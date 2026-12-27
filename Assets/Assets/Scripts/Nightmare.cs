using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Started by Adventure. Adds a lantern, a memory bridge, falling stones,
// sudden blackouts with watching eyes, and glowing blocks.
public class Nightmare : MonoBehaviour
{
    const float Floor = 0.25f;

    Transform player;
    Material stoneMat;
    Vector3 lastPos, speed;
    float safeUntil, nextRock, nextBlackout, nextShock, showUntil;
    bool bridgeSeen;

    readonly List<Renderer> tiles = new List<Renderer>();
    readonly List<Vector3> tilePos = new List<Vector3>();
    readonly List<bool> tileSafe = new List<bool>();
    readonly List<float> flashUntil = new List<float>();

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        GameObject sample = GameObject.Find("Block1");
        if (sample != null) stoneMat = sample.GetComponent<Renderer>().sharedMaterial;
        lastPos = player.position;
        nextRock = Time.time + 12f;
        nextBlackout = Time.time + 25f;

        BuildLantern();
        BuildBridge();
        GlowBlocks();
    }

    // ---------- the player's lantern: you only see a little ----------
    void BuildLantern()
    {
        GameObject lantern = new GameObject("Lantern");
        lantern.transform.SetParent(player, false);
        lantern.transform.localPosition = new Vector3(0, 1.8f, 0.4f);
        Light l = lantern.AddComponent<Light>();
        l.color = new Color(1f, 0.65f, 0.35f);
        l.intensity = 3.5f;
        l.range = 11f;
        lantern.AddComponent<Flicker>();
    }

    void BuildCorridorTorches()
    {
        for (int k = 0; k < 5; k++)
        {
            float side = k % 2 == 0 ? -3.1f : 3.1f;
            Vector3 spot = new Vector3(side, 2.2f, 26 + k * 8);
            Make(PrimitiveType.Sphere, spot, new Vector3(0.3f, 0.45f, 0.3f), new Color(1f, 0.35f, 0.05f), true);
            Light fire = AddLight(spot, new Color(1f, 0.5f, 0.15f), 3f, 9f);
            fire.gameObject.AddComponent<Flicker>();
        }
    }

    void GlowBlocks()   // moving blocks glow dark red so they stay visible
    {
        foreach (MovingBlock block in FindObjectsByType<MovingBlock>(FindObjectsSortMode.None))
        {
            Renderer r = block.GetComponent<Renderer>();
            if (r == null) continue;
            r.material.DisableKeyword("_EMISSION");
            r.material.color = new Color(0.62f, 0.55f, 0.5f);   // plain old stone

            Vector3 p = block.transform.position;
            Transform cap = Make(PrimitiveType.Cube, p + Vector3.up * 0.56f, new Vector3(1.7f, 0.12f, 1.7f), Color.gray);
            Skin(cap, new Color(0.38f, 0.34f, 0.32f));
            cap.SetParent(block.transform, true);
            Transform plinth = Make(PrimitiveType.Cube, p + Vector3.down * 0.42f, new Vector3(1.7f, 0.16f, 1.7f), Color.gray);
            Skin(plinth, new Color(0.38f, 0.34f, 0.32f));
            plinth.SetParent(block.transform, true);
            for (int bar = 0; bar < 2; bar++)   // a dull red warning rune on top
            {
                Transform rune = Make(PrimitiveType.Cube, p + Vector3.up * 0.63f, new Vector3(1.2f, 0.02f, 0.1f), new Color(0.5f, 0.03f, 0.02f), true);
                rune.rotation = Quaternion.Euler(0, bar * 90, 0);
                rune.SetParent(block.transform, true);
            }
        }
    }

    // ---------- memory bridge: remember the safe tiles ----------
    void BuildBridge()
    {
        for (int row = 0; row < 4; row++)
        {
            int safeColumn = Random.Range(0, 3);
            for (int c = 0; c < 3; c++)
            {
                Vector3 p = new Vector3((c - 1) * 2.3f, Floor + 0.04f, 22 + row * 2.5f);
                Transform t = Make(PrimitiveType.Cube, p, new Vector3(2.1f, 0.08f, 2.1f), new Color(0.07f, 0.06f, 0.07f), true);
                Skin(t, new Color(0.5f, 0.52f, 0.58f));   // cool gray temple stone, different from the brown floor
                Material tm = t.GetComponent<Renderer>().material;
                tm.mainTextureScale = Vector2.one;    // the stone material may be zoomed in, which also zooms the rune
                tm.mainTextureOffset = Vector2.zero;
                tm.EnableKeyword("_EMISSION");
                tm.SetTexture("_EmissionMap", Rune());
                tiles.Add(t.GetComponent<Renderer>());
                tilePos.Add(p);
                tileSafe.Add(c == safeColumn);
                flashUntil.Add(0f);
            }
        }
    }

    void ShowBridge()
    {
        showUntil = Time.time + 3.5f;
        Say("Remember the green tiles. They will fade!");
    }

    void UpdateBridge()
    {
        if (!bridgeSeen && player.position.z > 20.3f && player.position.z < 22.5f && Mathf.Abs(player.position.x) < 4.5f)
        {
            bridgeSeen = true;
            ShowBridge();
        }

        bool showing = Time.time < showUntil;
        for (int i = 0; i < tiles.Count; i++)
        {
            Color glow = Color.black;
            if (showing && tileSafe[i]) glow = new Color(0.1f, 1f, 0.3f);
            if (Time.time < flashUntil[i]) glow = new Color(1f, 0.05f, 0.02f);
            tiles[i].material.SetColor("_EmissionColor", glow);
            tiles[i].material.color = new Color(0.5f, 0.52f, 0.58f) + glow * 0.12f;

            Vector3 gap = player.position - tilePos[i];
            bool on = Mathf.Abs(gap.x) < 1.05f && Mathf.Abs(gap.z) < 1.05f && player.position.y < Floor + 0.6f;
            if (on && !tileSafe[i] && Time.time > nextShock)
            {
                nextShock = Time.time + 1.2f;
                flashUntil[i] = Time.time + 0.8f;
                Hit(5, "Shock! Wrong tile.");
                ShowBridge();
            }
        }
    }

    // ---------- falling stones ----------
    IEnumerator DropRock(Vector3 spot)
    {
        spot.y = Floor + 0.04f;
        Transform warning = Make(PrimitiveType.Cylinder, spot + Vector3.up * 0.12f, new Vector3(2.2f, 0.02f, 2.2f), new Color(0.12f, 0.02f, 0.02f), true);
        Material wm = warning.GetComponent<Renderer>().material;
        wm.SetTexture("_EmissionMap", Rune());
        wm.SetColor("_EmissionColor", new Color(1f, 0.1f, 0.03f) * 2.2f);
        Transform rock = Make(PrimitiveType.Sphere, spot + Vector3.up * 10f, new Vector3(1f, 0.75f, 0.85f), new Color(0.3f, 0.26f, 0.22f));
        rock.rotation = Random.rotation;
        Skin(rock, new Color(0.45f, 0.42f, 0.4f));
        for (int c = 0; c < 2; c++)   // small broken pieces
        {
            Transform chunk = Make(PrimitiveType.Sphere, rock.position + new Vector3(c == 0 ? 0.6f : -0.5f, -0.2f, c == 0 ? 0.2f : -0.3f), Vector3.one * 0.4f, Color.gray);
            Skin(chunk, new Color(0.4f, 0.38f, 0.36f));
            chunk.SetParent(rock, true);
        }

        for (float wait = 0; wait < 1.3f; wait += Time.deltaTime)   // the red rune spins and shrinks
        {
            warning.Rotate(0, 140 * Time.deltaTime, 0);
            warning.localScale = new Vector3(2.2f - wait * 0.5f, 0.02f, 2.2f - wait * 0.5f);
            yield return null;
        }

        Vector3 from = rock.position;
        Vector3 to = spot + Vector3.up * 0.4f;
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.25f)
        {
            rock.position = Vector3.Lerp(from, to, t);
            yield return null;
        }
        rock.position = to;
        GameSounds.RockLanded();

        Vector3 gap = player.position - spot;
        gap.y = 0;
        if (gap.magnitude < 1.2f && player.position.y < Floor + 1.2f) Hit(6, "Crushed by a falling stone!");

        Destroy(warning.gameObject);
        yield return new WaitForSeconds(1.5f);
        Destroy(rock.gameObject);
    }

    // ---------- blackout: torches die and eyes watch you ----------
    IEnumerator Blackout()
    {
        Say("The torches are dying...");
        yield return new WaitForSeconds(1f);

        Flicker.Dim = 0.03f;
        Vector3 ahead = Camera.main != null ? Camera.main.transform.forward : player.forward;
        ahead.y = 0;
        Vector3 spot = player.position + ahead.normalized * 7f + Vector3.up * 1.7f;
        Transform eyeA = Make(PrimitiveType.Sphere, spot + Vector3.left * 0.2f, Vector3.one * 0.18f, Color.red, true);
        Transform eyeB = Make(PrimitiveType.Sphere, spot + Vector3.right * 0.2f, Vector3.one * 0.18f, Color.red, true);

        yield return new WaitForSeconds(3.5f);

        Flicker.Dim = 1f;
        Destroy(eyeA.gameObject);
        Destroy(eyeB.gameObject);
    }

    void Update()
    {
        Vector3 move = (player.position - lastPos) / Mathf.Max(Time.deltaTime, 0.0001f);
        speed = Vector3.Lerp(speed, move, 0.2f);
        lastPos = player.position;

        UpdateBridge();

        bool inCorridor = (player.position.z > 21f && player.position.z < 58f && Mathf.Abs(player.position.x) < 4.5f)
                       || (player.position.z > 93f && player.position.z < 121f && Mathf.Abs(player.position.x) < 14f && player.position.y < 50f);
        if (inCorridor && Time.time > nextRock)
        {
            nextRock = Time.time + Random.Range(2.5f, 4f);
            Vector3 ahead = new Vector3(speed.x, 0, speed.z) * 0.9f;
            StartCoroutine(DropRock(player.position + ahead));
        }

        if (Time.time > nextBlackout && player.position.y < 50f)
        {
            nextBlackout = Time.time + Random.Range(25f, 40f);
            StartCoroutine(Blackout());
        }
    }

    // ---------- helpers ----------
    static Texture2D runeTexture;

    // draws a carved-looking circle rune with code, so no picture file is needed
    public static Texture2D Rune()
    {
        if (runeTexture != null) return runeTexture;
        int size = 128;
        runeTexture = new Texture2D(size, size, TextureFormat.RGBA32, true);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size * 2f - 1f;
                float v = (y + 0.5f) / size * 2f - 1f;
                float r = Mathf.Sqrt(u * u + v * v);
                float edge = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v));
                float angle = Mathf.Atan2(v, u);
                bool on = (edge > 0.86f && edge < 0.93f)
                       || Mathf.Abs(r - 0.62f) < 0.04f
                       || Mathf.Abs(r - 0.3f) < 0.035f
                       || r < 0.08f
                       || (r > 0.3f && r < 0.62f && Mathf.Abs(Mathf.Sin(angle * 4f)) < 0.07f);
                runeTexture.SetPixel(x, y, on ? Color.white : Color.black);
            }
        runeTexture.wrapMode = TextureWrapMode.Clamp;
        runeTexture.Apply();
        return runeTexture;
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
            m.SetColor("_EmissionColor", color == Color.black ? Color.black : color);
        }
        return part.transform;
    }

    Light AddLight(Vector3 position, Color color, float power, float range)
    {
        Light light = new GameObject("TorchLight").AddComponent<Light>();
        light.transform.position = position;
        light.color = color;
        light.intensity = power;
        light.range = range;
        return light;
    }

    void Say(string text)
    {
        if (GameManager.Instance != null) GameManager.Instance.Say(text);
    }

    void Hit(int damage, string text)
    {
        if (Time.time < safeUntil || GameManager.Instance == null) return;
        safeUntil = Time.time + 1.5f;
        GameManager.Instance.Damage(damage);
        GameManager.Instance.Say(text + "  -" + damage);
    }
}