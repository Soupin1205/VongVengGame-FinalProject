using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editor tool: keep this file in a folder named Editor.
// Menu: Tools > Find Missing Scripts. It only looks, it does not change anything.
public static class FindMissingScripts
{
    [MenuItem("Tools/Find Missing Scripts")]
    static void Find()
    {
        var found = new List<Object>();

        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0)
                {
                    found.Add(t.gameObject);
                    Debug.LogWarning("Missing script on: " + t.name, t.gameObject);
                }

        Selection.objects = found.ToArray();
        Debug.Log("Objects with a missing script: " + found.Count);
    }
}