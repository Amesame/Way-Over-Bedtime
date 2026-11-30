using NUnit.Framework;
using UnityEngine;

public sealed class SpriteSequenceTests
{
    private Texture2D texture;
    private Sprite first, second;
    [SetUp] public void Setup()
    {
        texture = new Texture2D(4, 4);
        first = Sprite.Create(texture, new Rect(0, 0, 2, 4), Vector2.zero);
        second = Sprite.Create(texture, new Rect(2, 0, 2, 4), Vector2.zero);
    }
    [TearDown] public void Cleanup()
    { Object.DestroyImmediate(first); Object.DestroyImmediate(second); Object.DestroyImmediate(texture); }
    [Test] public void VariableDurationsAndLoopBoundarySelectTheCorrectPainting()
    {
        var sequence = new SpriteSequence { frames = new[] { first, second }, durations = new[] { .1f, .4f } };
        Assert.AreSame(first, sequence.Sample(.09f));
        Assert.AreSame(second, sequence.Sample(.1f));
        Assert.AreSame(second, sequence.Sample(.49f));
        Assert.AreSame(first, sequence.Sample(.5f));
        Assert.AreSame(second, sequence.Sample(10, null, false));
    }
    [Test] public void EmptyOrMissingFramesUseTheExplicitFallback()
    {
        Assert.AreSame(first, new SpriteSequence().Sample(4, first));
        Assert.AreSame(second, new SpriteSequence { frames = new Sprite[] { null } }.Sample(0, second));
    }
    [Test] public void RegisteredPivotDoesNotShiftAPlantedPoseToThePaddedImageEdge()
    {
        var go = new GameObject("Registered actor", typeof(SpriteRenderer), typeof(RegisteredSpriteAnchor));
        go.GetComponent<SpriteRenderer>().sprite = first;
        var rig = new PandaVisualRig(go.GetComponent<SpriteRenderer>());
        try
        {
            rig.Pose(Vector3.zero);
            Assert.AreEqual(Vector3.zero, go.transform.localPosition);
            go.GetComponent<SpriteRenderer>().sprite = second;
            rig.Pose(Vector3.zero);
            Assert.AreEqual(Vector3.zero, go.transform.localPosition);
        }
        finally { Object.DestroyImmediate(rig.Anchor.gameObject); }
    }
    [Test] public void PaintedThumbsDoNotAcceptGlassTouchesButTheCentreAndUpperEdgesDo()
    {
        var go = new GameObject("Phone glass", typeof(PhoneScreenSurface));
        try
        {
            var surface = go.GetComponent<PhoneScreenSurface>();
            surface.size = new Vector2(10, 4); surface.thumbExclusion = new Vector2(.1f, .27f);
            Assert.IsTrue(surface.TryNormalize(Vector2.zero, out _));
            Assert.IsTrue(surface.TryNormalize(new Vector2(-4.9f, 1.9f), out _));
            Assert.IsFalse(surface.TryNormalize(new Vector2(-4.9f, -1.9f), out _));
            Assert.IsFalse(surface.TryNormalize(new Vector2(4.9f, -1.9f), out _));
        }
        finally { Object.DestroyImmediate(go); }
    }
}
