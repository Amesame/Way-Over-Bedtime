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
}
