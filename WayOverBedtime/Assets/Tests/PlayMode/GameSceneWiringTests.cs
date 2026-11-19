using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;

public class GameSceneWiringTests
{
    [UnityTest]
    public IEnumerator GameScene_HasRefactoredComponents()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;

        NightController night = Object.FindFirstObjectByType<NightController>();
        Assert.IsNotNull(night, "NightController is missing from GameScene");
        Assert.AreEqual(NightPhase.Menu, night.Phase);
        Assert.AreEqual(0f, Time.timeScale);
        Assert.IsNotNull(Object.FindFirstObjectByType<NightBriefingPresenter>());
        Assert.IsNotNull(night.GetComponent<MobileGestureManager>(), "C1 is missing");
        Assert.IsNotNull(night.GetComponent<ThreatDirector>(), "C7 is missing");
        Assert.IsNotNull(Object.FindFirstObjectByType<PlayerScript>(), "C2 is missing");
        Assert.IsNotNull(Object.FindFirstObjectByType<ParentScript>(), "Parent presentation is missing");
        Assert.IsNotNull(Object.FindFirstObjectByType<AudioManagerScript>(), "C4 audio is missing");
    }

    [UnityTest]
    public IEnumerator NightScenes_ParentRendersBehindDoorAndDoorCyclesSprites()
    {
        string[] scenes = { "GameScene", "Night2Scene", "Night3Scene" };
        foreach (string sceneName in scenes)
        {
            SceneManager.LoadScene(sceneName);
            yield return null;
            yield return null;

            var guidance=Object.FindFirstObjectByType<NightBriefingPresenter>();
            guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
            while(NightController.Instance.Phase==NightPhase.Preparation) yield return null;

            ParentScript parent = Object.FindFirstObjectByType<ParentScript>();
            ParentVisualScript visual = Object.FindFirstObjectByType<ParentVisualScript>();
            Assert.IsNotNull(parent, $"ParentScript missing in {sceneName}");
            Assert.IsNotNull(visual, $"ParentVisualScript missing in {sceneName}");
            Assert.IsNotNull(visual.DoorRenderer, $"DoorRenderer missing in {sceneName}");
            Assert.IsNotNull(visual.ParentRenderer, $"ParentRenderer missing in {sceneName}");
            Assert.IsNotNull(visual.DoorClosedSprite, $"DoorClosedSprite missing in {sceneName}");
            Assert.IsNotNull(visual.DoorAjarSprite, $"DoorAjarSprite missing in {sceneName}");
            Assert.IsNotNull(visual.DoorOpenSprite, $"DoorOpenSprite missing in {sceneName}");

            // Parent must render strictly behind the door layer.
            Assert.AreEqual(visual.DoorRenderer.sortingLayerID, visual.ParentRenderer.sortingLayerID,
                $"Parent sorting layer must match Door in {sceneName}");
            Assert.Less(visual.ParentRenderer.sortingOrder, visual.DoorRenderer.sortingOrder,
                $"Parent sortingOrder must be less than Door sortingOrder in {sceneName}");

            // Door starts closed with parent hidden.
            Assert.AreEqual(ParentVisualScript.DoorState.Closed, visual.CurrentDoorState, sceneName);
            Assert.AreEqual(visual.DoorClosedSprite, visual.DoorRenderer.sprite, sceneName);
            Assert.IsFalse(visual.ParentRenderer.enabled, sceneName);

            // Opening cycles closed -> ajar -> open and reveals parent behind the door.
            float stepWait = visual.DoorStepDuration + 0.1f;
            parent.SetChecking(true);
            Assert.AreEqual(ParentVisualScript.DoorState.Ajar, visual.CurrentDoorState, sceneName);
            Assert.AreEqual(visual.DoorAjarSprite, visual.DoorRenderer.sprite, sceneName);
            Assert.IsTrue(visual.ParentRenderer.enabled, sceneName);

            yield return new WaitForSeconds(stepWait);
            Assert.AreEqual(ParentVisualScript.DoorState.Open, visual.CurrentDoorState, sceneName);
            Assert.AreEqual(visual.DoorOpenSprite, visual.DoorRenderer.sprite, sceneName);
            Assert.IsTrue(visual.ParentRenderer.enabled, sceneName);
            Assert.Less(visual.ParentRenderer.sortingOrder, visual.DoorRenderer.sortingOrder, sceneName);

            // Closing cycles open -> ajar -> closed and hides parent once shut.
            parent.SetChecking(false);
            Assert.AreEqual(ParentVisualScript.DoorState.Ajar, visual.CurrentDoorState, sceneName);
            Assert.AreEqual(visual.DoorAjarSprite, visual.DoorRenderer.sprite, sceneName);
            Assert.IsTrue(visual.ParentRenderer.enabled, sceneName);

            yield return new WaitForSeconds(stepWait);
            Assert.AreEqual(ParentVisualScript.DoorState.Closed, visual.CurrentDoorState, sceneName);
            Assert.AreEqual(visual.DoorClosedSprite, visual.DoorRenderer.sprite, sceneName);
            Assert.IsFalse(visual.ParentRenderer.enabled, sceneName);
        }
    }
}
