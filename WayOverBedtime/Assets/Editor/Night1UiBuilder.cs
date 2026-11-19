using UnityEditor;
using UnityEditor.SceneManagement;
public static class Night1UiBuilder
{
    [MenuItem("Tools/Way Over Bedtime/Build Night 1 UI")]
    public static void Build()
    {
        UiRedesignBuilder.BuildAssets(); UiRedesignBuilder.MigrateCurrentScene(); EditorSceneManager.SaveOpenScenes();
    }
}
