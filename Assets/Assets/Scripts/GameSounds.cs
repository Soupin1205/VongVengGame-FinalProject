using System.Reflection;
using UnityEngine;

// Watches GameManager and Adventure, and plays the sounds.
public class GameSounds : MonoBehaviour
{
    public AudioClip playerHit;
    public AudioClip win;
    public AudioClip lose;
    public AudioClip colorRoom;
    public AudioClip doorOpen;
    public AudioClip respawn;
    public AudioClip rockFall;

    [Header("Optional: leave empty to use the built-in sound")]
    public AudioClip hammerPickup;
    public AudioClip jarBreak;
    public AudioClip collect;
    public AudioClip gateOpen;
    public AudioClip correct;
    public AudioClip fakeGem;

    bool hadHammer, gatePlayed;
    int brokenJars, lastStep, lastArtifacts;

    static GameSounds instance;
    Transform player;
    Vector3 lastPosition;

    void Awake() { instance = this; }

    // Nightmare calls this when a stone lands
    public static void RockLanded()
    {
        if (instance == null || instance.rockSource == null || instance.rockFall == null) return;
        instance.rockSource.Stop();   // cut the old rock so sounds do not pile up
        instance.rockSource.clip = instance.rockFall;
        instance.rockSource.Play();
    }

    Adventure adventure;
    bool wasCursed, hadPortal;
    readonly bool[] wasLit = new bool[4];
    readonly AudioClip[] tones = new AudioClip[4];

    AudioSource source, rockSource;
    int lastHealth;
    bool ended;

    void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        rockSource = gameObject.AddComponent<AudioSource>();
        rockSource.playOnAwake = false;
        rockSource.spatialBlend = 0f;

        // remove the quiet part at the start, so each sound plays on time
        playerHit = Prepare(playerHit, "Player Hit", 0.1f);
        win = Prepare(win, "Win", 0.05f);
        lose = Prepare(lose, "Lose", 0.05f);
        colorRoom = Prepare(colorRoom, "Color Room", 0.05f);
        doorOpen = Prepare(doorOpen, "Door Open", 0.05f);
        respawn = Prepare(respawn, "Respawn", 0.1f);
        rockFall = Prepare(rockFall, "Rock Fall", 0.35f);   // start at the crash
        GameObject found = GameObject.FindWithTag("Player");
        if (found != null) { player = found.transform; lastPosition = player.position; }
        adventure = FindFirstObjectByType<Adventure>();
        if (hammerPickup == null) hammerPickup = Build(0.6f, t => (Wave(1200f, t) + Wave(1830f, t) * 0.6f) * Mathf.Exp(-9f * t));
        if (jarBreak == null) jarBreak = Build(0.8f, t => Noise() * Mathf.Exp(-12f * t) + (Wave(2300f, t) + Wave(3100f, t)) * 0.3f * Mathf.Exp(-6f * t));
        if (collect == null) collect = Build(1.2f, t => (Wave(523f, t) + (t > 0.12f ? Wave(659f, t) : 0f) + (t > 0.24f ? Wave(784f, t) : 0f)) * Mathf.Exp(-3f * t));
        if (gateOpen == null) gateOpen = Build(3f, t => (Wave(45f, t) + Wave(67f, t) * 0.6f + Noise() * 0.35f) * Mathf.Sin(Mathf.PI * t / 3f));
        if (correct == null) correct = Build(0.6f, t => (Wave(880f, t) + (t > 0.1f ? Wave(1320f, t) : 0f)) * Mathf.Exp(-6f * t));
        if (fakeGem == null) fakeGem = Build(2f, t => (Wave(110f, t) + Wave(117f, t) + Wave(311f, t) * 0.5f + Wave(330f, t) * 0.5f) * Mathf.Exp(-1.5f * t));

        Boost("Whispers");
        Boost("Moan");
        if (GameManager.Instance != null) lastArtifacts = GameManager.Instance.Artifacts;

