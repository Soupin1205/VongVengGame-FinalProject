using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Put this file in Assets/Editor, then use the menu: Tools > Fit Temple To Level
// Nothing is deleted. Objects are only turned off.
public static class TempleFit
{
    [MenuItem("Tools/Fit Temple To Level")]
    static void Fit()
    {
        var temple = GameObject.Find("Temple_Build");
        if (temple == null)
        {
            Debug.LogError("Temple Fit: Temple_Build not found. Run Tools > Build Temple first.");
            return;
        }

        // 1. The new courtyard pieces overlap your own level, so turn them off
        foreach (var name in new[] { "Courtyard_Floor", "Courtyard_Path", "Courtyard_Pillars" })
        {
            var child = temple.transform.Find(name);
            if (child != null) TurnOff(child.gameObject);
        }

        // 2. Move the temple behind the Guardian Chamber, facing the player
        Undo.RecordObject(temple.transform, "Fit Temple");
        temple.transform.localScale = Vector3.one * 0.75f;
        temple.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        float ground = 0f;
        var terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain != null)
            ground = terrain.SampleHeight(new Vector3(0f, 0f, 145f)) + terrain.transform.position.y;
        temple.transform.position = new Vector3(0f, ground + 0.15f, 116f);

        // 3. Wall between the chamber and the temple, and doubled path tiles
        TurnOffPath("Environment/Temple/04_Guardian_Chamber/Guardian_Walls/Guardian_Wall_Back");
        TurnOffPath("Environment/Jungle/Courtyard/Courtyard_Path/Courtyard_Path_05");
        TurnOffPath("Environment/Jungle/Courtyard/Courtyard_Path/Courtyard_Path_06");

        // 4. Clear jungle objects standing inside the temple
        var renderers = temple.GetComponentsInChildren<Renderer>();
        var area = renderers[0].bounds;
        foreach (var r in renderers) area.Encapsulate(r.bounds);
        area.Expand(4f);

        int cleared = 0;
        foreach (var folder in new[] { "Plants", "Trees", "Rocks" })
        {
            var group = GameObject.Find("Environment/Jungle/" + folder);
            if (group == null) continue;
            foreach (Transform item in group.transform)
            {
                var p = item.position;
                if (item.gameObject.activeSelf &&
                    p.x > area.min.x && p.x < area.max.x && p.z > area.min.z && p.z < area.max.z)
                {
                    TurnOff(item.gameObject);
                    cleared++;
                }
            }
        }

        // 5. Brighter light, and fog that does not hide the temple
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.62f, 0.72f, 0.66f);
        RenderSettings.fogStartDistance = 60f;
        RenderSettings.fogEndDistance = 320f;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.62f, 0.70f);
        RenderSettings.ambientEquatorColor = new Color(0.42f, 0.45f, 0.38f);
        RenderSettings.ambientGroundColor = new Color(0.22f, 0.20f, 0.16f);

        var sun = GameObject.Find("Directional Light");
        if (sun != null && sun.TryGetComponent<Light>(out var light))
        {
            Undo.RecordObject(light, "Fit Temple");
            Undo.RecordObject(sun.transform, "Fit Temple");
            light.intensity = 1.4f;
            light.color = new Color(1f, 0.92f, 0.78f);
            sun.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
        }

        EditorSceneManager.MarkSceneDirty(temple.scene);
        Selection.activeGameObject = temple;
        Debug.Log("Temple Fit done. Turned off " + cleared + " jungle objects inside the temple.");
    }

    static void TurnOffPath(string path)
    {
        var go = GameObject.Find(path);
        if (go != null) TurnOff(go);
    }

    static void TurnOff(GameObject go)
    {
        Undo.RecordObject(go, "Fit Temple");
        go.SetActive(false);
    }
}