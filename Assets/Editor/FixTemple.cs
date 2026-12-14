using System.Linq;
using UnityEditor;
using UnityEngine;

public static class FixTemple
{
    const string Temple = "Environment/Temple/";
    const string CopyTag = "_AutoCopy";

    [MenuItem("Tools/Fix Temple Rooms")]
    static void Fix()
    {
        foreach (var name in new[] { "02_Corridor", "03_Puzzle_Chamber", "04_Guardian_Chamber" })
        {
            var room = GameObject.Find(Temple + name);
            if (room == null) { Debug.LogWarning(name + " not found"); continue; }
            Ground(room.transform);
        }
        BuildCorridorWalls();
        Debug.Log("Temple fixed. Ctrl+Z undoes it.");
    }

    // Lifts every piece that is partly under its room's floor
    static void Ground(Transform room)
    {
        var pieces = room.GetComponentsInChildren<Transform>()
            .Where(t => PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject)
                        && t.GetComponentInChildren<Renderer>() != null)
            .ToList();

        var floors = pieces.Where(t => t.name.Contains("Floor")).ToList();
        float floor = floors.Count > 0 ? floors.Max(t => B(t).max.y) : 0f;

        float lift = 0f;
        foreach (var t in pieces.Where(t => !t.name.Contains("Floor") && !t.name.Contains("Torch")))
        {
            float d = floor - B(t).min.y;
            if (d <= 0.05f) continue;
            Move(t, Vector3.up * d);
            lift = Mathf.Max(lift, d);
        }

        // Torches rise with the walls they sit on
        foreach (var t in pieces.Where(t => t.name.Contains("Torch")))
        {
            float d = Mathf.Max(lift, floor - B(t).min.y);
            if (d > 0.05f) Move(t, Vector3.up * d);
        }
    }

    // Repeats each corridor wall block end to end, from entrance to puzzle room
    static void BuildCorridorWalls()
    {
        var corridor = GameObject.Find(Temple + "02_Corridor");
        if (corridor == null) return;

        foreach (var old in corridor.GetComponentsInChildren<Transform>()
                     .Where(t => t.name.EndsWith(CopyTag)).ToList())
            Undo.DestroyObjectImmediate(old.gameObject);

        foreach (var side in new[] { "Corridor_Wall_Left", "Corridor_Wall_Right" })
        {
            var wall = corridor.transform.Find(side);
            if (wall == null) continue;

            var b = B(wall);
            if (b.size.x > b.size.z)
            {
                Undo.RecordObject(wall, "Fix Temple");
                wall.RotateAround(b.center, Vector3.up, 90f);
                b = B(wall);
            }

            float length = b.size.z;
            if (length < 0.5f) continue;

            const float start = 8f, end = 58f;
            Move(wall, Vector3.forward * (start - b.min.z));

            var source = PrefabUtility.GetCorrespondingObjectFromSource(wall.gameObject);
            int total = Mathf.Min(Mathf.CeilToInt((end - start) / length), 40);
            for (int i = 1; i < total; i++)
            {
                var copy = (GameObject)PrefabUtility.InstantiatePrefab(source, corridor.transform);
                copy.name = side + i + CopyTag;
                copy.transform.SetPositionAndRotation(
                    wall.position + Vector3.forward * length * i, wall.rotation);
                copy.transform.localScale = wall.localScale;
                Undo.RegisterCreatedObjectUndo(copy, "Fix Temple");
            }
        }
    }

    static Bounds B(Transform t)
    {
        var r = t.GetComponentsInChildren<Renderer>();
        var b = r[0].bounds;
        foreach (var x in r) b.Encapsulate(x.bounds);
        return b;
    }

    static void Move(Transform t, Vector3 delta)
    {
        Undo.RecordObject(t, "Fix Temple");
        t.position += delta;
    }
}