using UnityEngine;

/// <summary>Owns the one full-bleed camera frame and the registration painted inside it.</summary>
[RequireComponent(typeof(Camera))]
public sealed class GameplayViewport : MonoBehaviour
{
    /// <summary>World width the room was painted for; every layer is scaled from this width.</summary>
    public const float ReferenceWidth = 160f / 9f;
    /// <summary>Pixel width, canvas centre row and lower phone rail of the full-canvas paintings.</summary>
    private const float CanvasWidth = 1672f, CanvasPixelsPerUnit = 100f, CanvasCentreRow = 470.5f, PhoneRailRow = 765f;

    [Tooltip("Room layers sharing one registration. Authored children keep their painted offsets.")]
    public Transform roomRoot;
    [Tooltip("Phone and painted hand. They follow the camera frame instead of the room crop.")]
    public Transform phonePresentationRoot;
    [Tooltip("Union of the painted room layers measured in roomRoot local space at identity.")]
    public Bounds referenceRoomBounds;
    [Tooltip("Union of the closed, ajar and open door sprites in roomRoot local space at identity.")]
    public Bounds referenceDoorBounds;
    [Tooltip("Where the lower phone rail sits from the top of the frame, as a fraction of its height.")]
    [Range(.5f, 1f)] public float phoneRailFraction = .95f;

    private Camera target;
    private Rect lastSafe;
    private Vector2 size;
    private float lastOrthographic;
    private bool measured;

    public float OrthographicSize => ReferenceWidth * Screen.height / (2f * Mathf.Max(1, Screen.width));

    private void OnEnable()
    {
        target = GetComponent<Camera>();
        Refresh();
    }

    private void Update()
    {
        if (lastSafe != UiRoot.ScreenSafeArea || size != new Vector2(Screen.width, Screen.height)
            || (target != null && !Mathf.Approximately(lastOrthographic, target.orthographicSize))) Refresh();
    }

    private void Refresh()
    {
        lastSafe = UiRoot.ScreenSafeArea;
        size = new Vector2(Screen.width, Screen.height);
        if (size.x <= 0 || size.y <= 0 || target == null) return;
        // Safe insets move interactive regions only. The painted frame always fills the screen.
        target.rect = new Rect(0, 0, 1, 1);
        target.orthographicSize = OrthographicSize;
        lastOrthographic = target.orthographicSize;
        CoverRoom();
        FramePhone();
    }

    private void CoverRoom()
    {
        if (roomRoot == null) return;
        if (!measured || referenceRoomBounds.size.x <= 0 || referenceRoomBounds.size.y <= 0) MeasureReference();
        var reference = referenceRoomBounds.size;
        if (reference.x <= 0 || reference.y <= 0) return;
        float worldHeight = 2f * target.orthographicSize;
        float cover = Mathf.Max(ReferenceWidth / reference.x, worldHeight / reference.y);
        // A uniform cover keeps the painting's proportions; only the crop may move.
        roomRoot.localScale = Vector3.one * cover;
        roomRoot.localPosition = DoorSafeOffset(reference, referenceDoorBounds, cover);
    }

    private static Vector3 DoorSafeOffset(Vector3 reference, Bounds door, float cover)
    {
        float scaledWidth = reference.x * cover;
        float slack = Mathf.Max(0, (scaledWidth - ReferenceWidth) * .5f);
        // The door keeps its painted height; only the horizontal crop may slide to keep it in frame.
        float offset = 0;
        if (door.size.x > 0)
        {
            float centre = door.center.x * cover, half = door.size.x * cover * .5f;
            float left = -ReferenceWidth * .5f, right = ReferenceWidth * .5f;
            if (centre - half < left) offset = left - (centre - half);
            else if (centre + half > right) offset = right - (centre + half);
        }
        return new Vector3(Mathf.Clamp(offset, -slack, slack), 0, 0);
    }

    private void FramePhone()
    {
        if (phonePresentationRoot == null) return;
        float scale = ReferenceWidth / (CanvasWidth / CanvasPixelsPerUnit);
        phonePresentationRoot.localScale = Vector3.one * scale;
        // The painted upper body sits inside the frame; the wrist leaves through the bottom edge.
        float worldHeight = 2f * target.orthographicSize;
        float rail = worldHeight * (.5f - phoneRailFraction);
        float centre = rail + (PhoneRailRow - CanvasCentreRow) / CanvasPixelsPerUnit * scale;
        var visual = phonePresentationRoot.GetComponentInChildren<PlayerVisualScript>(true);
        float revealed = visual != null ? visual.revealedPosition.y : 0f;
        var position = phonePresentationRoot.localPosition;
        phonePresentationRoot.localPosition = new Vector3(position.x, centre - revealed, position.z);
    }

    /// <summary>Re-measure authored registration. Bounds are kept in roomRoot local space.</summary>
    public void MeasureReference()
    {
        measured = true;
        if (roomRoot == null) return;
        // The painted room sheet defines the cover rectangle; actors standing past its edge never widen it.
        var sheet = roomRoot.Find("RoomBase");
        if (sheet != null && sheet.TryGetComponent<SpriteRenderer>(out var room) && room.sprite != null)
            referenceRoomBounds = ToLocal(room);
        var door = roomRoot.Find("Door");
        if (door != null && door.TryGetComponent<SpriteRenderer>(out var renderer) && renderer.sprite != null)
            referenceDoorBounds = ToLocal(renderer);
    }

    private Bounds ToLocal(SpriteRenderer renderer)
    {
        var world = renderer.bounds;
        var min = Vector3.positiveInfinity; var max = Vector3.negativeInfinity;
        for (int i = 0; i < 8; i++)
        {
            var corner = new Vector3((i & 1) == 0 ? world.min.x : world.max.x,
                (i & 2) == 0 ? world.min.y : world.max.y, (i & 4) == 0 ? world.min.z : world.max.z);
            var local = roomRoot.InverseTransformPoint(corner);
            min = Vector3.Min(min, local); max = Vector3.Max(max, local);
        }
        var result = new Bounds((min + max) * .5f, max - min);
        return result;
    }

}
