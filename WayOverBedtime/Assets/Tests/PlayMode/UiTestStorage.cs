using System;
using System.IO;
using NUnit.Framework;
using WayOverBedtime.Data;

[SetUpFixture]
public sealed class UiTestStorage
{
#if UNITY_EDITOR
    private string previous,root;
    private bool previousFocus;
    private float previousDpi;
    private UnityEngine.InputSystem.InputSettings.BackgroundBehavior previousBackground;
    private UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode previousInputRouting;
    [OneTimeSetUp] public void UseIsolatedStore()
    {
        previousDpi=UiRoot.EditorDpiOverride; UiRoot.EditorDpiOverride=1;
        var input=UnityEngine.InputSystem.InputSystem.settings;
        previousBackground=input.backgroundBehavior; previousInputRouting=input.editorInputBehaviorInPlayMode;
        input.backgroundBehavior=UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;
        input.editorInputBehaviorInPlayMode=UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        previousFocus=LifecycleGuard.IgnoreEditorCallbacks; LifecycleGuard.IgnoreEditorCallbacks=true;
        previous=LocalStore.EditorRootOverride;
        root=Path.Combine(Path.GetTempPath(),"wob-playmode-"+Guid.NewGuid());
        LocalStore.EditorRootOverride=root;
    }
    [OneTimeTearDown] public void RestoreStore()
    {
        UiRoot.EditorDpiOverride=previousDpi;
        var input=UnityEngine.InputSystem.InputSystem.settings;
        input.backgroundBehavior=previousBackground; input.editorInputBehaviorInPlayMode=previousInputRouting;
        LocalStore.EditorRootOverride=previous; LifecycleGuard.IgnoreEditorCallbacks=previousFocus;
        if(Directory.Exists(root)) Directory.Delete(root,true);
    }
#endif
}
