using UnityEngine;
using UnityEditor;
using System;

/// <summary>
/// Add or remove certain component from parent and all its children
/// </summary>
public class ComponentHandler : EditorWindow
{
    GameObject parentObject;
    Component targetComponent; /// Update idea: Get a same kind of dropdown menu as with the get component in inspector.
    Type targetType;

    [MenuItem("Tools/Component Handler")]
    public static void ShowWindow()
    {
        GetWindow(typeof(ComponentHandler));
    }

    private void OnGUI()
    {
        GUILayout.Label("Add or remove certain component from parent and all its children", EditorStyles.boldLabel);

        // Basic input getters
        // String EditorGUILayout.TextField("Parent object", parentObject);
        // Int EditorGUILayout.IntField("Parent object", parentObject);
        // Slider Float EditorGUILayout.Slider("Parent object", parentObject, x, y);
        // Float EditorGUILayout.FloatField("Parent object", parentObject);

        GUILayout.Space(20);
        GUILayout.Label("Variables");
        parentObject = EditorGUILayout.ObjectField("Parent object", parentObject, typeof(GameObject), true) as GameObject;
        targetComponent = EditorGUILayout.ObjectField("Target Component", targetComponent, typeof(Component), true) as Component;
        

        GUILayout.Space(20);
        GUILayout.Label("Actions");
        if (GUILayout.Button("Remove component"))
        {
            targetType = targetComponent.GetType(); // Turn the component into usable form
                                                    // This is needed to make sure there is and get the wanted component
            RemoveComponent(parentObject, targetType);
        }
        GUILayout.Space(5);
        if (GUILayout.Button("Add component"))
        {
            targetType = targetComponent.GetType(); // Turn the component into usable form
                                                    // This is needed to make sure there is and get the wanted component
            AddComponent(parentObject, targetType);
        }
    }

    void RemoveComponent(GameObject parentObject, Type targetType)
    {
        // Remove component from current object
        Component component = parentObject.GetComponent(targetType);

        if (component != null)
        {
            DestroyImmediate(component);
        }

        // check the children
        if (parentObject.transform.childCount > 0)
        {   
            // Get children
            GameObject[] childObjects = new GameObject[parentObject.transform.childCount];
            for (int i = 0; i < parentObject.transform.childCount; i++)
            {
                childObjects[i] = parentObject.transform.GetChild(i).gameObject;
            }

            // Go through all children
            foreach (GameObject childObject in childObjects)
            {
                RemoveComponent(childObject, targetType);
            }
        }
    }

    void AddComponent(GameObject parentObject, Type targetType)
    {
        // Add the required component to current object if it is not added already
        if (!parentObject.TryGetComponent(targetType, out Component c))
        {
            parentObject.AddComponent(targetType);
        }
        

        // check the children
        if (parentObject.transform.childCount > 0)
        {
            // Get children
            GameObject[] childObjects = new GameObject[parentObject.transform.childCount];
            for (int i = 0; i < parentObject.transform.childCount; i++)
            {
                childObjects[i] = parentObject.transform.GetChild(i).gameObject;
            }

            // Go through all children
            foreach (GameObject childObject in childObjects)
            {
                AddComponent(childObject, targetType);
            }
        }
    }
}
