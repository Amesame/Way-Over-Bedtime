using NUnit.Framework;
using WayOverBedtime.Core;

public class LaneRunnerModelTests
{
    [Test]
    public void CenterStart_FirstRowIsSafe()
    {
        LaneRunnerModel model = new LaneRunnerModel();

        model.Tick(3f);

        Assert.IsFalse(model.Lost);
        Assert.AreEqual(1, model.Score);
    }

    [Test]
    public void MovingIntoBlockedLane_Loses()
    {
        LaneRunnerModel model = new LaneRunnerModel();
        Assert.IsTrue(model.TryMove(-1));

        model.Tick(3f);

        Assert.IsTrue(model.Lost);
        Assert.AreEqual(0, model.Score);
    }

    [Test]
    public void EdgeMoveIsRejected()
    {
        LaneRunnerModel model = new LaneRunnerModel();

        Assert.IsTrue(model.TryMove(-1));
        Assert.IsFalse(model.TryMove(-1));
        Assert.AreEqual(Lane.Left, model.CurrentLane);
    }

    [Test]
    public void BlockedLaneCyclesLeftCentreRight()
    {
        LaneRunnerModel model = new LaneRunnerModel();

        Assert.AreEqual(Lane.Left, model.BlockedLane);
        model.Tick(3f);
        Assert.AreEqual(Lane.Centre, model.BlockedLane);

        Assert.IsTrue(model.TryMove(-1));
        model.Tick(3f);
        Assert.AreEqual(Lane.Right, model.BlockedLane);

        Assert.IsTrue(model.TryMove(1));
        model.Tick(3f);
        Assert.AreEqual(Lane.Left, model.BlockedLane);
        Assert.AreEqual(3, model.Score);
    }

    [Test]
    public void FiftySafeRows_Wins()
    {
        LaneRunnerModel model = new LaneRunnerModel();

        for (int i = 0; i < LaneRunnerModel.WinScore; i++)
        {
            MoveAwayFromBlockedLane(model);
            model.Tick(3f);
        }

        Assert.IsTrue(model.Won);
        Assert.AreEqual(LaneRunnerModel.WinScore, model.Score);
    }

    [Test]
    public void CollisionAtFortyNine_DoesNotWin()
    {
        LaneRunnerModel model = new LaneRunnerModel();

        for (int i = 0; i < LaneRunnerModel.WinScore - 1; i++)
        {
            MoveAwayFromBlockedLane(model);
            model.Tick(3f);
        }

        Assert.AreEqual(49, model.Score);
        MoveTo(model, model.BlockedLane);
        model.Tick(3f);

        Assert.IsTrue(model.Lost);
        Assert.IsFalse(model.Won);
        Assert.AreEqual(49, model.Score);
    }

    private static void MoveAwayFromBlockedLane(LaneRunnerModel model)
    {
        Lane target = model.BlockedLane == Lane.Left ? Lane.Centre : Lane.Left;
        MoveTo(model, target);
    }

    private static void MoveTo(LaneRunnerModel model, Lane target)
    {
        while (model.CurrentLane != target)
        {
            int direction = (int)target > (int)model.CurrentLane ? 1 : -1;
            Assert.IsTrue(model.TryMove(direction));
        }
    }
}
