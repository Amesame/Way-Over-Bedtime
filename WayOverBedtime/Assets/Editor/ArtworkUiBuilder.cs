using UnityEditor;
public static class ArtworkUiBuilder
{
    [MenuItem("Tools/Way Over Bedtime/Rebuild artwork UI prefabs")]
    public static void Build() => UiRedesignBuilder.BuildAssets();
    public static void BuildAndVerify() { Build(); VerifyArtwork.Run(); }
}
