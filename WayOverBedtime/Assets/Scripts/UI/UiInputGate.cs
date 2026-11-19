using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WayOverBedtime.Core;

/// <summary>Ownership is decided at contact begin, never transferred on a drag.</summary>
public static class UiInputGate
{
    private static readonly HashSet<int> uiContacts = new HashSet<int>();
    private static readonly HashSet<object> modals = new HashSet<object>();
    private static readonly List<RaycastResult> hits = new List<RaycastResult>();
    public static int ContactGeneration { get; private set; }
    public static bool HasModal => modals.Count > 0 || UiSceneTransition.IsLoading;
    public static bool BlocksCommands => HasModal || NightController.Instance == null
        || NightController.Instance.IsTerminal || NightController.Instance.IsPaused
        || NightController.Instance.Phase == NightPhase.Menu;
    public static bool AllowsHolds => !HasModal && NightController.Instance != null
        && !NightController.Instance.IsTerminal && NightController.Instance.Phase != NightPhase.Menu
        && NightController.Instance.Phase != NightPhase.Paused;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() { uiContacts.Clear(); modals.Clear(); ContactGeneration++; }
    public static void SetModal(object owner, bool active)
    {
        if (active) modals.Add(owner); else modals.Remove(owner);
    }
    public static bool BeginContact(int id, Vector2 position)
    {
        bool owned = HasModal || IsInteractive(position);
        if (owned) uiContacts.Add(id); else uiContacts.Remove(id);
        return owned;
    }
    public static bool IsOwned(int id) => uiContacts.Contains(id);
    public static void EndContact(int id) => uiContacts.Remove(id);
    public static void CancelContacts() { uiContacts.Clear(); ContactGeneration++; }
    public static bool IsInteractive(Vector2 position)
    {
        if (EventSystem.current == null) return false;
        hits.Clear();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = position }, hits);
        foreach (var hit in hits)
            if (hit.gameObject.GetComponentInParent<Selectable>() != null
                || hit.gameObject.GetComponentInParent<ScrollRect>() != null
                || hit.gameObject.GetComponentInParent<FlashlightButton>() != null) return true;
        return false;
    }
}
