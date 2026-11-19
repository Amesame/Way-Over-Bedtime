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
    [OneTimeSetUp] public void UseIsolatedStore()
    {
        previousFocus=LifecycleGuard.IgnoreEditorCallbacks; LifecycleGuard.IgnoreEditorCallbacks=true;
        previous=LocalStore.EditorRootOverride;
        root=Path.Combine(Path.GetTempPath(),"wob-playmode-"+Guid.NewGuid());
        LocalStore.EditorRootOverride=root;
    }
    [OneTimeTearDown] public void RestoreStore()
    {
        LocalStore.EditorRootOverride=previous; LifecycleGuard.IgnoreEditorCallbacks=previousFocus;
        if(Directory.Exists(root)) Directory.Delete(root,true);
    }
#endif
}
