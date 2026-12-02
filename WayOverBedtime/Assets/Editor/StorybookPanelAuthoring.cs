using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Final, repeatable surface pass; never rebuilds the legacy UI or imports artwork.</summary>
public static class StorybookPanelAuthoring
{
    private const string StylePath = "Assets/UI/Resources/UI/StorybookPanelStyle.asset";
    private const string CurrentViews = "Assets/UI/Resources/UI/";
    private static StorybookPanelStyle sharedStyle;
    private static readonly HashSet<string> LegacyPanelGuids = new HashSet<string>(StringComparer.Ordinal)
    {
        "0f5681258d9f961fab6b3cbef3a53961", // VisualPolishV2 panel/normal
        "89b3742513e9e5913ab01f5e420d0c09", // TornFolio
        "77cb7f7e6caa1cc12a57bf3834ca8b16", // CharcoalFolio
        "cd02e59c298bf3d62aadcbdb4398a415"   // original PanelSlice
    };
    // These are surface owners, not illustration plates, gesture windows or room paintings.
    // Names also catch newly authored Frame() Images after UiTheme.panelSlice has been retired.
    private static readonly HashSet<string> SurfaceNames = new HashSet<string>(StringComparer.Ordinal)
    {
        "ModalPaper", "SettingsFolio", "GestureFolio", "NotebookFolio", "LeaderboardLedger",
        "BriefingFrame", "BriefingFolio", "RunNote", "NoteStock", "ChapterStock",
        "IllustrationFrame", "LessonFrame", "PlayPlate"
    };

    private static StorybookPanelStyle SharedStyle()
    {
        if (sharedStyle != null) return sharedStyle;
        sharedStyle = AssetDatabase.LoadAssetAtPath<StorybookPanelStyle>(StylePath);
        if (sharedStyle != null) return sharedStyle;
        Directory.CreateDirectory(Path.GetDirectoryName(StylePath));
        sharedStyle = ScriptableObject.CreateInstance<StorybookPanelStyle>();
        AssetDatabase.CreateAsset(sharedStyle, StylePath);
        return sharedStyle;
    }

    private static void RefreshSharedPalette()
    {
        var existing = SharedStyle();
        var approved = ScriptableObject.CreateInstance<StorybookPanelStyle>();
        approved.name = existing.name;
        try
        {
            // Updating source defaults alone does not migrate an already-authored shared asset.
            if (JsonUtility.ToJson(existing) == JsonUtility.ToJson(approved)) return;
            EditorUtility.CopySerialized(approved, existing);
            EditorUtility.SetDirty(existing);
        }
        finally { UnityEngine.Object.DestroyImmediate(approved); }
    }

