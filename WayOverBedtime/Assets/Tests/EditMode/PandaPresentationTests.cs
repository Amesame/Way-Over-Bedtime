using NUnit.Framework;
using UnityEngine;
using WayOverBedtime.Core;
using System.Reflection;

public class PandaPresentationTests
{
    [TestCase(NightPhase.Playing, true)]
    [TestCase(NightPhase.MusicLeadIn, true)]
    [TestCase(NightPhase.Menu, false)]
    [TestCase(NightPhase.Inspection, false)]
    [TestCase(NightPhase.FakeDeparture, false)]
    [TestCase(NightPhase.Recheck, false)]
    [TestCase(NightPhase.Defence, false)]
    [TestCase(NightPhase.Paused, false)]
    [TestCase(NightPhase.Preparation, false)]
    [TestCase(NightPhase.Victory, false)]
    [TestCase(NightPhase.Defeat, false)]
    public void PresentationClockUsesOnlyActiveGameplayPhases(NightPhase phase, bool expected)
    {
        var nightObject = new GameObject("PresentationTestNight");
        var playerObject = new GameObject("PresentationTestPlayer");
        try
        {
            var night = nightObject.AddComponent<NightController>();
            var player = playerObject.AddComponent<PlayerScript>();
            typeof(PlayerScript).GetField("isPhoneOn", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(player, true);
            typeof(PlayerScript).GetField("isHoldingPhone", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(player, true);
            player.SetEyesOpenValue(1f);
            night.SetPhase(phase);
            Assert.AreEqual(expected, PandaPresentation.CanAdvance(night, player));
            player.SetEyesOpenValue(0f);
            Assert.IsFalse(PandaPresentation.CanAdvance(night, player), "Closed eyes freeze every phase");
            player.SetEyesOpenValue(1f);
            typeof(PlayerScript).GetField("isPhoneOn", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(player, false);
            Assert.IsFalse(PandaPresentation.CanAdvance(night, player), "Powered-off phone freezes every phase");
            typeof(PlayerScript).GetField("isPhoneOn", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(player, true);
            typeof(PlayerScript).GetField("isHoldingPhone", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(player, false);
            Assert.IsFalse(PandaPresentation.CanAdvance(night, player), "Hidden phone freezes even if its power flag is on");
        }
        finally
        {
            Object.DestroyImmediate(playerObject);
            Object.DestroyImmediate(nightObject);
        }
    }

    [Test]
    public void LaneTransitionCompletesAt120Milliseconds()
    {
        var lane = new PandaLaneTransition(Vector3.zero);
        lane.Begin(Vector3.right * 2f);
        lane.Advance(.06f, false);
        Assert.That(lane.Position.x, Is.EqualTo(1f).Within(.0001f));
        Assert.Less(lane.Lean, 0f);
        lane.Advance(.06f, false);
        Assert.AreEqual(Vector3.right * 2f, lane.Position);
        Assert.AreEqual(0f, lane.Lean);
    }

    [Test]
    public void FrozenTransitionDoesNotAdvanceOrCatchUp()
    {
        var lane = new PandaLaneTransition(Vector3.zero);
        lane.Begin(Vector3.right);
        lane.Advance(.03f, false);
        Vector3 frozen = lane.Position;
        float lean = lane.Lean;
        for (int i = 0; i < 100; i++) lane.Advance(0f, false);
        Assert.AreEqual(frozen, lane.Position);
        Assert.AreEqual(lean, lane.Lean);
        lane.Advance(.03f, false);
        Assert.That(lane.Position.x, Is.EqualTo(.5f).Within(.0001f));
    }

    [Test]
    public void CollisionBoundarySnapsEvenWhenTransitionHasOnlyJustStarted()
    {
        var lane = new PandaLaneTransition(Vector3.left);
        lane.Begin(Vector3.right);
        lane.Advance(.001f, true);
        Assert.AreEqual(Vector3.right, lane.Position);
        Assert.AreEqual(0f, lane.Lean);
    }

    [Test]
    public void InterruptedTransitionStartsAtVisiblePosition()
    {
        var lane = new PandaLaneTransition(Vector3.zero);
        lane.Begin(Vector3.right);
        lane.Advance(.06f, false);
        Vector3 visible = lane.Position;
        lane.Begin(Vector3.left);
        Assert.AreEqual(visible, lane.Position);
        lane.Advance(.12f, false);
        Assert.AreEqual(Vector3.left, lane.Position);
    }

    [Test]
    public void VisualPoseKeepsGameplayAnchorAndFootContactStable()
    {
        var root = new GameObject("Screen");
        var body = new GameObject("Panda", typeof(SpriteRenderer));
        var texture = new Texture2D(16, 32);
        var sprite = Sprite.Create(texture, new Rect(0, 0, 16, 32), new Vector2(.5f, .5f), 16);
        try
        {
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(2f, 3f, 0);
            body.transform.localScale = Vector3.one * .6f;
            var renderer = body.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            Vector3 foot = body.transform.TransformPoint(new Vector3(0, sprite.bounds.min.y, 0));
            var rig = new PandaVisualRig(renderer);
            Vector3 anchor = rig.Anchor.localPosition;
            rig.Pose(Vector3.zero, 1.1f, .85f, 5f);
            Assert.AreEqual(anchor, rig.Anchor.localPosition);
            Assert.That(Vector3.Distance(foot, body.transform.TransformPoint(new Vector3(0, sprite.bounds.min.y, 0))), Is.LessThan(.0001f));
            Assert.AreEqual("Panda", rig.Anchor.name);
            Assert.AreEqual("VisualRoot", body.name);
        }
        finally
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(texture);
        }
    }
}
