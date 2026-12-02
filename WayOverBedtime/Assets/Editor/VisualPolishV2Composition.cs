using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One composition pass for the shared cards, guide, briefing and page frames.
/// Runs after artwork binding and before the readable-control pass, and is idempotent:
/// every node is looked up by name, stale layout drivers are removed before binding.
/// </summary>
public static partial class VisualPolishV2Builder
{
    private const float Dp = 1f; // One authored unit per dp in the 1280x720 reference canvas.
    private static readonly Rect CardPaper = new Rect(.025f, .025f, .95f, .95f);

    /// <summary>Paper and frame slices share one fixed border so their corners never stretch.</summary>
    private static readonly Vector4 PaperBorder = new Vector4(48, 32, 48, 40);

    private static void Composition(GameObject root)
    {
        SlicePapers();
        Backdrops(root);
        CoverEyes(root);
        // Scene instances can carry stale added nodes from earlier passes. They are not part of the
        // prefab, so they are removed and the prefab's own composition shows through.
        foreach (string owned in new[] { "LessonFrame", "CueBand", "IllustrationFrame", "BriefingFrame", "CardContent" })
            foreach (var added in root.GetComponentsInChildren<Transform>(true)
                .Where(node => node != null && node.name == owned && PrefabUtility.IsAddedGameObjectOverride(node.gameObject)).ToArray())
                UnityEngine.Object.DestroyImmediate(added.gameObject);
        RevertComposedRects(root);
        // Nested prefab instances are composed through their own prefab; their children cannot be reparented here.
        foreach (var view in root.GetComponentsInChildren<MetaMenuView>(true))
            if (Owned(view.chooseNight)) Chapters(view);
        foreach (var guidance in root.GetComponentsInChildren<NightBriefingPresenter>(true))
            if (guidance.help != null && Owned(guidance.help)) Guide(guidance);
        foreach (var briefing in root.GetComponentsInChildren<NightBriefingView>(true))
            if (Owned(briefing.GetComponent<UiPageView>())) BriefingPage(briefing);
        foreach (var page in root.GetComponentsInChildren<UiPageView>(true)) BindAdaptive(page);
        foreach (var view in root.GetComponentsInChildren<MetaMenuView>(true))
        {
            if (Owned(view.chooseNight)) ChapterPage(view.chooseNight);
            if (Owned(view.settings)) SettingsPage(view);
            if (Owned(view.records)) RecordsPage(view);
        }
        RestoreLabels(root);
    }

    /// <summary>
    /// Migration: an earlier pass hung decorative symbols on navigation buttons and pushed their
    /// captions inward. The symbols are gone, so the caption returns to the authored inset.
    /// </summary>
    private static void RestoreLabels(GameObject root)
    {
        foreach (var button in root.GetComponentsInChildren<Button>(true))
        {
            var icon = button.transform.Find("ButtonIcon");
            if (icon == null) continue;
            UnityEngine.Object.DestroyImmediate(icon.gameObject);
            var label = button.GetComponentInChildren<TMP_Text>(true);
            if (label == null) continue;
            var offsets = label.rectTransform.offsetMin;
            label.rectTransform.offsetMin = new Vector2(Mathf.Min(offsets.x, 16), offsets.y);
        }
    }

    /// <summary>
    /// Earlier passes wrote cue anchors into the scenes. The prefab owns those rects now, so the
    /// stale instance overrides are reverted instead of fighting them at runtime.
    /// </summary>
    private static void RevertComposedRects(GameObject root)
    {
        foreach (var guidance in root.GetComponentsInChildren<NightBriefingPresenter>(true))
        {
            if (guidance.help == null || !PrefabUtility.IsPartOfPrefabInstance(guidance.help)) continue;
            foreach (var cue in guidance.musicExamples)
                if (cue != null) RevertRect((RectTransform)cue.transform);
        }
    }

    private static void RevertRect(RectTransform rect)
    {
        if (rect == null || !PrefabUtility.IsPartOfPrefabInstance(rect)) return;
        var data = new SerializedObject(rect);
        foreach (string field in new[] { "m_AnchorMin", "m_AnchorMax", "m_AnchoredPosition", "m_SizeDelta", "m_Pivot" })
        {
            var property = data.FindProperty(field);
            if (property != null) PrefabUtility.RevertPropertyOverride(property, InteractionMode.AutomatedAction);
        }
    }

    /// <summary>True when this object's children belong to the file being authored, not a nested prefab.</summary>
    private static bool Owned(UnityEngine.Object target)
        => target != null && !PrefabUtility.IsPartOfPrefabInstance(target);

    // ---------------------------------------------------------------- artwork

    /// <summary>
    /// The hand light is rebuilt from the painted lamp layer so the glow keeps the hand's silhouette
    /// instead of rimming its square canvas. Source files stay locked; bytes change only with the art.
    /// </summary>
    private static void BuildDerivedPhoneArtwork()
    {
        const string light = "assets/complete-edition/room/screen-light-on-hands.png";
        const string idle = "assets/complete-edition/room/phone-idle-clean.png";
        const string target = "derived/phone/hand-light.png";
        var lightPath = Root + light; var idlePath = Root + idle; var outPath = Root + target;
        if (!File.Exists(lightPath)) throw new InvalidOperationException("Missing phone light source: " + lightPath);
        if (!File.Exists(idlePath)) throw new InvalidOperationException("Missing idle phone source: " + idlePath);
        var glow = Read(lightPath); var hand = Read(idlePath);
        if (glow == null || hand == null) throw new InvalidOperationException("Unreadable phone artwork near " + Root);
        if (glow.width != hand.width || glow.height != hand.height)
            throw new InvalidOperationException("Phone light must share the idle canvas: " + lightPath);
        var paper = new Color32(0xF3, 0xE5, 0xCC, 255);
        int canvasWidth = hand.width, canvasHeight = hand.height;
        var lightPixels = glow.GetPixels32(); var handPixels = hand.GetPixels32();
        if (lightPixels.Length != canvasWidth * canvasHeight || handPixels.Length != canvasWidth * canvasHeight)
            throw new InvalidOperationException("Phone light pixel buffers do not cover the idle canvas: " + lightPath);
        var result = new Color32[canvasWidth * canvasHeight];
        for (int i = 0; i < result.Length; i++)
        {
            float alpha = lightPixels[i].a / 255f * (handPixels[i].a / 255f) * .12f;
            result[i] = new Color32(paper.r, paper.g, paper.b, (byte)Mathf.RoundToInt(alpha * 255));
        }
        UnityEngine.Object.DestroyImmediate(glow); UnityEngine.Object.DestroyImmediate(hand);
        var texture = new Texture2D(canvasWidth, canvasHeight, TextureFormat.RGBA32, false);
        texture.SetPixels32(result); texture.Apply();
        var bytes = texture.EncodeToPNG(); UnityEngine.Object.DestroyImmediate(texture);
        Directory.CreateDirectory(Path.GetDirectoryName(outPath));
        if (!File.Exists(outPath) || !bytes.SequenceEqual(File.ReadAllBytes(outPath))) File.WriteAllBytes(outPath, bytes);
        AssetDatabase.ImportAsset(outPath);
        var written = AssetDatabase.LoadAssetAtPath<Texture2D>(outPath);
        if (written == null || written.width != canvasWidth || written.height != canvasHeight)
            throw new InvalidOperationException("Phone light derivative is " + (written == null ? "missing" : written.width + "x" + written.height)
                + ", expected " + canvasWidth + "x" + canvasHeight + ": " + outPath);
        var importer = AssetImporter.GetAtPath(outPath) as TextureImporter;
        if (importer == null) throw new InvalidOperationException("Not imported: " + outPath);
        string before = EditorJsonUtility.ToJson(importer);
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100; importer.mipmapEnabled = false; importer.isReadable = false;
        importer.alphaIsTransparency = true; importer.wrapMode = TextureWrapMode.Clamp; importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 2048; importer.textureCompression = TextureImporterCompression.Uncompressed;
        var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect; settings.spriteAlignment = (int)SpriteAlignment.Center;
        importer.SetTextureSettings(settings);
        var android = importer.GetPlatformTextureSettings("Android");
        android.name = "Android"; android.overridden = true; android.maxTextureSize = 2048; android.format = TextureImporterFormat.ASTC_4x4;
        android.compressionQuality = 100; importer.SetPlatformTextureSettings(android);
        if (before != EditorJsonUtility.ToJson(importer)) importer.SaveAndReimport();
        Art(target);
    }

    private static Texture2D Read(string path)
    {
        var bytes = File.ReadAllBytes(path);
        if (bytes.Length == 0) return null;
        var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        return texture.LoadImage(bytes) ? texture : null;
    }

