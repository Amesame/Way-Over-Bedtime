namespace WayOverBedtime.Core
{
    /// <summary>
    /// Accumulates run time only while the phase explicitly counts it.
    /// Loading, menu, pause, preparation and terminal phases must pass false.
    /// </summary>
    public sealed class RunClock
    {
        public float ActiveElapsed { get; private set; }

        public void Reset()
        {
            ActiveElapsed = 0f;
        }

        public void Tick(float deltaSeconds, bool counts)
        {
            if (!counts || deltaSeconds <= 0f)
            {
                return;
            }

            ActiveElapsed += deltaSeconds;
        }
    }
}
