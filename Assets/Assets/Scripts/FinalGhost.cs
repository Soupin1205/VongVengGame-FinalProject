using UnityEngine;

public class FinalGhost : MonoBehaviour
{
    public float speed = 1.8f;
    public GameObject ghostModel;   // leave empty to use the Ap

    const float Height = 2.2f;      // how high the ghost floats

    Transform player, ghost;
    Light glow;
    AudioSource voice, shout;
    Texture2D face;
    float scareStart = -10f;
    bool caught;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        ghost = new GameObject("Ghost").transform;

        if (ghostModel != null)
        {
            Transform m = Instantiate(ghostModel, ghost).transform;
            m.localPosition = Vector3.down * 2f;
            foreach (Collider c in m.GetComponentsInChildren<Collider>())
                Destroy(c);
        }
        else BuildBody();

        glow = new GameObject("GhostLight").AddComponent<Light>();
        glow.transform.SetParent(ghost, false);
        glow.transform.localPosition = new Vector3(0f, 0.3f, 0.9f);
        glow.color = new Color(0.8f, 0.1f, 0.1f);
        glow.range = 6f;

        voice = ghost.gameObject.AddComponent<AudioSource>();
        voice.clip = Sound(4f, false);
        voice.loop = true;
        voice.spatialBlend = 1f;
        voice.rolloffMode = AudioRolloffMode.Linear;
        voice.minDistance = 3f;
        voice.maxDistance = 25f;

        shout = gameObject.AddComponent<AudioSource>();
        shout.clip = Sound(1.2f, true);
        shout.playOnAwake = false;

