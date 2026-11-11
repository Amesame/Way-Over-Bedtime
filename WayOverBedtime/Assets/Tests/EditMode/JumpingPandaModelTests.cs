using NUnit.Framework;
using WayOverBedtime.Core;

public class JumpingPandaModelTests
{
    [Test]
    public void NoJumpAtFirstObstacle_Loses()
    {
        JumpingPandaModel model = new JumpingPandaModel();

        model.Tick(2f);

        Assert.IsTrue(model.Lost);
        Assert.AreEqual(0, model.Score);
    }

    [Test]
    public void MidpointJump_ClearsObstacle()
    {
        JumpingPandaModel model = new JumpingPandaModel();
        model.Tick(1.6f);

        Assert.IsTrue(model.TryJump());
        model.Tick(0.4f);

        Assert.IsFalse(model.Lost);
        Assert.AreEqual(1, model.Score);
        Assert.IsTrue(model.IsJumping);
        Assert.AreEqual(JumpingPandaModel.SafeCrossingTime, model.JumpElapsed, 0.001f);
    }

    [Test]
    public void LateJump_Collides()
    {
        JumpingPandaModel model = new JumpingPandaModel();
        model.Tick(1.9f);

        Assert.IsTrue(model.TryJump());
        model.Tick(0.1f);

        Assert.IsTrue(model.Lost);
    }

    [Test]
    public void AirborneJump_IsRejectedWithoutQueue()
    {
        JumpingPandaModel model = new JumpingPandaModel();
        model.Tick(1.6f);
        Assert.IsTrue(model.TryJump());

        model.Tick(0.1f);

        Assert.IsFalse(model.TryJump());
        Assert.IsTrue(model.IsJumping);
    }

    [Test]
    public void JumpFinishedBeforeObstacle_Loses()
    {
        JumpingPandaModel model = new JumpingPandaModel();
        model.Tick(1.0f);
        Assert.IsTrue(model.TryJump());

        model.Tick(1.0f);

        Assert.IsTrue(model.Lost);
    }

    [Test]
    public void OneHundredSafePasses_Wins()
    {
        JumpingPandaModel model = new JumpingPandaModel();

        for (int i = 0; i < JumpingPandaModel.WinScore; i++)
        {
            model.Tick(1.6f);
            Assert.IsTrue(model.TryJump());
            model.Tick(0.4f);
        }

        Assert.IsTrue(model.Won);
        Assert.AreEqual(JumpingPandaModel.WinScore, model.Score);
    }
}
