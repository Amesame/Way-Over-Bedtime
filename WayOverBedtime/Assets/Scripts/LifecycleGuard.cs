using UnityEngine;

/// <summary>
/// Pauses an active run when the app loses focus, is backgrounded or interrupted.
/// Returning to foreground never auto-resumes; the player must use Resume.
/// </summary>
public sealed class LifecycleGuard : MonoBehaviour
{
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            PauseForLifecycle();
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            PauseForLifecycle();
        }
    }

    public void PauseForLifecycle()
    {
        NightController night = NightController.Instance;
        if (night == null || night.IsTerminal || night.IsPaused)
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
