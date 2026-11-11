using NUnit.Framework;
using WayOverBedtime.Core;

public class RunClockTests
{
    [Test]
    public void Tick_AccumulatesOnlyWhenCounting()
    {
        RunClock clock = new RunClock();

        clock.Tick(0.5f, true);
        clock.Tick(0.25f, true);

        Assert.AreEqual(0.75f, clock.ActiveElapsed, 0.0001f);
    }

    [Test]
    public void Tick_PausedDoesNotAdvance()
    {
        RunClock clock = new RunClock();
        clock.Tick(1f, true);

        clock.Tick(2f, false);

        Assert.AreEqual(1f, clock.ActiveElapsed, 0.0001f);
    }

    [Test]
    public void Reset_ClearsElapsed()
    {
        RunClock clock = new RunClock();
        clock.Tick(3f, true);

        clock.Reset();

        Assert.AreEqual(0f, clock.ActiveElapsed, 0.0001f);
    }
}
