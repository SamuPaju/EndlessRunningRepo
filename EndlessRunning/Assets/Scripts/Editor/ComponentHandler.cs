using UnityEngine;
using UnityEditor;
using System;

/// <summary>
/// Add or remove certain component from parent and/or all its children
/// </summary>
public class ComponentHandler : EditorWindow
{
    GameObject parentObject;
    Component targetComponent; /// Update idea: Get a same kind of dropdown menu as with the get component in inspector.
    Type targetType;

    // Automatic
    bool automatic;
    bool onlyParent;
    bool allChildren;

    // Non automatic
    int alterChildLevelCount;

    [MenuItem("Tools/Component Handler")]
    public static void ShowWindow()
    {
        GetWindow(typeof(ComponentHandler));
    }

    private void OnGUI()
    {
        GUILayout.Label("Add or remove certain component from parent and all its children", EditorStyles.boldLabel);

        // Basic input getters as examples
        // String EditorGUILayout.TextField("Parent object", parentObject);
        // Int EditorGUILayout.IntField("Parent object", parentObject);
        // Slider Float EditorGUILayout.Slider("Parent object", parentObject, x, y);
        // Float EditorGUILayout.FloatField("Parent object", parentObject);

        GUILayout.Space(20);
        GUILayout.Label("Variables");
        parentObject = EditorGUILayout.ObjectField("Parent object", parentObject, typeof(GameObject), true) as GameObject;
        targetComponent = EditorGUILayout.ObjectField("Target Component", targetComponent, typeof(Component), true) as Component;

        GUILayout.Space(15);
        GUILayout.Label("Choose if you want simple (auto) or more customised settings");
        automatic = EditorGUILayout.Toggle("Auto", automatic);
        if (automatic)
        {
            onlyParent = EditorGUILayout.Toggle("Only Parent", onlyParent);

            // Cool altering bool switching
            //// Choose between altering only parent or also all children
            //onlyParent = EditorGUILayout.Toggle("Only Parent", onlyParent);
            //if (onlyParent)
            //    allChildren = false;

            //allChildren = EditorGUILayout.Toggle("All children", allChildren);
            //if (allChildren)
            //    onlyParent = false;

            //// Keep one always on
            //if (!onlyParent && !allChildren) 
            //    onlyParent = true;
        }
        else
        {
            if (parentObject != null)
            {
                int maxDepth = GetMaxChildDepth(parentObject.transform);

                alterChildLevelCount = EditorGUILayout.IntSlider(
                    "Alter Child Level Count",
                    alterChildLevelCount,
                    0,
                    maxDepth
                );
            }
        }
        

        // REMOVE
        GUILayout.Space(20);
        GUILayout.Label("Actions");
        if (GUILayout.Button("Remove component"))
        {
            targetType = targetComponent.GetType(); // Turn the component into usable form
                                                    // This is needed to make sure there is and get the wanted component
            if (automatic)
                RemoveComponent(parentObject, targetType, onlyParent);
            else 
                RemoveComponent(parentObject, targetType, alterChildLevelCount);
        }

        // ADD
        GUILayout.Space(5);
        if (GUILayout.Button("Add component"))
        {
            targetType = targetComponent.GetType(); // Turn the component into usable form
                                                    // This is needed to make sure there is and get the wanted component
            if (automatic)
                AddComponent(parentObject, targetType, onlyParent);
            else
                AddComponent(parentObject, targetType, alterChildLevelCount);
        }
    }

    void RemoveComponent(GameObject parentObject, Type targetType, bool onlyParent = false)
    {
        // Remove component from current object
        Component component = parentObject.GetComponent(targetType);

        if (component != null)
        {
            DestroyImmediate(component);
        }

        // check the children
        if (!onlyParent && parentObject.transform.childCount > 0)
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
    void RemoveComponent(GameObject parentObject, Type targetType, int levelNumber)
    {
        if (levelNumber < 0) return;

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
                RemoveComponent(childObject, targetType, levelNumber - 1);
            }
        }
    }


    void AddComponent(GameObject parentObject, Type targetType, bool onlyParent = false)
    {
        // Add the required component to current object if it is not added already
        if (!parentObject.TryGetComponent(targetType, out Component c))
        {
            parentObject.AddComponent(targetType);
        }
        

        // check the children
        if (!onlyParent && parentObject.transform.childCount > 0)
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
    void AddComponent(GameObject parentObject, Type targetType, int levelNumber)
    {
        if (levelNumber < 0) return;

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
                AddComponent(childObject, targetType, levelNumber - 1);
            }
        }
    }



    private int GetMaxChildDepth(Transform parent)
    {
        int maxDepth = 0;

        foreach (Transform child in parent)
        {
            int childDepth = 1 + GetMaxChildDepth(child);

            if (childDepth > maxDepth)
                maxDepth = childDepth;
        }

        return maxDepth;
    }
}
