using System;
using System.IO;
using NUnit.Framework;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

public class RunResultStoreTests
{
    private string root;
    private LocalStore store;
    [SetUp] public void Setup() { root=Path.Combine(Path.GetTempPath(),"wob-result-"+Guid.NewGuid()); store=new LocalStore(root); }
    [TearDown] public void Cleanup() { Directory.Delete(root,true); }
    private static RunUiSummary Victory(int night=2,string id="stable-run") => new RunUiSummary
    {
        runId=id,night=night,minigame=night==3 ? MinigameId.LaneRunner : night==2 ? MinigameId.JumpingPanda : MinigameId.FightPanda,
        victory=true,elapsedMs=234000,objectiveProgress=night==1 ? 60 : 50,endedAtUtc="2026-11-18T00:00:00Z",
        submission=new RunSubmission { runId=id,nightId=night,elapsedMs=234000,objectiveProgress=night==1 ? 60 : 50 }
    };
    [Test] public void CampaignRequiresThreeDistinctWinsInAnyOrder()
    {
        foreach (int night in new[] { 3, 3, 1, 2 })
        {
            var run = Victory(night, Guid.NewGuid().ToString());
            Assert.AreEqual(SaveStatus.Saved, RunResultStore.Save(run, store));
            store.LoadProgress(out var progress);
            Assert.AreEqual(night == 2, run.campaignComplete);
            Assert.AreEqual(night == 2, Array.Exists(progress.badgeIds, id => id == "Wide Awake"));
            if (night == 3) CollectionAssert.AreEqual(new[] { 3 }, progress.completedNightIds);
        }
    }
    [Test] public void RetryReloadsAndMergesWithoutDuplicatingOrLosingSubmissionState()
    {
        var run=Victory(); Assert.AreEqual(SaveStatus.Saved,RunResultStore.Save(run,store));
        store.LoadProgress(out var progress);
        progress.pendingSubmissions=new[]{new PendingSubmission { submission=run.submission,status=PendingSubmission.Sent }};
        store.SaveProgress(progress);
        Assert.AreEqual(SaveStatus.Saved,RunResultStore.Save(run,store));
        store.LoadProgress(out progress);
        Assert.AreEqual(1,progress.recentResults.Length); Assert.AreEqual(1,progress.completedNightIds.Length);
        Assert.AreEqual(3,progress.unlockedNight); Assert.AreEqual(PendingSubmission.Sent,progress.pendingSubmissions[0].status);
    }
    [Test] public void FailedWriteCanRecoverUsingTheSameInMemoryRun()
    {
        var run=Victory(); Directory.CreateDirectory(store.ProgressPath);
        Assert.AreEqual(SaveStatus.Failed,RunResultStore.Save(run,store));
        Assert.IsNotEmpty(run.saveError); Assert.AreEqual("stable-run",run.runId);
        Directory.Delete(store.ProgressPath);
        Assert.AreEqual(SaveStatus.Saved,RunResultStore.Save(run,store));
        store.LoadProgress(out var progress); Assert.AreEqual("stable-run",progress.recentResults[0].runId);
    }
    [Test] public void FutureSchemaIsPreservedByteForByte()
    {
        string original="{\"schemaVersion\":99,\"unknown\":\"preserve-me\"}";
        File.WriteAllText(store.ProgressPath,original);
        Assert.AreEqual(SaveStatus.FutureSchemaPreserved,RunResultStore.Save(Victory(),store));
        Assert.AreEqual(original,File.ReadAllText(store.ProgressPath));
    }
    [Test] public void DefeatRecordsUseExistingFormatAndDoNotUnlockNights()
    {
        var run=Victory(); run.victory=false; run.defeatCause=DefeatCause.Father;
        RunResultStore.Save(run,store); RunResultStore.Save(run,store);
        store.LoadProgress(out var progress); Assert.AreEqual(1,progress.recentResults.Length);
        Assert.AreEqual("Father",progress.recentResults[0].failureCause); Assert.AreEqual(1,progress.unlockedNight);
        Assert.IsNull(progress.lastVictory); Assert.IsEmpty(progress.completedNightIds);
    }
    [Test] public void DelayedRecoveryDoesNotReplaceANewerVictory()
    {
        var older=Victory(); var newer=Victory(1,"new-run"); newer.endedAtUtc="2026-11-18T01:00:00Z";
        RunResultStore.Save(newer,store); RunResultStore.Save(older,store);
        store.LoadProgress(out var progress); Assert.AreEqual("new-run",progress.lastVictory.runId);
    }
    [Test] public void OptionalPreferencesNormalizeOlderFiles()
    {
        File.WriteAllText(store.PreferencesPath,"{\"schemaVersion\":1,\"musicVolume\":0.4,\"tutorialSeen\":true}");
        store.LoadPreferences(out var preferences); Assert.AreEqual(1,preferences.textScale);
        Assert.IsFalse(preferences.reducedMotion); Assert.IsTrue(preferences.tutorialSeen); Assert.AreEqual(.4f,preferences.musicVolume);
        CollectionAssert.AreEqual(new[] { .35f, .8f, .8f, .8f }, preferences.soundMix);
        preferences.soundMix = new[] { 1f, .5f, 0f, .25f };
        Assert.AreEqual(SaveStatus.Saved, store.SavePreferences(preferences));
        Assert.AreEqual(LoadStatus.Loaded, store.LoadPreferences(out var reopened));
        CollectionAssert.AreEqual(preferences.soundMix, reopened.soundMix);
    }
    [Test] public void FutureBackupIsPreservedWhenPrimaryIsCorrupt()
    {
        File.WriteAllText(store.PreferencesPath,"corrupt");
        string original="{\"schemaVersion\":99,\"unknown\":\"backup\"}";
        File.WriteAllText(store.PreferencesPath+".bak",original);
        Assert.AreEqual(LoadStatus.FutureSchema,store.LoadPreferences(out var preferences));
        Assert.AreEqual(SaveStatus.FutureSchemaPreserved,store.SavePreferences(preferences));
        Assert.AreEqual(original,File.ReadAllText(store.PreferencesPath+".bak"));
        Assert.AreEqual("corrupt",File.ReadAllText(store.PreferencesPath));
    }
    [TestCase(1,"GameScene")][TestCase(2,"Night2Scene")][TestCase(3,"Night3Scene")]
    public void ResultRoutingRetainsNight(int night,string expected) => Assert.AreEqual(expected,UiSessionContext.SceneForNight(night));
}
