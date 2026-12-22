using System.Collections.Generic;
using UnityEngine;

// Add to ONE empty object. It builds all the new traps when you press Play.
public class TrapMaker : MonoBehaviour
{
    public float floorY = 0.25f;

    Transform player, boulder, pivot, ball;
    Material stoneMat;
    GameObject firePrefab;
    float fireSize = 1f;
    readonly List<Transform> flames = new List<Transform>();
    readonly List<Vector3> pools = new List<Vector3>();
    float safeUntil;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        GameObject sample = GameObject.Find("Block1");
        if (sample != null) stoneMat = sample.GetComponent<Renderer>().sharedMaterial;
        Adventure adventure = FindFirstObjectByType<Adventure>();
        if (adventure != null) { firePrefab = adventure.firePrefab; fireSize = adventure.fireSize; }

        // 1. Fire jets (orange) at the start of the puzzle room
        for (int i = 0; i < 5; i++)
        {
            float x = -4 + i * 2;
            Make(PrimitiveType.Cube, new Vector3(x, floorY + 0.03f, 64), new Vector3(1.1f, 0.06f, 1.1f), new Color(0.1f, 0.08f, 0.08f));
            if (firePrefab != null)
            {
                GameObject jet = Instantiate(firePrefab, new Vector3(x, floorY, 64), Quaternion.identity);
                jet.SetActive(false);
                flames.Add(jet.transform);
            }
            else flames.Add(Make(PrimitiveType.Cylinder, new Vector3(x, floorY, 64), Vector3.zero, new Color(1f, 0.45f, 0f), true));
        }

        // 2. Rolling boulder (brown) before the guardian door
        boulder = Make(PrimitiveType.Sphere, new Vector3(0, floorY + 1.2f, 86), Vector3.one * 2.4f, new Color(0.45f, 0.25f, 0.1f));
        Skin(boulder, new Color(0.55f, 0.5f, 0.45f));
        for (int i = 0; i < 3; i++)   // stripes, so you can see it roll
        {
            Transform stripe = Make(PrimitiveType.Cylinder, boulder.position, new Vector3(2.45f, 0.08f, 2.45f), new Color(0.22f, 0.1f, 0.05f));
            stripe.rotation = Quaternion.Euler(i == 0 ? 90 : 0, 0, i == 1 ? 90 : 0);
            stripe.SetParent(boulder, true);
        }

        // 3. Swinging ball (red) at the end of the corridor
        pivot = new GameObject("SwingPivot").transform;
        pivot.position = new Vector3(0, 4.5f, 54);
        Make(PrimitiveType.Cube, new Vector3(0, 2.65f, 54), new Vector3(0.12f, 3.7f, 0.12f), new Color(0.8f, 0.6f, 0.2f)).SetParent(pivot, true);
        ball = Make(PrimitiveType.Sphere, new Vector3(0, 0.8f, 54), Vector3.one * 1.4f, new Color(0.14f, 0.14f, 0.16f));
        Renderer rust = ball.GetComponent<Renderer>();
        rust.material.EnableKeyword("_EMISSION");
        rust.material.SetColor("_EmissionColor", new Color(0.35f, 0.04f, 0.02f));
        ball.SetParent(pivot, true);

        // 4. Poison pools (green) in the puzzle room
        pools.Add(new Vector3(-6, floorY, 82));
        pools.Add(new Vector3(0, floorY, 80));
        pools.Add(new Vector3(6, floorY, 82));
        foreach (Vector3 p in pools)
        {
            Transform pool = Make(PrimitiveType.Cylinder, p + Vector3.up * 0.04f, new Vector3(3f, 0.02f, 3f), new Color(0.04f, 0.1f, 0.03f), true);
            Material pm = pool.GetComponent<Renderer>().material;
            pm.SetTexture("_EmissionMap", Nightmare.Rune());
            pm.SetColor("_EmissionColor", new Color(0.2f, 1f, 0.3f) * 1.6f);
        }

        // make your moving blocks easier to see
        foreach (MovingBlock block in FindObjectsByType<MovingBlock>(FindObjectsSortMode.None))
            block.GetComponent<Renderer>().material.color = new Color(0.7f, 0.62f, 0.58f);
    }

    void Skin(Transform part, Color tint)
    {
        if (stoneMat == null) return;
        Material m = new Material(stoneMat);
        m.color = tint;
        m.DisableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", Color.black);
        part.GetComponent<Renderer>().material = m;
    }

    Transform Make(PrimitiveType type, Vector3 position, Vector3 size, Color color, bool glow = false)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        Destroy(part.GetComponent<Collider>());
        part.transform.position = position;
        part.transform.localScale = size;
        Material m = part.GetComponent<Renderer>().material;
        m.color = color;
        if (glow)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color);
        }
        return part.transform;
    }

    void Update()
    {
        Vector3 body = player.position + Vector3.up * 0.9f;

        // fire: small flame = warning, big flame = danger
        for (int i = 0; i < flames.Count; i++)
        {
            float t = (Time.time + (i % 2) * 1.5f) % 3f;
            float height = t < 1.4f ? 0f : t < 2f ? 0.3f : 2.5f;
            Transform f = flames[i];
            if (firePrefab != null)
            {
                bool lit = height > 0f;
                if (f.gameObject.activeSelf != lit) f.gameObject.SetActive(lit);
                f.localScale = Vector3.one * fireSize * (height > 1f ? 2.2f : 0.7f);
            }
            else
            {
                f.localScale = height == 0f ? Vector3.zero : new Vector3(0.9f, height / 2f, 0.9f);
                f.position = new Vector3(f.position.x, floorY + height / 2f, f.position.z);
            }
            if (height > 1f && Flat(player.position, f.position) < 0.7f && player.position.y < 2.7f)
                Hit(5, "Fire!");
        }

        // boulder
        float x = Mathf.PingPong(Time.time * 7f, 24f) - 12f;
        float moved = x - boulder.position.x;
        boulder.position = new Vector3(x, boulder.position.y, boulder.position.z);
        boulder.Rotate(Vector3.back, moved / 1.2f * Mathf.Rad2Deg, Space.World);
        if (Vector3.Distance(body, boulder.position) < 1.6f) Hit(10, "Crushed by the boulder!");

        // swinging ball
        pivot.rotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 2f) * 55f);
        if (Vector3.Distance(body, ball.position) < 1.1f) Hit(8, "Hit by the swinging ball!");

        // poison
        foreach (Vector3 p in pools)
            if (Flat(player.position, p) < 1.4f && player.position.y < floorY + 0.3f)
                Hit(2, "Poison! Jump out!");
    }

    static float Flat(Vector3 a, Vector3 b)
    {
        a.y = b.y;
        return Vector3.Distance(a, b);
    }

    void Hit(int damage, string text)
    {
        if (Time.time < safeUntil || GameManager.Instance == null) return;
        safeUntil = Time.time + 1.5f;
        GameManager.Instance.Damage(damage);
        GameManager.Instance.Say(text + "  -" + damage);
    }
}