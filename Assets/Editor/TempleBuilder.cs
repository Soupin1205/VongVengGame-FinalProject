using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Put this file in Assets/Editor, then use the menu: Tools > Build Temple
public static class TempleBuilder
{
    struct P
    {
        public string group, prefab; public float x, bottom, z, yaw;
        public P(string g, string n, float x, float b, float z, float yaw)
        { group = g; prefab = n; this.x = x; bottom = b; this.z = z; this.yaw = yaw; }
    }

    // x and z are the centre of the piece, bottom is the height of its lowest point
    static readonly P[] Layout =
    {
        new P("Courtyard_Floor", "8x8x.25_Floor_A", -8f, -0.75f, -8f, 0),
        new P("Courtyard_Floor", "8x8x.25_Floor_A", 0f, -0.75f, -8f, 0),
        new P("Courtyard_Floor", "8x8x.25_Floor_A", 8f, -0.75f, -8f, 0),
        new P("Courtyard_Floor", "8x8x.25_Floor_A", -8f, -0.75f, -16f, 0),
        new P("Courtyard_Floor", "8x8x.25_Floor_A", 0f, -0.75f, -16f, 0),
        new P("Courtyard_Floor", "8x8x.25_Floor_A", 8f, -0.75f, -16f, 0),
        new P("Courtyard_Floor", "8x8x.25_Floor_A", -8f, -0.75f, -24f, 0),
        new P("Courtyard_Floor", "8x8x.25_Floor_A", 0f, -0.75f, -24f, 0),
        new P("Courtyard_Floor", "8x8x.25_Floor_A", 8f, -0.75f, -24f, 0),
        new P("Courtyard_Path", "8x8x.25_Floor_A", 0f, -0.75f, 0f, 0),
        new P("Courtyard_Path", "8x8x.25_Floor_A", 0f, -0.75f, 8f, 0),
        new P("Courtyard_Path", "8x8x.25_Floor_A", 0f, -0.75f, 16f, 0),
        new P("Courtyard_Path", "8x8x.25_Floor_A", 0f, -0.75f, 24f, 0),
        new P("Temple_Stairs", "Temple_Stairs_Entrance_1A", 0f, -0.25f, -31.15f, 0),
        new P("Temple_Base", "Basic_Wall_1A", -10f, -0.25f, -34.8f, 0),
        new P("Temple_Base", "Basic_Wall_1A", -10f, -0.25f, -57.8f, 180),
        new P("Temple_Base", "Basic_Wall_1A", -6f, -0.25f, -34.8f, 0),
        new P("Temple_Base", "Basic_Wall_1A", -6f, -0.25f, -57.8f, 180),
        new P("Temple_Base", "Basic_Wall_1A", -2f, -0.25f, -34.8f, 0),
        new P("Temple_Base", "Basic_Wall_1A", -2f, -0.25f, -57.8f, 180),
        new P("Temple_Base", "Basic_Wall_1A", 2f, -0.25f, -34.8f, 0),
        new P("Temple_Base", "Basic_Wall_1A", 2f, -0.25f, -57.8f, 180),
        new P("Temple_Base", "Basic_Wall_1A", 6f, -0.25f, -34.8f, 0),
        new P("Temple_Base", "Basic_Wall_1A", 6f, -0.25f, -57.8f, 180),
        new P("Temple_Base", "Basic_Wall_1A", 10f, -0.25f, -34.8f, 0),
        new P("Temple_Base", "Basic_Wall_1A", 10f, -0.25f, -57.8f, 180),
        new P("Temple_Base", "Basic_Wall_1A", -11.5f, -0.25f, -36.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", 11.5f, -0.25f, -36.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", -11.5f, -0.25f, -40.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", 11.5f, -0.25f, -40.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", -11.5f, -0.25f, -44.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", 11.5f, -0.25f, -44.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", -11.5f, -0.25f, -48.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", 11.5f, -0.25f, -48.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", -11.5f, -0.25f, -52.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", 11.5f, -0.25f, -52.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", -11.5f, -0.25f, -56.3f, 90),
        new P("Temple_Base", "Basic_Wall_1A", 11.5f, -0.25f, -56.3f, 90),
        new P("Temple_Base", "8x8x.25_Floor_A", -8f, 3.27f, -38.3f, 0),
        new P("Temple_Base", "8x8x.25_Floor_A", -8f, 3.27f, -46.3f, 0),
        new P("Temple_Base", "8x8x.25_Floor_A", -8f, 3.27f, -54.3f, 0),
        new P("Temple_Base", "8x8x.25_Floor_A", 0f, 3.27f, -38.3f, 0),
        new P("Temple_Base", "8x8x.25_Floor_A", 0f, 3.27f, -46.3f, 0),
        new P("Temple_Base", "8x8x.25_Floor_A", 0f, 3.27f, -54.3f, 0),
        new P("Temple_Base", "8x8x.25_Floor_A", 8f, 3.27f, -38.3f, 0),
        new P("Temple_Base", "8x8x.25_Floor_A", 8f, 3.27f, -46.3f, 0),
        new P("Temple_Base", "8x8x.25_Floor_A", 8f, 3.27f, -54.3f, 0),
        new P("Temple_Stairs", "Temple_Stairs_Entrance_1A", 0f, 3.75f, -39.15f, 0),
        new P("Temple_Upper", "Basic_Wall_1A", -10f, 3.75f, -42.8f, 0),
        new P("Temple_Upper", "Basic_Wall_1A", -10f, 3.75f, -57.8f, 180),
        new P("Temple_Upper", "Basic_Wall_1A", -6f, 3.75f, -42.8f, 0),
        new P("Temple_Upper", "Basic_Wall_1A", -6f, 3.75f, -57.8f, 180),
        new P("Temple_Upper", "Basic_Wall_1A", -2f, 3.75f, -42.8f, 0),
        new P("Temple_Upper", "Basic_Wall_1A", -2f, 3.75f, -57.8f, 180),
        new P("Temple_Upper", "Basic_Wall_1A", 2f, 3.75f, -42.8f, 0),
        new P("Temple_Upper", "Basic_Wall_1A", 2f, 3.75f, -57.8f, 180),
        new P("Temple_Upper", "Basic_Wall_1A", 6f, 3.75f, -42.8f, 0),
        new P("Temple_Upper", "Basic_Wall_1A", 6f, 3.75f, -57.8f, 180),
        new P("Temple_Upper", "Basic_Wall_1A", 10f, 3.75f, -42.8f, 0),
        new P("Temple_Upper", "Basic_Wall_1A", 10f, 3.75f, -57.8f, 180),
        new P("Temple_Upper", "Basic_Wall_1A", -11.5f, 3.75f, -44.3f, 90),
        new P("Temple_Upper", "Basic_Wall_1A", 11.5f, 3.75f, -44.3f, 90),
        new P("Temple_Upper", "Basic_Wall_1A", -11.5f, 3.75f, -48.3f, 90),
        new P("Temple_Upper", "Basic_Wall_1A", 11.5f, 3.75f, -48.3f, 90),
        new P("Temple_Upper", "Basic_Wall_1A", -11.5f, 3.75f, -52.3f, 90),
        new P("Temple_Upper", "Basic_Wall_1A", 11.5f, 3.75f, -52.3f, 90),
        new P("Temple_Upper", "Basic_Wall_1A", -11.5f, 3.75f, -56.3f, 90),
        new P("Temple_Upper", "Basic_Wall_1A", 11.5f, 3.75f, -56.3f, 90),
        new P("Temple_Upper", "8x8x.25_Floor_A", -8f, 7.27f, -46.3f, 0),
        new P("Temple_Upper", "8x8x.25_Floor_A", -8f, 7.27f, -54.3f, 0),
        new P("Temple_Upper", "8x8x.25_Floor_A", 0f, 7.27f, -46.3f, 0),
        new P("Temple_Upper", "8x8x.25_Floor_A", 0f, 7.27f, -54.3f, 0),
        new P("Temple_Upper", "8x8x.25_Floor_A", 8f, 7.27f, -46.3f, 0),
        new P("Temple_Upper", "8x8x.25_Floor_A", 8f, 7.27f, -54.3f, 0),
        new P("Temple_Shrine", "Entrance_1A", 0f, 7.75f, -50.3f, 0),
        new P("Temple_Torches", "Torch_Post_1A", -11f, -0.25f, -27f, 0),
        new P("Temple_Torches", "Torch_Post_1A", -11f, 3.75f, -35.8f, 0),
        new P("Temple_Torches", "Torch_Post_1A", 11f, -0.25f, -27f, 0),
        new P("Temple_Torches", "Torch_Post_1A", 11f, 3.75f, -35.8f, 0),
        new P("Courtyard_Pillars", "Basic_Pillar_1A", -11f, -0.25f, -8f, 0),
        new P("Courtyard_Pillars", "Basic_Pillar_1A", -11f, -0.25f, -18f, 0),
        new P("Courtyard_Pillars", "Basic_Pillar_1A", 11f, -0.25f, -8f, 0),
        new P("Courtyard_Pillars", "Basic_Pillar_1A", 11f, -0.25f, -18f, 0),
    };

