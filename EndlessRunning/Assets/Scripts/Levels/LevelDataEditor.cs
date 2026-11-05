using UnityEditor;


//[CustomEditor(typeof(LevelData))]
public class LevelDataEditor : Editor
{
    /// <summary>
    /// Way 1 SerializedObjects
    /// </summary>
    //SerializedProperty proceduralGeneration;
    //SerializedProperty levelTime;
    //SerializedProperty mapPieces;
    //private void OnEnable()
    //{
    //    mapPieces = serializedObject.FindProperty("levelMapPieces");
    //    proceduralGeneration = serializedObject.FindProperty("proceduralGeneration");
    //    levelTime = serializedObject.FindProperty("levelTime");
    //}
    //public override void OnInspectorGUI()
    //{
    //    base.OnInspectorGUI();

    //    LevelData levelData = (LevelData)target;
    //    serializedObject.Update();

    //    // Checkbox
    //    EditorGUILayout.PropertyField(proceduralGeneration);

    //    if (proceduralGeneration.boolValue)
    //    {
    //        EditorGUILayout.PropertyField(levelTime);
    //    }
    //    else
    //    {
    //        EditorGUILayout.Space();
    //        EditorGUILayout.PropertyField(mapPieces, true);
    //    }

    //    serializedObject.ApplyModifiedProperties();
    //}

    /// <summary>
    /// Way 2 EditorGUILayout
    /// </summary>
    //SerializedProperty mapPieces;

    //private void OnEnable()
    //{
    //    mapPieces = serializedObject.FindProperty("levelMapPieces");
    //}
    //public override void OnInspectorGUI()
    //{
    //    LevelData levelData = (LevelData)target;

    //    levelData.proceduralGeneration = EditorGUILayout.Toggle("Procedural Generation", levelData.proceduralGeneration);

    //    if (levelData.proceduralGeneration)
    //    {
    //        levelData.levelTime = EditorGUILayout.FloatField("Level Time", levelData.levelTime);
    //    }
    //    else
    //    {
    //        EditorGUILayout.Space();
    //        EditorGUILayout.PropertyField(mapPieces, true);
    //    }

    //    if (GUI.changed)
    //    {
    //        EditorUtility.SetDirty(levelData);
    //    }
    //}
}
