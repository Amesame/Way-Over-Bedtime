using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Regenerates editable UI prefabs from the artwork collection.</summary>
public static class ArtworkUiBuilder
{
    private const string ArtworkRoot = "Assets/Artwork";
    private static readonly Color Ivory = new Color32(240, 225, 198, 255);
    private static readonly Color Dark = new Color32(34, 28, 23, 255);
    private static readonly Color Muted = new Color32(203, 184, 159, 255);

    [MenuItem("Tools/Way Over Bedtime/Rebuild artwork UI prefabs")]
    public static void Build()
    {
        Directory.CreateDirectory(ArtworkRoot + "/Prefabs/Results");
        BuildResult("Night1Clear", 1, "Night 1 cleared",
            "Panda reached 0 HP. Night 2 is available.", "fight", true);
        BuildResult("Night2Clear", 2, "Night 2 cleared",
            "Passed 100 obstacles. Night 3 is available.", "jump", true);
        BuildResult("Night3Clear", 3, "Night 3 cleared",
            "Passed 50 rows. All nights completed.", "lane", true);
        BuildResult("MotherDefeat", 1, "Caught by Mother",
            "Hide the phone and keep two fingers held through inspection.", "mother", false);
        BuildResult("FatherDefeat", 2, "Caught by Father",
            "Keep the phone hidden and eyes closed through his recheck.", "father", false);
        BuildResult("ShadowDefeat", 3, "Caught by Shadow",
            "Keep eyes open and hold Flashlight after hiding the phone.", "shadow", false);
        BuildResult("JumpObstacleDefeat", 2, "Hit an obstacle",
            "Jumping Panda collided with a rock.", "jump", false);
        BuildResult("LaneObstacleDefeat", 3, "Hit an obstacle",
            "Panda ran into a blocked lane.", "lane", false);
        BuildTutorial();
        BuildPause();
        BuildBadges();
        AssetDatabase.Refresh();
        AssetDatabase.SaveAssets();
        Debug.Log("Artwork UI built: 8 results, Tutorial, Pause and NightStateBadges.");
    }

    private static GameObject CanvasRoot(string name)
    {
        var root = new GameObject(name, typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(1280, 720);
        return root;
    }

    private static RectTransform Rect(Transform parent, string name,
        float x, float y, float width, float height)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }

    private static Image Picture(Transform parent, string name, string file,
        float x, float y, float width, float height, bool preserveAspect = true)
    {
        var image = Rect(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtworkRoot + "/" + file);
        if (image.sprite == null)
            throw new InvalidOperationException("Missing artwork sprite: " + file);
        image.preserveAspect = preserveAspect;
        image.raycastTarget = false;
        return image;
    }