    [MenuItem("Tools/Build Temple")]
    static void Build()
    {
        var prefabs = new Dictionary<string, GameObject>();
        foreach (var piece in Layout)
        {
            if (prefabs.ContainsKey(piece.prefab)) continue;
            var found = Find(piece.prefab);
            if (found == null)
            {
                Debug.LogError("Temple Builder: prefab not found: " + piece.prefab);
                return;
            }
            prefabs.Add(piece.prefab, found);
        }

        var old = GameObject.Find("Temple_Build");
        if (old != null) Undo.DestroyObjectImmediate(old);

        var root = new GameObject("Temple_Build");
        Undo.RegisterCreatedObjectUndo(root, "Build Temple");
        var groups = new Dictionary<string, Transform>();

        foreach (var piece in Layout)
        {
            if (!groups.TryGetValue(piece.group, out var parent))
            {
                parent = new GameObject(piece.group).transform;
                parent.SetParent(root.transform, false);
                groups.Add(piece.group, parent);
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[piece.prefab], parent);
            go.transform.rotation = Quaternion.Euler(0, piece.yaw, 0) * go.transform.rotation;

            // Place by the visible shape, so the prefab's pivot point does not matter
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) continue;
            var bounds = renderers[0].bounds;
            foreach (var r in renderers) bounds.Encapsulate(r.bounds);
            var current = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            go.transform.position += new Vector3(piece.x, piece.bottom, piece.z) - current;
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Selection.activeGameObject = root;
    }

    static GameObject Find(string name)
    {
        foreach (var guid in AssetDatabase.FindAssets(name + " t:Prefab"))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) == name)
                return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
        return null;
    }
}