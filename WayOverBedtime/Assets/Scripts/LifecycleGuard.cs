using UnityEngine;

/// <summary>
/// Pauses an active run when the app loses focus, is backgrounded or interrupted.
/// Returning to foreground never auto-resumes; the player must use Resume.
/// </summary>
public sealed class LifecycleGuard : MonoBehaviour
{
#if UNITY_EDITOR
    public static bool IgnoreEditorCallbacks;
#endif
    private void OnApplicationFocus(bool hasFocus)
    {
#if UNITY_EDITOR
        if (IgnoreEditorCallbacks) return;
#endif
        if (!hasFocus)
        {
            PauseForLifecycle();
        }
    }

    private void OnApplicationPause(bool paused)
    {
#if UNITY_EDITOR
        if (IgnoreEditorCallbacks) return;
#endif
        if (paused)
        {
            PauseForLifecycle();
        }
    }

    public void PauseForLifecycle()
    {
        NightController night = NightController.Instance;
        if (night == null || night.IsTerminal || night.Phase == WayOverBedtime.Core.NightPhase.Menu || night.Phase == WayOverBedtime.Core.NightPhase.Paused)
        {
            return;
        }

        GameUiBinder binder = Object.FindFirstObjectByType<GameUiBinder>();
        if (binder != null)
        {
            binder.ShowPause();
        }
        else
        {
            night.SetPaused(true);
        }
    }
}
