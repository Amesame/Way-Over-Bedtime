using UnityEngine;

/// <summary>Shared indigo/plum pigment washes, with no stretched raster or high-frequency texture.</summary>
[CreateAssetMenu(menuName = "Way Over Bedtime/Storybook Panel Style")]
public sealed class StorybookPanelStyle : ScriptableObject
{
    public Color upperFill = new Color32(48, 39, 64, 240);
    public Color lowerFill = new Color32(24, 28, 46, 245);
    public Color plumPigment = new Color32(87, 51, 82, 255);
    public Color indigoPigment = new Color32(45, 62, 92, 255);
    public Color warmPigment = new Color32(103, 74, 67, 255);
    public Color warmEdge = new Color32(189, 162, 129, 145);
    public Color coolEdge = new Color32(135, 145, 171, 112);
    public Color depth = new Color32(12, 10, 23, 105);
    [Range(0, 1)] public float pigmentStrength = .44f;
    [Min(0)] public float cornerRadius = 10;
    [Min(0)] public float edgeWidth = .85f;
    [Min(0)] public float depthWidth = 1.1f;
    [Min(0)] public float edgeWaver = .65f;
}
