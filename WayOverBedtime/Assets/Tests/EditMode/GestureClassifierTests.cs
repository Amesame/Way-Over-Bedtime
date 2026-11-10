using NUnit.Framework;
using WayOverBedtime.Core;

public class GestureClassifierTests
{
    [Test]
    public void SwipeUp_At48Dp_IsSwipeUp()
    {
        GestureKind kind = GestureClassifier.Classify(500f, 300f, 500f, 348f, 0.2f, 1f, out float travelDp);

        Assert.AreEqual(GestureKind.SwipeUp, kind);
        Assert.AreEqual(48f, travelDp, 0.01f);
    }

    [Test]
    public void SwipeDown_At48Dp_IsSwipeDown()
    {
        GestureKind kind = GestureClassifier.Classify(500f, 300f, 500f, 252f, 0.2f, 1f, out _);

        Assert.AreEqual(GestureKind.SwipeDown, kind);
    }

    [Test]
    public void Below48Dp_IsTap()
    {
        GestureKind kind = GestureClassifier.Classify(500f, 300f, 500f, 347f, 0.2f, 1f, out float travelDp);

        Assert.AreEqual(GestureKind.Tap, kind);
        Assert.AreEqual(47f, travelDp, 0.01f);
    }

    [Test]
    public void DiagonalTravel60Dp_WithVerticalBelowThreshold_IsNone()
    {
        GestureKind kind = GestureClassifier.Classify(500f, 300f, 537.2f, 347f, 0.2f, 1f, out float travelDp);

        Assert.AreEqual(GestureKind.None, kind);
        Assert.That(travelDp, Is.GreaterThan(48f));
    }

    [Test]
    public void HorizontalTravel60Dp_IsNone()
    {
        GestureKind kind = GestureClassifier.Classify(500f, 300f, 560f, 300f, 0.2f, 1f, out _);

        Assert.AreEqual(GestureKind.None, kind);
    }

    [Test]
    public void At2xDensity_96Pixels_Is48DpSwipe()
    {
        GestureKind kind = GestureClassifier.Classify(500f, 300f, 500f, 396f, 0.2f, 2f, out float travelDp);

        Assert.AreEqual(GestureKind.SwipeUp, kind);
        Assert.AreEqual(48f, travelDp, 0.01f);
    }

    [Test]
    public void LongPressBelowTravelThreshold_IsNotTap()
    {
        GestureKind kind = GestureClassifier.Classify(500f, 300f, 510f, 310f, 0.5f, 1f, out _);

        Assert.AreEqual(GestureKind.None, kind);
    }

    [Test]
    public void SwipeOrigin_RightHalf_IsAllowed()
    {
        Assert.IsTrue(GestureClassifier.IsSwipeOriginAllowed(500f, 400f, 1000f, 600f));
    }

    [Test]
    public void SwipeOrigin_LowerHalf_IsAllowed()
    {
        Assert.IsTrue(GestureClassifier.IsSwipeOriginAllowed(200f, 300f, 1000f, 600f));
    }

    [Test]
    public void SwipeOrigin_TopLeft_IsRejected()
    {
        Assert.IsFalse(GestureClassifier.IsSwipeOriginAllowed(200f, 400f, 1000f, 600f));
    }

    [Test]
    public void NonPositiveDensityScale_IsNone()
    {
        GestureKind kind = GestureClassifier.Classify(0f, 0f, 0f, 100f, 0.1f, 0f, out _);

        Assert.AreEqual(GestureKind.None, kind);
    }
}
