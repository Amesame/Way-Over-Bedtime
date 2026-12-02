using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;

public class Night3SceneTests
{
    [UnityTest]
    public IEnumerator Night3Scene_HasLaneRunnerAndShadowFlashlight()
    {
        SceneManager.LoadScene("Night3Scene");
        yield return null;
        yield return null;

        NightController night = Object.FindFirstObjectByType<NightController>();
        Assert.IsNotNull(night);
        Assert.AreEqual(MinigameId.LaneRunner, night.Minigame);

        LaneRunnerHost host = Object.FindFirstObjectByType<LaneRunnerHost>();
        Assert.IsNotNull(host, "LaneRunnerHost is missing");
        Assert.IsNotNull(host.Model);
        Assert.IsFalse(host.Won);

        // The reveal animation keeps the phone under a presentation root; the screen content is
        // asserted through the visual rather than a fixed scene path.
        var visual = Object.FindFirstObjectByType<PlayerVisualScript>();
        Assert.IsNotNull(visual, "PlayerVisual is missing");
        var screen = visual.transform.Find("Screen");
        Assert.IsNotNull(screen, "Screen is missing");
        Assert.IsNotNull(screen.Find("LaneTrack"));
        Assert.IsNotNull(screen.Find("LanePanda"));
        Assert.IsNotNull(screen.Find("LaneObstacle"));

        GameObject canvas = GameObject.Find("Canvas");
        Assert.IsNotNull(canvas);
        Assert.IsNotNull(canvas.GetComponent<ShadowFlashlightHud>());
        Transform flashlight = null;
        foreach (Transform child in canvas.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == "FlashlightHud")
            {
                flashlight = child;
                break;
            }
        }
        Assert.IsNotNull(flashlight);
        Assert.IsFalse(flashlight.gameObject.activeSelf); // briefing
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;
        Assert.IsTrue(flashlight.gameObject.activeSelf);
        night.SetPhase(WayOverBedtime.Core.NightPhase.MusicLeadIn);
        yield return null;
        Assert.IsTrue(flashlight.gameObject.activeSelf); // no arrival signal
    }
}
