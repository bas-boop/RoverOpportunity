using UnityEditor;
using UnityEditor.UI;

using UI.Canvas.Menus;

namespace Editor.Drawers
{
    [CustomEditor(typeof(SoundButton), true)]
    [CanEditMultipleObjects]
    public class SoundButtonEditor : ButtonEditor
    {
        private SerializedProperty _soundPressProp;
        private SerializedProperty _soundHoverProp;

        protected override void OnEnable()
        {
            base.OnEnable();
            _soundPressProp = serializedObject.FindProperty("soundPress");
            _soundHoverProp = serializedObject.FindProperty("soundHover");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.Update();
            EditorGUILayout.PropertyField(_soundPressProp);
            EditorGUILayout.PropertyField(_soundHoverProp);
            serializedObject.ApplyModifiedProperties();
        }
    }
}