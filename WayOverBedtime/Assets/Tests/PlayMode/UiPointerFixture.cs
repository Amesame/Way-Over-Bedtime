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

    protected static IEnumerator WaitForSceneTransition()
    {
        float deadline = Time.realtimeSinceStartup + 15f;
        while (UiSceneTransition.IsLoading && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.IsFalse(UiSceneTransition.IsLoading, "Scene transition timed out");
        yield return null;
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
        Assert.IsTrue(button.isActiveAndEnabled && button.IsInteractable(), button.name);
        var rect = (RectTransform)button.transform;
        var local = Rect.NormalizedToPoint(rect.rect, relative ?? new Vector2(.5f,.5f));
        var point = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(local));
        var events = EventSystem.current;
        var hits = new List<RaycastResult>();
        events.RaycastAll(new PointerEventData(events) { position = point }, hits);
        Assert.IsNotEmpty(hits, $"{button.name} at {point} of {Screen.width}×{Screen.height}, rect {rect.rect}");
        Assert.AreSame(button, hits[0].gameObject.GetComponentInParent<Selectable>(), button.name);
        Debug.Log($"Pointer route {SceneManager.GetActiveScene().name} {button.name} {point} → {hits[0].gameObject.name}");
        if (finger)
        {
            int contact = ++nextTouchId;
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = contact, position = point, phase = UnityEngine.InputSystem.TouchPhase.Began });
            yield return null;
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