        face = DrawFace(384);
        ghost.gameObject.SetActive(false);
    }

    void BuildBody()
    {
        Color skin = new Color(0.68f, 0.70f, 0.64f);
        Color shadow = new Color(0.16f, 0.17f, 0.15f);
        Color hair = new Color(0.015f, 0.012f, 0.018f);
        Color cloth = new Color(0.13f, 0.14f, 0.13f);
        Color darkCloth = new Color(0.055f, 0.06f, 0.055f);

        // head, jaw and nose
        Part(PrimitiveType.Sphere, 0f, 0.32f, 0f, 0.48f, 0.62f, 0.43f, skin);
        Part(PrimitiveType.Sphere, 0f, 0.10f, 0.04f, 0.33f, 0.25f, 0.32f, skin);
        Part(PrimitiveType.Sphere, 0f, 0.27f, 0.23f, 0.10f, 0.19f, 0.13f, skin);

        // eyes, eyebrows and cheeks
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Sphere, side * 0.13f, 0.37f, 0.19f, 0.19f, 0.13f, 0.09f, Color.black);
            Part(PrimitiveType.Sphere, side * 0.13f, 0.37f, 0.245f, 0.055f, 0.055f, 0.035f, Color.red);
            Part(PrimitiveType.Sphere, side * 0.13f, 0.46f, 0.20f, 0.21f, 0.045f, 0.06f, hair)
                .localRotation = Quaternion.Euler(0f, 0f, side * 15f);
            Part(PrimitiveType.Sphere, side * 0.17f, 0.21f, 0.16f, 0.10f, 0.16f, 0.07f, shadow);
        }

        // mouth
        Part(PrimitiveType.Sphere, 0f, 0.08f, 0.205f, 0.17f, 0.075f, 0.055f, Color.black);

        // long black hair
        Part(PrimitiveType.Sphere, 0f, 0.53f, -0.08f, 0.56f, 0.37f, 0.49f, hair);
        Part(PrimitiveType.Sphere, 0f, 0.10f, -0.22f, 0.55f, 1.15f, 0.28f, hair);
        for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < 6; i++)
                Part(PrimitiveType.Capsule, side * (0.19f + i * 0.035f), 0.02f - i * 0.045f, 0.12f - i * 0.055f,
                     0.075f, 0.48f + i * 0.025f, 0.075f, hair)
                    .localRotation = Quaternion.Euler(5f, 0f, side * (5f + i * 2f));
        for (int i = 0; i < 5; i++)
            Part(PrimitiveType.Capsule, -0.20f + i * 0.055f, 0.46f, 0.22f, 0.055f, 0.20f, 0.045f, hair)
                .localRotation = Quaternion.Euler(0f, 0f, -15f);

        // neck and body
        Part(PrimitiveType.Capsule, 0f, -0.10f, 0f, 0.19f, 0.18f, 0.19f, skin);
        Part(PrimitiveType.Sphere, 0f, -0.42f, -0.02f, 0.72f, 0.75f, 0.36f, cloth);
        Part(PrimitiveType.Cylinder, 0f, -0.92f, -0.03f, 0.58f, 0.48f, 0.32f, darkCloth);

        // long arms and fingers
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Sphere, side * 0.35f, -0.24f, 0f, 0.27f, 0.30f, 0.28f, cloth);
            Part(PrimitiveType.Capsule, side * 0.43f, -0.53f, 0f, 0.18f, 0.36f, 0.18f, cloth)
                .localRotation = Quaternion.Euler(0f, 0f, side * 12f);
            Part(PrimitiveType.Capsule, side * 0.49f, -0.94f, 0.08f, 0.13f, 0.34f, 0.13f, skin)
                .localRotation = Quaternion.Euler(-12f, 0f, side * 5f);
            Part(PrimitiveType.Sphere, side * 0.50f, -1.22f, 0.14f, 0.16f, 0.22f, 0.10f, skin);
            for (int i = 0; i < 4; i++)
                Part(PrimitiveType.Capsule, side * (0.44f + i * 0.045f), -1.37f, 0.15f, 0.032f, 0.15f, 0.032f, skin);
        }

        // torn floating robe
        for (int i = 0; i < 9; i++)
            Part(PrimitiveType.Capsule, -0.32f + i * 0.08f, -1.22f, -0.05f,
                 0.11f, 0.45f + (i % 3) * 0.12f, 0.13f, darkCloth)
                .localRotation = Quaternion.Euler(0f, 0f, i * 2f - 8f);
    }

    Transform Part(PrimitiveType type, float x, float y, float z, float w, float h, float d, Color color)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(ghost, false);
        g.transform.localPosition = new Vector3(x, y, z);
        g.transform.localScale = new Vector3(w, h, d);

        Material m = g.GetComponent<Renderer>().material;
        m.color = color;
        if (color == Color.red)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * 5f);
        }
        return g.transform;
    }

    // paints the jumpscare face
    Texture2D DrawFace(int size)
    {
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int px = 0; px < size; px++)
            for (int py = 0; py < size; py++)
            {
                float u = (px + 0.5f) / size * 2f - 1f;
                float v = (py + 0.5f) / size * 2f - 1f;
                float grain = Mathf.PerlinNoise(u * 9f + 5f, v * 9f + 5f);
                float x = Mathf.Abs(u);
                Color c = Color.black;

                float width = v > 0f ? 0.66f : 0.66f + v * 0.25f;
                float r = new Vector2(u / width, v / 0.96f).magnitude;
                if (r < 1f)
                {
                    c = new Color(0.62f, 0.64f, 0.55f) * (0.55f + grain * 0.6f);
                    c *= 1f - r * r * r * 0.85f;
                    float crack = Mathf.Abs(Mathf.PerlinNoise(u * 5f + 20f, v * 5f + 20f) - 0.5f);
                    if (crack < 0.018f) c *= 0.3f;

                    float eye = new Vector2((x - 0.27f) / 0.2f, (v - 0.2f - x * 0.25f + 0.07f) / 0.15f).magnitude;
                    c *= Mathf.Clamp01((eye - 0.6f) * 1.2f);
                    float pupil = Vector2.Distance(new Vector2(x, v), new Vector2(0.25f, 0.2f));
                    c += new Color(1f, 0.05f, 0f) * Mathf.Clamp01(1f - pupil / 0.07f) * 2f;

                    if (new Vector2((x - 0.05f) / 0.025f, (v + 0.05f) / 0.07f).magnitude < 1f) c = Color.black;

                    float mx = u / 0.34f;
                    float my = (v + 0.46f) / 0.34f;
                    float mouth = mx * mx + my * my;
                    if (mouth < 1.25f) c *= 0.4f;
                    if (mouth < 1f)
                    {
                        c = new Color(0.1f, 0f, 0f) * mouth;
                        float edge = Mathf.Sqrt(1f - mx * mx);
                        float tooth = Mathf.Abs(Mathf.Repeat(mx * 4.5f, 1f) - 0.5f) * 2f;
                        float length = 0.45f * (1f - tooth) * (0.6f + grain * 0.8f);
                        if (my > edge - length || my < -edge + length * 0.8f)
                            c = new Color(0.75f, 0.7f, 0.5f) * (0.5f + grain * 0.6f);
                    }
                }

                float strand = Mathf.PerlinNoise(u * 22f + v * 2f, v * 1.5f);
                if (x > 0.42f - v * 0.1f && strand > 0.48f) c = Color.black;
                if (v > 0.68f && strand > 0.36f) c = Color.black;

                c.a = 1f;
                t.SetPixel(px, py, c);
            }
        t.Apply();
        return t;
    }

    // a groan, or a scream, made by code
    AudioClip Sound(float seconds, bool scream)
    {
        float[] data = new float[(int)(seconds * 44100)];
        float phase = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / 44100f;
            float pitch = scream ? 750f - 250f * t + 60f * Mathf.Sin(t * 70f) : 70f + 15f * Mathf.Sin(t * Mathf.PI);
            phase += pitch / 44100f;
            float tone = (phase % 1f) * 2f - 1f;
            float noise = Random.value * 2f - 1f;
            float fade = scream ? Mathf.Min(1f, t * 50f) * (1f - t / seconds) : Mathf.Pow(Mathf.Sin(Mathf.PI * t / seconds), 2f);
            data[i] = (tone * 0.6f + noise * (scream ? 0.4f : 0.15f)) * fade * 0.8f;
        }
        AudioClip clip = AudioClip.Create("ghost", data.Length, 1, 44100, false);
        clip.SetData(data, 0);
        return clip;
    }

    void Update()
    {
        GameManager game = GameManager.Instance;
        if (game == null) return;

        if (caught)
        {
            if (Time.unscaledTime - scareStart > 1f) game.Damage(game.Health);
            return;
        }

        Vector3 p = player.position;
        bool active = !game.Won && !game.Lost && game.Artifacts >= game.artifactsNeeded
                      && p.z > 96f && p.z < 121f && Mathf.Abs(p.x) < 14f && p.y < 50f;

        if (!active) { ghost.gameObject.SetActive(false); return; }
        if (!ghost.gameObject.activeSelf)
        {
            ghost.position = new Vector3(0f, Height, 94f);
            ghost.gameObject.SetActive(true);
            voice.Play();
            game.Say("Something is behind you... RUN!");
        }

        float far = Vector2.Distance(new Vector2(ghost.position.x, ghost.position.z), new Vector2(p.x, p.z));
        float rush = far > 8f ? speed * 1.8f : speed;   // lunges when far away

        Vector3 target = new Vector3(p.x, Height, p.z);
        Vector3 next = Vector3.MoveTowards(ghost.position, target, rush * Time.deltaTime);
        next.y = Height + Mathf.Sin(Time.time * 3f) * 0.08f;

        ghost.position = next;
        ghost.LookAt(new Vector3(p.x, next.y, p.z));
        ghost.Rotate(10f, 0f, Mathf.Sin(Time.time * 7f) * 8f);   // leans and twitches

        glow.intensity = Random.value < 0.08f ? 0f : Mathf.Lerp(10f, 3f, far / 10f);
        voice.pitch = Mathf.Lerp(1.6f, 1f, far / 10f);

        if (Vector2.Distance(new Vector2(next.x, next.z), new Vector2(p.x, p.z)) < 0.9f)
        {
            caught = true;
            scareStart = Time.unscaledTime;
            shout.Play();
            ghost.gameObject.SetActive(false);
        }
    }

    // the face rushes at the screen when it catches you
    void OnGUI()
    {
        float age = Time.unscaledTime - scareStart;
        if (age > 1f) return;

        GUI.depth = -10;
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float size = Screen.height * Mathf.Lerp(0.6f, 1.45f, age * 5f);
        float shake = Screen.height * 0.012f;
        float x = (Screen.width - size) / 2f + Random.Range(-shake, shake);
        float y = (Screen.height - size) / 2f + Random.Range(-shake, shake);
        GUI.DrawTexture(new Rect(x, y, size, size), face);
    }
}