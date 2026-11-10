namespace WayOverBedtime.Core
{
    public readonly struct RunResult
    {
        public readonly bool IsTerminal;
        public readonly bool Victory;
        public readonly DefeatCause Cause;

        public RunResult(bool isTerminal, bool victory, DefeatCause cause)
        {
            IsTerminal = isTerminal;
            Victory = victory;
            Cause = cause;
        }
    }

    /// <summary>
    /// Result priority: pause/terminal guard, enemy safety/deadline, minigame collision,
    /// then minigame victory. One caller commits the returned result once.
    /// </summary>
    public static class ResultResolver
    {
        public static RunResult Resolve(
            bool pausedOrTerminal,
            bool enemyUnsafe,
            DefeatCause enemyCause,
            bool minigameCollision,
            bool objectiveComplete)
        {
            if (pausedOrTerminal)
            {
                return default;
            }

            if (enemyUnsafe)
            {
                return new RunResult(
                    true,
                    false,
                    enemyCause == DefeatCause.None ? DefeatCause.Mother : enemyCause);
            }

            if (minigameCollision)
            {
                return new RunResult(true, false, DefeatCause.Obstacle);
            }

            if (objectiveComplete)
            {
                return new RunResult(true, true, DefeatCause.None);
            }

            return default;
        }
    }
}
