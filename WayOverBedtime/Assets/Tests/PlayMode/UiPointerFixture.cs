using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public abstract class UiPointerFixture
{
    private Mouse mouse;
    private Touchscreen touch;
    private int nextTouchId;

    [SetUp] public void AddDevices()
    {
        mouse = InputSystem.AddDevice<Mouse>();
        touch = InputSystem.AddDevice<Touchscreen>();
    }

    [TearDown] public void RemoveDevices()
    {
        InputSystem.RemoveDevice(mouse);
        InputSystem.RemoveDevice(touch);
    }

    protected IEnumerator TwoFingerTap(Selectable control)
    {
        var rect = (RectTransform)control.transform;
        var ids = new[] { ++nextTouchId, ++nextTouchId };
        var points = new Vector2[2];
        for (int i = 0; i < 2; i++)
        {
            var local = Rect.NormalizedToPoint(rect.rect, new Vector2(.45f + i * .1f, .5f));
            points[i] = RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(local));
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = ids[i], position = points[i], phase = UnityEngine.InputSystem.TouchPhase.Began });
        }
        yield return null;
        for (int i = 0; i < 2; i++)
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = ids[i], position = points[i], phase = UnityEngine.InputSystem.TouchPhase.Ended });
        yield return null;
        yield return null;
    }

    protected IEnumerator Tap(Selectable button, bool finger = false, Vector2? relative = null, float settle = .25f)
    {
        Assert.IsNotNull(button);
        var rect = (RectTransform)button.transform;
        var hits = new List<RaycastResult>();
        Vector2 point = default;
        Vector2 previousPoint = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        int stableFrames = 0;
        float deadline = Time.realtimeSinceStartup + 2f;
        do
        {
            Canvas.ForceUpdateCanvases();
            var local = Rect.NormalizedToPoint(rect.rect, relative ?? new Vector2(.5f,.5f));
            point = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(local));
            hits.Clear();
            var events = EventSystem.current;
            if (events != null && button.isActiveAndEnabled && button.IsInteractable())
            {
                events.RaycastAll(new PointerEventData(events) { position = point }, hits);
                bool ready = hits.Count > 0 && hits[0].gameObject.GetComponentInParent<Selectable>() == button;
                stableFrames = ready && Vector2.Distance(point, previousPoint) < .5f ? stableFrames + 1 : 0;
                if (stableFrames >= 2) break;
            }
            else stableFrames = 0;
            previousPoint = point;
            yield return null;
        } while (Time.realtimeSinceStartup < deadline);
        Assert.IsTrue(button.isActiveAndEnabled && button.IsInteractable(), button.name);
        Assert.IsNotEmpty(hits, $"{button.name} at {point} of {Screen.width}×{Screen.height}, rect {rect.rect}");
        Assert.AreSame(button, hits[0].gameObject.GetComponentInParent<Selectable>(),
            $"{button.name} is covered by {hits[0].gameObject.name}");
        Debug.Log($"Pointer route {SceneManager.GetActiveScene().name} {button.name} {point} → {hits[0].gameObject.name}");
        if (finger)
        {
            int contact = ++nextTouchId;
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = contact, position = point, phase = UnityEngine.InputSystem.TouchPhase.Began });
            yield return null;
            yield return new WaitForEndOfFrame();
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = contact, position = point, phase = UnityEngine.InputSystem.TouchPhase.Ended });
        }
        else
        {
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point }.WithButton(MouseButton.Left));
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
        }
        yield return null;
        if (settle > 0) yield return new WaitForSecondsRealtime(settle);
    }

}
