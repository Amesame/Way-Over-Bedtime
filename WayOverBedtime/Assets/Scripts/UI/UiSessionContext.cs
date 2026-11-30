using System;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

[Serializable]
public sealed class RunUiSummary
{
    public RunMode mode;
    public string runId;
    public int night;
    public MinigameId minigame;
    public bool victory;
    public DefeatCause defeatCause;
    public long elapsedMs;
    public int objectiveProgress;
    public string[] awardedBadges = Array.Empty<string>();
    public int unlockedNight;
    public int newlyUnlockedNight;
    public bool replayedClear;
    public bool campaignComplete;
    public bool submissionEligible;
    public SaveStatus saveOutcome;
    public string saveError;
    public string endedAtUtc;
    public RunSubmission submission;
}

public static class UiSessionContext
{
    public static RunMode NextMode;
    public static string PracticeFocus;
    public static RunUiSummary Result;
    public static string TitleDestination;
    public static string BriefingOrigin;
    public static string SceneForNight(int night) => night == 2 ? "Night2Scene" : night == 3 ? "Night3Scene" : "GameScene";
}
