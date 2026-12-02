using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;

public class Night2SceneTests
{
    [UnityTest]
    public IEnumerator Night2Scene_HasJumpingPandaHostAndView()
    {
        SceneManager.LoadScene("Night2Scene");
        yield return null;
        yield return null;

        NightController night = Object.FindFirstObjectByType<NightController>();
        Assert.IsNotNull(night);
        Assert.AreEqual(MinigameId.JumpingPanda, night.Minigame);

        JumpingPandaHost host = Object.FindFirstObjectByType<JumpingPandaHost>();
        Assert.IsNotNull(host, "JumpingPandaHost is missing");
        Assert.IsNotNull(host.Model);
        Assert.IsFalse(host.Won);

        // The reveal animation keeps the phone under a presentation root; the screen content is
        // asserted through the visual rather than a fixed scene path.
        var visual = Object.FindFirstObjectByType<PlayerVisualScript>();
        Assert.IsNotNull(visual, "PlayerVisual is missing");
        var screen = visual.transform.Find("Screen");
        Assert.IsNotNull(screen, "Screen is missing");
        Assert.IsNotNull(screen.Find("JumpTrack"));
        Assert.IsNotNull(screen.Find("JumpPanda"));
        Assert.IsNotNull(screen.Find("JumpObstacle"));
    }
}
