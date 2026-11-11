using System;

namespace WayOverBedtime.Core
{
    public enum GestureKind
    {
        None,
        SwipeUp,
        SwipeDown,
        Tap
    }

    /// <summary>
    /// Pure gesture classification used by the Unity input adapter.
    /// Coordinates are screen pixels; pixelsPerDp is density scale (dpi / 160).
    /// </summary>
    public static class GestureClassifier
    {
        public const float SwipeThresholdDp = 48f;
        public const float TapMaxDurationSeconds = 0.4f;
        public const float SwipeVerticalDominance = 1.2f;

        public static bool IsSwipeOriginAllowed(float x, float y, float screenWidth, float screenHeight)
        {
            if (screenWidth <= 0f || screenHeight <= 0f)
            {
                return false;
            }

            return x >= screenWidth * 0.5f || y <= screenHeight * 0.5f;
        }

        public static GestureKind Classify(
            float startX,
            float startY,
            float endX,
            float endY,
            float durationSeconds,
            float pixelsPerDp,
            out float travelDp)
        {
            travelDp = 0f;
            if (pixelsPerDp <= 0f)
            {
                return GestureKind.None;
            }

            float dx = endX - startX;
            float dy = endY - startY;
            float travelPixels = (float)Math.Sqrt(dx * dx + dy * dy);
            travelDp = travelPixels / pixelsPerDp;

            float thresholdPixels = SwipeThresholdDp * pixelsPerDp;
            float absDx = Math.Abs(dx);
            float absDy = Math.Abs(dy);

            if (absDy >= thresholdPixels && absDy > absDx * SwipeVerticalDominance)
            {
                return dy > 0f ? GestureKind.SwipeUp : GestureKind.SwipeDown;
            }

            if (travelPixels < thresholdPixels && durationSeconds <= TapMaxDurationSeconds)
            {
                return GestureKind.Tap;
            }

            return GestureKind.None;
        }
    }
}
