using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TreeScatter : MonoBehaviour
{
    public Terrain terrain;
    public GameObject[] treePrefabs;
    public Transform[] keepClearAround;
    public Transform parentFolder;
    public Transform areaCenter;
    public float areaRadius = 90f;
    public int count = 40;
    public float clearMargin = 15f;
    public float minScale = 0.8f;
    public float maxScale = 1.3f;
    public float minHeight = 0f;
    public float maxSlope = 45f;

    [ContextMenu("Scatter Trees")]
    public void Scatter()
    {
        if (terrain == null || treePrefabs == null || treePrefabs.Length == 0)
        {
            Debug.LogWarning("Set the Terrain and Tree Prefabs first.");
            return;
        }

        List<Bounds> boxes = new List<Bounds>();
        foreach (Transform t in keepClearAround)
        {
            if (t == null) continue;
            foreach (Renderer r in t.GetComponentsInChildren<Renderer>())
            {
                Bounds b = r.bounds;
                b.Expand(clearMargin * 2f);
                boxes.Add(b);
            }
        }

        TerrainCollider col = terrain.GetComponent<TerrainCollider>();
        Vector3 tp = terrain.transform.position;
        Vector3 size = terrain.terrainData.size;
        int placed = 0, tries = 0;

        while (placed < count && tries < count * 200)
        {
            tries++;
            float x = tp.x + Random.value * size.x;
            float z = tp.z + Random.value * size.z;

            if (areaCenter != null)
            {
                Vector2 d = new Vector2(x - areaCenter.position.x, z - areaCenter.position.z);
                if (d.magnitude > areaRadius) continue;
            }

            bool blocked = false;
            foreach (Bounds b in boxes)
            {
                if (x > b.min.x && x < b.max.x && z > b.min.z && z < b.max.z)
                {
                    blocked = true;
                    break;
                }
            }
            if (blocked) continue;

            Ray ray = new Ray(new Vector3(x, tp.y + size.y + 50f, z), Vector3.down);
            RaycastHit hit;
            if (col == null || !col.Raycast(ray, out hit, size.y + 200f)) continue;

            if (hit.point.y - tp.y < minHeight) continue;
            if (Vector3.Angle(hit.normal, Vector3.up) > maxSlope) continue;

            GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];
            GameObject tree;
#if UNITY_EDITOR
            tree = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parentFolder);
            Undo.RegisterCreatedObjectUndo(tree, "Scatter Trees");
#else
            tree = Instantiate(prefab, parentFolder);
#endif
            tree.transform.position = hit.point;
            tree.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            tree.transform.localScale = Vector3.one * Random.Range(minScale, maxScale);
            placed++;
        }
        Debug.Log("Placed " + placed + " objects.");
    }
}