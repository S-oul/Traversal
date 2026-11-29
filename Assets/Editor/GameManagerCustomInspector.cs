using Game.Scripts;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GameManager))]
[CanEditMultipleObjects]
public class GameManagerCustomInspector : Editor
{
    GameManager _refScript;
    SerializedProperty _configProp;

    void OnEnable()
    {
        _refScript = (GameManager)target;
        _configProp = serializedObject.FindProperty("_currentSettings");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawPropertiesExcluding(serializedObject, "_currentSettings");

        if (_configProp != null)
        {
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.PropertyField(
                    _configProp,
                    includeChildren: true
                );
            }
        }

        serializedObject.ApplyModifiedProperties();
        EditorGUILayout.Space(10);
        
        if (GUILayout.Button("Start Game"))
        {
            _refScript.StartGame();
        }
    }
}