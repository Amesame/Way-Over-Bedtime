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
        // A control rebuilt by an earlier pass left its icon directly on the safe area; the stray
        // glyph renders at screen size over the room.
        var ui = Object.FindFirstObjectByType<UiRoot>(FindObjectsInactive.Include);
        var safe = ui != null ? ui.transform.Find("SafeArea") : null;
        if (safe != null)
            foreach (var orphan in safe.Cast<Transform>().ToArray())
                if (orphan.name == "CornerIcon" || orphan.name == "FlashlightIcon" || orphan.name == "Label")
                    Object.DestroyImmediate(orphan.gameObject);
        var room = GameObject.Find("Night1Room").transform;
        // One registration for every painted room layer, including the door and whoever stands behind it.
        var roomBase = Layer(room, "RoomBase", "assets/supplemental/effects/room-unlit-base.png", Vector3.zero, Width, -100);
        foreach (string old in new[] { "Curtain", "BedsideProps" })
        { var child = room.Find(old); if (child != null) child.gameObject.SetActive(false); }
        Layer(room, "MoonlightV2", "assets/supplemental/effects/moonlight-shaft.png", Vector3.zero, Width, -96);
        Layer(room, "FloorLightV2", "assets/supplemental/effects/moonlight-floor-panes.png", Vector3.zero, Width, -95);
        // The quilt's painted content is inset inside its canvas; scale by the content, not the frame,
        // and drop it until the fabric meets the bottom edge instead of floating above it.
        var quilt = Layer(room, "Blanket", "assets/complete-edition/room/quilt-00.png", Vector3.zero, 19.56f, 50);
        quilt.transform.localPosition = new Vector3(0f, .254f, 0f);
        var beam = Layer(room, "FlashlightBeamV2", "assets/supplemental/effects/flashlight-beam.png", Vector3.zero, Width, 20);
        var bedroom = Ensure<BedroomLayers>(room.gameObject); bedroom.flashlightBeam = beam;
        beam.enabled = false;
        // The doorway, its casing and its perspective are already painted into the room. The door
        // is pre-warped onto that aperture on a full-room canvas, so it lines up pixel for pixel
        // and carries the same perspective in the closed, ajar and open states.
        var door = room.Find("Door").GetComponent<SpriteRenderer>();
        var closed = DoorOverlay("RoomDoorClosed");
        door.sprite = closed;
        door.color = Color.white;
        door.maskInteraction = SpriteMaskInteraction.None;
        door.transform.localPosition = Vector3.zero;
        door.transform.localScale = roomBase.transform.localScale;
        var maskHost = room.Find("DoorMask");
        if (maskHost != null) UnityEngine.Object.DestroyImmediate(maskHost.gameObject);
        var parent = Object.FindFirstObjectByType<ParentVisualScript>();
        Adopt(room, parent.transform, Pixel(1340, 725));
        Set(parent, "doorClosedSprite", closed);
        Set(parent, "doorAjarSprite", DoorOverlay("RoomDoorAjar"));
        Set(parent, "doorOpenSprite", DoorOverlay("RoomDoorOpen"));
        parent.GetComponent<SpriteRenderer>().sprite = Art("assets/complete-edition/threats-results/poses/mother/01-lean.png");
        parent.transform.localScale = Vector3.one * (5.2f / parent.GetComponent<SpriteRenderer>().sprite.bounds.size.y);
        if (parent.GetComponent<Animator>() != null) parent.GetComponent<Animator>().enabled = false;

        var visual = Object.FindFirstObjectByType<PlayerVisualScript>();
        var painted = visual.GetComponent<SpriteRenderer>();
        painted.sprite = Art("assets/complete-edition/room/phone-idle-clean.png"); painted.color = Color.white;
        painted.sortingOrder = 71;
        // The phone and its hand are one full-canvas painting: scale the canvas, never the wrist.
        var presentation = PhonePresentation(visual);
        visual.transform.localScale = Vector3.one;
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
        surface.cornerRadius = .12f;
        surface.center = new Vector2(((309 + 1325) * .5f - 836) / 100, (470.5f - (248 + 675) * .5f) / 100);
        var glass = UiRedesignBuilder.BuildPhoneMask();
        var mask = screen.GetComponentInChildren<SpriteMask>(true);
        mask.sprite = glass;
        mask.transform.localPosition = surface.center;
        mask.transform.localScale = new Vector3(surface.size.x / mask.sprite.bounds.size.x, surface.size.y / mask.sprite.bounds.size.y, 1);
        mask.backSortingOrder = 59; mask.frontSortingOrder = 70;
        foreach (var renderer in screen.GetComponentsInChildren<SpriteRenderer>(true))
            if (renderer.name != "HealthBar") renderer.enabled = false;
        var off = visual.transform.Find("ScreenOff");
        if (off != null)
        {
            var sr = off.GetComponent<SpriteRenderer>();
            // The bezel and the hit test share one rounded outline; the glass never looks square-cut.
            sr.sprite = glass; sr.color = Color.black;
            sr.transform.localPosition = surface.center;
            sr.transform.localScale = new Vector3(surface.size.x / sr.sprite.bounds.size.x, surface.size.y / sr.sprite.bounds.size.y, 1);
            sr.sortingOrder = 60;
        }
        HandLight(visual.transform);
        if (night == 1) Fight(screen, surface);
        else if (night == 2) Jump(screen, surface);
        else Lane(screen, surface);
        Hud(screen, surface, night);
        Threats(room);
        foreach (var renderer in room.GetComponentsInChildren<SpriteRenderer>(true)) renderer.sharedMaterial = PaintedMaterial();
        foreach (var renderer in visual.GetComponentsInChildren<SpriteRenderer>(true)) renderer.sharedMaterial = PaintedMaterial();
        var viewport = Camera.main.GetComponent<GameplayViewport>();
        if (viewport != null)
        {
            viewport.roomRoot = room;
            viewport.phonePresentationRoot = presentation;
            viewport.MeasureReference();
        }
    }
    /// <summary>Room members keep their painted offsets; only the shared room transform scales them.</summary>
    private static void Adopt(Transform room, Transform member, Vector3 localPosition)
    {
        if (member.parent != room) member.SetParent(room, false);
        member.localPosition = localPosition;
        member.localRotation = Quaternion.identity;
    }
    /// <summary>The phone presentation root sits outside the reveal animation; only its children move.</summary>
    private static Transform PhonePresentation(PlayerVisualScript visual)
    {
        // Re-authoring must not nest a root inside itself: a previous pass already moved the
        // visual under the root, so parent is the root and Find("PhonePresentationRoot") misses it.
        Transform top = null;
        for (var t = visual.transform; t != null; t = t.parent)
            if (t.name == "PhonePresentationRoot" && (t.parent == null || t.parent.name != "PhonePresentationRoot"))
                top = t;
        var parent = top != null ? top.parent : visual.transform.parent;
        if (top == null)
        {
            var existing = parent.Find("PhonePresentationRoot");
            top = existing != null ? existing : new GameObject("PhonePresentationRoot").transform;
        }
        if (top.parent != parent) top.SetParent(parent, false);
        if (visual.transform.parent != top) visual.transform.SetParent(top, false);
        // Lift surviving content out of stale inner roots, then drop them.
        for (int i = top.childCount - 1; i >= 0; i--)
        {
            var child = top.GetChild(i);
            if (child == visual.transform || child.name != "PhonePresentationRoot") continue;
            foreach (var nested in child.GetComponentsInChildren<Transform>(true))
                if (nested != child && nested.name != "PhonePresentationRoot")
                    nested.SetParent(top, true);
            UnityEngine.Object.DestroyImmediate(child.gameObject);
        }
        top.localPosition = Vector3.zero; top.localRotation = Quaternion.identity; top.localScale = Vector3.one;
        visual.transform.localPosition = visual.hiddenPosition;
        return top;
    }
    /// <summary>The glow rides the phone so it lights the hand instead of rimming a rectangle behind it.</summary>
    private static void HandLight(Transform phone)
    {
        var stale = GameObject.Find("Night1Room")?.transform.Find("PhoneLight");
        if (stale != null) Object.DestroyImmediate(stale.gameObject);
        var renderer = Layer(phone, "PhoneLight", "derived/phone/hand-light.png", Vector3.zero, 1672f / 100f, 72);
        renderer.transform.localScale = Vector3.one;
        Ensure<PhoneLightBinding>(renderer.gameObject);
        renderer.color = new Color(1, 1, 1, 0); renderer.enabled = false;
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
        // Pause and Flashlight sit in the safe corners and never grow past their authored size.
        var binder = Object.FindFirstObjectByType<GameUiBinder>(FindObjectsInactive.Include);
        if (binder != null && binder.pauseAction != null) Corner(binder.pauseAction, false, "assets/ui/icons/256/pause.png");
        var presenter = Object.FindFirstObjectByType<NightHudPresenter>(FindObjectsInactive.Include);
        var flashlightButton = Object.FindFirstObjectByType<FlashlightButton>(FindObjectsInactive.Include);
        if (flashlightButton == null && night == 3)
        {
            flashlightButton = RepairFlashlight(binder);
            if (presenter != null && flashlightButton != null)
                presenter.flashlightLabel = flashlightButton.GetComponentInChildren<TMP_Text>(true);
        }
        if (flashlightButton != null) Corner(flashlightButton.GetComponent<Button>(), true, "assets/ui/icons/256/flashlight.png");
        if (presenter != null && presenter.flashlightLabel != null) presenter.flashlightLabel.text = "";
    }
    /// <summary>
    /// A stripped control takes its children with it. Rebuild the corner and clear the plate and caption
    /// it had lifted onto the safe area, which would otherwise cover the room.
    /// </summary>
    private static FlashlightButton RepairFlashlight(GameUiBinder binder)
    {
        var safe = binder != null ? binder.transform.parent as RectTransform : null;
        if (safe == null)
        {
            var ui = Object.FindFirstObjectByType<UiRoot>(FindObjectsInactive.Include);
            safe = ui != null ? ui.transform.Find("SafeArea") as RectTransform : null;
        }
        if (safe == null) return null;
        foreach (var orphan in safe.Cast<Transform>()
            .Where(child => child.name == "ActionSlip" || child.name == "Label").ToArray())
            Object.DestroyImmediate(orphan.gameObject);
        var host = new GameObject("FlashlightHud", typeof(RectTransform), typeof(Image), typeof(Button), typeof(UiTouchTarget));
        host.transform.SetParent(safe, false);
        var plate = host.GetComponent<Image>();
        plate.sprite = TrimmedSlice("assets/ui/controls/secondary/normal.png"); plate.type = Image.Type.Sliced;
        plate.pixelsPerUnitMultiplier = 1; plate.color = Color.white;
        var button = host.AddComponent<FlashlightButton>();
        UiFactory.Text(host.transform, "Label", "", 20);
        UiFactory.Fill(host.transform, "CornerIcon", Color.white);
        var shadow = Object.FindFirstObjectByType<ShadowFlashlightHud>(FindObjectsInactive.Include);
        if (shadow != null)
        {
            var data = new SerializedObject(shadow);
            data.FindProperty("flashlightButton").objectReferenceValue = host;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        return button;
    }

    /// <summary>One 64x48 dp corner target with a 12 dp inset; a symbol carries the meaning, not a sentence.</summary>
    private static void Corner(Button button, bool right, string iconPath)
    {
        var rect = (RectTransform)button.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(right ? 1 : 0, 1);
        rect.pivot = new Vector2(right ? 1 : 0, 1);
        rect.anchoredPosition = new Vector2(right ? -12 : 12, -12);
        rect.sizeDelta = new Vector2(64, 48);
        // The canvas unit is only a dp at the reference density; the runtime keeps the physical size.
        var target = Ensure<UiDpTarget>(button.gameObject);
        target.size = new Vector2(64, 48); target.inset = new Vector2(12, 12); target.right = right; target.top = true;
        button.GetComponent<UiTouchTarget>().fitStandaloneCaption = false;
        var label = button.GetComponentInChildren<TMP_Text>(true);
        var symbol = button.transform.Find("CornerIcon") as RectTransform;
        if (symbol == null)
        {
            var created = UiFactory.Fill(button.transform, "CornerIcon", Color.white);
            symbol = created.rectTransform;
        }
        var symbolImage = symbol.GetComponent<Image>();
        symbolImage.sprite = Art(iconPath); symbolImage.preserveAspect = true; symbolImage.raycastTarget = false;
        symbolImage.color = UiTheme.Production.paper;
        var oldFlashlight = button.transform.Find("FlashlightIcon");
        if (oldFlashlight != null) oldFlashlight.gameObject.SetActive(false);
        // A rebuilt corner has no plate of its own; a bare Image would read as a white chip.
        if (right)
        {
            var plate = button.GetComponent<Image>();
            if (plate != null && plate.sprite == null)
            {
                plate.sprite = TrimmedSlice("assets/ui/controls/secondary/normal.png");
                plate.type = Image.Type.Sliced; plate.pixelsPerUnitMultiplier = 1; plate.color = Color.white;
            }
        }
        if (label == null) { Box(symbol, new Rect(.28f, .18f, .44f, .64f)); return; }
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.enableAutoSizing = false;
        if (label.TryGetComponent<UiText>(out var metrics)) { metrics.baseSize = 20; metrics.enlargedBaseSize = 0; }
        if (!right)
        {
            // Pause is a symbol only; its caption would be a second label for the same state.
            label.gameObject.SetActive(false);
            Box(symbol, new Rect(.24f, .16f, .52f, .68f));
            return;
        }
        // Flashlight reads as a centred symbol when idle; the caption only appears for live state.
        label.alignment = TextAlignmentOptions.Center;
        label.rectTransform.anchorMin = new Vector2(.42f, .08f);
        label.rectTransform.anchorMax = new Vector2(1f, .92f);
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
        var corner = Ensure<UiCornerGlyph>(button.gameObject);
        corner.glyph = symbol; corner.caption = label; corner.idleSize = 32; corner.activeSize = 22;
    }
    private static void Threats(Transform room)
    {
        var threats = Object.FindFirstObjectByType<ThreatPresentation>();
        threats.mother = Art("assets/complete-edition/threats-results/poses/mother/01-lean.png"); threats.father = Art("assets/complete-edition/threats-results/poses/father/01-inspect.png"); threats.shadow = Art("assets/complete-edition/threats-results/poses/shadow/01-advance.png");
        threats.fatherDeparture = Art("assets/complete-edition/threats-results/poses/father/03-false-exit.png");
        threats.fatherRecheck = Art("assets/complete-edition/threats-results/poses/father/06-full-recheck.png");
        threats.motherActing = PoseSequence("mother"); threats.fatherActing = PoseSequence("father"); threats.shadowActing = PoseSequence("shadow");
        threats.target.sprite = threats.shadow; threats.target.sharedMaterial = PaintedMaterial();
        threats.target.transform.localScale = Vector3.one * (5.4f / threats.shadow.bounds.size.y);
        // Shadow stands inside the room so the shared cover keeps it beside the door.
        Adopt(room, threats.target.transform, Pixel(1080, 730));
        var defeat = Object.FindFirstObjectByType<DefeatPresentation>();
        if (defeat != null)
        {
            foreach (var variant in defeat.variants) ApplyUi(variant);
            var existing = defeat.overlay.transform.Find("PaintedEncounterV2");
            var backdrop = existing != null ? existing.GetComponent<Image>() : UiFactory.Fill(defeat.overlay.transform, "PaintedEncounterV2", Color.white);
            UiFactory.Stretch(backdrop.rectTransform);
            // One scene plate covers the frame; the old room layers behind it would double the drawing.
            backdrop.type = Image.Type.Simple; backdrop.preserveAspect = false;
            var roomLayer = defeat.overlay.transform.Find("TerminalMoonlight");
            if (roomLayer != null) roomLayer.gameObject.SetActive(false);
            var dawn = defeat.overlay.transform.Find("DawnRoom");
            if (dawn != null) dawn.gameObject.SetActive(false);
            var scenePlate = backdrop.GetComponent<UiRoomBackdrop>() ?? backdrop.gameObject.AddComponent<UiRoomBackdrop>();
            scenePlate.focalPoint = new Vector2(.5f, .62f);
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

}
