using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class TempleDetailer
{
    const string RootName = "Temple_Details";

    struct P
    {
        public string name; public float yaw, x, y, z;
        public P(string n, float yaw, float x, float y, float z) { name = n; this.yaw = yaw; this.x = x; this.y = y; this.z = z; }
    }

    // name, yaw, centre X, bottom Y, centre Z (world meters)
    static readonly P[] Items =
    {
        new P("Unique_Stack_A", 0f, -12.5f, 0.2f, 65.5f),
        new P("Unique_Stack_A", 0f, -12.5f, 0.2f, 84.5f),
        new P("Unique_Stack_A", 0f, 12.5f, 0.2f, 65.5f),
        new P("Unique_Stack_A", 0f, 12.5f, 0.2f, 84.5f),
        new P("6x6x.25_Floor_B", 0f, -8f, 0.2f, 68f),
        new P("6x6x.25_Floor_B", 0f, 8f, 0.2f, 68f),
        new P("6x6x.25_Floor_B", 0f, 0f, 0.2f, 83f),
        new P("6x6x.25_Floor_B", 0f, -3f, 0.2f, 104f),
        new P("6x6x.25_Floor_B", 0f, -3f, 0.2f, 110f),
        new P("6x6x.25_Floor_B", 0f, 3f, 0.2f, 104f),
        new P("6x6x.25_Floor_B", 0f, 3f, 0.2f, 110f),
        new P("6x6x.25_Floor_B", 0f, 0f, 0.7f, 107f),
        new P("Unique_Stack_B", 0f, -9.5f, 0.2f, 100f),
        new P("Unique_Stack_B", 0f, -9.5f, 0.2f, 114f),
        new P("Unique_Stack_B", 0f, 9.5f, 0.2f, 100f),
        new P("Unique_Stack_B", 0f, 9.5f, 0.2f, 114f),
        new P("Post_1A", 0f, -11f, 0.2f, 95f),
        new P("Bowl_1A", 0f, -11f, 2.45f, 95f),
        new P("Post_1A", 0f, -11f, 0.2f, 119f),
        new P("Bowl_1A", 0f, -11f, 2.45f, 119f),
        new P("Post_1A", 0f, 11f, 0.2f, 95f),
        new P("Bowl_1A", 0f, 11f, 2.45f, 95f),
        new P("Post_1A", 0f, 11f, 0.2f, 119f),
        new P("Bowl_1A", 0f, 11f, 2.45f, 119f),
        new P("Unique_Full_Railing_1", 90f, -5.5f, 0.2f, -21f),
        new P("Unique_Full_Railing_1", 90f, -5.5f, 0.2f, -16.5f),
        new P("Unique_Full_Railing_1", 90f, -5.5f, 0.2f, -12f),
        new P("Unique_Full_Railing_1", 90f, 5.5f, 0.2f, -21f),
        new P("Unique_Full_Railing_1", 90f, 5.5f, 0.2f, -16.5f),
        new P("Unique_Full_Railing_1", 90f, 5.5f, 0.2f, -12f),
        new P("Post_1A", 0f, -8f, 0.2f, -20f),
        new P("Bowl_1A", 0f, -8f, 2.45f, -20f),
        new P("Post_1A", 0f, -8f, 0.2f, -12f),
        new P("Bowl_1A", 0f, -8f, 2.45f, -12f),
        new P("Post_1A", 0f, 8f, 0.2f, -20f),
        new P("Bowl_1A", 0f, 8f, 2.45f, -20f),
        new P("Post_1A", 0f, 8f, 0.2f, -12f),
        new P("Bowl_1A", 0f, 8f, 2.45f, -12f),
        new P("Unique_Stack_C", 0f, -7.8f, 6.0f, 135.3f),
        new P("Unique_Stack_C", 0f, -7.8f, 6.0f, 144.3f),
        new P("Unique_Stack_C", 0f, 7.8f, 6.0f, 135.3f),
        new P("Unique_Stack_C", 0f, 7.8f, 6.0f, 144.3f),
    };

    // ---------------- helpers ----------------

    static GameObject Load(string name)
    {
        foreach (string guid in AssetDatabase.FindAssets(name + " t:Prefab"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) == name)
                return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
        Debug.LogError("[Vong Veng] Prefab not found: " + name + " (is the pack imported?)");
        return null;
    }

    static Bounds GetBounds(GameObject go)
    {
        Renderer[] rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.one);
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b;
    }

    static void PlaceAt(GameObject go, float cx, float bottomY, float cz)
    {
        Bounds b = GetBounds(go);
        go.transform.position += new Vector3(cx - b.center.x, bottomY - b.min.y, cz - b.center.z);
    }

    static Transform Child(Transform parent, string name)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    static void MarkDirty()
    {
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    // Copies every piece of an existing wall group upward, so the walls get taller with the same pieces and rotations.
    static void AddWallRows(string groupName, Transform parent, int extraRows)
    {
        GameObject group = GameObject.Find(groupName);
        if (group == null) { Debug.LogWarning("[Vong Veng] Wall group not found: " + groupName); return; }

        List<Transform> kids = new List<Transform>();
        foreach (Transform t in group.transform) kids.Add(t);
        if (kids.Count == 0) return;

        float h = GetBounds(kids[0].gameObject).size.y;
        Transform holder = Child(parent, groupName + "_ExtraRows");
        for (int r = 1; r <= extraRows; r++)
        {
            foreach (Transform k in kids)
            {
                GameObject src = PrefabUtility.GetCorrespondingObjectFromSource(k.gameObject);
                if (src == null) continue;
                GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(src, holder);
                go.transform.SetPositionAndRotation(k.position + Vector3.up * h * r, k.rotation);
                go.transform.localScale = k.lossyScale;
            }
        }
    }

    static void MakeGate(Transform parent)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = "Gate_Final";
        g.transform.SetParent(parent, false);
        g.transform.position = new Vector3(0f, 2.3f, 122.7f);
        g.transform.localScale = new Vector3(8f, 4.2f, 0.6f);

        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh != null)
        {
            Material m = new Material(sh);
            Color teal = new Color(0.11f, 0.62f, 0.46f);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", teal);
            m.color = teal;
            EnsureFolder("Assets/Environment/Materials");
            AssetDatabase.CreateAsset(m, AssetDatabase.GenerateUniqueAssetPath("Assets/Environment/Materials/Gate_Teal.mat"));
            g.GetComponent<Renderer>().sharedMaterial = m;
        }
    }

    static void MakeSpots(Transform parent)
    {
        Transform spots = Child(parent, "Spots");
        (string name, Vector3 pos)[] list =
        {
            ("Spot_GoldenKey",      new Vector3(6f, 0.7f, -16f)),
            ("Spot_Plate_1",        new Vector3(-8f, 0.7f, 68f)),
            ("Spot_Plate_2",        new Vector3(8f, 0.7f, 68f)),
            ("Spot_Plate_3",        new Vector3(0f, 0.7f, 83f)),
            ("Spot_Trap_1",         new Vector3(-4f, 0.2f, 70f)),
            ("Spot_Trap_2",         new Vector3(4f, 0.2f, 70f)),
            ("Spot_Trap_3",         new Vector3(-4f, 0.2f, 80f)),
            ("Spot_Trap_4",         new Vector3(4f, 0.2f, 80f)),
            ("Spot_SacredGem",      new Vector3(0f, 2.0f, 75f)),
            ("Spot_GuardianStatue", new Vector3(0f, 2.0f, 107f))
        };
        Texture2D icon = EditorGUIUtility.IconContent("sv_label_3").image as Texture2D;
        foreach (var s in list)
        {
            GameObject go = new GameObject(s.name);
            go.transform.SetParent(spots, false);
            go.transform.position = s.pos;
            if (icon != null) EditorGUIUtility.SetIconForObject(go, icon);
        }
    }

    // ---------------- menu ----------------

    [MenuItem("Vong Veng/Details/Add Temple Details")]
    public static void Add()
    {
        if (GameObject.Find(RootName) != null)
        {
            EditorUtility.DisplayDialog("Vong Veng", "Temple_Details already exists.\nRun 'Remove Temple Details' first.", "OK");
            return;
        }

        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Add Temple Details");

        // taller walls
        AddWallRows("Puzzle_Walls", root.transform, 1);
        AddWallRows("Guardian_Walls", root.transform, 2);

        // props from the pack
        Dictionary<string, GameObject> cache = new Dictionary<string, GameObject>();
        Transform props = Child(root.transform, "Props");
        int missing = 0;
        foreach (P p in Items)
        {
            if (!cache.ContainsKey(p.name)) cache[p.name] = Load(p.name);
            GameObject prefab = cache[p.name];
            if (prefab == null) { missing++; continue; }
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, props);
            go.transform.rotation = Quaternion.Euler(0f, p.yaw, 0f);
            PlaceAt(go, p.x, p.y, p.z);
        }

        MakeGate(root.transform);
        MakeSpots(root.transform);

        MarkDirty();
        Selection.activeGameObject = root;
        Debug.Log("[Vong Veng] Temple details added. Props: " + (Items.Length - missing) + "/" + Items.Length);
    }

    [MenuItem("Vong Veng/Details/Remove Temple Details")]
    public static void Remove()
    {
        GameObject root = GameObject.Find(RootName);
        if (root != null) Undo.DestroyObjectImmediate(root);
        MarkDirty();
        Debug.Log("[Vong Veng] Temple details removed.");
    }
}