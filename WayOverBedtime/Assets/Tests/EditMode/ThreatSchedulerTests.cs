using NUnit.Framework;
using WayOverBedtime.Core;

public class ThreatSchedulerTests
{
    [Test]
    public void NightOne_HasOnlyMother()
    {
        ThreatScheduler scheduler = new ThreatScheduler(1);

        Assert.IsNotNull(scheduler.Mother);
        Assert.IsNull(scheduler.Father);
        Assert.IsNull(scheduler.Shadow);
        Assert.AreEqual(12f, scheduler.Mother.Remaining, 0.001f);
    }

    [Test]
    public void NightTwo_AddsFather()
    {
        ThreatScheduler scheduler = new ThreatScheduler(2);

        Assert.IsNotNull(scheduler.Father);
        Assert.IsNull(scheduler.Shadow);
        Assert.AreEqual(20f, scheduler.Father.Remaining, 0.001f);
    }

    [Test]
    public void NightThree_AddsShadow()
    {
        ThreatScheduler scheduler = new ThreatScheduler(3);

        Assert.IsNotNull(scheduler.Shadow);
        Assert.AreEqual(14f, scheduler.Shadow.Remaining, 0.001f);
    }

    [Test]
    public void ClocksAdvanceAndEarliestWins()
    {
        ThreatScheduler scheduler = new ThreatScheduler(3,
            new[] { 12f, 10f },
            new[] { 20f, 24f },
            new[] { 14f, 12f });

        scheduler.Tick(12f);

        Assert.AreEqual(ThreatKind.Mother, scheduler.PickDue());
    }

    [Test]
    public void TieBreaksMotherThenFatherThenShadow()
    {
        ThreatScheduler scheduler = new ThreatScheduler(3,
            new[] { 10f },
            new[] { 10f },
            new[] { 10f });
        scheduler.Tick(10f);

        Assert.AreEqual(ThreatKind.Mother, scheduler.PickDue());
        scheduler.BeginEncounter(ThreatKind.Mother);
        scheduler.EndEncounter(true);
        scheduler.Tick(ThreatScheduler.PostEncounterGraceSeconds);

        Assert.AreEqual(ThreatKind.Father, scheduler.PickDue());
        scheduler.BeginEncounter(ThreatKind.Father);
        scheduler.EndEncounter(true);
        scheduler.Tick(ThreatScheduler.PostEncounterGraceSeconds);

        Assert.AreEqual(ThreatKind.Shadow, scheduler.PickDue());
    }

    [Test]
    public void OnlyResolvedClockAdvances()
    {
        ThreatScheduler scheduler = new ThreatScheduler(2,
            new[] { 12f, 10f },
            new[] { 20f, 24f },
            null);
        scheduler.Tick(12f);
        scheduler.BeginEncounter(ThreatKind.Mother);
        scheduler.EndEncounter(true);

        Assert.AreEqual(1, scheduler.Mother.Index);
        Assert.AreEqual(10f, scheduler.Mother.Remaining, 0.001f);
        Assert.AreEqual(0, scheduler.Father.Index);
        Assert.AreEqual(8f, scheduler.Father.Remaining, 0.001f);
    }

    [Test]
    public void GraceBlocksNewThreatAndFreezesClocks()
    {
        ThreatScheduler scheduler = new ThreatScheduler(2,
            new[] { 12f },
            new[] { 12.5f },
            null);
        scheduler.Tick(12f);
        scheduler.BeginEncounter(ThreatKind.Mother);
        scheduler.EndEncounter(true);

        Assert.IsNull(scheduler.PickDue());
        scheduler.Tick(2f);
        Assert.IsNull(scheduler.PickDue());
        Assert.AreEqual(0.5f, scheduler.Father.Remaining, 0.001f);

        scheduler.Tick(2f);
        scheduler.Tick(0.5f);
        Assert.AreEqual(ThreatKind.Father, scheduler.PickDue());
    }

    [Test]
    public void FailedEncounterDoesNotGrantGrace()
    {
        ThreatScheduler scheduler = new ThreatScheduler(1);
        scheduler.Tick(12f);
        scheduler.BeginEncounter(ThreatKind.Mother);
        scheduler.EndEncounter(false);

        Assert.IsNull(scheduler.ActiveThreat);
        Assert.AreEqual(0f, scheduler.GraceRemaining, 0.001f);
        Assert.AreEqual(0, scheduler.Mother.Index);
    }
}
