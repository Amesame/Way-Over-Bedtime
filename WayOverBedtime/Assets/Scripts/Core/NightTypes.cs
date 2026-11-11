namespace WayOverBedtime.Core
{
    public enum NightPhase
    {
        Menu,
        Playing,
        MusicLeadIn,
        Inspection,
        FakeDeparture,
        Recheck,
        Defence,
        Paused,
        Preparation,
        Victory,
        Defeat
    }

    public enum DefeatCause
    {
        None,
        Mother,
        Father,
        Shadow,
        Obstacle
    }

    public enum MinigameId
    {
        FightPanda,
        JumpingPanda,
        LaneRunner
    }
}
