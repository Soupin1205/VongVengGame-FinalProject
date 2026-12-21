using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Put this file in Assets/Editor, then use the menu: Tools > Fix Jungle
// Drops floating jungle objects onto the terrain and hides any inside the temple.
public static class JungleFix
{
    [MenuItem("Tools/Fix Jungle")]
    static void Fix()
    {
        var terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null)
        {
            Debug.LogError("Fix Jungle: no terrain found.");
            return;
        }
        var origin = terrain.transform.position;
        var size = terrain.terrainData.size;

        var temple = GameObject.Find("Temple_Build");
        var templeArea = new Bounds();
        if (temple != null)
        {
            var parts = temple.GetComponentsInChildren<Renderer>();
            if (parts.Length > 0)
            {
                templeArea = parts[0].bounds;
                foreach (var r in parts) templeArea.Encapsulate(r.bounds);
            }
        }

        int lowered = 0, hidden = 0;
        foreach (var folder in new[] { "Plants", "Trees", "Rocks" })
        {
            var group = GameObject.Find("Environment/Jungle/" + folder);
            if (group == null) continue;

            foreach (Transform item in group.transform)
            {
                if (!item.gameObject.activeSelf) continue;
                var renderers = item.GetComponentsInChildren<Renderer>();
                if (renderers.Length == 0) continue;
                var box = renderers[0].bounds;
                foreach (var r in renderers) box.Encapsulate(r.bounds);

                var p = item.position;

                // Inside the temple: hide it
                if (p.x > templeArea.min.x && p.x < templeArea.max.x &&
                    p.z > templeArea.min.z && p.z < templeArea.max.z)
                {
                    Undo.RecordObject(item.gameObject, "Fix Jungle");
                    item.gameObject.SetActive(false);
                    hidden++;
                    continue;
                }

                // Outside the terrain there is no ground to measure
                if (p.x < origin.x || p.x > origin.x + size.x ||
                    p.z < origin.z || p.z > origin.z + size.z) continue;

                // Lowest visible point compared with the ground under it
                float ground = terrain.SampleHeight(p) + origin.y;
                float gap = box.min.y - ground;
                if (gap > 0.3f)
                {
                    Undo.RecordObject(item, "Fix Jungle");
                    item.position += Vector3.down * (gap + 0.05f);
                    lowered++;
                }
            }
        }

        EditorSceneManager.MarkAllScenesDirty();
        Debug.Log("Fix Jungle done. Lowered " + lowered + " floating objects, hid " +
                  hidden + " inside the temple.");
    }
}