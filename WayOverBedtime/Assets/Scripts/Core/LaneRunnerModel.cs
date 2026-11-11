namespace WayOverBedtime.Core
{
    public enum Lane
    {
        Left = 0,
        Centre = 1,
        Right = 2
    }

    /// <summary>
    /// Night 3 Panda Lane Runner rules with the fixed lane-v1 course:
    /// one blocked lane cycling Left, Centre, Right every row.
    /// </summary>
    public sealed class LaneRunnerModel
    {
        public const int WinScore = 50;
        public const float RowInterval = 3f;
        public const float FirstRowTime = 3f;

        public float SimulationTime { get; private set; }
        public int Score { get; private set; }
        public bool Lost { get; private set; }
        public bool Won { get; private set; }
        public Lane CurrentLane { get; private set; }
        public Lane BlockedLane { get; private set; }
        public float NextRowTime { get; private set; }

        private int rowIndex;

        public bool IsTerminal => Lost || Won;

        public LaneRunnerModel()
        {
            Reset();
        }

        public void Reset()
        {
            SimulationTime = 0f;
            Score = 0;
            Lost = false;
            Won = false;
            CurrentLane = Lane.Centre;
            BlockedLane = Lane.Left;
            NextRowTime = FirstRowTime;
            rowIndex = 0;
        }

        public bool TryMove(int direction)
        {
            if (IsTerminal || direction == 0)
            {
                return false;
            }

            int next = (int)CurrentLane + (direction > 0 ? 1 : -1);
            if (next < (int)Lane.Left || next > (int)Lane.Right)
            {
                return false;
            }

            CurrentLane = (Lane)next;
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            if (IsTerminal || deltaSeconds <= 0f)
            {
                return;
            }

            float target = SimulationTime + deltaSeconds;
            while (!IsTerminal && NextRowTime <= target)
            {
                SimulationTime = NextRowTime;

                if (CurrentLane == BlockedLane)
                {
                    Lost = true;
                    return;
                }

                Score++;
                if (Score >= WinScore)
                {
                    Won = true;
                    return;
                }

                rowIndex++;
                BlockedLane = (Lane)(rowIndex % 3);
                NextRowTime += RowInterval;
            }

            if (!IsTerminal)
            {
                SimulationTime = target;
            }
        }
    }
}
