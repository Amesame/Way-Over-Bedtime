using NUnit.Framework;
using WayOverBedtime.Core;

public class ResultResolverTests
{
    [Test]
    public void PausedOrTerminal_ReturnsNoNewResult()
    {
        RunResult result = ResultResolver.Resolve(true, true, DefeatCause.Mother, true, true);

        Assert.IsFalse(result.IsTerminal);
        Assert.IsFalse(result.Victory);
    }

    [Test]
    public void EnemyUnsafe_BeatsObjectiveCompletion()
    {
        RunResult result = ResultResolver.Resolve(false, true, DefeatCause.Father, false, true);

        Assert.IsTrue(result.IsTerminal);
        Assert.IsFalse(result.Victory);
        Assert.AreEqual(DefeatCause.Father, result.Cause);
    }

    [Test]
    public void MinigameCollision_BeatsObjectiveCompletion()
    {
        RunResult result = ResultResolver.Resolve(false, false, DefeatCause.None, true, true);

        Assert.IsTrue(result.IsTerminal);
        Assert.IsFalse(result.Victory);
        Assert.AreEqual(DefeatCause.Obstacle, result.Cause);
    }

    [Test]
    public void ObjectiveComplete_WithoutHazards_Wins()
    {
        RunResult result = ResultResolver.Resolve(false, false, DefeatCause.None, false, true);

        Assert.IsTrue(result.IsTerminal);
        Assert.IsTrue(result.Victory);
    }

    [Test]
    public void NoTerminalCondition_ReturnsNoResult()
    {
        RunResult result = ResultResolver.Resolve(false, false, DefeatCause.None, false, false);

        Assert.IsFalse(result.IsTerminal);
        Assert.IsFalse(result.Victory);
    }

    [Test]
    public void EnemyUnsafe_WithoutCause_DefaultsToMother()
    {
        RunResult result = ResultResolver.Resolve(false, true, DefeatCause.None, false, false);

        Assert.IsTrue(result.IsTerminal);
        Assert.AreEqual(DefeatCause.Mother, result.Cause);
    }
}
