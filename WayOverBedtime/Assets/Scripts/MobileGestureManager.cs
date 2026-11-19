using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.LowLevel;
using WayOverBedtime.Core;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

/// <summary>
/// C1: translates one-finger gestures and two-finger eye closure into commands.
/// It never changes health, phases or results directly.
/// Uses ONLY the New Input System (UnityEngine.InputSystem & EnhancedTouch).
/// </summary>
public sealed class MobileGestureManager : MonoBehaviour
{
    [SerializeField] private float tapMaxDuration = GestureClassifier.TapMaxDurationSeconds;

    private struct FingerTracker
    {
        public int deviceId;
        public int touchId;
        public Vector2 startPosition;
        public Vector2 lastPosition;
        public float startTime;
        public bool swipeTriggered;
        public bool canceledByMultiTouch;
    }

    private readonly struct TouchSignature : IEquatable<TouchSignature>
    {
        public readonly int deviceId;
        public readonly int fingerIndex;
        public readonly int touchId;
        public readonly double startTime;

        public TouchSignature(Touch touch)
        {
            deviceId = touch.screen != null ? touch.screen.deviceId : 0;
            fingerIndex = touch.finger.index;
            touchId = touch.touchId;
            startTime = touch.startTime;
        }

        public bool Equals(TouchSignature other)
        {
            return deviceId == other.deviceId
                && fingerIndex == other.fingerIndex
                && touchId == other.touchId
                && startTime.Equals(other.startTime);
        }

        public override bool Equals(object obj)
        {
            return obj is TouchSignature other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = deviceId;
                hash = (hash * 397) ^ fingerIndex;
                hash = (hash * 397) ^ touchId;
                hash = (hash * 397) ^ startTime.GetHashCode();
                return hash;
            }
        }
    }

    private readonly Dictionary<int, FingerTracker> activeFingers = new Dictionary<int, FingerTracker>();
    private readonly HashSet<TouchSignature> deadGhosts = new HashSet<TouchSignature>();
    private readonly List<TouchSignature> pruneBuffer = new List<TouchSignature>(8);
    private readonly List<Touch> validTouches = new List<Touch>(16);
    private readonly List<Touch> validContactingTouches = new List<Touch>(16);
    private readonly Dictionary<long, Touch> freshestContactByKey = new Dictionary<long, Touch>(16);
    private readonly Dictionary<long, Vector2> endedKeysThisFrame = new Dictionary<long, Vector2>(8);
    private readonly List<int> activeFingerKeyBuffer = new List<int>(8);

    private float twoFingerHoldDuration;
    private const float TwoFingerHoldThreshold = 0.06f; // 60ms to filter out rapid-tap overlap

    private bool trackingMouse;
    private Vector2 mouseStartPosition;
    private float mouseStartTime;
    private bool mouseSwipeTriggered;

    private bool eyesClosed;
    private int contactGeneration;
    private bool keyboardFresh=true;
    private readonly HashSet<TouchSignature> freshContacts=new HashSet<TouchSignature>();
    private const int MouseContact=-999;
    public void CancelContacts()
    {
        ClearAllTrackingState(); freshContacts.Clear(); keyboardFresh=false;
        PlayerScript.Instance?.SetFlashlightHeld(false);
    }
    private static int ContactId(Touch touch) => new TouchSignature(touch).GetHashCode();

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
        ClearAllTrackingState();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            ResetContactsOnInterruption();
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            ResetContactsOnInterruption();
        }
    }

    private void Update()
    {
        if(contactGeneration!=UiInputGate.ContactGeneration)
        { contactGeneration=UiInputGate.ContactGeneration; CancelContacts(); }
        CollectValidTouches();
        foreach(var touch in validTouches)
            if(touch.phase==TouchPhase.Began)
            { freshContacts.Add(new TouchSignature(touch)); UiInputGate.BeginContact(ContactId(touch),touch.screenPosition); }
        UpdateEyes();
        if(UiInputGate.BlocksCommands) { activeFingers.Clear(); trackingMouse=false; }
        else { UpdateTouches(); UpdateEditorFallback(); }
        foreach(var touch in validTouches)
            if(touch.phase==TouchPhase.Ended || touch.phase==TouchPhase.Canceled)
            { freshContacts.Remove(new TouchSignature(touch)); UiInputGate.EndContact(ContactId(touch)); }

    }

    private void ClearAllTrackingState()
    {
        activeFingers.Clear();
        freshContacts.Clear();
        deadGhosts.Clear();
        validTouches.Clear();
        validContactingTouches.Clear();
        freshestContactByKey.Clear();
        endedKeysThisFrame.Clear();
        twoFingerHoldDuration = 0f;
        trackingMouse = false;
        mouseSwipeTriggered = false;
    }

    private void ResetContactsOnInterruption()
    {
        if (EnhancedTouchSupport.enabled)
        {
            var touches = Touch.activeTouches;
            for (int i = 0; i < touches.Count; i++)
            {
                Touch touch = touches[i];
                if (IsContacting(touch))
                {
                    deadGhosts.Add(new TouchSignature(touch));
                    CancelStuckTouchSlot(touch);
                }
            }
        }

        activeFingers.Clear();
        freshContacts.Clear();
        keyboardFresh=false;
        twoFingerHoldDuration = 0f;
        trackingMouse = false;
        mouseSwipeTriggered = false;
        SetEyesClosed(false);
    }

    private static long MakeTouchKey(int deviceId, int touchId)
    {
        return ((long)deviceId << 32) | (uint)touchId;
    }

    private float GetPixelsPerDp()
    {
        return Screen.dpi > 0f
            ? Screen.dpi / 160f
            : Mathf.Max(1f, Screen.height / 1080f);
    }

    private static bool IsContacting(Touch touch)
    {
        return touch.phase == TouchPhase.Began
            || touch.phase == TouchPhase.Moved
            || touch.phase == TouchPhase.Stationary;
    }

    private static int PhaseFreshnessRank(TouchPhase phase)
    {
        switch (phase)
        {
            case TouchPhase.Began:
                return 3;
            case TouchPhase.Moved:
                return 2;
            case TouchPhase.Stationary:
                return 1;
            default:
                return 0;
        }
    }

    private static bool IsTouchFresher(Touch candidate, Touch existing)
    {
        if (candidate.startTime > existing.startTime)
        {
            return true;
        }

        if (candidate.startTime < existing.startTime)
        {
            return false;
        }

        int candidateRank = PhaseFreshnessRank(candidate.phase);
        int existingRank = PhaseFreshnessRank(existing.phase);
        if (candidateRank != existingRank)
        {
            return candidateRank > existingRank;
        }

        return candidate.time > existing.time;
    }

    private static void CancelStuckTouchSlot(Touch stuckTouch)
    {
        Touchscreen screen = stuckTouch.screen;
        if (screen == null)
        {
            return;
        }

        int slot = stuckTouch.finger.index;
        if (slot < 0 || slot >= screen.touches.Count)
        {
            return;
        }

        TouchControl control = screen.touches[slot];
        TouchState state = control.ReadValue();
        if (state.touchId == stuckTouch.touchId && state.isInProgress)
        {
            bool wasPrimary = state.isPrimaryTouch;
            state.phase = TouchPhase.Canceled;
            state.touchId = 0;
            state.isPrimaryTouch = false;
            InputState.Change(control, state);

            if (wasPrimary)
            {
                bool anyOtherInProgress = false;
                for (int i = 0; i < screen.touches.Count; i++)
                {
                    if (i != slot && screen.touches[i].isInProgress)
                    {
                        anyOtherInProgress = true;
                        break;
                    }
                }

                if (!anyOtherInProgress)
                {
                    TouchState primaryState = screen.primaryTouch.ReadValue();
                    if (primaryState.isInProgress)
                    {
                        primaryState.phase = TouchPhase.Canceled;
                        primaryState.touchId = 0;
                        primaryState.isPrimaryTouch = false;
                        InputState.Change(screen.primaryTouch, primaryState);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Filters out stuck/ghost touch records that can arise when a Touchscreen (such as Unity's
    /// Device Simulator Touchscreen) receives a new Began with the same touchId before an Ended
    /// cleared an earlier slot, leaving a duplicate touchId permanently stuck in Stationary.
    /// </summary>
    private void CollectValidTouches()
    {
        validTouches.Clear();
        validContactingTouches.Clear();
        freshestContactByKey.Clear();
        endedKeysThisFrame.Clear();

        var rawTouches = Touch.activeTouches;

        // 1. Prune dead ghost signatures that are no longer present in activeTouches.
        if (deadGhosts.Count > 0)
        {
            pruneBuffer.Clear();
            foreach (TouchSignature ghost in deadGhosts)
            {
                bool stillPresent = false;
                for (int i = 0; i < rawTouches.Count; i++)
                {
                    if (new TouchSignature(rawTouches[i]).Equals(ghost))
                    {
                        stillPresent = true;
                        break;
                    }
                }

                if (!stillPresent)
                {
                    pruneBuffer.Add(ghost);
                }
            }

            for (int i = 0; i < pruneBuffer.Count; i++)
            {
                deadGhosts.Remove(pruneBuffer[i]);
            }
        }

        // 2. Record any Ended/Canceled (deviceId, touchId) seen this frame so duplicate stuck slots
        //    with the exact same touchId are immediately ended and cleared.
        for (int i = 0; i < rawTouches.Count; i++)
        {
            Touch touch = rawTouches[i];
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                int devId = touch.screen != null ? touch.screen.deviceId : 0;
                long key = MakeTouchKey(devId, touch.touchId);
                endedKeysThisFrame[key] = touch.screenPosition;
            }
        }

        if (endedKeysThisFrame.Count > 0)
        {
            float swipeThreshold = GestureClassifier.SwipeThresholdDp * GetPixelsPerDp();
            for (int i = 0; i < rawTouches.Count; i++)
            {
                Touch touch = rawTouches[i];
                if (!IsContacting(touch))
                {
                    continue;
                }

                // A Began in the same frame after an Ended on the same touchId is a new touch, not a ghost.
                if (touch.phase == TouchPhase.Began)
                {
                    continue;
                }

                int devId = touch.screen != null ? touch.screen.deviceId : 0;
                long key = MakeTouchKey(devId, touch.touchId);
                if (!endedKeysThisFrame.TryGetValue(key, out Vector2 endPos))
                {
                    continue;
                }

                TouchSignature sig = new TouchSignature(touch);
                if (deadGhosts.Add(sig))
                {
                    CancelStuckTouchSlot(touch);
                    if (activeFingers.TryGetValue(touch.finger.index, out FingerTracker tracker))
                    {
                        activeFingers.Remove(touch.finger.index);
                        CompleteTrackedTouch(tracker, endPos, swipeThreshold);
                    }
                }
            }
        }

        // 3. Deduplicate contacting touches by (deviceId, touchId). Two physical contacts on the
        //    same Touchscreen can never share the same touchId; keep only the freshest slot.
        for (int i = 0; i < rawTouches.Count; i++)
        {
            Touch touch = rawTouches[i];
            if (!IsContacting(touch))
            {
                continue;
            }

            TouchSignature sig = new TouchSignature(touch);
            if (deadGhosts.Contains(sig))
            {
                continue;
            }

            int devId = touch.screen != null ? touch.screen.deviceId : 0;
            long key = MakeTouchKey(devId, touch.touchId);
            if (freshestContactByKey.TryGetValue(key, out Touch existing))
            {
                if (IsTouchFresher(touch, existing))
                {
                    deadGhosts.Add(new TouchSignature(existing));
                    activeFingers.Remove(existing.finger.index);
                    CancelStuckTouchSlot(existing);
                    freshestContactByKey[key] = touch;
                }
                else
                {
                    deadGhosts.Add(sig);
                    activeFingers.Remove(touch.finger.index);
                    CancelStuckTouchSlot(touch);
                }
            }
            else
            {
                freshestContactByKey[key] = touch;
            }
        }

        // 4. Populate validTouches and validContactingTouches excluding all dead ghosts.
        for (int i = 0; i < rawTouches.Count; i++)
        {
            Touch touch = rawTouches[i];
            TouchSignature sig = new TouchSignature(touch);
            if (deadGhosts.Contains(sig))
            {
                continue;
            }

            validTouches.Add(touch);
            if (IsContacting(touch))
            {
                validContactingTouches.Add(touch);
            }
        }
    }

    private bool IsSwipeOriginAllowedForPhone(Vector2 startPos)
    {
        if (PlayerScript.Instance != null && PlayerScript.Instance.IsHoldingPhone())
        {
            // When holding the phone, putting it away via swipe down is always allowed
            return true;
        }

        if (PlayerScript.Instance != null && PlayerScript.Instance.PlayerVisual != null && Camera.main != null)
        {
            float camDist = Mathf.Abs(Camera.main.transform.position.z);
            if (camDist <= 0.001f) camDist = 1f;
            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(new Vector3(startPos.x, startPos.y, camDist));
            if (PlayerScript.Instance.PlayerVisual.IsPointOnPhoneScreen(worldPoint))
            {
                return true;
            }
        }

        return GestureClassifier.IsSwipeOriginAllowed(startPos.x, startPos.y, Screen.width, Screen.height);
    }

    private void CompleteTrackedTouch(FingerTracker tracker, Vector2 endPosition, float swipeThreshold)
    {
        if (UiInputGate.BlocksCommands || tracker.swipeTriggered || tracker.canceledByMultiTouch || eyesClosed)
        {
            return;
        }

        Vector2 delta = endPosition - tracker.startPosition;
        float duration = Time.unscaledTime - tracker.startTime;
        float travel = delta.magnitude;

        if (travel < swipeThreshold && duration <= tapMaxDuration)
        {
            NightController.Instance?.HandleTap(endPosition);
        }
        else
        {
            // In case swipe threshold was crossed on the final frame
            Dispatch(tracker.startPosition, endPosition, duration);
        }
    }

    private void UpdateTouches()
    {
        float pixelsPerDp = GetPixelsPerDp();
        float swipeThreshold = GestureClassifier.SwipeThresholdDp * pixelsPerDp;

        int contactingCount = validContactingTouches.Count;

        // If 2 or more distinct fingers are contacting, mark all active fingers as multi-touch canceled for single taps
        if (contactingCount >= 2)
        {
            activeFingerKeyBuffer.Clear();
            foreach (int key in activeFingers.Keys)
            {
                activeFingerKeyBuffer.Add(key);
            }

            for (int i = 0; i < activeFingerKeyBuffer.Count; i++)
            {
                int key = activeFingerKeyBuffer[i];
                FingerTracker ft = activeFingers[key];
                ft.canceledByMultiTouch = true;
                activeFingers[key] = ft;
            }
        }

        // Process all valid active touches
        for (int i = 0; i < validTouches.Count; i++)
        {
            Touch touch = validTouches[i];
            if(!freshContacts.Contains(new TouchSignature(touch)) || UiInputGate.IsOwned(ContactId(touch))) continue;
            int fingerId = touch.finger.index;
            int devId = touch.screen != null ? touch.screen.deviceId : 0;

            if (touch.phase == TouchPhase.Began)
            {
                FingerTracker tracker = new FingerTracker
                {
                    deviceId = devId,
                    touchId = touch.touchId,
                    startPosition = touch.screenPosition,
                    lastPosition = touch.screenPosition,
                    startTime = Time.unscaledTime,
                    swipeTriggered = false,
                    canceledByMultiTouch = contactingCount >= 2
                };
                activeFingers[fingerId] = tracker;
            }
            else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                if (!activeFingers.TryGetValue(fingerId, out FingerTracker tracker))
                {
                    // If we missed Began, start tracking now
                    tracker = new FingerTracker
                    {
                        deviceId = devId,
                        touchId = touch.touchId,
                        startPosition = touch.screenPosition,
                        lastPosition = touch.screenPosition,
                        startTime = Time.unscaledTime,
                        swipeTriggered = false,
                        canceledByMultiTouch = contactingCount >= 2
                    };
                    activeFingers[fingerId] = tracker;
                }
                else
                {
                    tracker.lastPosition = touch.screenPosition;
                    activeFingers[fingerId] = tracker;
                }

                if (tracker.canceledByMultiTouch || eyesClosed) continue;
                if (!tracker.swipeTriggered)
                {
                    Vector2 delta = touch.screenPosition - tracker.startPosition;
                    float absDx = Mathf.Abs(delta.x);
                    float absDy = Mathf.Abs(delta.y);

                    if (absDy >= swipeThreshold && absDy > absDx * GestureClassifier.SwipeVerticalDominance)
                    {
                        if (delta.y < 0f)
                        {
                            // Swipe down: immediately put phone away if origin is allowed or phone is held
                            if (IsSwipeOriginAllowedForPhone(tracker.startPosition))
                            {
                                tracker.swipeTriggered = true;
                                activeFingers[fingerId] = tracker;
                                PlayerScript.Instance?.PutPhoneAway();
                            }
                        }
                        else if (delta.y > 0f)
                        {
                            // Swipe up: pull phone out if allowed
                            if (GestureClassifier.IsSwipeOriginAllowed(tracker.startPosition.x, tracker.startPosition.y, Screen.width, Screen.height)
                                || IsSwipeOriginAllowedForPhone(tracker.startPosition))
                            {
                                tracker.swipeTriggered = true;
                                activeFingers[fingerId] = tracker;
                                PlayerScript.Instance?.PullPhoneOut();
                            }
                        }
                    }
                }
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                if (activeFingers.TryGetValue(fingerId, out FingerTracker tracker))
                {
                    activeFingers.Remove(fingerId);
                    CompleteTrackedTouch(tracker, touch.screenPosition, swipeThreshold);
                }
            }
            else if (touch.phase == TouchPhase.Canceled)
            {
                activeFingers.Remove(fingerId);
            }
        }

        // Clean up any stale fingers not present in valid touches
        if (validTouches.Count == 0 && activeFingers.Count > 0)
        {
            activeFingers.Clear();
        }
    }

    private void UpdateEyes()
    {
        int contactingCount=0;
        foreach(var touch in validContactingTouches) if(freshContacts.Contains(new TouchSignature(touch))) contactingCount++;
        if(!keyboardFresh && (Keyboard.current==null || !Keyboard.current.shiftKey.isPressed) && (Mouse.current==null || !Mouse.current.rightButton.isPressed)) keyboardFresh=true;

        if (contactingCount >= 2)
        {
            PlayerScript.Instance?.SetFlashlightHeld(false);
            twoFingerHoldDuration += Time.unscaledDeltaTime;
        }
        else
        {
            twoFingerHoldDuration = 0f;
        }

        // Two distinct fingers close eyes when held for at least the threshold
        bool twoFingerHold = contactingCount >= 2 && twoFingerHoldDuration >= TwoFingerHoldThreshold;

        bool shouldClose = twoFingerHold;

        // Fallbacks for Editor / PC testing
        if (!shouldClose && keyboardFresh && Keyboard.current != null)
        {
            // Shift is ToggleEyes in InputSystem_Actions
            shouldClose = Keyboard.current.shiftKey.isPressed;
        }

        if (!shouldClose && keyboardFresh && Mouse.current != null && Mouse.current.enabled)
        {
            shouldClose = Mouse.current.rightButton.isPressed;
        }

        if(!UiInputGate.AllowsHolds) return;
        if(shouldClose) PlayerScript.Instance?.SetFlashlightHeld(false);
        SetEyesClosed(shouldClose);
    }

    private void SetEyesClosed(bool shouldClose)
    {
        if (shouldClose == eyesClosed)
        {
            return;
        }

        eyesClosed = shouldClose;

        if (PlayerScript.Instance != null)
        {
            PlayerScript.Instance.SetEyesOpenValue(shouldClose ? 0f : 1f);
        }

        if (CameraManagerScript.Instance != null)
        {
            if (shouldClose)
            {
                CameraManagerScript.Instance.CloseEyelids();
            }
            else
            {
                CameraManagerScript.Instance.OpenEyelids();
            }
        }
    }

    private void UpdateEditorFallback()
    {
        if (Keyboard.current != null)
        {
            // Space toggles phone (matches InputSystem_Actions TogglePhone binding)
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                PlayerScript.Instance?.ToggleHoldingPhone();
            }
            else if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
            {
                PlayerScript.Instance?.PullPhoneOut();
            }
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
            {
                PlayerScript.Instance?.PutPhoneAway();
            }
        }

        if(Mouse.current!=null && Mouse.current.leftButton.wasReleasedThisFrame && !trackingMouse) UiInputGate.EndContact(MouseContact);
        if (validTouches.Count > 0 || Mouse.current == null || !Mouse.current.enabled)
        {
            return;
        }

        float pixelsPerDp = GetPixelsPerDp();
        float swipeThreshold = GestureClassifier.SwipeThresholdDp * pixelsPerDp;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if(UiInputGate.BeginContact(MouseContact,Mouse.current.position.ReadValue())) { trackingMouse=false; return; }
            trackingMouse = true;
            mouseStartPosition = Mouse.current.position.ReadValue();
            mouseStartTime = Time.unscaledTime;
            mouseSwipeTriggered = false;
        }
        else if (Mouse.current.leftButton.isPressed && trackingMouse && !mouseSwipeTriggered)
        {
            Vector2 delta = Mouse.current.position.ReadValue() - mouseStartPosition;
            float absDx = Mathf.Abs(delta.x);
            float absDy = Mathf.Abs(delta.y);

            if (absDy >= swipeThreshold && absDy > absDx * GestureClassifier.SwipeVerticalDominance)
            {
                if (delta.y < 0f)
                {
                    if (IsSwipeOriginAllowedForPhone(mouseStartPosition))
                    {
                        mouseSwipeTriggered = true;
                        PlayerScript.Instance?.PutPhoneAway();
                    }
                }
                else if (delta.y > 0f)
                {
                    if (GestureClassifier.IsSwipeOriginAllowed(mouseStartPosition.x, mouseStartPosition.y, Screen.width, Screen.height)
                        || IsSwipeOriginAllowedForPhone(mouseStartPosition))
                    {
                        mouseSwipeTriggered = true;
                        PlayerScript.Instance?.PullPhoneOut();
                    }
                }
            }
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame && trackingMouse)
        {
            trackingMouse = false;
            UiInputGate.EndContact(MouseContact);
            if (!mouseSwipeTriggered)
            {
                Vector2 currentPos = Mouse.current.position.ReadValue();
                Vector2 delta = currentPos - mouseStartPosition;
                float duration = Time.unscaledTime - mouseStartTime;

                if (delta.magnitude < swipeThreshold && duration <= tapMaxDuration && !eyesClosed)
                {
                    NightController.Instance?.HandleTap(currentPos);
                }
                else
                {
                    Dispatch(mouseStartPosition, currentPos, duration);
                }
            }
        }
    }

    public void Dispatch(Vector2 start, Vector2 end, float durationSeconds)
    {
        if(UiInputGate.BlocksCommands || UiInputGate.IsInteractive(start)) return;
        float pixelsPerDp = GetPixelsPerDp();

        GestureKind kind = GestureClassifier.Classify(
            start.x,
            start.y,
            end.x,
            end.y,
            Mathf.Min(durationSeconds, tapMaxDuration + 1f),
            pixelsPerDp,
            out _);

        if (kind == GestureKind.Tap && durationSeconds > tapMaxDuration)
        {
            kind = GestureKind.None;
        }

        switch (kind)
        {
            case GestureKind.SwipeUp:
                if (GestureClassifier.IsSwipeOriginAllowed(start.x, start.y, Screen.width, Screen.height)
                    || IsSwipeOriginAllowedForPhone(start))
                {
                    PlayerScript.Instance?.PullPhoneOut();
                }
                break;

            case GestureKind.SwipeDown:
                if (IsSwipeOriginAllowedForPhone(start))
                {
                    PlayerScript.Instance?.PutPhoneAway();
                }
                break;

            case GestureKind.Tap:
                if (!eyesClosed)
                {
                    NightController.Instance?.HandleTap(end);
                }
                break;
        }
    }
}
