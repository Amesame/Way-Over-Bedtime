using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.TestTools;
using WayOverBedtime.Data;
using WayOverBedtime.Core;

/// <summary>
/// Composition-level checks that only hold on a rendered Game View: paper containment,
/// one illustration per lesson, rounded glass hit geometry and room registration.
/// </summary>
public class UiCompositionTests : UiPointerFixture
{
    private static IEnumerator Title()
    {
        SceneManager.LoadScene("TitleScene"); yield return null; yield return null;
    }

    private static Rect Ink(TMP_Text text, Transform space)
    {
        text.ForceMeshUpdate();
        var bounds = text.textBounds;
        var min = space.InverseTransformPoint(text.transform.TransformPoint(bounds.min));
        var max = space.InverseTransformPoint(text.transform.TransformPoint(bounds.max));
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    [UnityTest] public IEnumerator ChaptersKeepEveryCaptionInsideThePaperAtDoubleScale()
    {
        yield return Title();
        var menu = Object.FindFirstObjectByType<MetaMenuController>();
        UiRoot.Apply(new PreferencesData { textScale = 2, tutorialSeen = true });
        menu.ShowChooseNight(); yield return null; yield return null;
        var page = menu.view.chooseNight;
        var pager = page.GetComponentInChildren<UiEntryPager>(true);
        for (int i = 0; i < 3; i++)
        {
            if (!menu.view.chapterActions[i].gameObject.activeInHierarchy)
            {
                if (pager == null) Assert.Fail("Night " + (i + 1) + " has no card and no pager.");
                pager.next.onClick.Invoke(); yield return null; yield return null;
            }
            Assert.IsTrue(menu.view.chapterActions[i].gameObject.activeInHierarchy, "Night " + (i + 1) + " visible.");
            var card = menu.view.chapterActions[i].transform.parent;
            var paper = card.Find("CardContent") as RectTransform;
            Assert.IsNotNull(paper, "Card content missing on " + card.name);
            var bounds = paper.rect;
            foreach (var text in paper.GetComponentsInChildren<TMP_Text>(true).Where(t => t.gameObject.activeInHierarchy && !string.IsNullOrEmpty(t.text)))
            {
                var ink = Ink(text, paper);
                Assert.GreaterOrEqual(ink.xMin, bounds.xMin - 4, text.name + " spills left");
                Assert.LessOrEqual(ink.xMax, bounds.xMax + 4, text.name + " spills right");
                Assert.GreaterOrEqual(ink.yMin, bounds.yMin - 6, text.name + " spills down");
                Assert.LessOrEqual(ink.yMax, bounds.yMax + 6, text.name + " spills up");
            }
        }
        UiRoot.Apply(new PreferencesData { tutorialSeen = true });
        Assert.IsTrue(menu.view.chapterBests.All(best => best != null && !string.IsNullOrWhiteSpace(best.text)), "Best rows keep their place.");
    }

    [UnityTest] public IEnumerator HelpShowsOneIllustrationPerLessonAndReturnsToItsOwner()
    {
        yield return Title();
        var menu = Object.FindFirstObjectByType<MetaMenuController>();
        var guidance = menu.guidance;
        guidance.OpenHelpFrom(menu.view.home); yield return null; yield return null;
        var page = guidance.help;
        for (int lesson = 0; lesson < 3; lesson++)
        {
            var plates = page.GetComponentsInChildren<Image>(true)
                .Where(i => i.gameObject.activeInHierarchy && i.sprite != null && i.name.Contains("LessonPlate")).ToArray();
            Assert.AreEqual(1, plates.Length, "Lesson " + (lesson + 1) + " must show exactly one plate.");
            Assert.IsNull(page.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "GestureIllustration"),
                "The duplicated room thumbnail is gone.");
            Assert.AreEqual(lesson == 2 ? "Finish" : "Next", page.primary.GetComponentInChildren<TMP_Text>().text);
            page.primary.onClick.Invoke(); yield return null;
            if (lesson < 2) Assert.AreEqual((lesson + 2) + " / 3", guidance.pageCounter.text);
        }
        yield return null;
        Assert.IsFalse(page.gameObject.activeInHierarchy, "Finish closes the guide.");
        Assert.IsTrue(menu.view.home.gameObject.activeInHierarchy, "The opener gets the page back.");
    }

    private static IEnumerator Play(string scene)
    {
        SceneManager.LoadScene(scene); yield return null; yield return new WaitForSecondsRealtime(.3f);
        var briefing = Object.FindFirstObjectByType<NightBriefingPresenter>();
        if (briefing != null && briefing.briefing != null && briefing.briefing.gameObject.activeSelf)
            briefing.briefing.primary.onClick.Invoke();
        float deadline = Time.realtimeSinceStartup + 12f;
        while (NightController.Instance != null && NightController.Instance.Phase != NightPhase.Playing &&
               Time.realtimeSinceStartup < deadline) yield return null;
        Assert.AreEqual(NightPhase.Playing, NightController.Instance.Phase, "The night is running.");
        PlayerScript.Instance.SetEyesOpenValue(1f);
        yield return null;
    }

