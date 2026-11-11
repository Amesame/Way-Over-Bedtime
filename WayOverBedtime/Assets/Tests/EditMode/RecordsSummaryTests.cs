using NUnit.Framework;
using WayOverBedtime.Data;

public class RecordsSummaryTests
{
    [Test]
    public void FormatsMinutesAndSeconds()
    {
        Assert.AreEqual("0:00", RecordsSummary.FormatTime(0));
        Assert.AreEqual("1:01", RecordsSummary.FormatTime(61000));
        Assert.AreEqual("0:00", RecordsSummary.FormatTime(-500));
    }

    [Test]
    public void EmptyProgressExplainsWhatIsMissing()
    {
        string text = RecordsSummary.Build(new ProgressData());

        StringAssert.Contains("No nights cleared yet.", text);
        StringAssert.Contains("No best times yet.", text);
        StringAssert.Contains("Badges: none", text);
        StringAssert.Contains("No runs recorded yet.", text);
    }

    [Test]
    public void PopulatedProgressListsNightsBestsAndRecentRuns()
    {
        ProgressData progress = new ProgressData
        {
            completedNightIds = new[] { 1, 2 },
            bestTimes = new[]
            {
                new NightBest { nightId = 1, rulesVersion = "standard-v4", elapsedMs = 61000 }
            },
            badgeIds = new[] { "First Night" },
            recentResults = new[]
            {
                new RunRecord
                {
                    nightId = 2,
                    outcome = "Defeat",
                    failureCause = "Mother",
                    elapsedActiveMs = 42000
                }
            }
        };

        string text = RecordsSummary.Build(progress);

        StringAssert.Contains("Night 1, Night 2", text);
        StringAssert.Contains("Night 1: 1:01 (standard-v4)", text);
        StringAssert.Contains("First Night", text);
        StringAssert.Contains("Night 2: Defeat in 0:42 (Mother)", text);
    }
}
