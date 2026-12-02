using System;
using System.IO;
using UnityEngine;
using WayOverBedtime.Core;

// Install beside PhaseAReferencePreview in the isolated review project.
public static class PolishCapture
{
    static string Output => Environment.GetEnvironmentVariable("WOB_REVIEW_OUTPUT");
    public static void Run()
    {
        PhaseAReferencePreview.InspectMenus = Menus;
        PhaseAReferencePreview.Run();
    }

    static async Awaitable Menus()
    {
        var menu = UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
        await Still("home");
        menu.ShowSettings();
        await Awaitable.WaitForSecondsAsync(.35f);
        await Still("settings");
        menu.HidePanels();
    }

    static async Awaitable Still(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var image = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(Output, name + ".png"), image.EncodeToPNG());
        UnityEngine.Object.Destroy(image);
    }

    public static async Awaitable Clip(string scene)
    {
        var dir = Path.Combine(Output, scene);
        Directory.CreateDirectory(dir);
        var gestures = UnityEngine.Object.FindFirstObjectByType<MobileGestureManager>();
        var player = PlayerScript.Instance;
        int previousRate = Time.captureFramerate;
        try
        {
            Time.captureFramerate = 30;
            for (int i = 0; i < 108; ++i)
            {
                Vector3 p = Camera.main.WorldToScreenPoint(player.PlayerVisual.PhoneScreenBounds.center);
                if (scene == "GameScene" && i % 34 == 5)
                    gestures.Dispatch(p,p,.08f);
                if (scene == "Night2Scene")
                {
                    var model = JumpingPandaHost.Instance.Model;
                    float lead = model.NextObstacleTime - model.SimulationTime;
                    if (!model.IsJumping && lead > .33f && lead < .43f) gestures.Dispatch(p,p,.08f);
                }
                if (scene == "Night3Scene" && (i == 12 || i == 44))
                {
                    p.x += (i == 12 ? 1 : -1) * Screen.width * .08f;
                    gestures.Dispatch(p,p,.08f);
                }
                await Awaitable.EndOfFrameAsync();
                var frame = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(dir,i.ToString("D3")+".jpg"),frame.EncodeToJPG(90));
                UnityEngine.Object.Destroy(frame);
                await Awaitable.NextFrameAsync();
            }
            if (NightController.Instance.IsTerminal) throw new InvalidOperationException("Premature terminal in "+scene);
        }
        finally { Time.captureFramerate = previousRate; }
    }
}
