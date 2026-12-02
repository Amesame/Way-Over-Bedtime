using System;
using System.Collections.Generic;
using WayOverBedtime.Data;

/// <summary>Reload before every commit. Retry merges the same run into current progress.</summary>
public static class RunResultStore
{
    public static SaveStatus Save(RunUiSummary run, LocalStore store = null)
    {
        if (run.mode != WayOverBedtime.Core.RunMode.Standard)
        {
            run.saveError = "Practice does not create campaign results.";
            return run.saveOutcome = SaveStatus.Failed;
        }
        try
        {
            store = store ?? new LocalStore();
            if (store.LoadProgress(out var progress) == LoadStatus.FutureSchema)
            {
                run.saveError = "This save belongs to a newer version. Its file has been preserved.";
                return run.saveOutcome = SaveStatus.FutureSchemaPreserved;
            }
            var results = new List<RunRecord>(progress.recentResults ?? Array.Empty<RunRecord>());
            bool runWasRecorded = results.Exists(record => record.runId == run.runId);
            if (!runWasRecorded)
            {
                results.Insert(0, new RunRecord { runId = run.runId, nightId = run.night,
                    rulesVersion = "standard-v4", outcome = run.victory ? "Victory" : "Defeat",
                    failureCause = run.defeatCause.ToString(), elapsedActiveMs = run.elapsedMs, endedAtUtc = run.endedAtUtc });
                if (results.Count > 20) results.RemoveRange(20, results.Count - 20);
                progress.recentResults = results.ToArray();
            }
            if (run.victory)
            {
                var completed = new List<int>(progress.completedNightIds ?? Array.Empty<int>());
                if (!completed.Contains(run.night)) completed.Add(run.night);
                else if (!runWasRecorded) run.replayedClear = true;
                run.newlyUnlockedNight = 0;
                completed.Sort(); progress.completedNightIds = completed.ToArray();
                run.campaignComplete = completed.Contains(1) && completed.Contains(2) && completed.Contains(3);
                var bests = new List<NightBest>(progress.bestTimes ?? Array.Empty<NightBest>());
                var best = bests.Find(item => item.nightId == run.night && item.rulesVersion == "standard-v4");
                if (best == null) bests.Add(new NightBest { nightId = run.night, rulesVersion = "standard-v4", elapsedMs = run.elapsedMs });
                else best.elapsedMs = Math.Min(best.elapsedMs, run.elapsedMs);
                progress.bestTimes = bests.ToArray();
                var badges = new List<string>(progress.badgeIds ?? Array.Empty<string>());
                var earned = new List<string>(run.awardedBadges ?? Array.Empty<string>());
                if (run.night == 1 && !badges.Contains("First Night")) { badges.Add("First Night"); if (!earned.Contains("First Night")) earned.Add("First Night"); }
                if (completed.Contains(1) && completed.Contains(2) && completed.Contains(3) && !badges.Contains("Wide Awake"))
                { badges.Add("Wide Awake"); if (!earned.Contains("Wide Awake")) earned.Add("Wide Awake"); }
                progress.badgeIds = badges.ToArray();
                run.awardedBadges = earned.ToArray();
                // A delayed recovery must not replace a newer victory chosen for submission.
                bool newerVictory = results.Exists(item => item.runId != run.runId && item.outcome == "Victory"
                    && string.CompareOrdinal(item.endedAtUtc, run.endedAtUtc) > 0);
                if (!newerVictory) progress.lastVictory = run.submission;
                run.unlockedNight = progress.unlockedNight;
            }
            run.saveOutcome = store.SaveProgress(progress);
            run.saveError = run.saveOutcome == SaveStatus.Saved ? null : run.saveOutcome == SaveStatus.FutureSchemaPreserved
                ? "A newer-version save or backup is preserved. Open it with the newer version."
                : store.LastError ?? "The progress file could not be written.";
            return run.saveOutcome;
        }
        catch (Exception exception)
        { run.saveError = exception.Message; return run.saveOutcome = SaveStatus.Failed; }
    }
}
