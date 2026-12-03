using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using WayOverBedtime.Data;
using Object = UnityEngine.Object;

public sealed class LedgerJourneyTests : UiPointerFixture
{
    // The presenter and JSON client are the production instances. Only the HTTP exchange is staged.
    private sealed class DelayedReply : IApiTransport
    {
        public readonly List<ApiCall> calls = new List<ApiCall>();
        public ApiTransportResponse reply;
        public IEnumerator Send(ApiCall call, Action<ApiTransportResponse> completed)
        {
            calls.Add(call);
            yield return new WaitUntil(() => reply != null);
            var response = reply;
            reply = null;
            completed(response);
        }
    }

    [UnityTest] public IEnumerator OfferedVictoryCanRegisterSubmitAndRetryWithoutLosingItsRunId()
    {
        var store = new LocalStore();
        store.LoadProgress(out var prior);
        var guest = GuestSession.Load();
        var previousResult = UiSessionContext.Result;
        var payload = new RunSubmission { runId = "local-ledger", nightId = 1, elapsedMs = 125000 };
        try
        {
            store.SaveProgress(new ProgressData { lastVictory = payload });
            GuestSession.Clear();
            UiSessionContext.Result = new RunUiSummary { submission = payload, night = 1, victory = true,
                saveOutcome = SaveStatus.Saved, submissionEligible = true };
            SceneManager.LoadScene("WinScene");
            yield return new WaitForSecondsRealtime(.45f);
            yield return Tap(Object.FindFirstObjectByType<RunResultPresenter>().submit, true);
            yield return new WaitForSecondsRealtime(.65f);
            var menu = Object.FindFirstObjectByType<MetaMenuController>();
            var view = menu.view;
            var server = InstallTransport(menu);
            Assert.IsTrue(view.boardTabs.sections[1].activeInHierarchy);
            yield return Tap(view.nickname, true);
            view.nickname.text = "SleepyPanda";
            yield return Tap(view.register, true);
            Assert.IsFalse(view.register.interactable);
            Assert.AreEqual(1, server.calls.Count);
            server.reply = new ApiTransportResponse {StatusCode=201, Body="{\"guestId\":\"test\",\"nickname\":\"SleepyPanda\",\"bearerToken\":\"fixture\"}"};
            yield return new WaitForSecondsRealtime(.2f);
            Assert.IsTrue(view.boardTabs.sections[2].activeInHierarchy);
            Assert.AreEqual("SleepyPanda", GuestSession.Load().nickname);
            yield return Tap(view.submit, true);
            server.reply = new ApiTransportResponse {StatusCode=0, Error="offline"};
            yield return new WaitForSecondsRealtime(.25f);
            StringAssert.Contains("Pending", view.submissionStatus.text);
            store.LoadProgress(out var progress);
            Assert.AreEqual(PendingSubmission.Pending, progress.pendingSubmissions.Single().status);
            var retry = view.pendingRows.GetComponentInChildren<Button>();
            yield return Tap(retry, true);
            Assert.AreEqual(server.calls[1].JsonBody, server.calls[2].JsonBody);
            server.reply = new ApiTransportResponse {StatusCode=201, Body="{\"runId\":\"local-ledger\",\"status\":\"accepted\"}"};
            yield return new WaitForSecondsRealtime(.25f);
            StringAssert.Contains("Sent", view.submissionStatus.text);
            store.LoadProgress(out progress);
            Assert.AreEqual(PendingSubmission.Sent, progress.pendingSubmissions.Single().status);
            Assert.IsNull(view.pendingRows.GetComponentInChildren<Button>());
            Assert.IsFalse(view.submit.gameObject.activeInHierarchy);
        }
        finally { store.SaveProgress(prior); GuestSession.Save(guest); UiSessionContext.Result = previousResult; }
    }