    private static Image Fill(Transform parent, string name, Color color,
        float x, float y, float width, float height)
    {
        var image = Rect(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static Text Label(Transform parent, string name, string value,
        float x, float y, float width, float height, int size, Color? color = null)
    {
        var label = Rect(parent, name, x, y, width, height).gameObject.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = value;
        label.fontSize = size;
        label.color = color ?? Ivory;
        label.raycastTarget = false;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        return label;
    }

    private static void Action(Transform parent, string name, string value,
        float x, float y, bool secondary = false, float width = 230)
    {
        var graphic = Fill(parent, name, secondary ? Dark : Ivory, x, y, width, 56);
        graphic.raycastTarget = true;
        var button = graphic.gameObject.AddComponent<Button>();
        button.targetGraphic = graphic;
        var colors = button.colors;
        colors.highlightedColor = new Color(1, 0.94f, 0.82f);
        colors.pressedColor = new Color(0.8f, 0.7f, 0.55f);
        button.colors = colors;
        var label = Label(graphic.transform, "Label", value, 6, 0, width - 12, 56,
            24, secondary ? Ivory : Dark);
        label.alignment = TextAnchor.MiddleCenter;
    }

    private static void Background(Transform parent, bool victory)
    {
        Picture(parent, "Bedroom", "Bedroom/" +
            (victory ? "bedroom-dawn-v01.png" : "bedroom-base-v02.png"),
            0, 0, 1280, 720, false);
        Fill(parent, "Shade", new Color(0.04f, 0.03f, 0.03f, 0.62f), 0, 0, 1280, 720);
    }

    private static void BuildResult(string name, int night, string title,
        string description, string illustration, bool victory)
    {
        var root = CanvasRoot(name);
        Background(root.transform, victory);
        Label(root.transform, "Night", "NIGHT " + night + (victory ? " / COMPLETE" : " / DEFEAT"),
            90, 120, 580, 40, 23, Muted);
        Label(root.transform, "Title", title, 88, 170, 620, 145, 58).fontStyle = FontStyle.Bold;
        Label(root.transform, "Description", description, 90, 330, 575, 120, 28);
        string primary = victory ? night == 3 ? "Night select" : "Next night" : "Retry";
        Action(root.transform, "PrimaryAction", primary, 90, 490);
        Action(root.transform, "SecondaryAction", victory ? "Replay" : "Night select",
            338, 490, true);
        if (illustration == "mother" || illustration == "father" || illustration == "shadow")
        {
            Picture(root.transform, "Enemy", "Encounters/" + illustration + "-jumpscare-v01.png",
                755, 150, 440, 440);
        }
        else
        {
            BuildInset(root.transform, illustration, victory);
        }
        Save(root, ArtworkRoot + "/Prefabs/Results/" + name + ".prefab");
    }

    private static void BuildInset(Transform parent, string game, bool victory)
    {
        var panel = Rect(parent, "GameIllustration", 760, 235, 450, 198);
        panel.gameObject.AddComponent<RectMask2D>();
        string backdrop = game == "fight" ? "fight-arena-v01" :
            game == "jump" ? "jump-track-v01" : "lane-track-v01";
        Picture(panel, "Track", "Minigames/" + backdrop + ".png", 0, 0, 450, 198, false);
        if (game == "fight")
        {
            Picture(panel, "Rabbit", "Minigames/rabbit-idle-v01.png", 88, 45, 110, 125);
            Picture(panel, "Panda", "Minigames/panda-defeated-v01.png", 245, 74, 110, 100);
        }
        else if (game == "jump")
        {
            Picture(panel, "Rock", "Minigames/jump-obstacle-v01.png", 155, 123, 95, 55);
            Picture(panel, "Panda", "Minigames/panda-" + (victory ? "airborne" : "grounded") +
                "-v01.png", victory ? 160 : 120, victory ? 42 : 81, 100, 110);
        }
        else
        {
            Picture(panel, "LaneDividers", "Minigames/lane-guides-v01.png", 0, 0, 450, 198, false);
            Picture(panel, "Stump", "Minigames/lane-obstacle-v01.png",
                victory ? 275 : 183, 95, 75, 60);
            Picture(panel, "Panda", "Minigames/panda-lane-run-v01.png", 180, 102, 90, 88);
        }
        string score = !victory ? "Obstacle" : game == "fight" ? "0 HP" :
            game == "jump" ? "100 / 100" : "50 / 50";
        Fill(panel, "ScorePanel", Ivory, 15, 12, 135, 30);
        Label(panel, "Score", score, 22, 14, 120, 28, 19, Dark);
    }

    private static void BuildTutorial()
    {
        var root = CanvasRoot("Tutorial");
        Background(root.transform, false);
        Label(root.transform, "Title", "How to play", 75, 70, 900, 90, 54).fontStyle = FontStyle.Bold;
        (string file, string label)[] gestures =
        {
            ("swipe-up", "Reveal phone"),
            ("tap", "Tap to play"),
            ("swipe-down", "Hide phone"),
            ("hold-two", "Hold two fingers"),
            ("hold-flashlight", "Hold Flashlight")
        };
        for (int index = 0; index < gestures.Length; index++)
        {
            float x = 70 + index * 232;
            Picture(root.transform, gestures[index].file,
                "Tutorial/" + gestures[index].file + "-v01.png", x, 190, 215, 165);
            var caption = Label(root.transform, "Caption" + index, gestures[index].label,
                x, 375, 215, 65, 24);
            caption.alignment = TextAnchor.UpperCenter;
        }
        Label(root.transform, "EnemyResponses",
            "Mother / Father: hide the phone and hold two fingers through the whole inspection.\n" +
            "Shadow: hide the phone, keep eyes open and hold Flashlight.",
            90, 480, 1070, 100, 26);
        Label(root.transform, "SoundRequirement",
            "Sound on. Listen to the music. Silent play has no equivalent threat cue.",
            90, 607, 900, 60, 23, Muted);
        Action(root.transform, "Continue", "Continue", 980, 610);
        Save(root, ArtworkRoot + "/Prefabs/Tutorial.prefab");
    }

    private static void BuildPause()
    {
        var root = CanvasRoot("Pause");
        Background(root.transform, false);
        Label(root.transform, "Title", "Paused", 90, 150, 720, 100, 64).fontStyle = FontStyle.Bold;
        Action(root.transform, "Resume", "Resume", 90, 300);
        Action(root.transform, "Retry", "Retry", 90, 375, true);
        Action(root.transform, "NightSelect", "Night select", 90, 450, true);
        Picture(root.transform, "PauseIcon", "UI/pause-v01.png", 850, 235, 150, 150);
        Save(root, ArtworkRoot + "/Prefabs/Pause.prefab");
    }

    private static void BuildBadges()
    {
        var root = CanvasRoot("NightStateBadges");
        (string icon, string text)[] states =
        {
            ("check", "Completed"), ("play", "Available"), ("lock", "Locked")
        };
        for (int index = 0; index < states.Length; index++)
        {
            float x = 90 + index * 300;
            Fill(root.transform, states[index].text, Dark, x, 150, 270, 65);
            Picture(root.transform, "Icon" + index, "UI/" + states[index].icon + "-v01.png",
                x + 15, 167, 28, 28);
            Label(root.transform, "Label" + index, states[index].text, x + 60, 168, 200, 40, 26);
        }
        Save(root, ArtworkRoot + "/Prefabs/NightStateBadges.prefab");
    }

    private static void Save(GameObject root, string path)
    {
        PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
    }

    public static void BuildAndVerify()
    {
        Build();
        VerifyArtwork.Run();
    }
}
