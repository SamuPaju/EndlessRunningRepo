using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LevelManager))]
public class LevelManagerEditor : Editor
{
    SerializedProperty proceduralGeneration;
    SerializedProperty allMapPieces;
    SerializedProperty levelBasedMapPieces;
    SerializedProperty minBeforeChange;
    SerializedProperty chancePercentage;


    private void OnEnable()
    {
        proceduralGeneration = serializedObject.FindProperty("proceduralGeneration");
        allMapPieces = serializedObject.FindProperty("allMapPieces");
        levelBasedMapPieces = serializedObject.FindProperty("levelBasedMapPieces");
        minBeforeChange = serializedObject.FindProperty("minBeforeChange");
        chancePercentage = serializedObject.FindProperty("chancePercentage");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update(); // Get values

        // Make the script reference for quick opening but keep it unchangeable
        GUI.enabled = false;
        EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
        GUI.enabled = true;

        // Checkbox for procedural generation bool
        EditorGUILayout.PropertyField(proceduralGeneration);

        EditorGUILayout.Space();

        if (proceduralGeneration.boolValue)
        {
            EditorGUILayout.PropertyField(allMapPieces, true);
            EditorGUILayout.PropertyField(minBeforeChange);
            EditorGUILayout.PropertyField(chancePercentage);
        }
        else
        {
            EditorGUILayout.PropertyField(levelBasedMapPieces, true);
        }

        EditorGUILayout.Space();
        DrawPropertiesExcluding(serializedObject,
            "proceduralGeneration", "allMapPieces", 
            "levelBasedMapPieces", "minBeforeChange", 
            "chancePercentage", "m_Script");

        serializedObject.ApplyModifiedProperties(); // Apply values
    }
}
