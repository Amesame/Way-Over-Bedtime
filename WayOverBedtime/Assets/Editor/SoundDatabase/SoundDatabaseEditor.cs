using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using WayOverBedtime.Audio;

namespace WayOverBedtime.EditorTools
{
    [CustomEditor(typeof(SoundDatabase))]
    public sealed class SoundDatabaseEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();

            Button openButton = new Button(() => SoundDatabaseEditorWindow.OpenWindow(target as SoundDatabase))
            {
                text = "Open Sound Database Editor"
            };
            root.Add(openButton);

            IMGUIContainer defaultInspector = new IMGUIContainer(() => DrawDefaultInspector());
            root.Add(defaultInspector);

            return root;
        }
    }
}
