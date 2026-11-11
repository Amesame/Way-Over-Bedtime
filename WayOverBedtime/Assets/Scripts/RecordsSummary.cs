using System.Text;
using WayOverBedtime.Data;

/// <summary>
/// C5: human-readable summary of the local campaign record. Pure formatting so
/// the Records panel and tests share the same wording.
/// </summary>
public static class RecordsSummary
{
    public static string Build(ProgressData progress)
    {
        StringBuilder text = new StringBuilder(512);
        text.AppendLine("NIGHTS CLEARED");
        if (progress.completedNightIds == null || progress.completedNightIds.Length == 0)
        {
            text.AppendLine("No nights cleared yet.");
        }
        else
        {
            text.Append("Night ");
            text.AppendLine(string.Join(", Night ", progress.completedNightIds));
        }

        text.AppendLine();
        text.AppendLine("PERSONAL BESTS");
        if (progress.bestTimes == null || progress.bestTimes.Length == 0)
        {
            text.AppendLine("No best times yet.");
        }
        else
        {
            foreach (NightBest best in progress.bestTimes)
            {
                text.Append("Night ");
                text.Append(best.nightId);
                text.Append(": ");
                text.Append(FormatTime(best.elapsedMs));
                text.Append(" (");
                text.Append(string.IsNullOrEmpty(best.rulesVersion) ? "unknown rules" : best.rulesVersion);
                text.AppendLine(")");
            }
        }

        text.AppendLine();
        text.Append("Badges: ");
        text.AppendLine(progress.badgeIds == null || progress.badgeIds.Length == 0
            ? "none"
            : string.Join(", ", progress.badgeIds));

        text.AppendLine();
        text.AppendLine("RECENT RESULTS");
        if (progress.recentResults == null || progress.recentResults.Length == 0)
        {
            text.AppendLine("No runs recorded yet.");
        }
        else
        {
            int shown = 0;
            foreach (RunRecord run in progress.recentResults)
            {
                if (shown >= 5)
                {
                    break;
                }

                text.Append("Night ");
                text.Append(run.nightId);
                text.Append(": ");
                text.Append(string.IsNullOrEmpty(run.outcome) ? "Unknown" : run.outcome);
                text.Append(" in ");
                text.Append(FormatTime(run.elapsedActiveMs));
                if (!string.IsNullOrEmpty(run.failureCause) && run.failureCause != "None")
                {
                    text.Append(" (");
                    text.Append(run.failureCause);
                    text.Append(")");
                }

                text.AppendLine();
                shown++;
            }
        }

        return text.ToString();
    }

    public static string FormatTime(long milliseconds)
    {
        if (milliseconds < 0)
        {
            milliseconds = 0;
        }

        long totalSeconds = milliseconds / 1000;
        long minutes = totalSeconds / 60;
        long seconds = totalSeconds % 60;
        return minutes + ":" + seconds.ToString("00");
    }
}