    [UnityTest] public IEnumerator CachedRankingsSurviveOfflineReplyWhileReadingAnotherSection()
    {
        var store = new LocalStore();
        store.LoadProgress(out var prior);
        try
        {
            store.SaveProgress(new ProgressData());
            SceneManager.LoadScene("TitleScene");
            yield return new WaitForSecondsRealtime(.45f);
            var menu = Object.FindFirstObjectByType<MetaMenuController>();
            var server = InstallTransport(menu);
            var view = menu.view;
            yield return Tap(view.leaderboardAction, true);
            yield return Tap(view.refresh, true);
            server.reply = new ApiTransportResponse {StatusCode=200, Body="{\"nightId\":1,\"fetchedAtUtc\":\"2026-11-19T03:00:00Z\",\"entries\":[{\"rank\":1,\"nickname\":\"UnderTheCovers16\",\"elapsedMs\":125000}]}"};
            yield return new WaitForSecondsRealtime(.25f);
            yield return Tap(view.refresh, true);
            yield return Tap(view.boardTabs.buttons[1], true);
            server.reply = new ApiTransportResponse {StatusCode=0, Error="timeout"};
            yield return new WaitForSecondsRealtime(.25f);
            Assert.IsTrue(view.boardTabs.sections[1].activeInHierarchy);
            Assert.IsFalse(view.leaderboard.status.gameObject.activeInHierarchy);
            yield return Tap(view.boardTabs.buttons[0], true);
            StringAssert.Contains("Showing cached times", view.leaderboard.status.text);
            Assert.IsTrue(view.boardRows.GetComponentsInChildren<TMPro.TMP_Text>().Any(x=>x.text=="UnderTheCovers16"));
            yield return Tap(view.nightTabs[1], true);
            Assert.IsFalse(view.leaderboard.status.gameObject.activeInHierarchy);
            yield return Tap(view.refresh, true);
            server.reply = new ApiTransportResponse {StatusCode=200, Body="{\"nightId\":2,\"entries\":[]}"};
            yield return new WaitForSecondsRealtime(.2f);
            Assert.AreEqual("No times for Night 2", view.rankEmptyTitle.text);
        }
        finally { store.SaveProgress(prior); }
    }

    private static DelayedReply InstallTransport(MetaMenuController menu)
    {
        var transport = new DelayedReply();
        typeof(MetaMenuController).GetField("leaderboardClient", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(menu, new LeaderboardClient("https://example.invalid", transport));
        return transport;
    }

    [UnityTest] public IEnumerator RejectedSubmissionRemainsReadableWhenTheLedgerReopens()
    {
        var store = new LocalStore();
        store.LoadProgress(out var previous);
        var guest = GuestSession.Load();
        try
        {
            var run = new RunSubmission {runId="rejected-run",nightId=2,elapsedMs=201000};
            store.SaveProgress(new ProgressData {lastVictory=run});
            GuestSession.Save(new GuestSessionData {guestId="test",nickname="SleepyPanda",bearerToken="fixture"});
            UiSessionContext.TitleDestination=null;
            SceneManager.LoadScene("TitleScene");
            yield return null;
            yield return null;
            yield return new WaitForSecondsRealtime(.3f);
            var menu=Object.FindFirstObjectByType<MetaMenuController>();
            var v=menu.view;
            var server=InstallTransport(menu);
            yield return Tap(v.leaderboardAction,true);
            yield return Tap(v.boardTabs.buttons[2],true);
            yield return Tap(v.submit,true);
            server.reply=new ApiTransportResponse {StatusCode=422,Body="{\"code\":\"invalid_run\"}"};
            yield return new WaitForSecondsRealtime(.25f);
            Assert.IsTrue(v.submissionStatus.text.Contains("Rejected"));
            yield return Tap(v.leaderboard.back,true);
            yield return Tap(v.leaderboardAction,true);
            if (!v.boardTabs.sections[2].activeInHierarchy) yield return Tap(v.boardTabs.buttons[2],true);
            store.LoadProgress(out var saved);
            Assert.AreEqual(PendingSubmission.Rejected,saved.pendingSubmissions.Single().status);
            Assert.IsNull(v.pendingRows.GetComponentInChildren<Button>());
            Assert.IsFalse(v.submit.gameObject.activeInHierarchy);
            Assert.IsTrue(v.pendingRows.GetComponentsInChildren<TMPro.TMP_Text>().Any(label =>
                label.text=="Rejected" || label.text.Contains("could not be accepted")));
            Assert.AreEqual(1,server.calls.Count);
        }
        finally { store.SaveProgress(previous); GuestSession.Save(guest); }
    }
}