        float[] notes = { 392f, 494f, 587f, 784f };   // one note for each color
        for (int i = 0; i < 4; i++) tones[i] = Tone(notes[i]);
        if (GameManager.Instance != null) lastHealth = GameManager.Instance.Health;
    }

    void Update()
    {
        GameManager game = GameManager.Instance;
        if (game == null || ended) return;

        if (game.Won || game.Lost)
        {
            ended = true;
            CancelInvoke();
            foreach (AudioSource a in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
                a.Stop();   // stop background, whispers, moan and effects
            Play(game.Won ? win : lose);
        }
        else if (game.Health < lastHealth)
        {
            Play(playerHit);
        }

        if (game.Artifacts > lastArtifacts)
        {
            Play(collect);
            if (!gatePlayed && game.Artifacts >= game.artifactsNeeded)
            {
                gatePlayed = true;
                Invoke(nameof(PlayGate), 1.2f);   // the final gate opens
            }
        }
        lastArtifacts = game.Artifacts;

        lastHealth = game.Health;
        if (!ended) WatchColorRoom();
    }

    void WatchColorRoom()
    {
        // a sudden big jump means the player was sent back
        bool jumped = player != null && Time.timeSinceLevelLoad > 1f && Vector3.Distance(player.position, lastPosition) > 4f;
        if (player != null) lastPosition = player.position;

        if (adventure == null) { if (jumped) Play(respawn); return; }

        bool cursed = (bool)Read("cursed");
        if (cursed != wasCursed)
        {
            if (cursed) { Play(fakeGem); Invoke(nameof(PlayColorRoom), 1.5f); }
            else Play(respawn);
        }
        else if (jumped) Play(respawn);
        wasCursed = cursed;

        bool hasPortal = (Transform)Read("portal") != null;
        if (hasPortal && !hadPortal) Play(doorOpen);
        hadPortal = hasPortal;

        bool hasHammer = (bool)Read("hasHammer");
        if (hasHammer && !hadHammer) Play(hammerPickup);
        hadHammer = hasHammer;

        int broken = 0;
        foreach (Transform jar in (System.Collections.Generic.List<Transform>)Read("jars"))
            if (jar == null) broken++;
        if (broken > brokenJars) Play(jarBreak);
        brokenJars = broken;

        int step = (int)Read("step");
        if (step > lastStep) Play(correct);
        lastStep = step;

        Light[] lights = (Light[])Read("plateLights");
        for (int i = 0; i < 4; i++)
        {
            bool lit = lights[i] != null && lights[i].intensity > 10f;
            if (lit && !wasLit[i]) Play(tones[i]);
            wasLit[i] = lit;
        }
    }

    void PlayGate() { Play(gateOpen); }
    void PlayColorRoom() { Play(colorRoom); }

    // makes a quiet 3D sound much louder and lets it be heard from farther away
    void Boost(string objectName)
    {
        GameObject found = GameObject.Find(objectName);
        AudioSource a = found != null ? found.GetComponent<AudioSource>() : null;
        if (a == null || a.clip == null) return;

        AudioClip clip = a.clip;
        clip.LoadAudioData();
        float[] data = new float[clip.samples * clip.channels];
        if (clip.GetData(data, 0))
        {
            float peak = 0.0001f;
            foreach (float v in data) peak = Mathf.Max(peak, Mathf.Abs(v));
            for (int i = 0; i < data.Length; i++) data[i] = (float)System.Math.Tanh(4f * data[i] / peak);
            AudioClip loud = AudioClip.Create(clip.name, clip.samples, clip.channels, clip.frequency, false);
            loud.SetData(data, 0);
            a.clip = loud;
        }
        a.volume = 1f;
        a.spatialBlend = 1f;
        a.rolloffMode = AudioRolloffMode.Linear;
        a.minDistance = 12f;
        a.maxDistance = 40f;
        a.loop = true;
        a.Play();
    }

    static float Wave(float frequency, float t) { return Mathf.Sin(2f * Mathf.PI * frequency * t); }
    static float Noise() { return Random.value * 2f - 1f; }

    static AudioClip Build(float seconds, System.Func<float, float> shape)
    {
        float[] data = new float[(int)(seconds * 44100)];
        float peak = 0.0001f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / 44100f;
            data[i] = shape(t) * Mathf.Min(1f, t * 200f);
            peak = Mathf.Max(peak, Mathf.Abs(data[i]));
        }
        for (int i = 0; i < data.Length; i++) data[i] *= 0.8f / peak;
        AudioClip clip = AudioClip.Create("built", data.Length, 1, 44100, false);
        clip.SetData(data, 0);
        return clip;
    }

    object Read(string field)
    {
        return typeof(Adventure).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(adventure);
    }

    // level: how loud (0 to 1, compared with the loudest point) counts as the start
    static AudioClip Prepare(AudioClip clip, string box, float level)
    {
        if (clip == null)
        {
            Debug.LogWarning("GameSounds: the " + box + " box is empty.");
            return null;
        }
        clip.LoadAudioData();
        int channels = clip.channels;
        float[] data = new float[clip.samples * channels];
        if (!clip.GetData(data, 0)) return clip;

        float peak = 0f;
        foreach (float v in data) peak = Mathf.Max(peak, Mathf.Abs(v));
        if (peak <= 0f) return clip;

        int first = 0;
        while (Mathf.Abs(data[first]) < peak * level) first++;
        int start = Mathf.Max(0, first / channels - clip.frequency / 100);
        if (start == 0) return clip;

        float[] cut = new float[(clip.samples - start) * channels];
        System.Array.Copy(data, start * channels, cut, 0, cut.Length);
        AudioClip result = AudioClip.Create(clip.name, clip.samples - start, channels, clip.frequency, false);
        result.SetData(cut, 0);
        return result;
    }

    static AudioClip Tone(float frequency)
    {
        float[] data = new float[22050];   // half a second
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / 44100f;
            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * Mathf.Exp(-6f * t) * Mathf.Min(1f, t * 200f) * 0.8f;
        }
        AudioClip clip = AudioClip.Create("tone", data.Length, 1, 44100, false);
        clip.SetData(data, 0);
        return clip;
    }

    void Play(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip);
    }
}