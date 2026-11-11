using System;

namespace WayOverBedtime.Core
{
    /// <summary>
    /// Night 2 Jumping Panda rules. Pure logic: the caller advances simulation
    /// time only while the minigame is running (not hidden, paused or in a threat).
    /// </summary>
    public sealed class JumpingPandaModel
    {
        public const int WinScore = 100;
        public const float ObstacleInterval = 2f;
        public const float FirstObstacleTime = 2f;
        public const float JumpDuration = 0.8f;
        public const float SafeCrossingTime = 0.4f;
        public const float SafeWindowStart = 0.2f;
        public const float SafeWindowEnd = 0.6f;

        public float SimulationTime { get; private set; }
        public int Score { get; private set; }
        public bool Lost { get; private set; }
        public bool Won { get; private set; }
        public bool IsJumping { get; private set; }
        public float JumpElapsed { get; private set; }
        public float NextObstacleTime { get; private set; }

        public bool IsGrounded => !IsJumping;
        public bool IsTerminal => Lost || Won;

        public JumpingPandaModel()
        {
            Reset();
        }

        public void Reset()
        {
            SimulationTime = 0f;
            Score = 0;
            Lost = false;
            Won = false;
            IsJumping = false;
            JumpElapsed = 0f;
            NextObstacleTime = FirstObstacleTime;
        }

        public bool TryJump()
        {
            if (IsTerminal || IsJumping)
            {
                return false;
            }

            IsJumping = true;
            JumpElapsed = 0f;
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            if (IsTerminal || deltaSeconds <= 0f)
            {
                return;
            }

            float target = SimulationTime + deltaSeconds;
            while (!IsTerminal)
            {
                float jumpEnd = IsJumping ? SimulationTime + (JumpDuration - JumpElapsed) : float.PositiveInfinity;
                float nextEvent = Math.Min(NextObstacleTime, jumpEnd);

                if (nextEvent > target)
                {
                    AdvanceTo(target);
                    break;
                }

                AdvanceTo(nextEvent);

                if (nextEvent == jumpEnd)
                {
                    LandJump();
                    continue;
                }

                EvaluateObstacle();
            }
        }

        private void AdvanceTo(float time)
        {
            float delta = time - SimulationTime;
            SimulationTime = time;
            if (IsJumping)
            {
                JumpElapsed += delta;
            }
        }

        private void LandJump()
        {
            IsJumping = false;
            JumpElapsed = 0f;
        }

        private void EvaluateObstacle()
        {
            bool safe = IsJumping && JumpElapsed >= SafeWindowStart && JumpElapsed <= SafeWindowEnd;
            if (!safe)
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

            NextObstacleTime += ObstacleInterval;
        }
    }
}
