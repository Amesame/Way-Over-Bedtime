using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// Review-only Game View specimen. Calibrate from the rendered letter's glyph metrics, since
// nominal point size and the OS/2 capHeight field differ between these sources.
public static partial class JourneyReview
{
    private static async Awaitable MatchedTypeStudy()
    {
        var ui = UnityEngine.Object.FindFirstObjectByType<UiRoot>();
        var sheet = UiFactory.Rect(ui.safeArea, "Matched type");
        UiFactory.Stretch(sheet);
        var theme = UiTheme.Production;
        var samples = new[] { "H", "Something in the Room", "Pretend to be asleep",
            "Mother’s music", "Hold Flashlight", "0:16    33 / 60", "UnderTheCovers16", "‘Wait’ — “Ready?” …" };
        var metrics = Path.Combine(output, "matched-type.tsv");
        File.WriteAllText(metrics, "face\tstock\tsample\tsize\tcapPixels\twidthPixels\tfallbacks\n");
        foreach (string name in new[] { "BedroomPencil-Regular", "BedroomPencil-Proof", "AmaticSC-Bold",
            "RoadRage-Regular", "AtkinsonHyperlegibleNext-SemiBold" })
        {
            var font = name == "BedroomPencil-Regular" ? theme.headingFont :
                name == "AtkinsonHyperlegibleNext-SemiBold" ? theme.semiboldFont : null;
            bool temporary = font == null;
            if (temporary)
            {
                var source = AssetDatabase.LoadAssetAtPath<Font>("Assets/ReviewFonts/" + name + ".ttf");
                if (!source) throw new FileNotFoundException(name);
                font = TMP_FontAsset.CreateFontAsset(source, 64, 8, GlyphRenderMode.SDFAA,
                    1024, 1024, AtlasPopulationMode.Dynamic, false);
                font.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { theme.bodyFont };
            }
            for (int side = 0; side < 2; side++)
            {
                string stock = side == 0 ? "CharcoalFolio" : "ChapterPaper";
                var panel = UiFactory.Fill(sheet, stock, Color.white);
                panel.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Artwork/UnderTheCovers/" + stock + ".png");
                UnderTheCoversSlice.Box(panel.rectTransform, new Rect(.5f * side, 0, .5f, 1));
                for (int i = 0; i < samples.Length; i++)
                {
                    var label = UiFactory.Text(panel.transform, "Specimen", "H", 40);
                    label.GetComponent<UiText>().enabled = false;
                    label.font = font;
                    label.fontSharedMaterial = font.material;
                    label.fontSize = 40;
                    label.color = side == 0 ? theme.paper : theme.ink;
                    label.alignment = TextAlignmentOptions.MidlineLeft;
                    label.textWrappingMode = TextWrappingModes.NoWrap;
                    UnderTheCoversSlice.Box(label.rectTransform, new Rect(.10f, .08f + i*.104f, .83f, .103f));
                    label.ForceMeshUpdate();
                    var h = label.textInfo.characterInfo[0];
                    float canvasScale = label.canvas.rootCanvas.scaleFactor;
                    float capPixels = i <= 2 ? 25 : 15;
                    label.fontSize *= capPixels / (h.textElement.glyph.metrics.height * h.scale * canvasScale);
                    label.text = samples[i];
                    label.ForceMeshUpdate();
                    string substitutions = string.Join(" ", label.textInfo.characterInfo.Take(label.textInfo.characterCount)
                        .Where(c => c.isVisible && c.fontAsset != font).Select(c => c.character + "=" + c.fontAsset.name).Distinct());
                    File.AppendAllText(metrics, $"{name}\t{stock}\t{label.text}\t{label.fontSize:F2}\t{capPixels}\t{label.preferredWidth * canvasScale:F1}\t{substitutions}\n");
                }
            }
            await Capture("matched-" + name);
            UiFactory.Clear(sheet);
            await Awaitable.NextFrameAsync();
            if (temporary) UnityEngine.Object.Destroy(font);
        }
        UnityEngine.Object.Destroy(sheet.gameObject);
    }
}
