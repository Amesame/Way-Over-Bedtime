using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

public sealed class PracticeLessonTests
{
    private static void WarmUp(PracticeLesson lesson)
    {
        Assert.IsFalse(lesson.Observe(false, false, 0));
        Assert.IsTrue(lesson.Observe(true, false, 0));
        Assert.IsTrue(lesson.Observe(false, false, 0));
        Assert.IsFalse(lesson.Observe(true, true, 0));
        Assert.IsTrue(lesson.Observe(false, true, 0));
        Assert.AreEqual(PracticeStep.Minigame, lesson.Step);
        Assert.IsFalse(lesson.Observe(true, false, lesson.Goal - 1));
        Assert.IsTrue(lesson.Observe(true, false, lesson.Goal));
    }
    [TestCase(1, 10)] [TestCase(2, 8)] [TestCase(3, 8)]
    public void ShortObjectivesThenOnlyThisNightsThreats(int night, int goal)
    {
        var lesson = new PracticeLesson(night);
        Assert.AreEqual(goal, lesson.Goal); WarmUp(lesson);
        lesson.EncounterFinished(ThreatKind.Mother, true);
        if (night > 1) lesson.EncounterFinished(ThreatKind.Father, true);
        if (night > 2) lesson.EncounterFinished(ThreatKind.Shadow, true);
        Assert.IsTrue(lesson.Complete);
    }
    [Test] public void FailureAndWrongEncounterCannotAdvanceTheLesson()
    {
        var lesson = new PracticeLesson(3); WarmUp(lesson);
        lesson.EncounterFinished(ThreatKind.Shadow, true);
        Assert.AreEqual(PracticeStep.Mother, lesson.Step);
        lesson.EncounterFinished(ThreatKind.Mother, false);
        Assert.AreEqual(1, lesson.Attempts);
        Assert.AreEqual(PracticeStep.Mother, lesson.Step);
        lesson.EncounterFinished(ThreatKind.Mother, true);
        Assert.AreEqual(PracticeStep.Father, lesson.Step);
    }
    [Test] public void PracticeResultCannotMutateCampaignOrPendingSubmissions()
    {
        string directory = Path.Combine(Path.GetTempPath(), "wob-practice-" + Guid.NewGuid());
        try
        {
            var store = new LocalStore(directory);
            var progress = new ProgressData { completedNightIds = new[] { 2 }, pendingSubmissions = new[] { new PendingSubmission { submission = new RunSubmission { runId = "ranked-pending" } } } };
            store.SaveProgress(progress); string before = File.ReadAllText(store.ProgressPath);
            var run = new RunUiSummary { mode = RunMode.Practice, night = 1, victory = true, runId = "practice" };
            Assert.AreEqual(SaveStatus.Failed, RunResultStore.Save(run, store));
            Assert.AreEqual(before, File.ReadAllText(store.ProgressPath));
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }
    private sealed class NeverSend : IApiTransport
    {
        public IEnumerator Send(ApiCall call, Action<ApiTransportResponse> completed)
        { Assert.Fail("Practice reached the HTTP transport"); yield break; }
    }
    [Test] public void PracticeSubmissionIsRejectedBeforeAnyNetworkRequest()
    {
        var client = new LeaderboardClient(transport: new NeverSend());
        ApiResult<RunSubmitResponse> result = null;
        var routine = client.SubmitRun(new RunSubmission { mode = "Practice" }, "", value => result = value);
        Assert.IsFalse(routine.MoveNext());
        Assert.AreEqual("PRACTICE_NOT_RANKED", result.ErrorCode);
    }
    [Test] public void LegacyPreferencesRemainReadableWithOptionalLearningFields()
    {
        var preferences = JsonUtility.FromJson<PreferencesData>("{\"schemaVersion\":1,\"tutorialSeen\":true}");
        Assert.IsTrue(preferences.tutorialSeen);
        Assert.IsTrue(preferences.practiceCompletedNightIds == null || preferences.practiceCompletedNightIds.Length == 0);
    }
}
