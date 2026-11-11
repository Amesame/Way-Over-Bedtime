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

        Assert.IsNotNull(GameObject.Find("MainGame/Player/PlayerVisual/Screen/JumpTrack"));
        Assert.IsNotNull(GameObject.Find("MainGame/Player/PlayerVisual/Screen/JumpPanda"));
        Assert.IsNotNull(GameObject.Find("MainGame/Player/PlayerVisual/Screen/JumpObstacle"));
    }
}