    /// <summary>The paper controls and cards share one nine-slice border; the art itself is untouched.</summary>
    private static void SlicePapers()
    {
        foreach (var family in new[] { "primary", "secondary" })
            foreach (var state in new[] { "normal", "pressed", "focused", "disabled" })
            {
                string path = Root + "assets/ui/controls/" + family + "/" + state + ".png";
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;
                if (importer.spriteBorder == PaperBorder) continue;
                importer.spriteBorder = PaperBorder; importer.SaveAndReimport();
            }
    }

    /// <summary>Closed eyes cover the whole frame, not only the safe rect: notches must not show the room.</summary>
    private static void CoverEyes(GameObject root)
    {
        var binder = root.GetComponentInChildren<GameUiBinder>(true);
        if (binder == null || binder.eyesOcclusion == null) return;
        var ui = root.GetComponentInChildren<UiRoot>(true);
        if (ui == null || ui.safeArea == null) return;
        var area = (RectTransform)ui.safeArea.parent;
        // The camera frame is full bleed; the old four-image room crop would double the painting.
        var borders = area.Find("ViewportBorders");
        if (borders != null) UnityEngine.Object.DestroyImmediate(borders.gameObject);
        var eyes = (RectTransform)binder.eyesOcclusion.transform;
        if (eyes.parent != area) eyes.SetParent(area, false);
        UiFactory.Stretch(eyes);
        eyes.SetSiblingIndex(Mathf.Max(0, ui.safeArea.GetSiblingIndex()));
        var image = binder.eyesOcclusion.GetComponent<Image>();
        if (image != null) { image.type = Image.Type.Simple; image.preserveAspect = false; image.raycastTarget = true; }
    }

    // -------------------------------------------------------------- backdrops

    /// <summary>Every page plate covers the root canvas; the page content stays inside the safe area.</summary>
    private static void Backdrops(GameObject root)
    {
        foreach (var page in root.GetComponentsInChildren<UiPageView>(true))
        {
            var image = page.GetComponent<Image>();
            if (image == null) continue;
            image.type = Image.Type.Simple; image.preserveAspect = false;
            var backdrop = image.GetComponent<UiRoomBackdrop>() ?? image.gameObject.AddComponent<UiRoomBackdrop>();
            bool scare = page.name.IndexOf("Defeat", StringComparison.OrdinalIgnoreCase) >= 0
                || page.name.IndexOf("Death", StringComparison.OrdinalIgnoreCase) >= 0;
            backdrop.focalPoint = scare ? new Vector2(.5f, .62f) : new Vector2(.5f, .5f);
        }
    }

    // ------------------------------------------------------------------ cards

