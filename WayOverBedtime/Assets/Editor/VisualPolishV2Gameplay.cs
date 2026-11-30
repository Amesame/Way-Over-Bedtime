using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static partial class VisualPolishV2Builder
{
    private const float Width = 160f / 9f;
    private static Material PaintedMaterial()
    {
        const string path = Root + "PaintedUnlit.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) throw new InvalidOperationException("URP sprite-unlit shader is missing.");
            material = new Material(shader); AssetDatabase.CreateAsset(material, path);
        }
        return material;
    }
    private static Vector3 Pixel(float x, float y) => new Vector3((x / 1672f - .5f) * Width, (.5f - y / 941f) * 10, 0);
    private static SpriteRenderer Layer(Transform parent, string name, string path, Vector3 position, float width, int order, bool masked = false)
    {
        var child = parent.Find(name);
        if (child == null) { child = new GameObject(name).transform; child.SetParent(parent, false); }
        var renderer = Ensure<SpriteRenderer>(child.gameObject); renderer.sprite = Art(path);
        renderer.color = Color.white; renderer.enabled = true; renderer.sortingLayerName = "Default"; renderer.sortingOrder = order;
        renderer.sharedMaterial = PaintedMaterial();
        child.localPosition = position; child.localRotation = Quaternion.identity;
        child.localScale = Vector3.one * (width / renderer.sprite.bounds.size.x);
        renderer.maskInteraction = masked ? SpriteMaskInteraction.VisibleInsideMask : SpriteMaskInteraction.None;
        return renderer;
    }
    private static SpriteRenderer Stage(Transform screen, string name, string path, PhoneScreenSurface surface, int order)
    {
        var result = Layer(screen, name, path, surface.center, surface.size.x, order, true);
        result.transform.localScale = new Vector3(surface.size.x / result.sprite.bounds.size.x, surface.size.y / result.sprite.bounds.size.y, 1);
        return result;
    }
    private static SpriteRenderer Actor(Transform screen, string name, SpriteSequence sequence, Vector3 foot, float canvasHeight, int order = 65)
    {
        var sprite = sequence.frames[0];
        string path = AssetDatabase.GetAssetPath(sprite).Substring(Root.Length);
        var renderer = Layer(screen, name, path, foot, canvasHeight * sprite.bounds.size.x / sprite.bounds.size.y, order, true);
        Ensure<RegisteredSpriteAnchor>(renderer.gameObject);
        return renderer;
    }
    private static void Gameplay(int night)
    {
        var room = GameObject.Find("Night1Room").transform;
        Layer(room, "RoomBase", "assets/supplemental/effects/room-unlit-base.png", Vector3.zero, Width, -100);
        foreach (string old in new[] { "Curtain", "BedsideProps" })
        { var child = room.Find(old); if (child != null) child.gameObject.SetActive(false); }
        Layer(room, "MoonlightV2", "assets/supplemental/effects/moonlight-shaft.png", Vector3.zero, Width, -96);
        Layer(room, "FloorLightV2", "assets/supplemental/effects/moonlight-floor-panes.png", Vector3.zero, Width, -95);
        Layer(room, "Blanket", "assets/complete-edition/room/quilt-00.png", Vector3.zero, Width, 50);
        var light = Layer(room, "PhoneLight", "assets/complete-edition/room/screen-light-on-hands.png", Vector3.zero, Width, 58);
        Ensure<PhoneLightBinding>(light.gameObject);
        light.color = new Color(1, 1, 1, 0); light.enabled = false;
        var beam = Layer(room, "FlashlightBeamV2", "assets/supplemental/effects/flashlight-beam.png", Vector3.zero, Width, 20);
        var bedroom = Ensure<BedroomLayers>(room.gameObject); bedroom.flashlightBeam = beam;
        beam.enabled = false;
        var door = room.Find("Door").GetComponent<SpriteRenderer>();
        door.sprite = Art("assets/base/DoorClosed.png");
        door.transform.localScale = Vector3.one * (6.4f / door.sprite.bounds.size.y);
        door.transform.localPosition = Pixel(1350, 732);
        var parent = Object.FindFirstObjectByType<ParentVisualScript>();
        Set(parent, "doorClosedSprite", Art("assets/base/DoorClosed.png"));
        Set(parent, "doorAjarSprite", Art("assets/base/DoorAjar.png"));
        Set(parent, "doorOpenSprite", Art("assets/base/DoorOpen.png"));
        parent.GetComponent<SpriteRenderer>().sprite = Art("assets/complete-edition/threats-results/poses/mother/01-lean.png");
        parent.transform.localPosition = Pixel(1340, 725);
        parent.transform.localScale = Vector3.one * (5.2f / parent.GetComponent<SpriteRenderer>().sprite.bounds.size.y);
        if (parent.GetComponent<Animator>() != null) parent.GetComponent<Animator>().enabled = false;

        var visual = Object.FindFirstObjectByType<PlayerVisualScript>();
        var painted = visual.GetComponent<SpriteRenderer>();
        painted.sprite = Art("assets/complete-edition/room/phone-idle-clean.png"); painted.color = Color.white;
        painted.sortingOrder = 71;
        visual.transform.localScale = Vector3.one * (Width / painted.sprite.bounds.size.x * .95f);
        visual.transform.localRotation = Quaternion.identity;
        visual.revealedPosition = new Vector3(0, -.25f, -2);
        visual.hiddenPosition = new Vector3(0, -12, -2);
        visual.transform.localPosition = visual.hiddenPosition;
        var phoneAnimation = Ensure<PaintedPhoneFeedback>(visual.gameObject);
        phoneAnimation.target = painted; phoneAnimation.idle = painted.sprite;
        phoneAnimation.left = Frames(Enumerable.Range(0, 7).Select(i => "phone/final/left/" + new[] { "00-rest", "01-approach", "02-contact", "03-press", "04-release", "05-settle", "06-rest" }[i] + ".png").ToArray(), .08f);
        phoneAnimation.right = Frames(Enumerable.Range(0, 7).Select(i => "phone/final/right/" + new[] { "00-rest", "01-approach", "02-contact", "03-press", "04-release", "05-settle", "06-rest" }[i] + ".png").ToArray(), .08f);
        var screen = visual.transform.Find("Screen"); screen.localPosition = Vector3.zero; screen.localRotation = Quaternion.identity; screen.localScale = Vector3.one;
        var surface = screen.GetComponent<PhoneScreenSurface>();
        surface.size = new Vector2(10.16f, 4.27f);
        surface.thumbExclusion = new Vector2(.10f, .27f);
        surface.center = new Vector2(((309 + 1325) * .5f - 836) / 100, (470.5f - (248 + 675) * .5f) / 100);
        var mask = screen.GetComponentInChildren<SpriteMask>(true);
        mask.transform.localPosition = surface.center;
        mask.transform.localScale = new Vector3(surface.size.x / mask.sprite.bounds.size.x, surface.size.y / mask.sprite.bounds.size.y, 1);
        mask.backSortingOrder = 59; mask.frontSortingOrder = 70;
        foreach (var renderer in screen.GetComponentsInChildren<SpriteRenderer>(true))
            if (renderer.name != "HealthBar") renderer.enabled = false;
        var off = visual.transform.Find("ScreenOff");
        if (off != null)
        {
            var sr = off.GetComponent<SpriteRenderer>();
            sr.transform.localPosition = surface.center; sr.transform.localScale = new Vector3(surface.size.x / sr.sprite.bounds.size.x, surface.size.y / sr.sprite.bounds.size.y, 1);
        }
        if (night == 1) Fight(screen, surface);
        else if (night == 2) Jump(screen, surface);
        else Lane(screen, surface);
        Hud(screen, surface, night);
        Threats();
        Practice();
        foreach (var renderer in room.GetComponentsInChildren<SpriteRenderer>(true)) renderer.sharedMaterial = PaintedMaterial();
        foreach (var renderer in visual.GetComponentsInChildren<SpriteRenderer>(true)) renderer.sharedMaterial = PaintedMaterial();
        var viewport = Camera.main.GetComponent<GameplayViewport>();
        if (viewport != null)
            foreach (var border in new[] { viewport.leftBorder, viewport.rightBorder, viewport.topBorder, viewport.bottomBorder })
                if (border != null) border.texture = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GetAssetPath(Art("assets/supplemental/effects/room-unlit-base.png")));
    }
    private static void Fight(Transform screen, PhoneScreenSurface surface)
    {
        Stage(screen, "GameBg", "assets/complete-edition/fight/far-backdrop.png", surface, 60);
        var floor = Layer(screen, "WalnutStageV2", "assets/complete-edition/fight/walnut-floor.png", surface.center + Vector2.down * surface.size.y * .33f, surface.size.x, 61, true);
        floor.transform.localScale = new Vector3(surface.size.x / floor.sprite.bounds.size.x, surface.size.y * .34f / floor.sprite.bounds.size.y, 1);
        var rabbitIdle = Frames("rabbit-idle"); var pandaIdle = Frames("panda-fight-idle");
        var feedback = Ensure<FightPandaFeedback>(screen.parent.gameObject);
        feedback.rabbit = Actor(screen, "Rabbit", rabbitIdle, surface.center + new Vector2(-surface.size.x * .13f, -surface.size.y * .39f), surface.size.y * .78f);
        feedback.panda = Actor(screen, "Panda", pandaIdle, surface.center + new Vector2(surface.size.x * .12f, -surface.size.y * .39f), surface.size.y * .82f);
        feedback.rabbitIdleSequence = rabbitIdle; feedback.pandaIdleSequence = pandaIdle;
        feedback.rabbitAttackSequence = Frames("rabbit-impact"); feedback.pandaHitSequence = Frames("panda-impact");
        feedback.idle = rabbitIdle.frames[0]; feedback.normal = pandaIdle.frames[0];
        feedback.strike = feedback.rabbitAttackSequence.frames[1]; feedback.hurt = feedback.pandaHitSequence.frames[1];
        feedback.rabbitRecovery = feedback.rabbitAttackSequence.frames[3]; feedback.pandaRecovery = feedback.pandaHitSequence.frames[3];
        var impact = Layer(screen, "Impact", "assets/complete-edition/lane-world/effects/collision-01.png", surface.center + new Vector2(0, .05f), surface.size.y * .22f, 68, true);
        feedback.impact = impact; impact.enabled = false;
        foreach (int side in new[] { -1, 1 })
        {
            var audience = Layer(screen, "AudienceV2" + side, "assets/minigame-polish/fight/stage-personality/audience-" + (side < 0 ? "left" : "right") + ".png",
                surface.center + new Vector2(side * surface.size.x * .43f, -surface.size.y * .40f), surface.size.x * .11f, 63, true);
            audience.color = new Color(1, 1, 1, .65f);
        }
        var curtain = Frames("curtain-sway");
        foreach (int side in new[] { -1, 1 })
        {
            var sr = Actor(screen, "CurtainV2" + side, curtain, surface.center + new Vector2(side * surface.size.x * .46f, surface.size.y * .52f), surface.size.y * 1.18f, 64);
            if (side > 0) sr.flipX = true;
            var motion = Ensure<PaintedWorldMotion>(sr.gameObject); motion.sequence = curtain; motion.target = sr;
        }
        var health = screen.Find("HealthBar").GetComponent<SpriteRenderer>();
        health.sprite = Art("assets/complete-edition/ui/fight-hp-fill.png");
        health.transform.localPosition = surface.center + new Vector2(surface.size.x * .30f, surface.size.y * .38f);
        health.transform.localScale = new Vector3(surface.size.x * .20f / health.sprite.bounds.size.x, surface.size.y * .065f / health.sprite.bounds.size.y, 1);
        health.enabled = true; health.sortingOrder = 69;
    }
    private static void Jump(Transform screen, PhoneScreenSurface surface)
    {
        Stage(screen, "GameBg", "assets/minigame-polish/jump/lantern-grove-contact-plane.png", surface, 60);
        var ground = Layer(screen, "SoilV2", "assets/minigame-polish/jump/ground-strip-01.png", surface.center + Vector2.down * surface.size.y * .43f, surface.size.x, 62, true);
        ground.transform.localScale = new Vector3(surface.size.x / ground.sprite.bounds.size.x, surface.size.y * .15f / ground.sprite.bounds.size.y, 1);
        var scroll = Ensure<PaintedWorldMotion>(ground.gameObject);
        scroll.travel = Vector2.left * surface.size.x; scroll.cycleSeconds = WayOverBedtime.Core.JumpingPandaModel.ObstacleInterval / .79f;
        var soil = Layer(screen, "SoilRepeatV2", "assets/minigame-polish/jump/ground-strip-01.png", ground.transform.localPosition + Vector3.right * surface.size.x, surface.size.x, 62, true);
        soil.transform.localScale = ground.transform.localScale;
        var repeat = Ensure<PaintedWorldMotion>(soil.gameObject); repeat.travel = scroll.travel; repeat.cycleSeconds = scroll.cycleSeconds;
        var host = Object.FindFirstObjectByType<JumpingPandaHost>();
        var run = Frames("panda-side-run");
        Vector3 foot = surface.center + new Vector2(-surface.size.x * .25f, -surface.size.y * .34f);
        var panda = Actor(screen, "JumpPanda", run, foot, surface.size.y * .52f);
        var obstacle = Layer(screen, "JumpObstacle", "assets/minigame-polish/jump/log.png", foot, surface.size.x * .12f, 65, true);
        Set(host, "panda", panda); Set(host, "obstacle", obstacle);
        Set(host, "groundedSprite", run.frames[0]); Set(host, "airborneSprite", Frames("profile-jump-flight").frames[1]);
        Vector(host, "pandaGroundPosition", foot); Vector(host, "pandaAirPosition", foot + Vector3.up * surface.size.y * .33f);
        Vector(host, "obstacleStartPosition", new Vector3(surface.center.x + surface.size.x * .54f, foot.y, 0)); Vector(host, "obstacleEndPosition", foot);
        host.runSequence = run; host.flightSequence = Frames("profile-jump-flight"); host.landingSequence = Frames("landing-transition");
        Set(host, "landingSprite", host.landingSequence.frames[0]);
        // Decorative obstacle variations have the same rule crossing; the log remains the Standard silhouette.
        host.obstacleVariants = new[] { Art("assets/minigame-polish/jump/log.png") };
        Set(host, "groundShadow", Layer(screen, "PandaGroundShadowV2", "assets/supplemental/effects/shadow-character-feet.png", foot, surface.size.x * .12f, 63, true));
    }
    private static void Lane(Transform screen, PhoneScreenSurface surface)
    {
        Stage(screen, "GameBg", "assets/minigame-polish/lane/stage/attic-stage-phone-1016x427.png", surface, 60);
        var host = Object.FindFirstObjectByType<LaneRunnerHost>(); var run = Frames("panda-rear-run");
        float y = surface.center.y - surface.size.y * .40f;
        var panda = Actor(screen, "LanePanda", run, new Vector3(surface.center.x, y, 0), surface.size.y * .53f);
        var obstacle = Layer(screen, "LaneObstacle", "assets/minigame-polish/lane/hazards/log-near-low.png", Vector3.zero, surface.size.x * .16f, 65, true);
        Set(host, "panda", panda); Set(host, "obstacle", obstacle);
        Set(host, "pandaFrameA", run.frames[0]); Set(host, "pandaFrameB", run.frames[4]);
        var data = new SerializedObject(host); var lanes = data.FindProperty("lanePositions"); lanes.arraySize = 3;
        for (int i = 0; i < 3; i++) lanes.GetArrayElementAtIndex(i).vector3Value = new Vector3(surface.center.x + (i - 1) * surface.size.x * .28f, y, 0);
        data.FindProperty("obstacleStartY").floatValue = surface.center.y + surface.size.y * .25f;
        data.FindProperty("obstacleEndY").floatValue = y; data.ApplyModifiedPropertiesWithoutUndo();
        host.runSequence = run;
        host.bankLeft = Frames(Enumerable.Range(1, 4).Select(i => "assets/minigame-polish/living/panda-bank/" + i.ToString("D2") + ".png").ToArray(), .03f);
        host.bankRight = Frames(Enumerable.Range(5, 4).Select(i => "assets/minigame-polish/living/panda-bank/" + i.ToString("D2") + ".png").ToArray(), .03f);
        host.obstacleDepths = new[] { "log", "toy-chest", "wood-blocks", "broken-beam" }
            .SelectMany(f => new[] { "far-high", "middle", "near-low" }.Select(d => Art("assets/minigame-polish/lane/hazards/" + f + "-" + d + ".png"))).ToArray();
        host.perspectiveProjection = true;
        Set(host, "groundShadow", Layer(screen, "PandaGroundShadowV2", "assets/supplemental/effects/shadow-character-feet.png", new Vector3(surface.center.x, y, 0), surface.size.x * .13f, 63, true));
    }
    private static void Hud(Transform screen, PhoneScreenSurface surface, int night)
    {
        var header = screen.Find("PhoneHeader");
        if (header != null)
        {
            header.localPosition = surface.center + new Vector2(0, surface.size.y * .41f);
            header.localScale = Vector3.one * (surface.size.x / 620);
            var paper = header.GetComponentsInChildren<Image>(true).FirstOrDefault();
            if (paper != null)
            {
                paper.sprite = Art("assets/ui/controls/tab-inactive/normal.png"); paper.color = Color.white;
                Box(paper.rectTransform, new Rect(0, 0, 1, 1));
            }
            var hud = Object.FindFirstObjectByType<NightHudPresenter>();
            hud.counter.color = hud.readiness.color = UiTheme.Production.paper;
            foreach (var text in header.GetComponentsInChildren<TMP_Text>(true)) text.fontSize = text.GetComponent<UiText>() != null ? text.GetComponent<UiText>().baseSize : 24;
        }
    }
    private static void Threats()
    {
        var threats = Object.FindFirstObjectByType<ThreatPresentation>();
        threats.mother = Art("assets/complete-edition/threats-results/poses/mother/01-lean.png"); threats.father = Art("assets/complete-edition/threats-results/poses/father/01-inspect.png"); threats.shadow = Art("assets/complete-edition/threats-results/poses/shadow/01-advance.png");
        threats.fatherDeparture = Art("assets/complete-edition/threats-results/poses/father/03-false-exit.png");
        threats.fatherRecheck = Art("assets/complete-edition/threats-results/poses/father/06-full-recheck.png");
        threats.motherActing = PoseSequence("mother"); threats.fatherActing = PoseSequence("father"); threats.shadowActing = PoseSequence("shadow");
        threats.target.sprite = threats.shadow; threats.target.sharedMaterial = PaintedMaterial();
        threats.target.transform.localScale = Vector3.one * (5.4f / threats.shadow.bounds.size.y);
        threats.target.transform.position = Pixel(1080, 730);
        var defeat = Object.FindFirstObjectByType<DefeatPresentation>();
        if (defeat != null)
        {
            foreach (var variant in defeat.variants) ApplyUi(variant);
            var existing = defeat.overlay.transform.Find("PaintedEncounterV2");
            var backdrop = existing != null ? existing.GetComponent<Image>() : UiFactory.Fill(defeat.overlay.transform, "PaintedEncounterV2", Color.white);
            UiFactory.Stretch(backdrop.rectTransform); backdrop.preserveAspect = true;
            var roomLayer = defeat.overlay.transform.Find("TerminalMoonlight");
            backdrop.transform.SetSiblingIndex(roomLayer != null ? roomLayer.GetSiblingIndex() + 1 : 0);
            defeat.sceneArtwork = backdrop;
            defeat.scenePlates = new[] { "jumpscares/mother-pillow-jumpscare", "jumpscares/father-pillow-jumpscare", "jumpscares/shadow-pillow-jumpscare", "results/jump-miss", "results/lane-miss" }
                .Select(p => Art("assets/complete-edition/threats-results/" + p + "-landscape-safe.png")).ToArray();
            backdrop.sprite = defeat.scenePlates[0];
            foreach (var variant in defeat.variants)
                foreach (var image in variant.GetComponentsInChildren<Image>(true)) image.enabled = false;
            var captionRoot = defeat.overlay.transform.Find("ScareCaptionV2");
            var caption = captionRoot != null ? captionRoot.GetComponent<Image>() : UiFactory.Fill(defeat.overlay.transform, "ScareCaptionV2", new Color(.10f, .07f, .15f, .92f));
            Box(caption.rectTransform, new Rect(.59f, .08f, .35f, .17f)); caption.transform.SetAsLastSibling();
            var page = defeat.overlay.GetComponent<UiPageView>();
            if (page != null) Region(page, caption.rectTransform, new Rect(.59f, .08f, .35f, .17f), new Rect(.56f, .04f, .40f, .27f));
            defeat.heading.transform.SetParent(caption.transform, false); UiFactory.Stretch(defeat.heading.rectTransform);
            defeat.heading.margin = new Vector4(16, 6, 16, 6); defeat.heading.alignment = TextAlignmentOptions.Center;
            var metrics = defeat.heading.GetComponent<UiText>();
            if (metrics != null) { metrics.baseSize = 34; metrics.enlargedBaseSize = 22; }
            Compact(defeat.heading);
        }
    }
    private static SpriteSequence PoseSequence(string kind)
    {
        string prefix = "assets/complete-edition/threats-results/poses/" + kind + "/";
        return Frames(catalog.entries.Where(e => e.source.StartsWith(prefix, StringComparison.Ordinal)).Select(e => e.source).OrderBy(p => p).ToArray(), .35f);
    }
    private static void Practice()
    {
        var ui = Object.FindFirstObjectByType<UiRoot>(); var safe = ui.safeArea;
        var old = safe.Find("PracticePresentation");
        if (old != null)
        {
            var previous = old.GetComponent<PracticeController>();
            previous.hint.transform.parent.gameObject.SetActive(false);
            previous.coaching.gameObject.SetActive(false); previous.sheet.Hide();
            StylePractice(previous);
            return;
        }
        var root = UiFactory.Rect(safe, "PracticePresentation"); UiFactory.Stretch(root);
        var controller = root.gameObject.AddComponent<PracticeController>();
        var banner = UiFactory.Fill(root, "PracticeBanner", new Color(.12f, .10f, .18f, .95f));
        Box(banner.rectTransform, new Rect(.19f, .84f, .59f, .14f));
        controller.hint = UiFactory.Text(banner.transform, "Instruction", "PRACTICE", 24);
        UiFactory.Stretch(controller.hint.rectTransform); controller.hint.margin = new Vector4(16, 6, 16, 6);
        controller.hint.GetComponent<UiText>().menuText = false;
        controller.coaching = UiFactory.Button(root, "Coaching", "Coaching: on"); Box((RectTransform)controller.coaching.transform, new Rect(.39f, .015f, .24f, .09f));
        var pageRoot = UiFactory.Fill(root, "PracticeSheet", new Color(.09f, .07f, .14f, .98f)); UiFactory.Stretch(pageRoot.rectTransform);
        var page = pageRoot.gameObject.AddComponent<UiPageView>(); pageRoot.gameObject.AddComponent<UiModal>();
        var scrollRoot = UiFactory.Rect(pageRoot.transform, "ReadingArea"); Box(scrollRoot, new Rect(.10f, .25f, .80f, .67f));
        var scroll = UiFactory.Scroll(scrollRoot, "LessonReading", out var content);
        page.title = UiFactory.Text(content, "Title", "Practice", 40, true); UiFactory.Layout(page.title.gameObject, 100);
        page.description = UiFactory.Text(content, "Lesson", "", 28); UiFactory.Layout(page.description.gameObject, 250);
        page.primary = UiFactory.Button(pageRoot.transform, "Continue", "Continue", true); Box((RectTransform)page.primary.transform, new Rect(.66f, .07f, .25f, .13f));
        page.secondary = UiFactory.Button(pageRoot.transform, "Repeat", "Repeat practice"); Box((RectTransform)page.secondary.transform, new Rect(.365f, .07f, .27f, .13f));
        page.back = UiFactory.Button(pageRoot.transform, "Nights", "Nights"); Box((RectTransform)page.back.transform, new Rect(.09f, .07f, .25f, .13f));
        controller.sheet = page; pageRoot.gameObject.SetActive(false);
        banner.gameObject.SetActive(false); controller.coaching.gameObject.SetActive(false);
        foreach (var button in root.GetComponentsInChildren<Button>(true)) Dress(button);
        StylePractice(controller);
    }
    private static void StylePractice(PracticeController controller)
    {
        Box((RectTransform)controller.hint.transform.parent, new Rect(.28f, .60f, .70f, .20f));
        Box((RectTransform)controller.sheet.primary.transform, new Rect(.66f, .035f, .25f, .19f));
        Box((RectTransform)controller.sheet.secondary.transform, new Rect(.365f, .035f, .27f, .19f));
        Box((RectTransform)controller.sheet.back.transform, new Rect(.09f, .035f, .25f, .19f));
        foreach (var button in controller.GetComponentsInChildren<Button>(true))
        {
            bool primary = button == controller.sheet.primary;
            var image = button.GetComponent<Image>();
            image.sprite = primary ? UiTheme.Production.primaryPaper : UiTheme.Production.secondaryPaper;
            image.color = Color.white;
            var label = button.GetComponentInChildren<TMP_Text>(true); label.color = primary ? UiTheme.Production.ink : UiTheme.Production.paper;
            label.rectTransform.offsetMin = new Vector2(16, 0);
            label.rectTransform.offsetMax = new Vector2(-16, 0);
            Compact(label); Dress(button);
        }
        foreach (var text in new[] { controller.sheet.title, controller.sheet.description })
        {
            var element = text.GetComponent<LayoutElement>();
            if (element != null) element.preferredHeight = -1;
        }
        var rect = (RectTransform)controller.coaching.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1); rect.pivot = new Vector2(0, 1);
        rect.sizeDelta = new Vector2(220, 72); rect.anchoredPosition = new Vector2(24, -160);
        controller.coaching.GetComponent<UiTouchTarget>().fitStandaloneCaption = true;
    }
}
