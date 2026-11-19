using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using WayOverBedtime.Core;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

/// <summary>
/// C1: translates one-finger gestures and two-finger eye closure into commands.
/// It never changes health, phases or results directly.
/// </summary>
public sealed class MobileGestureManager : MonoBehaviour
{
    [SerializeField] private float tapMaxDuration = GestureClassifier.TapMaxDurationSeconds;

    private bool tracking;
    private int trackedFingerIndex = -1;
    private Vector2 touchStartPosition;
    private float touchStartTime;
    private bool secondFingerSeen;

    private bool trackingMouse;
    private Vector2 mouseStartPosition;
    private float mouseStartTime;

    private bool eyesClosed;
    private int contactGeneration;
    private readonly HashSet<int> freshFingers = new HashSet<int>();
    private bool keyboardFresh = true;
    public void CancelContacts()
    {
        CancelTracking(); CancelMouseTracking(); freshFingers.Clear();
        keyboardFresh = false;
        PlayerScript.Instance?.SetFlashlightHeld(false);
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        if (contactGeneration != UiInputGate.ContactGeneration)
        { contactGeneration = UiInputGate.ContactGeneration; CancelContacts(); }
        foreach (var touch in Touch.activeTouches)
            if (touch.phase == TouchPhase.Began)
            { freshFingers.Add(touch.finger.index); UiInputGate.BeginContact(touch.finger.index, touch.screenPosition); }
        UpdateEyes();
        if (UiInputGate.BlocksCommands) { CancelTracking(); CancelMouseTracking(); return; }
        UpdateTouches();
        UpdateEditorFallback();
    }

    private void UpdateEyes()
    {
        int fresh = 0;
        foreach (var touch in Touch.activeTouches)
            if (freshFingers.Contains(touch.finger.index) && touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled) fresh++;
        bool shouldClose = fresh >= 2;

        if (!keyboardFresh && (Keyboard.current == null || (!Keyboard.current.spaceKey.isPressed && !Keyboard.current.shiftKey.isPressed))
            && (Mouse.current == null || !Mouse.current.rightButton.isPressed)) keyboardFresh = true;
        if (!shouldClose && keyboardFresh && Keyboard.current != null)
        {
            shouldClose = Keyboard.current.spaceKey.isPressed || Keyboard.current.shiftKey.isPressed;
        }

        if (!shouldClose && keyboardFresh && Mouse.current != null)
        {
            shouldClose = Mouse.current.rightButton.isPressed;
        }

        if (!UiInputGate.AllowsHolds) return;
        if (shouldClose) PlayerScript.Instance?.SetFlashlightHeld(false);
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

        if (shouldClose)
        {
            CancelTracking();
            CancelMouseTracking();
        }
    }

    private void UpdateTouches()
    {
        int touchCount = Touch.activeTouches.Count;

        if (touchCount >= 2)
        {
            secondFingerSeen = true;
            tracking = false;
            return;
        }

        if (touchCount == 0)
        {
            tracking = false;
            secondFingerSeen = false;
            return;
        }

        if (eyesClosed)
        {
            return;
        }

        Touch touch = Touch.activeTouches[0];

        if (touch.phase == TouchPhase.Began)
        {
            tracking = !UiInputGate.IsOwned(touch.finger.index);
            secondFingerSeen = false;
            trackedFingerIndex = touch.finger.index;
            touchStartPosition = touch.screenPosition;
            touchStartTime = Time.unscaledTime;
            return;
        }

        if (!tracking || touch.finger.index != trackedFingerIndex)
        {
            return;
        }

        if (touch.phase == TouchPhase.Ended)
        {
            tracking = false;
            if (secondFingerSeen)
            {
                secondFingerSeen = false;
                return;
            }

            Dispatch(
                touchStartPosition,
                touch.screenPosition,
                Time.unscaledTime - touchStartTime);
        }
        else if (touch.phase == TouchPhase.Canceled)
        {
            tracking = false;
        }
    }

    private void UpdateEditorFallback()
    {
        if (eyesClosed || Touch.activeTouches.Count > 0)
        {
            return;
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
            {
                PlayerScript.Instance?.PullPhoneOut();
            }
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
            {
                PlayerScript.Instance?.PutPhoneAway();
            }
        }

        if (Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            trackingMouse = !UiInputGate.BeginContact(-1, Mouse.current.position.ReadValue());
            mouseStartPosition = Mouse.current.position.ReadValue();
            mouseStartTime = Time.unscaledTime;
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame && trackingMouse)
        {
            trackingMouse = false;
            Dispatch(
                mouseStartPosition,
                Mouse.current.position.ReadValue(),
                Time.unscaledTime - mouseStartTime);
        }
    }

    private void Dispatch(Vector2 start, Vector2 end, float durationSeconds)
    {
        if (UiInputGate.BlocksCommands) return;
        float pixelsPerDp = Screen.dpi > 0f
            ? Screen.dpi / 160f
            : Mathf.Max(1f, Screen.height / 1080f);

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
            case GestureKind.SwipeDown:
                if (!GestureClassifier.IsSwipeOriginAllowed(start.x, start.y, Screen.width, Screen.height))
                {
                    return;
                }

                if (kind == GestureKind.SwipeUp)
                {
                    PlayerScript.Instance?.PullPhoneOut();
                }
                else
                {
                    PlayerScript.Instance?.PutPhoneAway();
                }
                break;

            case GestureKind.Tap:
                NightController.Instance?.HandleTap(end);
                break;
        }
    }

    private void CancelTracking()
    {
        tracking = false;
        trackedFingerIndex = -1;
    }

    private void CancelMouseTracking()
    {
        trackingMouse = false;
    }
}
