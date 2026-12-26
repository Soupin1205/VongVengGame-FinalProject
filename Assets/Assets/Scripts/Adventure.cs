using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Add to ONE empty object. Everything is built when you press Play.
public class Adventure : MonoBehaviour
{
    [Header("Drag Asset Store prefabs here (optional)")]
    public GameObject jarPrefab;
    public GameObject hammerPrefab;
    public GameObject firePrefab;
    public GameObject spikePrefab;
    public float jarSize = 1f, hammerSize = 1f, fireSize = 1f, spikeSize = 1f;

    Transform player, sweeper, hammer, rune, portal;
    Material templeMat;
    Transform keyFlame, portalRing;
    GameObject gateObject;
    float nextGateHint;
    bool allFoundHint;
    readonly List<Transform> waveJets = new List<Transform>();
    readonly List<Vector3> waveBase = new List<Vector3>();
    readonly List<float> waveDelay = new List<float>();
    GameObject key, fake;
    readonly List<Transform> jars = new List<Transform>();
    readonly Transform[] plates = new Transform[4];
    readonly Light[] plateLights = new Light[4];
    readonly Renderer[] plateGlow = new Renderer[4];
    readonly Color[] colors = { Color.red, new Color(0.1f, 0.4f, 1f), Color.green, Color.yellow };
    readonly List<int> order = new List<int>();

    int keyJar, step, lastPlate = -1;
    bool hasHammer, cursed, hasRune, showing;
    float safeUntil;
    Vector3 returnPoint;
    readonly Vector3 room = new Vector3(200, 100, 0);   // the secret Curse Room

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        gateObject = GameObject.Find("Gate_Final");
        GameObject sample = GameObject.Find("Block1");
        if (sample != null) templeMat = sample.GetComponent<Renderer>().sharedMaterial;
        Say("Find the glowing hammer in the courtyard. Press E near things.");
        Atmosphere();
        BuildKeyHunt();
        MarkSpikeTraps();
        BuildCurseRoom();
        BuildSweeper();
        BuildGauntlet();
        gameObject.AddComponent<Nightmare>();

