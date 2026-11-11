using System;
using System.IO;
using NUnit.Framework;
using WayOverBedtime.Data;

public class LocalStoreTests
{
    private string root;
    private LocalStore store;

    [SetUp]
    public void SetUp()
    {
        root = Path.Combine(Path.GetTempPath(), "wob-local-store-" + Guid.NewGuid().ToString("N"));
        store = new LocalStore(root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(root))
        {
            Directory.Delete(root, true);
        }
    }

    [Test]
    public void PreferencesRoundTrip()
    {
        PreferencesData saved = new PreferencesData
        {
            musicVolume = 0.4f,
            effectsVolume = 0.7f,
            hapticsEnabled = false,
            reducedFlash = true,
            reducedVibration = true,
            tutorialSeen = true
        };

        Assert.AreEqual(SaveStatus.Saved, store.SavePreferences(saved));
        Assert.AreEqual(LoadStatus.Loaded, store.LoadPreferences(out PreferencesData loaded));

        Assert.AreEqual(0.4f, loaded.musicVolume, 0.001f);
        Assert.AreEqual(0.7f, loaded.effectsVolume, 0.001f);
        Assert.IsFalse(loaded.hapticsEnabled);
        Assert.IsTrue(loaded.reducedFlash);
        Assert.IsTrue(loaded.reducedVibration);
        Assert.IsTrue(loaded.tutorialSeen);
    }

    [Test]
    public void ProgressRoundTrip()
    {
        ProgressData saved = new ProgressData
        {
            completedNightIds = new[] { 1, 2 },
            unlockedNight = 3,
            bestTimes = new[]
            {
                new NightBest { nightId = 1, rulesVersion = "standard-v4", elapsedMs = 61000 }
            },
            badgeIds = new[] { "First Night" },
            recentResults = new[]
            {
                new RunRecord
                {
                    runId = "run-1",
                    nightId = 1,
                    rulesVersion = "standard-v4",
                    outcome = "Victory",
                    failureCause = "None",
                    elapsedActiveMs = 61000,
                    endedAtUtc = "2026-11-11T00:00:00Z"
                }
            }
        };

        Assert.AreEqual(SaveStatus.Saved, store.SaveProgress(saved));
        Assert.AreEqual(LoadStatus.Loaded, store.LoadProgress(out ProgressData loaded));

        Assert.AreEqual(3, loaded.unlockedNight);
        Assert.AreEqual(2, loaded.completedNightIds.Length);
        Assert.AreEqual(61000, loaded.bestTimes[0].elapsedMs);
        Assert.AreEqual("First Night", loaded.badgeIds[0]);
        Assert.AreEqual("run-1", loaded.recentResults[0].runId);
    }

    [Test]
    public void CorruptPrimaryRecoversLastValidBackup()
    {
        Assert.AreEqual(SaveStatus.Saved, store.SavePreferences(new PreferencesData { musicVolume = 0.4f }));
        Assert.AreEqual(SaveStatus.Saved, store.SavePreferences(new PreferencesData { musicVolume = 0.8f }));
        File.WriteAllText(store.PreferencesPath, "{not valid json");

        Assert.AreEqual(LoadStatus.RecoveredBackup, store.LoadPreferences(out PreferencesData loaded));
        Assert.AreEqual(0.4f, loaded.musicVolume, 0.001f);
    }

    [Test]
    public void BothFilesCorruptUsesDefaults()
    {
        File.WriteAllText(store.PreferencesPath, "broken");
        File.WriteAllText(store.PreferencesPath + ".bak", "broken too");

        Assert.AreEqual(LoadStatus.Defaults, store.LoadPreferences(out PreferencesData loaded));
        Assert.AreEqual(1f, loaded.musicVolume, 0.001f);
        Assert.IsTrue(loaded.hapticsEnabled);
    }

    [Test]
    public void FutureSchemaIsPreservedAndNotOverwritten()
    {
        string futureJson = "{\"schemaVersion\":2,\"musicVolume\":0.1}";
        File.WriteAllText(store.PreferencesPath, futureJson);

        Assert.AreEqual(LoadStatus.FutureSchema, store.LoadPreferences(out _));
        Assert.AreEqual(SaveStatus.FutureSchemaPreserved, store.SavePreferences(new PreferencesData()));
        Assert.AreEqual(futureJson, File.ReadAllText(store.PreferencesPath));
    }

    [Test]
    public void MissingFilesUseDefaults()
    {
        Assert.AreEqual(LoadStatus.Defaults, store.LoadProgress(out ProgressData progress));
        Assert.AreEqual(1, progress.unlockedNight);
        Assert.AreEqual(0, progress.completedNightIds.Length);
    }

    [Test]
    public void ProgressPayloadQueueAndBoardCacheRoundTrip()
    {
        ProgressData saved = new ProgressData
        {
            lastVictory = new RunSubmission
            {
                runId = "run-queue-1",
                nightId = 3,
                elapsedMs = 234000,
                minigameId = "LaneRunner",
                objectiveProgress = 50,
                motherSurvivals = 2,
                fatherSurvivals = 1,
                shadowDefences = 1
            },
            pendingSubmissions = new[]
            {
                new PendingSubmission
                {
                    submission = new RunSubmission { runId = "run-queue-1", nightId = 3 },
                    status = PendingSubmission.Pending,
                    updatedAtUtc = "2026-11-11T00:00:00Z"
                }
            },
            leaderboardCache = new LeaderboardCache
            {
                nightId = 3,
                rulesVersion = "standard-v4",
                fetchedAtUtc = "2026-11-11T00:00:00Z",
                entries = new[]
                {
                    new LeaderboardEntry { rank = 1, nickname = "MoonRabbit", elapsedMs = 234000, runId = "run-queue-1" }
                }
            }
        };

        Assert.AreEqual(SaveStatus.Saved, store.SaveProgress(saved));
        Assert.AreEqual(LoadStatus.Loaded, store.LoadProgress(out ProgressData loaded));

        Assert.AreEqual("run-queue-1", loaded.lastVictory.runId);
        Assert.AreEqual(50, loaded.lastVictory.objectiveProgress);
        Assert.AreEqual(PendingSubmission.Pending, loaded.pendingSubmissions[0].status);
        Assert.AreEqual("MoonRabbit", loaded.leaderboardCache.entries[0].nickname);
    }

    [Test]
    public void SuccessfulSaveLeavesNoTemporaryFile()
    {
        Assert.AreEqual(SaveStatus.Saved, store.SavePreferences(new PreferencesData()));

        Assert.IsFalse(File.Exists(store.PreferencesPath + ".tmp"));
    }
}
