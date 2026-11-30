using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static partial class VisualPolishV2Builder
{
    private static void Compact(TMP_Text text)
    {
        var control = Ensure<UiCompactLabel>(text.gameObject);
        string[] full = { "Practice first", "Start Night", "Retry night", "Next Night", "Register guest", "Previous", "Your guest", "Submissions", "Display", "Leaderboard", "NIGHT 01", "NIGHT 02", "NIGHT 03", "Caught by Mother", "Caught by Father", "Caught by Shadow", "Repeat practice", "Start Standard", "Coaching: on", "Coaching: off" };
        string[] shortCopy = { "Practice", "Start", "Retry", "Next", "Register", "Prev", "Guest", "Uploads", "View", "Scores", "Night 1", "Night 2", "Night 3", "Caught: Mother", "Caught: Father", "Caught: Shadow", "Repeat", "Standard", "Hints on", "Hints off" };
        control.alternatives = full.Select((copy, i) => new UiCompactLabel.Pair { full = copy, compact = shortCopy[i] }).ToArray();
    }
    private static void LargeOnly(UiPageView page, RectTransform rect, Rect topLeft)
    {
        var layout = page.GetComponent<UiAdaptivePage>();
        var existing = layout.regions.LastOrDefault(r => r.rect == rect);
        Rect normal = existing.rect != null ? new Rect(existing.normal.x, existing.normal.y, existing.normal.z, existing.normal.w)
            : new Rect(rect.anchorMin, rect.anchorMax - rect.anchorMin);
        Region(page, rect, normal, new Rect(topLeft.x, 1 - topLeft.yMax, topLeft.width, topLeft.height));
    }
    private static void ShortRegion(UiPageView page, RectTransform rect, Rect normal, Rect large)
    {
        var layout = page.GetComponent<UiAdaptivePage>();
        var list = layout.shortLandscape.Where(r => r.rect != rect).ToList();
        list.Add(new UiAdaptivePage.Region { rect = rect,
            normal = new Vector4(normal.x, 1 - normal.yMax, normal.width, normal.height),
            large = new Vector4(large.x, 1 - large.yMax, large.width, large.height) });
        layout.shortLandscape = list.ToArray();
    }
    private static void ReadableControls(GameObject root)
    {
        foreach (var text in root.GetComponentsInChildren<TMP_Text>(true)) Compact(text);
        foreach (var button in root.GetComponentsInChildren<Button>(true))
        {
            if (button.GetComponentInParent<PaperChapter>(true) != null) continue;
            var text = button.GetComponentInChildren<TMP_Text>(true); if (text == null) continue;
            var rect = text.rectTransform;
            rect.anchorMin = new Vector2(rect.anchorMin.x, 0); rect.anchorMax = new Vector2(rect.anchorMax.x, 1);
            rect.offsetMin = new Vector2(rect.offsetMin.x, 0); rect.offsetMax = new Vector2(rect.offsetMax.x, 0);
            var page = button.GetComponentInParent<UiPageView>(true);
            if (page == null) continue;
            var layout = page.GetComponent<UiAdaptivePage>(); if (layout == null) continue;
            // Preserve horizontal reading margins and any icon beside the caption.
            var regions = layout.regions;
            for (int i = 0; i < regions.Length; i++) if (regions[i].rect == rect)
            { regions[i].normal.y = regions[i].large.y = 0; regions[i].normal.w = regions[i].large.w = 1; }
            var shortRegions = layout.shortLandscape;
            for (int i = 0; i < shortRegions.Length; i++) if (shortRegions[i].rect == rect)
            { shortRegions[i].normal.y = shortRegions[i].large.y = 0; shortRegions[i].normal.w = shortRegions[i].large.w = 1; }
        }
        foreach (var pager in root.GetComponentsInChildren<UiReadingPages>(true))
        {
            var rect = pager.position.rectTransform;
            var page = pager.GetComponentInParent<UiPageView>(true);
            if (page != null) LargeOnly(page, rect, new Rect(.37f, .73f, .26f, .27f));
            if (page != null)
            {
                LargeOnly(page, (RectTransform)pager.previous.transform, new Rect(.0f, .73f, .35f, .27f));
                LargeOnly(page, (RectTransform)pager.next.transform, new Rect(.65f, .73f, .35f, .27f));
            }
        }
        foreach (var meta in root.GetComponentsInChildren<MetaMenuView>(true))
        {
            var metrics = meta.settings.title.GetComponent<UiText>();
            if (metrics != null) { metrics.baseSize = 48; metrics.enlargedBaseSize = 30; }
            ShortRegion(meta.settings, meta.settings.title.rectTransform, new Rect(.175f, .025f, .25f, .23f), new Rect(.175f, .015f, .25f, .245f));
            var backLabel = meta.settings.back.GetComponentInChildren<TMP_Text>(true).rectTransform;
            LargeOnly(meta.settings, backLabel, new Rect(backLabel.anchorMin.x, -.20f, backLabel.anchorMax.x - backLabel.anchorMin.x, 1.40f));
            if (meta.home == null) continue;
            for (int i = 0; i < meta.chapterActions.Length; i++)
            {
                var card = meta.chapterActions[i].transform.parent;
                // Account for the painted paper's transparent top and bottom margins.
                LargeOnly(meta.chooseNight, (RectTransform)card.Find("ChapterStock"), new Rect(0, -.13f, 1, 1.26f));
                Both(meta.chooseNight, (RectTransform)card.Find("Night"), new Rect(.035f,.41f,.93f,.145f), new Rect(.40f, 0, .58f, .24f));
                Both(meta.chooseNight, (RectTransform)card.Find("ChapterTitle"), new Rect(.025f,.555f,.95f,.15f), new Rect(.39f, .25f, .60f, .24f));
                Both(meta.chooseNight, meta.chapterActions[i].GetComponentInChildren<TMP_Text>(true).rectTransform, new Rect(.025f,.705f,.95f,.14f), new Rect(.39f, .50f, .60f, .24f));
                Both(meta.chooseNight, meta.chapterBests[i].rectTransform, new Rect(.04f,.853f,.92f,.14f), new Rect(.39f, .75f, .60f, .24f));
            }
        }
    }
    private static void Both(UiPageView page, RectTransform rect, Rect normal, Rect large)
        => Region(page, rect, new Rect(normal.x, 1-normal.yMax, normal.width, normal.height), new Rect(large.x, 1-large.yMax, large.width, large.height));
}