    private static bool IsLegacy(Sprite sprite)
        => sprite != null && LegacyPanelGuids.Contains(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(sprite)));

    /// <summary>Use at the end of current authoring, after composition and control readability.</summary>
    public static int Apply(GameObject root)
    {
        int changed = 0;
        foreach (var image in root.GetComponentsInChildren<Image>(true))
        {
            // Rounded paintings keep their masks and layout containers without a second border.
            // Page-wide decorative strokes can intersect content as the page reflows.
            if (image.name == "LessonFrame" || image.name == "IllustrationFrame" ||
                image.name == "BriefingFrame" || image.name == "HandRuledHeader" || image.name == "PencilRule")
            {
                if (image.enabled)
                {
                    image.enabled = false;
                    if (PrefabUtility.IsPartOfPrefabInstance(image)) PrefabUtility.RecordPrefabInstancePropertyModifications(image);
                    EditorUtility.SetDirty(image);
                    changed++;
                }
                continue;
            }
            if (image.name == "SettingsBlanket" || image.name == "ForegroundBlanket")
            {
                if (RestoreRoomArtwork(image)) changed++;
                continue;
            }
            // These Images are stencil/clip geometry, not panel artwork.
            if (image.name == "LessonWindow" || image.name == "ArtViewport") continue;
            if (image.GetComponent<StorybookPanel>() == null && !SurfaceNames.Contains(image.name)
                && !IsLegacy(image.sprite) && !IsLegacy(image.overrideSprite)) continue;
            bool updated = Attach(image);
            updated |= FitPageSurface(image);
            if (updated) changed++;
        }
        return changed;
    }

    /// <summary>Explicit surface entry for new authoring that does not use one of the named owners.</summary>
    public static bool Attach(Image image)
    {
        bool changed = false;
        var panel = image.GetComponent<StorybookPanel>();
        if (panel == null) { panel = image.gameObject.AddComponent<StorybookPanel>(); changed = true; }
        var style = SharedStyle();
        if (panel.style != style) { panel.style = style; changed = true; }
        if (!panel.enabled) { panel.enabled = true; changed = true; }
        if (image.sprite != null || image.overrideSprite != null)
        { image.overrideSprite = null; image.sprite = null; changed = true; }
        if (image.type != Image.Type.Simple) { image.type = Image.Type.Simple; changed = true; }
        if (image.preserveAspect) { image.preserveAspect = false; changed = true; }
        if (image.useSpriteMesh) { image.useSpriteMesh = false; changed = true; }
        if (image.color != Color.white) { image.color = Color.white; changed = true; }
        // A painted plate's aspect must no longer fight the responsive page's rectangle.
        var fitter = image.GetComponent<AspectRatioFitter>();
        if (fitter != null && fitter.enabled && image.name != "LessonFrame")
        {
            fitter.enabled = false;
            EditorUtility.SetDirty(fitter);
            if (PrefabUtility.IsPartOfPrefabInstance(fitter)) PrefabUtility.RecordPrefabInstancePropertyModifications(fitter);
            changed = true;
        }
        // Depth is part of the procedural contour; do not retain a second raster-era drop shadow.
        foreach (var shadow in image.GetComponents<Shadow>())
            if (shadow.enabled)
            {
                shadow.enabled = false;
                EditorUtility.SetDirty(shadow);
                if (PrefabUtility.IsPartOfPrefabInstance(shadow)) PrefabUtility.RecordPrefabInstancePropertyModifications(shadow);
                changed = true;
            }
        if (!changed) return false;
        image.SetVerticesDirty();
        EditorUtility.SetDirty(image);
        EditorUtility.SetDirty(panel);
        if (PrefabUtility.IsPartOfPrefabInstance(image)) PrefabUtility.RecordPrefabInstancePropertyModifications(image);
        if (PrefabUtility.IsPartOfPrefabInstance(panel)) PrefabUtility.RecordPrefabInstancePropertyModifications(panel);
        return true;
    }

    private static bool RestoreRoomArtwork(Image image)
    {
        var panel = image.GetComponent<StorybookPanel>();
        if (panel == null) return false;
        const string path = "Assets/Artwork/VisualPolishV2/assets/complete-edition/room/quilt-00.png";
        var quilt = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (quilt == null) throw new InvalidOperationException("Missing locked room artwork: " + path);
        UnityEngine.Object.DestroyImmediate(panel);
        image.overrideSprite = null;
        image.sprite = quilt;
        image.color = Color.white;
        image.type = Image.Type.Simple;
        image.SetVerticesDirty();
        EditorUtility.SetDirty(image);
        if (PrefabUtility.IsPartOfPrefabInstance(image)) PrefabUtility.RecordPrefabInstancePropertyModifications(image);
        return true;
    }

    private static bool FitPageSurface(Image image)
    {
        if (image.name != "GestureFolio" && image.name != "NotebookFolio" && image.name != "SettingsFolio") return false;
        var page = image.GetComponentInParent<UiPageView>(true);
        if (page == null) return false;
        var frame = page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(rect => rect.name == "ScreenFrame");
        if (frame == null) return false;
        var rect = image.rectTransform;
        bool changed = false;
        if (rect.parent != page.transform) { rect.SetParent(page.transform, false); changed = true; }
        var minimum = new Vector2(.03f, .035f);
        var maximum = new Vector2(.97f, .965f);
        if (rect.anchorMin != minimum || rect.anchorMax != maximum || rect.offsetMin != Vector2.zero || rect.offsetMax != Vector2.zero)
        {
            rect.anchorMin = minimum; rect.anchorMax = maximum;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            changed = true;
        }
        if (frame.parent == rect.parent)
        {
            int beforeFrame = frame.GetSiblingIndex() - (rect.GetSiblingIndex() < frame.GetSiblingIndex() ? 1 : 0);
            if (rect.GetSiblingIndex() != beforeFrame) { rect.SetSiblingIndex(beforeFrame); changed = true; }
        }
        var adaptive = page.GetComponent<UiAdaptivePage>();
        if (adaptive != null)
        {
            adaptive.Normalize();
            // One geometry owner: these fixed page-relative surfaces cannot retain old folio rules.
            bool stale = adaptive.regions.Any(region => region.rect == rect)
                || adaptive.shortLandscape.Any(region => region.rect == rect)
                || adaptive.normalOnly.Contains(image.gameObject) || adaptive.largeOnly.Contains(image.gameObject);
            if (stale)
            {
                adaptive.regions = adaptive.regions.Where(region => region.rect != rect).ToArray();
                adaptive.shortLandscape = adaptive.shortLandscape.Where(region => region.rect != rect).ToArray();
                adaptive.normalOnly = adaptive.normalOnly.Where(item => item != image.gameObject).ToArray();
                adaptive.largeOnly = adaptive.largeOnly.Where(item => item != image.gameObject).ToArray();
                EditorUtility.SetDirty(adaptive);
                if (PrefabUtility.IsPartOfPrefabInstance(adaptive)) PrefabUtility.RecordPrefabInstancePropertyModifications(adaptive);
                changed = true;
            }
        }
        if (changed)
        {
            EditorUtility.SetDirty(rect);
            if (PrefabUtility.IsPartOfPrefabInstance(rect)) PrefabUtility.RecordPrefabInstancePropertyModifications(rect);
        }
        return changed;
    }

    /// <summary>
    /// Migrates every prefab and scene under Assets, including reusable artwork prefabs and
    /// nested instances. Current views/build scenes also receive the final composition pass.
    /// Open dirty scenes are refused rather than saving a collaborator's uncommitted editing.
    /// </summary>
    [MenuItem("Tools/Way Over Bedtime/Apply Storybook Panels")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Exit Play Mode before authoring panels.");
        for (int i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty)
                throw new InvalidOperationException("Save the open scene before migrating panels: " + SceneManager.GetSceneAt(i).path);
        RefreshSharedPalette();
        int prefabCount = 0, sceneCount = 0, surfaceCount = 0;
        var prefabPaths = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" })
            .Select(AssetDatabase.GUIDToAssetPath).Where(path => path.EndsWith(".prefab", StringComparison.Ordinal)).ToArray();
        var ordered = new List<string>(prefabPaths.Length);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var available = new HashSet<string>(prefabPaths, StringComparer.Ordinal);
        foreach (string path in prefabPaths) VisitPrefab(path, available, visited, ordered);
        foreach (string path in ordered)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                bool compose = path.StartsWith(CurrentViews, StringComparison.Ordinal);
                if (compose) VisualPolishV2Builder.RefreshPanelDesign(root);
                int changed = Apply(root);
                if (!compose && changed == 0) continue;
                if (PrefabUtility.SaveAsPrefabAsset(root, path) == null)
                    throw new IOException("Could not save migrated prefab: " + path);
                prefabCount++;
                surfaceCount += root.GetComponentsInChildren<StorybookPanel>(true).Length;
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        var buildScenes = new HashSet<string>(EditorBuildSettings.scenes.Select(scene => scene.path), StringComparer.Ordinal);
        var active = SceneManager.GetActiveScene();
        try
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var scene = SceneManager.GetSceneByPath(path);
                bool wasOpen = scene.IsValid() && scene.isLoaded;
                if (!wasOpen) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                try
                {
                    bool compose = buildScenes.Contains(path);
                    int changed = 0, panels = 0;
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        if (compose) VisualPolishV2Builder.RefreshPanelDesign(root);
                        changed += Apply(root);
                        panels += root.GetComponentsInChildren<StorybookPanel>(true).Length;
                    }
                    if (!compose && changed == 0) continue;
                    EditorSceneManager.MarkSceneDirty(scene);
                    if (!EditorSceneManager.SaveScene(scene, path))
                        throw new IOException("Could not save migrated scene: " + path);
                    sceneCount++;
                    surfaceCount += panels;
                }
                finally { if (!wasOpen) EditorSceneManager.CloseScene(scene, true); }
            }
        }
        finally { if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active); }

        // These are retired sprite references, not a new substitute raster. Panels share StylePath.
        foreach (string guid in AssetDatabase.FindAssets("t:UiTheme", new[] { "Assets" }))
        {
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>(AssetDatabase.GUIDToAssetPath(guid));
            if (theme.panelSlice == null) continue;
            theme.panelSlice = null;
            EditorUtility.SetDirty(theme);
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"Storybook panels: {prefabCount} prefab assets, {sceneCount} scenes saved; {surfaceCount} panel instances share {StylePath}. Artwork, controls and navigation are preserved.");
    }

    private static void VisitPrefab(string path, HashSet<string> available, HashSet<string> visited, List<string> ordered)
    {
        if (!visited.Add(path)) return;
        foreach (string dependency in AssetDatabase.GetDependencies(path, false))
            if (dependency != path && available.Contains(dependency)) VisitPrefab(dependency, available, visited, ordered);
        ordered.Add(path);
    }
}