    private static void Chapters(MetaMenuView view)
    {
        var page = view.chooseNight;
        if (page == null || view.chapterActions == null || view.chapterActions.Length < 3) return;
        var cards = Find(page.content, "Chapters");
        if (cards == null) return;
        var row = cards.GetComponent<HorizontalLayoutGroup>() ?? cards.gameObject.AddComponent<HorizontalLayoutGroup>();
        row.spacing = 16 * Dp; row.childControlWidth = row.childControlHeight = true;
        row.childForceExpandWidth = true; row.childForceExpandHeight = true;
        var adaptive = page.GetComponent<UiAdaptivePage>();
        adaptive?.Normalize();
        var stacks = new RectTransform[view.chapterActions.Length];
        for (int i = 0; i < view.chapterActions.Length; i++)
        {
            var button = view.chapterActions[i];
            if (button == null) continue;
            var card = (RectTransform)button.transform.parent;
            var stock = card.Find("ChapterStock")?.GetComponent<Image>() ?? UiFactory.Fill(card, "ChapterStock", Color.white);
            stock.sprite = UiTheme.Production.primaryPaper ?? stock.sprite;
            stock.type = Image.Type.Sliced; stock.pixelsPerUnitMultiplier = 1;
            stock.color = Color.white; stock.raycastTarget = false;
            UiFactory.Stretch(stock.rectTransform); stock.transform.SetAsFirstSibling();
            StorybookPanelAuthoring.Attach(stock);
            foreach (var driver in card.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(driver);
            var element = card.GetComponent<LayoutElement>() ?? card.gameObject.AddComponent<LayoutElement>();
            element.minWidth = 240 * Dp; element.flexibleWidth = 1; element.flexibleHeight = 1;
            var sheet = card.GetComponent<Image>();
            if (sheet != null) { sheet.raycastTarget = false; sheet.color = Color.clear; sheet.sprite = null; }

            var content = card.Find("CardContent") as RectTransform;
            if (content == null) content = UiFactory.Rect(card, "CardContent");
            foreach (var driver in content.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(driver);
            content.anchorMin = new Vector2(CardPaper.xMin, CardPaper.yMin);
            content.anchorMax = new Vector2(CardPaper.xMax, CardPaper.yMax);
            content.offsetMin = content.offsetMax = Vector2.zero;

            // The vignette is a square painting; its window always follows that ratio. The layout
            // component decides whether the copy sits under the picture or beside it.
            var slot = content.Find("PhotoSlot") as RectTransform ?? UiFactory.Rect(content, "PhotoSlot");
            var staleSlotAspect = slot.GetComponent<UiAspectHeight>();
            if (staleSlotAspect != null) UnityEngine.Object.DestroyImmediate(staleSlotAspect);
            var details = content.Find("Details") as RectTransform
                ?? UiFactory.Stack(content, "Details", 0, Mathf.RoundToInt(8 * Dp));
            var detailsStack = details.GetComponent<VerticalLayoutGroup>() ?? details.gameObject.AddComponent<VerticalLayoutGroup>();
            detailsStack.padding = new RectOffset(0, 0, 0, 0); detailsStack.spacing = 4 * Dp;
            detailsStack.childControlHeight = detailsStack.childControlWidth = true;
            detailsStack.childForceExpandHeight = false; detailsStack.childForceExpandWidth = true;
            detailsStack.childAlignment = TextAnchor.UpperCenter;
            var layout = Ensure<UiChapterCardLayout>(content.gameObject);
            layout.slot = slot; layout.details = details; layout.stack = detailsStack; layout.gap = 6 * Dp;
            // Earlier passes put the frame straight in the stack; move it into the slot instead of
            // leaving a second frame for the layout group to count.
            var legacy = content.Find("IllustrationFrame") as RectTransform;
            if (legacy != null && legacy.parent != slot) legacy.SetParent(slot, false);
            var frame = Frame(slot, "IllustrationFrame");
            foreach (var staleFrame in content.GetComponentsInChildren<RectTransform>(true)
                .Where(rect => rect.name == "IllustrationFrame" && rect != frame).ToArray())
                UnityEngine.Object.DestroyImmediate(staleFrame.gameObject);
            UiFactory.Stretch(frame);
            var fit = Ensure<AspectRatioFitter>(frame.gameObject);
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio = 1f;
            var viewport = ArtViewport(frame);
            // Pick the painting that actually carries a sprite: a repeated run leaves empty copies behind.
            var plates = card.GetComponentsInChildren<Image>(true).Where(image => image.name == "MinigameArt").ToArray();
            var source = plates.FirstOrDefault(image => image.sprite != null) ?? plates.FirstOrDefault();
            var plate = source != null ? source.rectTransform : UiFactory.Fill(viewport, "MinigameArt", Color.white).rectTransform;
            foreach (var stale in plates)
                if (stale != null && stale.rectTransform != plate) UnityEngine.Object.DestroyImmediate(stale.gameObject);
            if (plate.parent != viewport) plate.SetParent(viewport, false);
            var art = plate.GetComponent<Image>();
            if (art.sprite != null) art.sprite = RoundedCopy(art.sprite);
            art.preserveAspect = true; art.type = Image.Type.Simple; art.raycastTarget = false;
            UiFactory.Stretch(plate);
            var plateElement = plate.GetComponent<LayoutElement>();
            if (plateElement != null) UnityEngine.Object.DestroyImmediate(plateElement);
            var staleAspect = frame.GetComponent<UiAspectHeight>();
            if (staleAspect != null) UnityEngine.Object.DestroyImmediate(staleAspect);

            // Legacy captions are direct card children, not CardContent children. Move the
            // actual labels into the measured stack rather than leaving their old page anchors.
            var night = Move(card, details, "Night");
            var title = Move(card, details, "ChapterTitle");
            var best = view.chapterBests != null && i < view.chapterBests.Length ? view.chapterBests[i] : null;
            if (best != null && best.transform.parent != details) best.transform.SetParent(details, false);
            var slack = (details.Find("Slack") ?? content.Find("Slack")) as RectTransform ?? UiFactory.Rect(details, "Slack");
            if (slack.parent != details) slack.SetParent(details, false);
            var slackElement = slack.GetComponent<LayoutElement>() ?? slack.gameObject.AddComponent<LayoutElement>();
            slackElement.minHeight = 0; slackElement.preferredHeight = 0; slackElement.flexibleHeight = 1;
            // A plate authored before the split lives on the card root; move it instead of adding a twin.
            var existingPlay = (details.Find("PlayPlate") ?? content.Find("PlayPlate")) as RectTransform;
            if (existingPlay != null && existingPlay.parent != details) existingPlay.SetParent(details, false);
            foreach (var stale in content.GetComponentsInChildren<Transform>(true)
                .Where(node => (node.name == "PlayPlate" || node.name == "Slack") && node.parent == content).ToArray())
                UnityEngine.Object.DestroyImmediate(stale.gameObject);
            foreach (string hidden in new[] { "State", "Minigame", "Objective", "ThreatPortraits", "Threats" })
            {
                var node = card.Find(hidden);
                if (node != null) node.gameObject.SetActive(false);
            }
            // The plate owns its own label; any caption left on the transparent tap sheet is a duplicate.
            foreach (string stale in new[] { "Label", "ActionSlip" })
                foreach (var node in card.GetComponentsInChildren<Transform>(true).Where(t => t.name == stale).ToArray())
                    UnityEngine.Object.DestroyImmediate(node.gameObject);
            var play = PlayPlate(details, out var playLabel);
            // The status array pointed at the old caption; the plate label is the same promise, restated.
            if (view.chapterStatus != null && i < view.chapterStatus.Length) view.chapterStatus[i] = playLabel;
            // PaperChapter still held the destroyed caption; rebind it to the surviving labels.
            var chapter = card.GetComponent<PaperChapter>();
            if (chapter != null)
                chapter.Configure(stock, stock.sprite, stock.sprite,
                    new TMP_Text[] { night, title, best }.Where(label => label != null).ToArray());
            // Two children only: the picture slot, then the copy that reflows around it.
            slot.SetSiblingIndex(0); details.SetSiblingIndex(1);
            int index = 0;
            if (night != null) night.transform.SetSiblingIndex(index++);
            if (title != null) title.transform.SetSiblingIndex(index++);
            slack.SetSiblingIndex(index++);
            if (best != null) best.transform.SetSiblingIndex(index++);
            play.SetSiblingIndex(index);
            Sliced(frame.gameObject);
            Box(frame, new Rect(0, 0, 1, 1));
            if (night != null) Measure(night.gameObject, 22 * Dp, -1);
            if (title != null) Measure(title.gameObject, 30 * Dp, -1);
            if (best != null) Measure(best.gameObject, 18 * Dp, -1);
            // Enlarged copy pins its own height; the stack then gives the picture the remaining budget.
            foreach (var label in new TMP_Text[] { night, title, best }.Where(t => t != null))
                Ensure<UiTextHeight>(label.gameObject);
            Size(night, 18); Size(best, 17); Size(title, 27);
            foreach (var text in new TMP_Text[] { night, title, best }.Where(t => t != null))
            {
                text.alignment = TextAlignmentOptions.Center;
                text.overflowMode = TextOverflowModes.Overflow; text.enableAutoSizing = false;
                text.color = text == night ? UiTheme.Production.lamplight : UiTheme.Production.paper;
                var rect = text.rectTransform;
                rect.offsetMin = new Vector2(6 * Dp, 0); rect.offsetMax = new Vector2(-6 * Dp, 0);
            }
            if (night != null) night.text = "Night " + (i + 1);
            if (best != null) best.text = "Best —";

            // A transparent sheet owns the whole card so the paper and plate never eat the tap.
            var background = button.GetComponent<Image>();
            background.sprite = null; background.color = Color.clear; background.raycastTarget = true;
            var target = button.GetComponent<UiTouchTarget>() ?? button.gameObject.AddComponent<UiTouchTarget>();
            target.fitStandaloneCaption = false;
            button.transform.SetAsLastSibling();
            UiFactory.Stretch((RectTransform)button.transform);
            ChapterFeedback(button, play.GetComponent<Image>());
            // The whole card subtree is composed here, including stock, photo slot and copy.
            // Legacy adaptive regions on any of those nodes must not reposition them afterward.
            stacks[i] = card;
        }
        if (adaptive != null)
        {
            // The card stack owns these rects now; a leftover region would overwrite its layout.
            var owned = new List<RectTransform>();
            foreach (var content in stacks)
            {
                if (content == null) continue;
                owned.Add(content);
                owned.AddRange(content.GetComponentsInChildren<RectTransform>(true));
            }
            adaptive.regions = adaptive.regions.Where(region => region.rect == null || !owned.Contains(region.rect)).ToArray();
            adaptive.shortLandscape = adaptive.shortLandscape.Where(region => region.rect == null || !owned.Contains(region.rect)).ToArray();
            adaptive.normalOnly = adaptive.normalOnly.Where(item => item == null || !owned.Contains(item.transform as RectTransform)).ToArray();
            adaptive.largeOnly = adaptive.largeOnly.Where(item => item == null || !owned.Contains(item.transform as RectTransform)).ToArray();
            // The tap sheet is the card action. A stale normal-only entry would hide it in large text.
            var cardRoots = view.chapterActions.Where(button => button != null)
                .Select(button => button.transform.parent).ToArray();
            adaptive.normalOnly = adaptive.normalOnly.Where(item => item == null || !cardRoots.Contains(item.transform)).ToArray();
            adaptive.largeOnly = adaptive.largeOnly.Where(item => item == null || !cardRoots.Contains(item.transform)).ToArray();
            // Real size and copy decide the pager; a serialized override from an earlier pass would win.
            adaptive.useTextScaleOnly = false;

            // The two-part card owns its own reflow, so paging follows the page size and text scale,
            // not a measured copy region authored for the old card.
            adaptive.illustratedStacks = System.Array.Empty<RectTransform>();
            adaptive.illustratedLabels = System.Array.Empty<TMP_Text>();
        }
    }

    /// <summary>A framed picture is a paper window: the art sits inside a clipped viewport.</summary>
    private static RectTransform ArtViewport(RectTransform frame)
    {
        var viewport = frame.Find("ArtViewport") as RectTransform;
        if (viewport == null) viewport = UiFactory.Rect(frame, "ArtViewport");
        // A rect mask leaves sharp corners over the carved frame; a rounded stencil seats the
        // painting inside it the way a photograph sits in a mount.
        var oldRect = viewport.GetComponent<RectMask2D>();
        if (oldRect != null) UnityEngine.Object.DestroyImmediate(oldRect);
        var mask = Ensure<Mask>(viewport.gameObject);
        mask.showMaskGraphic = false;
        var shape = viewport.GetComponent<Image>() ?? viewport.gameObject.AddComponent<Image>();
        shape.sprite = RoundedMask(); shape.type = Image.Type.Simple;
        shape.color = Color.white; shape.raycastTarget = false;
        viewport.anchorMin = new Vector2(.025f, .025f);
        viewport.anchorMax = new Vector2(.975f, .975f);
        viewport.offsetMin = viewport.offsetMax = Vector2.zero;
        return viewport;
    }

    /// <summary>The card action looks like a paper slip with the play symbol, not a line of text.</summary>
    private static RectTransform PlayPlate(Transform content, out TMP_Text label)
    {
        var plate = content.Find("PlayPlate") as RectTransform;
        if (plate == null) plate = UiFactory.Fill(content, "PlayPlate", Color.white).rectTransform;
        var art = plate.GetComponent<Image>();
        // A clean rounded plate: the folded paper slip reads as a damaged corner on a button.
        art.sprite = RoundedPlate(); art.type = Image.Type.Simple;
        art.color = Color.white; art.raycastTarget = false;
        // The caption alone carries the action; a symbol beside two words only adds noise.
        foreach (var stale in plate.GetComponentsInChildren<Transform>(true)
            .Where(node => node.name == "PlayIcon").ToArray())
            UnityEngine.Object.DestroyImmediate(stale.gameObject);
        // Own label: identity survives repeated authoring runs and never depends on a stale caption.
        var caption = plate.Find("PlayLabel")?.GetComponent<TMP_Text>()
            ?? UiFactory.Text(plate, "PlayLabel", "Play night", 24);
        label = caption;
        caption.text = "Play night";
        UiFactory.Stretch(caption.rectTransform);
        caption.rectTransform.offsetMin = new Vector2(6 * Dp, 2);
        caption.rectTransform.offsetMax = new Vector2(-6 * Dp, -2);
        caption.alignment = TextAlignmentOptions.Center;
        caption.color = UiTheme.Production.paper;
        caption.raycastTarget = false;
        Ensure<UiTextHeight>(caption.gameObject);
        Size(caption, 24);
        var element = plate.GetComponent<LayoutElement>() ?? plate.gameObject.AddComponent<LayoutElement>();
        element.minHeight = 48 * Dp; element.preferredHeight = 52 * Dp; element.flexibleHeight = 0;
        // The slip follows its caption, so an enlarged label grows the plate instead of escaping it.
        var fit = Ensure<UiTextHeight>(caption.gameObject);
        fit.box = plate; fit.boxPadding = 8 * Dp; fit.boxMinimum = 52 * Dp;
        return plate;
    }


    // ------------------------------------------------------------------ guide

    private static void Guide(NightBriefingPresenter guide)
    {
        var page = guide.help;
        if (page == null) return;
        var adaptive = page.GetComponent<UiAdaptivePage>();
        adaptive?.Normalize();
        var body = page.content;
        // Duplicate room thumbnails and their contact marks are gone; only one plate per lesson remains.
        foreach (string stale in new[] { "GestureIllustration", "CompanionGesture", "HidePhoneGesture", "IllustrationBounds", "FirstContact", "SecondContact" })
            foreach (var node in page.GetComponentsInChildren<Transform>(true).Where(t => t.name == stale).ToArray())
                UnityEngine.Object.DestroyImmediate(node.gameObject);
        if (adaptive != null)
        {
            adaptive.regions = adaptive.regions.Where(r => r.rect != null).ToArray();
            adaptive.shortLandscape = adaptive.shortLandscape.Where(r => r.rect != null).ToArray();
            adaptive.normalOnly = adaptive.normalOnly.Where(item => item != null).ToArray();
            adaptive.largeOnly = adaptive.largeOnly.Where(item => item != null).ToArray();
        }

        var plate = Find(page.transform, "LessonPlate");
        if (plate == null)
        {
            // The plate node is rebuilt because its old script slot could not be serialized.
            var created = UiFactory.Fill(body, "LessonPlate", Color.white);
            created.sprite = guide.lessonPlates != null && guide.lessonPlates.Length > 0 ? guide.lessonPlates[0] : null;
            guide.lessonIllustration = created;
            plate = created.rectTransform;
        }
        // The responsive column owns the available space; the inner frame follows the painting.
        var mount = body.Find("LessonMount") as RectTransform ?? UiFactory.Rect(body, "LessonMount");
        var frame = Find(body, "LessonFrame") ?? Frame(mount, "LessonFrame");
        if (frame.parent != mount) frame.SetParent(mount, false);
        UiFactory.Stretch(frame);
        var frameFit = Ensure<AspectRatioFitter>(frame.gameObject);
        frameFit.enabled = true;
        frameFit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        var reference = guide.lessonPlates.FirstOrDefault(sprite => sprite != null);
        frameFit.aspectRatio = reference != null ? reference.rect.width / reference.rect.height : 1.5f;
        PageRegionRemove(page, frame);
        foreach (var extra in page.GetComponentsInChildren<Transform>(true)
            .Where(node => node != null && node.name == "LessonFrame" && node != frame)
            .OrderByDescending(Depth).ToArray())
        {
            if (extra == null) continue;
            var inner = extra.Find("LessonPlate");
            if (inner != null && frame.Find("LessonPlate") == null) inner.SetParent(frame, false);
            UnityEngine.Object.DestroyImmediate(extra.gameObject);
        }
        if (plate == null) plate = frame.Find("LessonPlate") as RectTransform;
        if (plate == null) return;
        // Keep only a narrow mount around the painting, rather than a second large panel.
        var lessonWindow = frame.Find("LessonWindow") as RectTransform ?? UiFactory.Rect(frame, "LessonWindow");
        lessonWindow.anchorMin = new Vector2(.02f, .02f); lessonWindow.anchorMax = new Vector2(.98f, .98f);
        lessonWindow.offsetMin = lessonWindow.offsetMax = Vector2.zero;
        var oldRect = lessonWindow.GetComponent<RectMask2D>();
        if (oldRect != null) UnityEngine.Object.DestroyImmediate(oldRect);
        var lessonMask = Ensure<Mask>(lessonWindow.gameObject);
        lessonMask.showMaskGraphic = false;
        var lessonShape = lessonWindow.GetComponent<Image>() ?? lessonWindow.gameObject.AddComponent<Image>();
        lessonShape.sprite = RoundedMask(); lessonShape.type = Image.Type.Simple;
        lessonShape.color = Color.white; lessonShape.raycastTarget = false;
        if (plate.parent != lessonWindow) plate.SetParent(lessonWindow, false);
        Sliced(frame.gameObject);
        var image = plate.GetComponent<Image>();
        image.preserveAspect = true; image.type = Image.Type.Simple; image.raycastTarget = false;
        UiFactory.Stretch(plate);
        var element = plate.GetComponent<LayoutElement>();
        if (element != null) UnityEngine.Object.DestroyImmediate(element);

        var reading = Find(body, "InstructionRegion");
        var band = Find(body, "CueBand");
        if (band == null)
        {
            band = UiFactory.Rect(body, "CueBand");
            foreach (var cue in guide.musicExamples) cue.transform.SetParent(band, false);
        }
        PageRegion(page, (RectTransform)page.title.transform.parent, new Rect(.03f, .84f, .94f, .15f), new Rect(.03f, .83f, .94f, .17f));
        PageRegion(page, body, new Rect(.03f, .18f, .94f, .64f), new Rect(.03f, .18f, .94f, .64f));
        // A landscape mount fills the illustration column; cues own a separate band below it.
        PageRegion(page, mount, new Rect(.01f, .34f, .46f, .64f), new Rect(.01f, .34f, .46f, .64f));
        PageRegion(page, reading, new Rect(.51f, .02f, .48f, .96f), new Rect(.51f, .02f, .48f, .96f));
        PageRegion(page, band, new Rect(0, 0, 0, 0), new Rect(0, 0, 0, 0));
        var cueList = Find(body, "CueList") as RectTransform ?? UiFactory.Rect(body, "CueList");
        PageRegion(page, cueList, new Rect(.01f, .01f, .46f, .29f), new Rect(.01f, .01f, .46f, .29f));
        foreach (var driver in cueList.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(driver);
        var helpLayout = page.GetComponent<UiAdaptivePage>();
        if (helpLayout != null) helpLayout.footerColumns = 2;
        for (int i = 0; i < guide.musicExamples.Length && i < 4; i++)
        {
            var cue = (RectTransform)guide.musicExamples[i].transform;
            if (cue.parent != cueList) cue.SetParent(cueList, false);
            // Only Mother and Father appear together. Solo samples sit below the painting's centre.
            float left = i == 1 ? .015f : i == 2 ? .515f : .265f;
            Box(cue, new Rect(left, .18f, .47f, .67f));
            var cueElement = cue.GetComponent<LayoutElement>() ?? cue.gameObject.AddComponent<LayoutElement>();
            cueElement.minHeight = 48; cueElement.preferredHeight = 48; cueElement.flexibleHeight = 0;
            // Cue buttons keep their caption and playing underline, without a play triangle.
            var glyph = cue.Find("PlayCue");
            if (glyph != null) UnityEngine.Object.DestroyImmediate(glyph.gameObject);
            var cuePlate = cue.GetComponent<Image>();
            if (cuePlate != null) StorybookPanelAuthoring.Attach(cuePlate);
            var label = cue.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                label.text = new[] { "Normal", "Mother", "Father", "Shadow" }[i];
                label.color = UiTheme.Production.paper;
                label.alignment = TextAlignmentOptions.Midline;
                var rect = label.rectTransform;
                rect.anchorMin = new Vector2(0, 0); rect.anchorMax = new Vector2(1, 1);
                rect.offsetMin = new Vector2(16 * Dp, 0); rect.offsetMax = new Vector2(-16 * Dp, 0);
                Size(label, 20);
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.overflowMode = TextOverflowModes.Overflow;
            }
            var cueTouch = cue.GetComponent<UiTouchTarget>();
            if (cueTouch != null) cueTouch.fitStandaloneCaption = false;
        }
        var footer = page.primary.transform.parent as RectTransform;
        var screenFrame = Find(page.transform, "ScreenFrame");
        if (screenFrame != null && footer.parent != screenFrame) footer.SetParent(screenFrame, false);
        foreach (var driver in footer.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(driver);
        PageRegion(page, footer, new Rect(.03f, .01f, .94f, .14f), new Rect(.03f, .01f, .94f, .14f));
        PageRegion(page, (RectTransform)page.back.transform, new Rect(0, 0, .26f, 1), new Rect(0, 0, .26f, 1));
        PageRegion(page, (RectTransform)page.primary.transform, new Rect(.74f, 0, .26f, 1), new Rect(.74f, 0, .26f, 1));
        if (guide.pageCounter != null)
        {
            guide.pageCounter.transform.SetParent(footer, false);
            PageRegion(page, guide.pageCounter.rectTransform, new Rect(.30f, 0, .40f, 1), new Rect(.30f, 0, .40f, 1));
            guide.pageCounter.alignment = TextAlignmentOptions.Center;
            guide.pageCounter.gameObject.SetActive(true);
            if (adaptive != null) adaptive.normalOnly = adaptive.normalOnly.Where(item => item != guide.pageCounter.gameObject).ToArray();
        }
        StandardPageFrame(page);
        page.title.color = UiTheme.Production.paper;
        page.description.color = UiTheme.Production.paper;
        page.description.alignment = TextAlignmentOptions.TopLeft;
        page.description.overflowMode = TextOverflowModes.Overflow;
        if (adaptive != null) adaptive.illustratedLabels = new[] { page.description };
        if (adaptive != null)
        {
            // Only the cue children and the plate are hand-boxed; the band and frame keep their
            // responsive regions because those are the intended owners for normal and large.
            var owned = guide.musicExamples.Select(cue => (RectTransform)cue.transform)
                .Concat(new[] { plate }).ToArray();
            adaptive.regions = adaptive.regions.Where(region => region.rect == null || !owned.Contains(region.rect)).ToArray();
            adaptive.shortLandscape = adaptive.shortLandscape.Where(region => region.rect == null || !owned.Contains(region.rect)).ToArray();
        }
    }

    // -------------------------------------------------------------- briefing

    private static void ChapterFeedback(Button button, Image playPlate)
    {
        var focus = (RectTransform)button.transform.Find("FocusStroke");
        focus.anchorMin = new Vector2(.35f, .045f);
        focus.anchorMax = new Vector2(.65f, .045f);
        focus.anchoredPosition = Vector2.zero;
        focus.sizeDelta = new Vector2(0, 3);
        var line = focus.GetComponent<Image>();
        line.sprite = null;
        line.color = new Color(.65f, .79f, .94f, .9f);
        button.GetComponent<PaperControl>().Configure(button, playPlate, focus.GetComponent<CanvasGroup>(),
            null, null, null, button.GetComponent<AudioSource>());
    }

    private static void BriefingPage(NightBriefingView view)
    {
        var page = view.GetComponent<UiPageView>();
        if (page == null || page.content == null) return;
        var columns = Find(page.content, "BriefingColumns");
        var objective = page.description.transform.parent as RectTransform;
        // Resolve the column by name: once the shared rule is moved to the page, its parent is the
        // page itself, and treating that as the column would wipe the whole prefab.
        var controls = Find(page.content, "Controls");
        if (objective == null || controls == null) return;
        if (columns != null) UnityEngine.Object.DestroyImmediate(columns.GetComponent<LayoutGroup>());
        foreach (var driver in objective.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(driver);
        foreach (var driver in controls.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(driver);

        // The picture sits in a masked window that follows the painting's own square ratio.
        var host = objective.Find("ArtHost") as RectTransform ?? UiFactory.Rect(objective, "ArtHost");
        // Earlier passes put the frame directly on the column; migrate it instead of stacking a second one.
        var frames = objective.GetComponentsInChildren<RectTransform>(true)
            .Where(rect => rect.name == "BriefingFrame").ToArray();
        var illustration = page.illustration;
        var frame = frames.FirstOrDefault(rect => illustration != null && illustration.transform.IsChildOf(rect))
            ?? frames.FirstOrDefault(rect => rect.parent == host)
            ?? frames.FirstOrDefault();
        if (frame == null) frame = Frame(host, "BriefingFrame");
        // The painting must leave a stale frame before that frame is removed with its children.
        if (illustration != null && !illustration.transform.IsChildOf(frame)) illustration.transform.SetParent(frame, false);
        foreach (var stale in frames)
            if (stale != null && stale != frame) UnityEngine.Object.DestroyImmediate(stale.gameObject);
        if (frame.parent != host) frame.SetParent(host, false);
        var legacyAspect = frame.GetComponent<UiAspectHeight>();
        if (legacyAspect != null) UnityEngine.Object.DestroyImmediate(legacyAspect);
        var legacyElement = frame.GetComponent<LayoutElement>();
        if (legacyElement != null) UnityEngine.Object.DestroyImmediate(legacyElement);
        UiFactory.Stretch(frame);
        var fit = Ensure<AspectRatioFitter>(frame.gameObject);
        fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio = 1f;
        var window = ArtViewport(frame);
        if (page.illustration != null)
        {
            page.illustration.transform.SetParent(window, false);
            page.illustration.preserveAspect = true; page.illustration.type = Image.Type.Simple;
            page.illustration.raycastTarget = false;
            UiFactory.Stretch(page.illustration.rectTransform);
            var element = page.illustration.GetComponent<LayoutElement>();
            if (element != null) UnityEngine.Object.DestroyImmediate(element);
            // A region authored for the old parent would shrink the picture back to a stamp.
            PageRegionRemove(page, (RectTransform)page.illustration.transform);
        }
        Sliced(frame.gameObject);

        // Threats are separate characters, so they form a gallery: pose, name and one response each.
        // The gallery is rebuilt whole; earlier passes left orphan children on the column.
        var oldGallery = controls.Find("ThreatGallery");
        if (oldGallery != null) UnityEngine.Object.DestroyImmediate(oldGallery.gameObject);
        // Only gallery-owned leftovers are removed; the column may also hold the page heading.
        string[] leftovers = { "Portrait", "Name", "Pose", "Action", "Threats", "Rule", "ThreatRule",
            "Threat0", "Threat1", "Threat2", "ThreatRow0", "ThreatRow1", "ThreatRow2" };
        foreach (var child in controls.Cast<Transform>().ToArray())
            if (child != view.controls.transform && System.Array.IndexOf(leftovers, child.name) >= 0)
                UnityEngine.Object.DestroyImmediate(child.gameObject);
        string[] posePaths =
        {
            "assets/complete-edition/threats-results/poses/mother/01-lean.png",
            "assets/complete-edition/threats-results/poses/father/01-inspect.png",
            "assets/complete-edition/threats-results/poses/shadow/01-advance.png"
        };
        var gallery = UiFactory.Rect(controls, "ThreatGallery");
        foreach (var staleGroup in gallery.GetComponents<GridLayoutGroup>())
            UnityEngine.Object.DestroyImmediate(staleGroup);
        foreach (var staleGroup in gallery.GetComponents<HorizontalLayoutGroup>())
            UnityEngine.Object.DestroyImmediate(staleGroup);
        // One column of character rows: one-line responses keep all three inside the body.
        var band = gallery.GetComponent<VerticalLayoutGroup>() ?? gallery.gameObject.AddComponent<VerticalLayoutGroup>();
        band.spacing = 2 * Dp; band.padding = new RectOffset(0, 0, 0, 0);
        band.childControlWidth = band.childControlHeight = true;
        band.childForceExpandWidth = true; band.childForceExpandHeight = false;
        band.childAlignment = TextAnchor.UpperLeft;
        var rows = new NightThreatCell[3];
        var rowTexts = new TMP_Text[3];
        for (int i = 0; i < rows.Length; i++)
        {
            var cell = UiFactory.Rect(gallery, "Threat" + i);
            rows[i] = cell.gameObject.AddComponent<NightThreatCell>();

            var portrait = cell.Find("Portrait") as RectTransform ?? UiFactory.Fill(cell, "Portrait", Color.white).rectTransform;
            var portraitArt = portrait.GetComponent<Image>();
            // A clean rounded plate: the folded paper slip reads as a bad corner at this size.
            portraitArt.sprite = RoundedPlate(); portraitArt.type = Image.Type.Simple;
            portraitArt.color = Color.white; portraitArt.raycastTarget = false;
            var pose = portrait.Find("Pose") as RectTransform ?? UiFactory.Fill(portrait, "Pose", Color.white).rectTransform;
            var poseArt = pose.GetComponent<Image>();
            poseArt.sprite = Art(posePaths[i]); poseArt.preserveAspect = true;
            poseArt.raycastTarget = false; poseArt.color = Color.white;
            pose.anchorMin = new Vector2(.06f, .06f); pose.anchorMax = new Vector2(.94f, .94f);
            pose.offsetMin = pose.offsetMax = Vector2.zero;
            var name = cell.Find("Name")?.GetComponent<TMP_Text>() ?? UiFactory.Text(cell, "Name", "", 22, true);
            name.text = NightBriefingView.ThreatNames[i];
            name.color = UiTheme.Production.lamplight; name.alignment = TextAlignmentOptions.TopLeft;
            name.textWrappingMode = TextWrappingModes.NoWrap; name.raycastTarget = false;
            Size(name, 22);
            var action = cell.Find("Action")?.GetComponent<TMP_Text>() ?? UiFactory.Text(cell, "Action", "", 19);
            action.text = NightBriefingView.ThreatActions[i];
            action.color = UiTheme.Production.paper; action.alignment = TextAlignmentOptions.TopLeft;
            action.textWrappingMode = TextWrappingModes.Normal; action.raycastTarget = false;
            Size(action, 19);
            rows[i].pose = poseArt; rows[i].name = name; rows[i].action = action;
            rows[i].poseSize = 56 * Dp; rows[i].gap = 2 * Dp;
            rowTexts[i] = action;
        }
        view.threatRows = rows;
        var heading = controls.Find("Heading")?.GetComponent<TMP_Text>();
        if (heading != null)
        {
            heading.color = UiTheme.Production.lamplight;
            heading.alignment = TextAlignmentOptions.Left;
        }
        // The shared rule is a caption under the picture, not a fourth row in the threat list.
        view.controls.color = UiTheme.Production.agedPaper;
        Size(view.controls, 17);
        // The shared rule stays visible as its own line above the character rows.
        view.controls.gameObject.SetActive(true);
        if (view.controls.transform.parent != controls)
            view.controls.transform.SetParent(controls, false);
        if (view.controls.transform.parent != controls)
            view.controls.transform.SetParent(controls, false);
        // The enlarged briefing is paged by subject: an overview, then one page per threat with its
        // pose. It is not a flowing text block, so art and identity survive at 150-200% text.
        // Text size is fixed, so the enlarged reader is dead weight; its pager also fought the
        // page actions. Remove it and keep the illustrated briefing at every target size.
        var enlarged = Find(page.content, "EnlargedBriefing");
        if (enlarged != null) UnityEngine.Object.DestroyImmediate(enlarged.gameObject);
        PageRegion(page, page.title.transform.parent as RectTransform, new Rect(.03f, .838f, .94f, .158f), new Rect(.03f, .835f, .94f, .163f));
        PageRegion(page, page.content, new Rect(.03f, .235f, .94f, .595f), new Rect(.03f, .235f, .94f, .595f));
        // The sound requirement keeps its own region; inside the header layout group its rect collapses.
        if (page.status != null && page.status.transform.parent != page.transform)
            page.status.transform.SetParent(page.transform, false);
        PageRegion(page, objective, new Rect(0, 0, .46f, 1), new Rect(0, 0, .46f, 1));
        // A bounded, clipped window for the threat column: the footer can never be covered.
        var scrollHost = Find(page.content, "ThreatScroll");
        if (scrollHost == null) scrollHost = UiFactory.Rect(controls.parent, "ThreatScroll");
        PageRegion(page, scrollHost, new Rect(.47f, 0, .53f, 1), new Rect(.47f, 0, .53f, 1));
        var threatScroll = scrollHost.GetComponent<ScrollRect>() ?? scrollHost.gameObject.AddComponent<ScrollRect>();
        threatScroll.horizontal = false; threatScroll.vertical = true;
        threatScroll.movementType = ScrollRect.MovementType.Clamped; threatScroll.scrollSensitivity = 30;
        var threatViewport = scrollHost.Find("Viewport") as RectTransform ?? UiFactory.Rect(scrollHost, "Viewport");
        UiFactory.Stretch(threatViewport);
        if (threatViewport.GetComponent<RectMask2D>() == null) threatViewport.gameObject.AddComponent<RectMask2D>();
        if (controls.parent != threatViewport) controls.SetParent(threatViewport, false);
        controls.anchorMin = new Vector2(0, 1); controls.anchorMax = new Vector2(1, 1);
        controls.pivot = new Vector2(.5f, 1); controls.sizeDelta = Vector2.zero;
        var threatFitter = controls.GetComponent<ContentSizeFitter>() ?? controls.gameObject.AddComponent<ContentSizeFitter>();
        threatFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        threatScroll.viewport = threatViewport; threatScroll.content = controls;
        PageRegion(page, controls, new Rect(0, 0, 1, 1), new Rect(0, 0, 1, 1));
        // The caption is one line at this width; the window keeps the square art large.
        PageRegion(page, host, new Rect(0, .42f, 1, .58f), new Rect(0, .42f, 1, .58f));
        PageRegion(page, page.description.rectTransform, new Rect(0, .075f, 1, .34f), new Rect(0, .075f, 1, .34f));
        if (view.controls.transform.parent == objective)
        {
            var ruleRect = view.controls.rectTransform;
            ruleRect.anchorMin = new Vector2(0, .245f); ruleRect.anchorMax = new Vector2(1, .32f);
            ruleRect.offsetMin = ruleRect.offsetMax = Vector2.zero;
        }
        PageRegion(page, page.status.rectTransform, new Rect(.70f, .775f, .26f, .05f), new Rect(.70f, .775f, .26f, .05f));
        var staleRule = page.transform.Find("RuleV2");
        if (staleRule != null) UnityEngine.Object.DestroyImmediate(staleRule.gameObject);
        // Right column: heading, one row per threat, then the rules. All measured from real text.
        var column = controls.GetComponent<VerticalLayoutGroup>() ?? controls.gameObject.AddComponent<VerticalLayoutGroup>();
        column.padding = new RectOffset(0, 0, 0, 0); column.spacing = 10;
        column.childControlHeight = column.childControlWidth = true;
        column.childForceExpandHeight = false; column.childForceExpandWidth = true;
        // The block is centred in the column so one threat does not leave the lower half empty.
        column.childAlignment = TextAnchor.MiddleLeft;
        int order = 0;
        if (heading != null) heading.transform.SetSiblingIndex(order++);
        view.controls.transform.SetSiblingIndex(order++);
        gallery.SetSiblingIndex(order);
        foreach (var label in new TMP_Text[] { heading, view.controls }.Where(t => t != null))
        {
            PageRegionRemove(page, (RectTransform)label.transform);
            Ensure<UiTextHeight>(label.gameObject);
        }

        // Footer inside the paper: Start is the only primary action.
        var footer = page.primary.transform.parent as RectTransform;
        var buttons = new[] { page.back, page.secondary, page.primary }.Where(b => b != null).ToArray();
        foreach (var action in buttons) if (action.transform.parent != footer) action.transform.SetParent(footer, false);
        for (int i = 0; i < buttons.Length; i++)
        {
            PageRegion(page, (RectTransform)buttons[i].transform, new Rect(i / 3f + .01f, 0, 1f / 3f - .02f, 1), new Rect(i / 3f + .01f, 0, 1f / 3f - .02f, 1));
            buttons[i].transform.SetSiblingIndex(i);
        }
        ConfigureBriefingFlow(view);
        var adaptive = page.GetComponent<UiAdaptivePage>();
        adaptive?.Normalize();
        if (adaptive != null) adaptive.Normalize();
        if (adaptive != null)
        {
            // With the reader gone and text fixed, the illustrated layout is the only layout.
            adaptive.useTextScaleOnly = true;
            adaptive.footerColumns = Mathf.Max(1, buttons.Length);
            // The copy guard stays on: the reader takes over when the objective no longer fits.
            adaptive.illustratedLabels = new[] { page.description };
            adaptive.illustratedStacks = System.Array.Empty<RectTransform>();
            // Large text keeps the picture and the threat rows; only the rules column paginates.
            var keep = new List<GameObject> { frame.gameObject, host.gameObject, gallery.gameObject };
            if (heading != null) keep.Add(heading.gameObject);
            adaptive.normalOnly = adaptive.normalOnly.Where(item => item == null || !keep.Contains(item)).ToArray();
        }
    }


    private static void ConfigureBriefingFlow(NightBriefingView view)
    {
        var page = view.GetComponent<UiPageView>();
        var frame = (RectTransform)page.content.parent;
        var footer = (RectTransform)page.primary.transform.parent;
        footer.SetParent(frame, false);
        var footerArea = new Rect(.03f, .025f, .94f, .15f);
        PageRegion(page, footer, footerArea, footerArea);
        var folio = Find(page.transform, "BriefingFolio");
        var paperArea = new Rect(.04f, .025f, .92f, .95f);
        PageRegion(page, folio, paperArea, paperArea);
        var frameArea = new Rect(.5f, .045f, 0, .91f);
        PageRegion(page, frame, frameArea, frameArea);
        frame.GetComponent<UiContentWidth>().Refresh();

        var threats = Find(page.content, "ThreatScroll").GetComponent<ScrollRect>();
        ConfigureReadingColumn(page, threats, threats.content);
        view.controls.transform.SetAsLastSibling();

        var objective = (RectTransform)page.description.transform.parent;
        var columns = Find(page.content, "BriefingColumns");
        var left = columns.Find("ObjectiveScroll") as RectTransform ?? UiFactory.Rect(columns, "ObjectiveScroll");
        var leftArea = new Rect(0, 0, .43f, 1);
        PageRegion(page, left, leftArea, leftArea);
        var scroll = Ensure<ScrollRect>(left.gameObject);
        scroll.viewport = left.Find("Viewport") as RectTransform ?? UiFactory.Rect(left, "Viewport");
        UiFactory.Stretch(scroll.viewport);
        Ensure<RectMask2D>(scroll.viewport.gameObject);
        ConfigureReadingColumn(page, scroll, objective);

        var painting = (RectTransform)objective.Find("ArtHost");
        painting.SetAsFirstSibling();
        PageRegionRemove(page, painting);
        PageRegionRemove(page, page.description.rectTransform);
        var height = Ensure<LayoutElement>(painting.gameObject);
        height.preferredHeight = height.minHeight = 132;
        Ensure<UiTextHeight>(page.description.gameObject);
        var stack = Ensure<VerticalLayoutGroup>(objective.gameObject);
        stack.spacing = 8;
        stack.childAlignment = TextAnchor.UpperCenter;
        stack.childControlWidth = stack.childControlHeight = true;
        stack.childForceExpandWidth = true;
        stack.childForceExpandHeight = false;
    }

    private static void ConfigureReadingColumn(UiPageView page, ScrollRect scroll, RectTransform content)
    {
        var hit = Ensure<Image>(scroll.viewport.gameObject);
        hit.color = Color.clear;
        hit.raycastTarget = true;
        PageRegionRemove(page, content);
        content.SetParent(scroll.viewport, false);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = Vector2.one;
        content.pivot = new Vector2(.5f, 1);
        content.sizeDelta = content.anchoredPosition = Vector2.zero;
        Ensure<ContentSizeFitter>(content.gameObject).verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
    }

    // These pages share one geometry owner: the measured header/body/action frame.
    // The panel surface is authored separately behind this frame, never around individual labels.
    private static void StandardPageFrame(UiPageView page)
    {
        var frame = Find(page.transform, "ScreenFrame");
        if (frame == null) return;
        var header = Find(frame, "Header");
        var actions = Find(page.transform, "Actions");
        if (header == null || actions == null || page.content == null) return;
        foreach (var rect in new[] { header, page.content, actions })
            if (rect.parent != frame) rect.SetParent(frame, false);
        // Not every legacy page has a width controller. A stretched frame must never depend
        // on one appearing later, or all settings controls collapse onto the centre line.
        foreach (var driver in frame.GetComponents<UiContentWidth>()) UnityEngine.Object.DestroyImmediate(driver);
        PageRegion(page, frame, new Rect(.03f, .045f, .94f, .91f), new Rect(.03f, .045f, .94f, .91f));
        PageRegion(page, header, new Rect(.025f, .83f, .95f, .17f), new Rect(.025f, .83f, .95f, .17f));
        PageRegion(page, page.content, new Rect(.025f, .17f, .95f, .64f), new Rect(.025f, .17f, .95f, .64f));
        PageRegion(page, actions, new Rect(.025f, 0, .95f, .15f), new Rect(.025f, 0, .95f, .15f));
        if (page.title.transform.parent != header) page.title.transform.SetParent(header, false);
        PageRegion(page, page.title.rectTransform, new Rect(0, .35f, 1, .65f), new Rect(0, .35f, 1, .65f));
        var adaptive = page.GetComponent<UiAdaptivePage>();
        if (adaptive != null)
        {
            adaptive.width = null;
            adaptive.actionsBottomInset = 0;
            adaptive.normalMaximum = 1200;
            adaptive.adaptiveHeader = header; adaptive.adaptiveBody = page.content; adaptive.adaptiveActions = actions;
            adaptive.headerLabels = header.GetComponentsInChildren<TMP_Text>(true)
                .OrderByDescending(label => label.rectTransform.anchorMax.y).ToArray();
        }
        page.title.color = UiTheme.Production.paper;
        Size(page.title, 40);
        if (page.description != null) page.description.color = UiTheme.Production.agedPaper;
    }

    private static void ChapterPage(UiPageView page)
    {
        StandardPageFrame(page);
        var cards = Find(page.content, "Chapters");
        PageRegion(page, cards, new Rect(.005f, .01f, .99f, .98f), new Rect(.005f, .01f, .99f, .98f));
    }

    private static void SettingsPage(MetaMenuView view)
    {
        var page = view.settings;
        StandardPageFrame(page);
        var tabs = page.GetComponentInChildren<UiSectionTabs>(true);
        if (tabs == null) return;
        var body = page.content;
        tabs.transform.SetParent(body, false);
        PageRegion(page, (RectTransform)tabs.transform, new Rect(.12f, .81f, .76f, .17f), new Rect(.12f, .81f, .76f, .17f));
        foreach (var section in tabs.sections)
        {
            section.transform.SetParent(body, false);
            PageRegion(page, (RectTransform)section.transform, new Rect(.14f, .025f, .72f, .74f), new Rect(.14f, .025f, .72f, .74f));
        }
        void Place(Component item, Rect bounds)
        {
            if (item != null) PageRegion(page, (RectTransform)item.transform, bounds, bounds);
        }
        void AudioRow(Slider slider, TMP_Text value, float y)
        {
            if (value == null || slider == null) return;
            Place(Find(body, value.name + "Caption"), new Rect(0, y + .21f, .72f, .18f));
            Place(value, new Rect(.76f, y + .21f, .24f, .18f));
            Place(slider, new Rect(0, y, 1, .20f));
        }
        AudioRow(view.music, view.musicValue, .53f);
        AudioRow(view.effects, view.effectsValue, .05f);
        Place(view.reducedMotion, new Rect(.02f, .55f, .96f, .27f));
        Place(view.reducedFlash, new Rect(.02f, .16f, .96f, .27f));
        if (view.mixSliders != null && view.mixValues != null)
            for (int i = 0; i < view.mixSliders.Length && i < view.mixValues.Length; i++)
            {
                float x = i % 2 * .53f, y = i < 2 ? .53f : .05f;
                Place(Find(body, ((WayOverBedtime.Data.MixChannel)i) + "Caption"), new Rect(x, y + .21f, .31f, .18f));
                Place(view.mixValues[i], new Rect(x + .31f, y + .21f, .16f, .18f));
                Place(view.mixSliders[i], new Rect(x, y, .47f, .20f));
            }
        var actions = Find(page.transform, "Actions");
        foreach (var driver in actions.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(driver);
        page.back.transform.SetParent(actions, false);
        Place(page.back, new Rect(0, 0, .23f, 1));
        if (page.status != null)
        {
            page.status.transform.SetParent(actions, false);
            Place(page.status, new Rect(.27f, .08f, .72f, .84f));
            Size(page.status, 20);
        }
        AlignSettingsControls(view);
    }

    public static void AlignSettingsControls(MetaMenuView view)
    {
        var page = view.settings;
        var body = page.content;
        void Place(Component item, Rect bounds)
        {
            if (item != null) PageRegion(page, (RectTransform)item.transform, bounds, bounds);
        }
        string[] icons = { "MusicMark", "EffectsMark" };
        TMP_Text[] values = { view.musicValue, view.effectsValue };
        float[] rows = { .53f, .05f };
        for (int i = 0; i < icons.Length; i++)
        {
            var caption = Find(body, values[i].name + "Caption");
            Place(caption, new Rect(.07f, rows[i] + .21f, .65f, .18f));
            var icon = Find(body, icons[i]);
            Place(icon, new Rect(0, rows[i] + .21f, .05f, .18f));
            if (icon != null && icon.TryGetComponent<Image>(out var image)) image.preserveAspect = true;
        }
        foreach (var button in new[] { view.reducedMotion, view.reducedFlash })
        {
            if (button == null) continue;
            var caption = Find(button.transform, "SettingCaption");
            Place(caption, new Rect(.04f, 0, .60f, 1));
            foreach (var text in button.GetComponentsInChildren<TMP_Text>(true))
            {
                if (caption != null && text.transform == caption) continue;
                Place(text, new Rect(.69f, 0, .12f, 1));
                text.alignment = TextAlignmentOptions.MidlineRight;
            }
            foreach (string name in new[] { "CheckboxFrame", "CheckboxCheck" })
            {
                var icon = Find(button.transform, name);
                Place(icon, new Rect(.87f, .15f, .09f, .70f));
                if (icon != null && icon.TryGetComponent<Image>(out var image)) image.preserveAspect = true;
            }
        }
    }

    private static void RecordsPage(MetaMenuView view)
    {
        var page = view.records;
        StandardPageFrame(page);
        var frame = Find(page.transform, "ScreenFrame");
        var header = Find(frame, "Header");
        if (page.title.transform.parent != header) page.title.transform.SetParent(header, false);
        PageRegion(page, page.title.rectTransform, new Rect(0, .38f, 1, .62f), new Rect(0, .38f, 1, .62f));
        page.title.alignment = TextAlignmentOptions.Center;
        if (page.description.transform.parent != header) page.description.transform.SetParent(header, false);
        PageRegion(page, page.description.rectTransform, new Rect(0, 0, 1, .36f), new Rect(0, 0, 1, .36f));
        page.description.alignment = TextAlignmentOptions.Center;
        var tabs = page.GetComponentInChildren<UiSectionTabs>(true);
        if (tabs == null) return;
        tabs.transform.SetParent(page.content, false);
        PageRegion(page, (RectTransform)tabs.transform, new Rect(.02f, .83f, .96f, .16f), new Rect(.02f, .83f, .96f, .16f));
        foreach (var section in tabs.sections)
        {
            section.transform.SetParent(page.content, false);
            PageRegion(page, (RectTransform)section.transform, new Rect(.025f, .025f, .95f, .77f), new Rect(.025f, .025f, .95f, .77f));
        }
        for (int i = 0; i < view.campaignViews.Length; i++)
        {
            var entry = view.campaignViews[i];
            if (entry == null) continue;
            PageRegion(page, (RectTransform)entry.transform, new Rect(.02f, .68f - i * .33f, .96f, .29f), new Rect(.02f, .13f, .96f, .85f));
            var art = Find(entry.transform, "ArchiveIllustration");
            PageRegion(page, art, new Rect(.015f, .08f, .14f, .84f), new Rect(.015f, .08f, .22f, .84f));
            PageRegion(page, view.campaignEntries[i].rectTransform, new Rect(.18f, .56f, .46f, .38f), new Rect(.27f, .72f, .70f, .23f));
            PageRegion(page, entry.chapterTitle.rectTransform, new Rect(.18f, .04f, .46f, .50f), new Rect(.27f, .40f, .70f, .30f));
            PageRegion(page, entry.stateIcon.rectTransform, new Rect(.65f, .55f, .035f, .33f), new Rect(.27f, .10f, .045f, .23f));
            PageRegion(page, entry.state.rectTransform, new Rect(.70f, .51f, .28f, .43f), new Rect(.33f, .08f, .27f, .25f));
            PageRegion(page, entry.best.rectTransform, new Rect(.70f, .04f, .28f, .43f), new Rect(.63f, .08f, .34f, .25f));
            Size(entry.chapterTitle, 27); Size(entry.state, 21); Size(entry.best, 21);
            entry.chapterTitle.color = UiTheme.Production.paper;
            entry.state.color = entry.best.color = UiTheme.Production.agedPaper;
        }
        var pager = page.GetComponentInChildren<UiEntryPager>(true);
        if (pager != null) PageRegion(page, (RectTransform)pager.transform, new Rect(.28f, 0, .70f, .12f), new Rect(.28f, 0, .70f, .12f));
        var footer = Find(page.transform, "Actions");
        foreach (var driver in footer.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(driver);
        PageRegion(page, (RectTransform)page.back.transform, new Rect(0, 0, .23f, 1), new Rect(0, 0, .23f, 1));
        var adaptive = page.GetComponent<UiAdaptivePage>();
        if (adaptive != null) adaptive.headerLabels = header.GetComponentsInChildren<TMP_Text>(true).OrderByDescending(label => label.rectTransform.anchorMax.y).ToArray();
    }

    // ---------------------------------------------------------------- frames

    /// <summary>Bind the preferred-height composition and re-collect the header labels.</summary>
    private static void BindAdaptive(UiPageView page)
    {
        var adaptive = page.GetComponent<UiAdaptivePage>();
        adaptive?.Normalize();
        if (adaptive == null) return;
        var frame = Find(page.transform, "ScreenFrame");
        if (frame == null) return;
        var header = Find(frame, "Header");
        var body = Find(frame, "Body");
        var actions = Find(frame, "Actions");
        if (header == null || body == null || actions == null) return;
        if (page.name == "Pause")
        {
            // The two button rows and separate Resume button already have authored regions.
            adaptive.adaptiveHeader = adaptive.adaptiveBody = adaptive.adaptiveActions = null;
            return;
        }
        adaptive.adaptiveHeader = header; adaptive.adaptiveBody = body; adaptive.adaptiveActions = actions;
        // A region that starts outside its parent is a stale authoring artifact. The rect keeps the last
        // anchors that were applied, so it is given one clear row instead of floating off the page.
        var stale = adaptive.regions.Where(region => region.rect != null && !Inside(region)).Select(region => region.rect).Distinct().ToArray();
        adaptive.regions = adaptive.regions.Where(region => region.rect != null && Inside(region)).ToArray();
        adaptive.shortLandscape = adaptive.shortLandscape.Where(Inside).ToArray();
        for (int i = 0; i < stale.Length; i++)
        {
            float width = 1f / stale.Length;
            var slot = new Rect(i * width + .02f, .02f, width - .04f, .16f);
            Region(page, stale[i], slot, slot);
        }
        // The board's own actions keep their section but always sit in the right column, clear of
        // the night tabs on the left. The stored region is replaced unconditionally.
        if (page.name == "LeaderboardPanel")
        {
            // The board actions belong to their own tab section, never to the shared footer.
            var rankings = Find(body, "RankingsPage");
            var submissions = Find(body, "SubmissionsPage");
            var refresh = Find(page.transform, "RefreshButton");
            var submit = Find(page.transform, "SubmitButton");
            if (refresh != null && rankings != null && refresh.parent != rankings) refresh.SetParent(rankings, false);
            if (submit != null && submissions != null && submit.parent != submissions) submit.SetParent(submissions, false);
            if (refresh != null) PageRegion(page, refresh, new Rect(.55f, .02f, .2f, .12f), new Rect(.55f, .02f, .2f, .12f));
            if (submit != null) PageRegion(page, submit, new Rect(.55f, .02f, .2f, .12f), new Rect(.55f, .02f, .2f, .12f));
            adaptive.footerColumns = 3;
        }
        // Rects keep whatever anchors the last applied region wrote, even after that region is gone.
        var floating = body.GetComponentsInChildren<RectTransform>(true)
            .Where(rect => rect != body && rect.GetComponent<Selectable>() != null && rect.GetComponentInParent<ScrollRect>() == null &&
                (rect.anchorMin.y < -.001f || rect.anchorMax.y > 1.001f || rect.anchorMin.x < -.001f || rect.anchorMax.x > 1.001f))
            .ToArray();
        for (int i = 0; i < floating.Length; i++)
        {
            float width = .43f / Mathf.Max(1, floating.Length);
            var slot = new Rect(.55f + i * width, .02f, width - .01f, .14f);
            Region(page, floating[i], slot, slot);
        }
        // Authoring order is the painted top-to-bottom order; the reflow allocates real heights to it.
        adaptive.headerLabels = header.GetComponentsInChildren<TMP_Text>(true)
            .OrderByDescending(label => label.rectTransform.anchorMax.y + label.rectTransform.anchoredPosition.y * .001f).ToArray();
        foreach (var label in adaptive.headerLabels)
        {
            var element = label.GetComponent<LayoutElement>();
            if (element == null) continue;
            if (label.GetComponent<UiTouchTarget>() != null) { element.preferredHeight = -1; continue; }
            UnityEngine.Object.DestroyImmediate(element);
        }
    }

    // --------------------------------------------------------------- helpers

    private static int Depth(Transform node)
    {
        int depth = 0;
        for (var walk = node; walk != null; walk = walk.parent) depth++;
        return depth;
    }

    private static void PageRegionRemove(UiPageView page, RectTransform rect)
    {
        var adaptive = page.GetComponent<UiAdaptivePage>();
        adaptive?.Normalize();
        if (adaptive == null || rect == null) return;
        adaptive.regions = adaptive.regions.Where(region => region.rect != rect).ToArray();
        adaptive.shortLandscape = adaptive.shortLandscape.Where(region => region.rect != rect).ToArray();
    }

    private static bool Inside(UiAdaptivePage.Region region)
        => region.rect != null && region.normal.y > -.001f && region.normal.y + region.normal.w < 1.001f;

    private static void PageRegion(UiPageView page, RectTransform rect, Rect normal, Rect large)
    {
        if (rect == null) return;
        Region(page, rect, normal, large);
    }

    private static RectTransform Find(Transform root, string name)
        => root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name) as RectTransform;

    private static RectTransform Frame(Transform parent, string name)
    {
        if (parent.Find(name) is RectTransform existing) return existing;
        var image = UiFactory.Fill(parent, name, Color.white);
        image.sprite = UiTheme.Production.panelSlice; image.type = Image.Type.Sliced;
        image.color = new Color(.30f, .26f, .34f, .96f); image.raycastTarget = false;
        return image.rectTransform;
    }

    private static void Sliced(GameObject target)
    {
        var image = target.GetComponent<Image>();
        if (image == null || image.sprite == null) return;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 1;
    }

    /// <summary>Idempotent move: the node may already sit in the composed parent from an earlier run.</summary>
    private static TMP_Text Move(Transform from, Transform to, string name)
    {
        var node = to.Find(name) ?? from.Find(name);
        if (node == null) return null;
        if (node.parent != to) node.SetParent(to, false);
        return node.GetComponent<TMP_Text>();
    }

    private static void Order(Transform parent, params string[] names)
    {
        for (int i = 0; i < names.Length; i++)
        {
            var item = parent.Find(names[i]);
            if (item != null) item.SetSiblingIndex(i);
        }
    }

    private static void Pin(TMP_Text text)
    {
        if (text == null) return;
        Ensure<UiTextHeight>(text.gameObject);
    }

    private static void Size(TMP_Text text, float size)
    {
        if (text == null || !text.TryGetComponent<UiText>(out var metrics)) return;
        metrics.baseSize = size; metrics.enlargedBaseSize = 0;
    }

    private static void Measure(GameObject target, float minimum, float preferred)
    {
        var element = target.GetComponent<LayoutElement>() ?? target.AddComponent<LayoutElement>();
        element.minHeight = minimum;
        element.preferredHeight = preferred;
        element.flexibleWidth = 1; element.flexibleHeight = 0;
    }
}
