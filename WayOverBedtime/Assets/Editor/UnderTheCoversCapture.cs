using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class UnderTheCoversCapture
{
    [Serializable]
    private sealed class Frame
    {
        public string unityVersion;
        public string scene;
        public string state;
        public int width;
        public int height;
        public float textScale;
        public Rect safeArea;
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Capture Game View")]
    private static async void CaptureGameView()
    {
        if (!EditorApplication.isPlaying) return;

        string scene = SceneManager.GetActiveScene().name;
        string folder = Path.GetFullPath(Path.Combine(Application.dataPath,
            "../../docs/ui-redesign/under-the-covers/slice-review"));
        Directory.CreateDirectory(folder);
        string path = EditorUtility.SaveFilePanel("Capture the visible Game View", folder, scene, "png");
        if (string.IsNullOrEmpty(path)) return;

        await Awaitable.EndOfFrameAsync();
        if (!EditorApplication.isPlaying) return;

        Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        try
        {
            var frame = new Frame
            {
                unityVersion = Application.unityVersion,
                scene = SceneManager.GetActiveScene().name,
                state = Path.GetFileNameWithoutExtension(path),
                width = screenshot.width,
                height = screenshot.height,
                textScale = UiRoot.TextScale,
                safeArea = Screen.safeArea
            };
            File.WriteAllBytes(path, screenshot.EncodeToPNG());
            File.WriteAllText(Path.ChangeExtension(path, ".json"), JsonUtility.ToJson(frame, true));
            Debug.Log($"Saved native Game View frame to {path}");
        }
        finally
        {
            UnityEngine.Object.Destroy(screenshot);
        }
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Capture Game View", true)]
    private static bool ValidateCaptureGameView() => EditorApplication.isPlaying;
}
