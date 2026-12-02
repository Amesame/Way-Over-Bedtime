#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

// Copy only into the isolated review project's Assets/Editor. Call Snapshot()
// after each page transition while Play Mode is active. Never modifies fonts.
public static class VisualPolishV2Verify
{
    [Serializable] public sealed class Label
    {
        public string hierarchy, text, fontPath;
        public bool active, primaryIsSchoolbell;
        public string[] renderedFontPaths, missingPrimaryGlyphs;
    }
    [Serializable] public sealed class Report
    {
        public string utc, scene;
        public bool playing;
        public Label[] labels;
        public int activeLabels, activeNonSchoolbell;
        public string limitation = "Active hierarchy does not prove on-screen visibility. Inspect screenshot clipping, raycast interaction, image lettering and runtime states separately.";
    }
    public static string Snapshot()
    {
        var labels = new List<Label>();
        int active = 0, wrong = 0;
        foreach (var text in Resources.FindObjectsOfTypeAll<TMP_Text>())
        {
            if (!text.gameObject.scene.IsValid()) continue;
            var fonts = new HashSet<string>();
            var absent = new HashSet<string>();
            bool enabled = text.isActiveAndEnabled && text.gameObject.activeInHierarchy;
            if (enabled)
            {
                text.ForceMeshUpdate();
                for (int i = 0; i < text.textInfo.characterCount; ++i)
                {
                    var c = text.textInfo.characterInfo[i];
                    if (c.fontAsset != null) fonts.Add(AssetDatabase.GetAssetPath(c.fontAsset));
                    if (!char.IsWhiteSpace(c.character) && text.font != null &&
                        !text.font.characterLookupTable.ContainsKey(c.character))
                        absent.Add("U+" + ((int)c.character).ToString("X4"));
                }
            }
            string path = AssetDatabase.GetAssetPath(text.font);
            bool schoolbell = path == "Assets/UI/Fonts/Schoolbell-Regular SDF.asset";
            if (enabled) { active++; if (!schoolbell) wrong++; }
            string hierarchy = text.name;
            for (Transform t = text.transform.parent; t != null; t = t.parent)
                hierarchy = t.name + "/" + hierarchy;
            labels.Add(new Label { hierarchy = hierarchy, text = text.text,
                fontPath = path, active = enabled, primaryIsSchoolbell = schoolbell,
                renderedFontPaths = new List<string>(fonts).ToArray(),
                missingPrimaryGlyphs = new List<string>(absent).ToArray() });
        }
        var report = new Report { utc = DateTime.UtcNow.ToString("o"),
            scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
            playing = EditorApplication.isPlaying, labels = labels.ToArray(),
            activeLabels = active, activeNonSchoolbell = wrong };
        return JsonUtility.ToJson(report, true);
    }
    public static void Save(string absolutePath)
    {
        var directory = Path.GetDirectoryName(absolutePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        File.WriteAllText(absolutePath, Snapshot());
    }
}
#endif