        fake = GameObject.Find("FakeGem");
        if (fake != null)
            foreach (MonoBehaviour c in fake.GetComponents<MonoBehaviour>())
                if (c.GetType().Name == "FakeTreasure") c.enabled = false;
    }

    // ---------- 1. hammer and jars ----------
    void BuildKeyHunt()
    {
        key = GameObject.Find("Golden Key");
        if (key == null) return;
        key.SetActive(false);

        Vector3[] spots = { new Vector3(-6, 3, -20), new Vector3(-2, 3, -12), new Vector3(3, 3, -22),
                            new Vector3(8, 3, -10), new Vector3(-9, 3, -14) };
        keyJar = Random.Range(0, spots.Length);
        for (int n = 0; n < spots.Length; n++)
        {
            Transform jar;
            if (jarPrefab != null)
            {
                jar = Instantiate(jarPrefab, OnFloor(spots[n], 0f), Quaternion.Euler(0, Random.Range(0, 360), 0)).transform;
                jar.localScale *= jarSize;
            }
            else
            {
                jar = Make(PrimitiveType.Capsule, OnFloor(spots[n], 0.7f), new Vector3(1f, 0.7f, 1f), new Color(0.35f, 0.18f, 0.1f));
                Make(PrimitiveType.Cylinder, jar.position + Vector3.up * 0.7f, new Vector3(0.7f, 0.08f, 0.7f), new Color(0.25f, 0.2f, 0.12f)).SetParent(jar, true);
            }
            // only the jar that hides the key has a small fire burning beside it
            if (n == keyJar) keyFlame = AddFire(jar.position + Vector3.right * 0.9f, 0.4f, false);
            jars.Add(jar);
        }

        // the hammer is hidden far from the jars
        if (hammerPrefab != null)
        {
            hammer = Instantiate(hammerPrefab, OnFloor(new Vector3(10, 3, -25), 0.3f), Quaternion.identity).transform;
            hammer.localScale *= hammerSize;
        }
        else
        {
            hammer = new GameObject("Hammer").transform;
            hammer.position = OnFloor(new Vector3(10, 3, -25), 0.22f);
            Transform handle = Make(PrimitiveType.Cylinder, hammer.position, new Vector3(0.09f, 0.75f, 0.09f), new Color(0.32f, 0.18f, 0.08f));
            handle.rotation = Quaternion.Euler(0, 0, 90);
            handle.SetParent(hammer, true);
            Transform head = Make(PrimitiveType.Cylinder, hammer.position + Vector3.right * 0.6f, new Vector3(0.4f, 0.34f, 0.4f), new Color(0.16f, 0.16f, 0.18f));
            head.rotation = Quaternion.Euler(90, 0, 0);
            head.SetParent(hammer, true);
            AddFire(hammer.position + Vector3.left * 1.1f, 0.35f, false).SetParent(hammer, true);   // a small fire shows where it lies
        }
        AddLight(hammer.position + Vector3.up, new Color(1f, 0.8f, 0.4f), 5f).transform.SetParent(hammer, true);
    }

    // ---------- 2. the Curse Room ----------
    void BuildCurseRoom()
    {
        Color stone = new Color(0.18f, 0.14f, 0.22f);
        Skin(Make(PrimitiveType.Cube, room, new Vector3(16, 0.5f, 16), stone, false, true), new Color(0.55f, 0.5f, 0.6f));
        for (int i = 0; i < 4; i++)
        {
            Vector3 dir = Quaternion.Euler(0, i * 90, 0) * Vector3.forward;
            Transform wall = Make(PrimitiveType.Cube, room + dir * 8 + Vector3.up * 3, new Vector3(16, 6, 0.5f), stone, false, true);
            wall.rotation = Quaternion.Euler(0, i * 90, 0);
            Skin(wall, new Color(0.6f, 0.55f, 0.65f));
            Vector3 side = Quaternion.Euler(0, i * 90, 0) * Vector3.right;
            for (int t = -1; t <= 1; t += 2)   // torches
            {
                Vector3 spot = room + dir * 7.4f + side * (t * 4f) + Vector3.up * 2.5f;
                Make(PrimitiveType.Cube, spot + Vector3.down * 0.3f, new Vector3(0.35f, 0.3f, 0.35f), new Color(0.1f, 0.09f, 0.09f));
                AddFire(spot, 1f, true);
            }
        }

        Vector3[] corners = { new Vector3(-4, 0, -4), new Vector3(4, 0, -4), new Vector3(-4, 0, 4), new Vector3(4, 0, 4) };
        for (int i = 0; i < 4; i++)
        {
            plates[i] = Make(PrimitiveType.Cylinder, room + corners[i] + Vector3.up * 0.3f, new Vector3(2.4f, 0.05f, 2.4f), new Color(0.25f, 0.23f, 0.25f));
            Skin(plates[i], new Color(0.4f, 0.38f, 0.42f));
            plateGlow[i] = Make(PrimitiveType.Cylinder, plates[i].position + Vector3.up * 0.06f, new Vector3(1.3f, 0.03f, 1.3f), colors[i], true).GetComponent<Renderer>();
            plateGlow[i].material.SetTexture("_EmissionMap", Nightmare.Rune());
            plateLights[i] = AddLight(plates[i].position + Vector3.up * 1.5f, colors[i], 1f);
            Skin(Make(PrimitiveType.Cylinder, room + corners[i] * 1.5f + Vector3.up * 1.75f, new Vector3(1.5f, 1.75f, 1.5f), stone * 1.6f, false, true), new Color(0.7f, 0.65f, 0.7f));
        }
        for (int i = 0; i < 4; i++) SetPlate(i, false);
        AddLight(room + Vector3.up * 5, new Color(0.6f, 0.3f, 1f), 3f);

        Vector3 hidden = corners[Random.Range(0, 4)] * 1.75f;
        rune = Make(PrimitiveType.Cube, room + hidden + Vector3.up * 0.8f, Vector3.one * 0.45f, Color.cyan, true);

        for (int i = 0; i < 4; i++) order.Add(i);   // every color exactly once
        for (int i = order.Count - 1; i > 0; i--)   // then shuffle them
        {
            int j = Random.Range(0, i + 1);
            int swap = order[i];
            order[i] = order[j];
            order[j] = swap;
        }
    }

    // ---------- 3. spinning fire bars around the gem ----------
    void BuildSweeper()
    {
        GameObject oldTraps = GameObject.Find("Trap");
        if (oldTraps != null) oldTraps.SetActive(false);   // hides the flat gray squares

        sweeper = new GameObject("Sweeper").transform;
        sweeper.position = new Vector3(0, 0.65f, 75);
        Make(PrimitiveType.Cube, sweeper.position, new Vector3(10, 0.25f, 0.25f), new Color(0.12f, 0.1f, 0.1f)).SetParent(sweeper, true);
        for (int side = -1; side <= 1; side += 2)   // fire burns at both ends of the bar
            AddFire(sweeper.position + Vector3.right * (side * 4.6f) + Vector3.up * 0.2f, 1.3f, false).SetParent(sweeper, true);
        Make(PrimitiveType.Cylinder, sweeper.position, new Vector3(1f, 0.5f, 1f), new Color(0.08f, 0.08f, 0.08f)).SetParent(sweeper, true);
    }

    void Update()
    {
        bool pressE = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;

        // jars and hammer
        if (hammer != null && Near(hammer.position, 2f))
        {
            Say("Press E to take the hammer");
            if (pressE) { hasHammer = true; Destroy(hammer.gameObject); hammer = null; Say("The key sleeps in the jar warmed by a small fire. Press E to break it."); }
        }
        for (int i = 0; i < jars.Count; i++)
        {
            if (jars[i] == null || !Near(jars[i].position, 2f)) continue;
            if (!pressE) continue;
            if (!hasHammer) { Say("Too strong. Find the hammer first!"); continue; }
            Vector3 place = jars[i].position;
            Destroy(jars[i].gameObject);
            jars[i] = null;
            if (i == keyJar) RevealKey(place);
            else Hit(5, "Poison gas inside!");
        }

        // fake gem sends you to the Curse Room
        if (fake != null && Near(fake.transform.position, 1.3f))
        {
            returnPoint = player.position;
            Destroy(fake);
            fake = null;
            cursed = true;
            Teleport(room + new Vector3(0, 1, -6));
            Say("CURSED! Find the blue rune to escape.");
        }
        if (cursed) CurseRoom(pressE);

        // fire bar: jump over it
        sweeper.Rotate(0, 75 * Time.deltaTime, 0);
        Vector3 local = sweeper.InverseTransformPoint(player.position);
        if (Mathf.Abs(local.z) < 0.4f && Mathf.Abs(local.x) < 5f && player.position.y < 0.8f)
            Hit(6, "Burned! Jump over the fire.");

        UpdateGauntlet();
        CheckWin();
    }

    // ---------- win: reach the final gate with every artifact ----------
    void CheckWin()
    {
        GameManager game = GameManager.Instance;
        if (game == null || game.Won || game.Lost) return;

        if (!allFoundHint && game.Artifacts >= game.artifactsNeeded)
        {
            allFoundHint = true;
            Say("You have everything! Run to the final gate!");
        }

        if (gateObject == null) return;
        Vector3 gap = player.position - gateObject.transform.position;
        if (Mathf.Abs(gap.x) < 5f && Mathf.Abs(gap.z) < 5f && Mathf.Abs(gap.y) < 6f)
        {
            if (game.Artifacts >= game.artifactsNeeded) game.Win();
            else if (Time.time > nextGateHint)
            {
                nextGateHint = Time.time + 4f;
                Say("The gate is sealed. You need all " + game.artifactsNeeded + " artifacts!");
            }
        }
    }

    // ---------- the last room: waves of fire ----------
    void BuildGauntlet()
    {
        for (int row = 0; row < 2; row++)
            for (int k = 0; k < 7; k++)
            {
                Vector3 p = new Vector3(-9 + k * 3, 0.25f, 98 + row * 4);
                Make(PrimitiveType.Cube, p + Vector3.up * 0.03f, new Vector3(1.1f, 0.06f, 1.1f), new Color(0.1f, 0.08f, 0.08f));
                Transform jet = AddFire(p, 1f, false);
                waveBase.Add(jet.localScale);
                jet.gameObject.SetActive(false);
                waveJets.Add(jet);
                waveDelay.Add(k * 0.55f + row * 1.6f);
            }
    }

    void UpdateGauntlet()
    {
        for (int i = 0; i < waveJets.Count; i++)
        {
            float phase = (Time.time + waveDelay[i]) % 4f;
            bool warn = phase > 2.5f && phase <= 3f;
            bool danger = phase > 3f;
            Transform jet = waveJets[i];
            if (jet.gameObject.activeSelf != (warn || danger)) jet.gameObject.SetActive(warn || danger);
            jet.localScale = waveBase[i] * (danger ? 1.8f : 0.5f);

            Vector3 gap = player.position - jet.position;
            gap.y = 0;
            if (danger && gap.magnitude < 0.9f && player.position.y < 2.5f) Hit(6, "Flame wave!");
        }
    }

    void RevealKey(Vector3 place)
    {
        MonoBehaviour floating = key.GetComponent("KeyFloat") as MonoBehaviour;
        if (floating != null) floating.enabled = false;
        if (keyFlame != null) Destroy(keyFlame.gameObject);
        key.transform.position = place + Vector3.up * 0.3f;
        key.SetActive(true);
        Say("You found the Golden Key!");
    }

    void CurseRoom(bool pressE)
    {
        if (!hasRune)
        {
            if (Near(rune.position, 1.8f))
            {
                Say("Press E to take the rune");
                if (pressE) { hasRune = true; rune.gameObject.SetActive(false); StartCoroutine(ShowOrder()); }
            }
            return;
        }

        if (portal != null)
        {
            portal.Rotate(0, 40 * Time.deltaTime, 0);
            portalRing.Rotate(0, -120 * Time.deltaTime, 0);
            if (Near(portal.position, 1.2f))
            {
                cursed = false;
                Teleport(returnPoint);
                Destroy(portal.gameObject);
                Say("You escaped the curse!");
            }
            return;
        }

        if (showing) return;
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            Hit(3, "Replay");
            step = 0;
            StartCoroutine(ShowOrder());
            return;
        }
        int on = CurrentPlate();
        if (on == lastPlate) return;
        lastPlate = on;
        if (on < 0) return;

        if (on == order[step])
        {
            step++;
            Say("Correct " + step + " / " + order.Count);
            if (step == order.Count)
            {
                portal = Make(PrimitiveType.Cylinder, room + Vector3.up * 0.33f, new Vector3(2.6f, 0.05f, 2.6f), new Color(0.1f, 0.02f, 0.16f), true);
                Material pm = portal.GetComponent<Renderer>().material;
                pm.SetTexture("_EmissionMap", Nightmare.Rune());
                pm.SetColor("_EmissionColor", new Color(0.8f, 0.25f, 1f) * 2.5f);
                portalRing = Make(PrimitiveType.Cylinder, portal.position + Vector3.up * 0.08f, new Vector3(1.5f, 0.03f, 1.5f), new Color(0.1f, 0.02f, 0.16f), true);
                Material rm = portalRing.GetComponent<Renderer>().material;
                rm.SetTexture("_EmissionMap", Nightmare.Rune());
                rm.SetColor("_EmissionColor", new Color(1f, 0.6f, 1f) * 3f);
                portalRing.SetParent(portal, true);
                AddLight(portal.position + Vector3.up * 1.5f, new Color(0.7f, 0.3f, 1f), 8f).transform.SetParent(portal, true);
                Say("The portal is open. Step in!");
            }
        }
        else
        {
            step = 0;
            Hit(3, "Wrong color! Press Q to see the order again (-3)");
            StartCoroutine(ShowOrder());
        }
    }

    IEnumerator ShowOrder()
    {
        showing = true;
        Say("Watch the colors and remember...");
        yield return new WaitForSeconds(1.5f);
        foreach (int i in order)
        {
            SetPlate(i, true);
            yield return new WaitForSeconds(0.9f);
            SetPlate(i, false);
            yield return new WaitForSeconds(0.25f);
        }
        lastPlate = CurrentPlate();   // standing on a plate does not count as a step
        showing = false;
        Say("Your turn! Step on the colors in the same order.");
    }

    // ---------- helpers ----------
    Transform Make(PrimitiveType type, Vector3 position, Vector3 size, Color color, bool glow = false, bool solid = false)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        if (!solid) Destroy(part.GetComponent<Collider>());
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

    void SetPlate(int i, bool on)   // rune glows bright while it shows its color
    {
        Color c = colors[i];
        plateGlow[i].material.color = c * (on ? 1f : 0.45f);
        plateGlow[i].material.SetColor("_EmissionColor", c * (on ? 4f : 0.35f));
        plateLights[i].intensity = on ? 15f : 1f;
    }

    int CurrentPlate()
    {
        int on = -1;
        for (int i = 0; i < 4; i++)
            if (Near(plates[i].position, 1.1f)) on = i;
        return on;
    }

    // dark night, fog, flickering torches and a dark vignette
    void Atmosphere()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.012f;
        RenderSettings.fogColor = new Color(0.04f, 0.06f, 0.07f);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.2f, 0.21f, 0.28f);

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.03f, 0.05f);
        }

        GameObject sun = GameObject.Find("Directional Light");
        if (sun != null)
        {
            Light l = sun.GetComponent<Light>();
            l.color = new Color(0.5f, 0.6f, 0.9f);
            l.intensity = 0.8f;
        }

        Volume volume = FindFirstObjectByType<Volume>();
        if (volume != null && volume.profile != null)
        {
            Vignette v;
            if (!volume.profile.TryGet(out v)) v = volume.profile.Add<Vignette>(true);
            v.active = true;
            v.intensity.Override(0.45f);
            v.color.Override(new Color(0.1f, 0f, 0f));

            Bloom bloom;
            if (!volume.profile.TryGet(out bloom)) bloom = volume.profile.Add<Bloom>(true);
            bloom.active = true;
            bloom.intensity.Override(1.2f);
            bloom.threshold.Override(1f);

            ColorAdjustments grade;
            if (!volume.profile.TryGet(out grade)) grade = volume.profile.Add<ColorAdjustments>(true);
            grade.active = true;
            grade.contrast.Override(15f);
            grade.saturation.Override(10f);
        }

        // real fire in every torch, bowl and brazier of the temple
        List<Vector3> lit = new List<Vector3>();
        foreach (Transform t in FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            string n = t.name.ToLower();
            bool torch = n.Contains("torch") || n.StartsWith("bowl_1a") || n.Contains("brazier");
            if (!torch || n.EndsWith("torches") || n.StartsWith("vfx") || n.Contains("light") || lit.Count >= 40) continue;

            Renderer[] parts = t.GetComponentsInChildren<Renderer>();
            if (parts.Length == 0) continue;
            Bounds box = parts[0].bounds;
            foreach (Renderer r in parts) box.Encapsulate(r.bounds);
            if (box.size.magnitude > 8f) continue;   // skip big groups

            Vector3 top = new Vector3(box.center.x, box.max.y - 0.1f, box.center.z);
            bool duplicate = false;
            foreach (Vector3 p in lit) if (Vector3.Distance(p, top) < 0.8f) duplicate = true;
            if (duplicate) continue;

            lit.Add(top);
            AddFire(top);
        }
    }

    Transform AddFire(Vector3 top, float scale = 1f, bool withLight = true)
    {
        Transform flame;
        if (firePrefab != null)
        {
            flame = Instantiate(firePrefab, top, Quaternion.identity).transform;
            flame.localScale *= fireSize * scale;
        }
        else flame = Make(PrimitiveType.Sphere, top, new Vector3(0.3f, 0.45f, 0.3f) * scale, new Color(1f, 0.35f, 0.05f), true);

        if (withLight)
        {
            Light fire = AddLight(top + Vector3.up * 0.3f, new Color(1f, 0.5f, 0.15f), 3.5f);
            fire.range = 8f;
            fire.gameObject.AddComponent<Flicker>();
        }
        return flame;
    }

    void Skin(Transform part, Color tint)
    {
        if (templeMat == null) return;
        Material m = new Material(templeMat);
        m.color = tint;
        part.GetComponent<Renderer>().material = m;
    }

    void MarkSpikeTraps()   // shows a cracked tile where each SpikeTrap hides its spikes
    {
        foreach (SpikeTrap trap in FindObjectsByType<SpikeTrap>(FindObjectsSortMode.None))
        {
            Vector3 p = trap.transform.position;
            Make(PrimitiveType.Cube, new Vector3(p.x, p.y + 0.02f, p.z), new Vector3(1.8f, 0.04f, 1.8f), new Color(0.07f, 0.05f, 0.05f));
            for (int c = 0; c < 2; c++)   // glowing blood-red cracks
                Make(PrimitiveType.Cube, new Vector3(p.x, p.y + 0.05f, p.z), new Vector3(1.7f, 0.01f, 0.05f), new Color(0.7f, 0.03f, 0.02f), true).rotation = Quaternion.Euler(0, 30 + c * 100, 0);
            if (spikePrefab != null)
            {
                foreach (Renderer r in trap.spikes.GetComponentsInChildren<Renderer>()) r.enabled = false;
                GameObject real = Instantiate(spikePrefab, trap.spikes);
                real.transform.localPosition = Vector3.zero;
                real.transform.localScale *= spikeSize;
            }
            else
                foreach (Renderer r in trap.spikes.GetComponentsInChildren<Renderer>())
                    r.material.color = new Color(0.8f, 0.75f, 0.62f);   // bone
        }
    }

    Light AddLight(Vector3 position, Color color, float power)
    {
        Light light = new GameObject("RoomLight").AddComponent<Light>();
        light.transform.position = position;
        light.color = color;
        light.intensity = power;
        light.range = 14f;
        return light;
    }

    Vector3 OnFloor(Vector3 from, float height)
    {
        RaycastHit hit;
        float y = 0.25f;
        if (Physics.Raycast(from, Vector3.down, out hit, 10f, ~0, QueryTriggerInteraction.Ignore)) y = hit.point.y;
        return new Vector3(from.x, y + height, from.z);
    }

    bool Near(Vector3 point, float distance)
    {
        Vector3 gap = player.position - point;
        if (Mathf.Abs(gap.y) > 2.5f) return false;
        gap.y = 0;
        return gap.magnitude < distance;
    }

    void Teleport(Vector3 point)
    {
        CharacterController body = player.GetComponent<CharacterController>();
        body.enabled = false;
        player.position = point;
        body.enabled = true;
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

public class Flicker : MonoBehaviour
{
    Light fire;
    float baseIntensity, seed;

    public static float Dim = 1f;   // the blackout makes this small

    void Start()
    {
        fire = GetComponent<Light>();
        baseIntensity = fire.intensity;
        seed = Random.value * 10f;
    }

    void Update()
    {
        fire.intensity = baseIntensity * Dim * (0.7f + 0.6f * Mathf.PerlinNoise(Time.time * 7f, seed));
    }
}