    [UnityTest] public IEnumerator RoundedGlassRejectsCornersAndAcceptsTheMiddleBand()
    {
        yield return Play("GameScene");
        var player = PlayerScript.Instance;
        var visual = Object.FindFirstObjectByType<PlayerVisualScript>();
        player.PullPhoneOut();
        float reveal = Time.realtimeSinceStartup + 2f;
        while (visual.transform.localPosition != visual.revealedPosition && Time.realtimeSinceStartup < reveal) yield return null;
        Assert.AreEqual(visual.revealedPosition, visual.transform.localPosition, "The phone is up.");
        var surface = visual.Surface;
        Assert.IsNotNull(surface);
        Assert.Greater(surface.cornerRadius, 0, "Production glass is rounded.");
        // The corner belongs to the painted bezel, the middle band is the screen.
        Assert.IsFalse(surface.TryNormalize(surface.transform.TransformPoint(surface.center + surface.size * .5f), out _), "Corner rejected.");
        Assert.IsFalse(surface.TryNormalize(surface.transform.TransformPoint(surface.center + new Vector2(surface.size.x * .5f, -surface.size.y * .5f)), out _), "Corner rejected.");
        Assert.IsTrue(surface.TryNormalize(surface.transform.TransformPoint(surface.center + new Vector2(0, surface.size.y * .45f)), out var upper), "Top middle accepted.");
        Assert.IsTrue(surface.TryNormalize(surface.transform.TransformPoint(surface.center + Vector2.down * surface.size.y * .45f), out _), "Bottom middle accepted.");
        Assert.Greater(upper.y, .85f, upper.ToString());
        Assert.AreEqual(1f, visual.transform.localScale.x, "The phone canvas is not shrunk.");
        var center = Camera.main.WorldToScreenPoint(surface.WorldBounds.center);
        Assert.IsTrue(new Rect(0, 0, Screen.width, Screen.height).Contains(center), "Glass is inside the frame: " + center);
    }

    [UnityTest] public IEnumerator RoomAndPhoneKeepOneRegistrationAcrossResizes()
    {
        yield return Play("GameScene");
        var viewport = Camera.main.GetComponent<GameplayViewport>();
        var player = PlayerScript.Instance;
        var visual = Object.FindFirstObjectByType<PlayerVisualScript>();
        Assert.IsNotNull(viewport);
        Assert.AreEqual(new Rect(0, 0, 1, 1), Camera.main.rect, "The camera owns the whole frame.");
        var door = GameObject.Find("Night1Room").transform.Find("Door");
        Assert.IsTrue(door.IsChildOf(viewport.roomRoot), "The door shares the room registration.");
        Assert.IsTrue(visual.transform.IsChildOf(viewport.phonePresentationRoot), "The phone rides its presentation root.");
        var parent = Object.FindFirstObjectByType<ParentVisualScript>();
        Assert.IsTrue(parent.transform.IsChildOf(viewport.roomRoot), "The parent stands inside the room.");

        player.PullPhoneOut(); yield return new WaitForSecondsRealtime(.4f);
        var rest = viewport.phonePresentationRoot.position;
        var scale = viewport.roomRoot.localScale;
        for (int i = 0; i < 3; i++)
        {
            player.PutPhoneAway(); yield return new WaitForSecondsRealtime(.25f);
            player.PullPhoneOut(); yield return new WaitForSecondsRealtime(.3f);
            Assert.AreEqual(rest.y, viewport.phonePresentationRoot.position.y, .01f, "Reveal repeat does not drift.");
            Assert.AreEqual(scale.x, viewport.roomRoot.localScale.x, .0001f, "Cover scale is not compounded.");
        }
        // A safe-area change moves interactive regions, never the painted frame.
        UiRoot.EditorSafeAreaOverride = new Rect(65, 0, Screen.width - 80, Screen.height);
        yield return null; yield return null;
        Assert.AreEqual(scale.x, viewport.roomRoot.localScale.x, .0001f, "Safe insets leave the room cover alone.");
        Assert.AreEqual(rest.y, viewport.phonePresentationRoot.position.y, .01f, "Safe insets leave the phone alone.");
        UiRoot.EditorSafeAreaOverride = null;
        yield return null;
    }

    [UnityTest] public IEnumerator ClosedEyesCoverTheWholeFrameBeneathTheHud()
    {
        SceneManager.LoadScene("GameScene"); yield return null; yield return null;
        var binder = Object.FindFirstObjectByType<GameUiBinder>();
        Assert.IsNotNull(binder.eyesOcclusion, "Closed eyes are bound.");
        var eyes = (RectTransform)binder.eyesOcclusion.transform;
        var ui = Object.FindFirstObjectByType<UiRoot>();
        Assert.AreEqual((RectTransform)ui.safeArea.parent, eyes.parent, "Closed eyes cover the canvas, not the safe rect.");
        var canvas = (RectTransform)ui.safeArea.parent;
        Assert.AreEqual(canvas.rect.size.x, eyes.rect.size.x, 1f);
        Assert.AreEqual(canvas.rect.size.y, eyes.rect.size.y, 1f);
        Assert.Less(eyes.GetSiblingIndex(), ui.safeArea.GetSiblingIndex(), "HUD and modals stay above the blackout.");
        Assert.IsTrue(eyes.GetComponent<Image>().raycastTarget);
    }
}
