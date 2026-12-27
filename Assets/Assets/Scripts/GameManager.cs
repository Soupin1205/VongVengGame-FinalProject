using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Keeps health, time and artifacts, and draws the on-screen display.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int maxHealth = 150;
    public int artifactsNeeded = 3;
    public float timeLimit = 420f;   // seconds (420 = 7 minutes)

    public int Health { get; private set; }
    public int Artifacts { get; private set; }
    public bool Won { get; private set; }
    public bool Lost { get; private set; }

    readonly HashSet<string> collected = new HashSet<string>();

    public bool Has(string artifactName) { return collected.Contains(artifactName); }

    string message = "";
    float messageUntil, messageStart, flashUntil, timeLeft;
    Texture2D white;

    void Awake()
    {
        Instance = this;
        maxHealth = Mathf.Max(maxHealth, 150);      // saved values in the scene can not make it harder than this
        timeLimit = Mathf.Max(timeLimit, 420f);
        Health = maxHealth;
        timeLeft = timeLimit;
        Time.timeScale = 1f;
        white = new Texture2D(1, 1);
        white.SetPixel(0, 0, Color.white);
        white.Apply();
    }

    public void AddArtifact(string artifactName)
    {
        Artifacts++;
        collected.Add(artifactName);
        Say("Collected: " + artifactName);
    }

    public void Damage(int amount)
    {
        if (Won || Lost) return;
        Health = Mathf.Max(0, Health - amount);
        BestTime.Hurt();   // no "Perfect run" after damage
        flashUntil = Time.unscaledTime + 0.35f;
        if (Health == 0) Lose();
    }

    void Lose()
    {
        Lost = true;
        Time.timeScale = 0f;
    }

    public void Win()
    {
        if (Won || Lost) return;
        Won = true;
        BestTime.Win();    // save and show the time and stars
        Time.timeScale = 0f;
    }

    public void Say(string text)
    {
        message = text;
        messageStart = Time.unscaledTime;
        messageUntil = Time.unscaledTime + 3.5f;
    }

    void Update()
    {
        if (!Won && !Lost)
        {
            timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
            if (timeLeft == 0f) Lose();
        }

        if ((Won || Lost) && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ---------- drawing helpers ----------
    void Fill(Rect r, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(r, white);
        GUI.color = Color.white;
    }

    void Text(Rect r, string text, int size, Color color, TextAnchor anchor)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = size;
        style.fontStyle = FontStyle.Bold;
        style.alignment = anchor;
        style.clipping = TextClipping.Overflow;
        style.normal.textColor = new Color(0f, 0f, 0f, 0.85f * color.a);
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), text, style);   // shadow
        style.normal.textColor = color;
        GUI.Label(r, text, style);
    }

    void OnGUI()
    {
        float s = Screen.height / 1080f;
        Color gold = new Color(0.9f, 0.7f, 0.25f);
        float hp = Mathf.Clamp01((float)Health / maxHealth);
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);

        // red flash when you are hurt, and a soft red glow when health is low
        if (Time.unscaledTime < flashUntil)
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.8f, 0f, 0f, (flashUntil - Time.unscaledTime) / 0.35f * 0.35f));
        else if (hp < 0.25f && !Lost)
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.6f, 0f, 0f, 0.08f + 0.08f * pulse));

        // ----- main panel -----
        float x = 24 * s, y = 24 * s, w = 420 * s;
        Fill(new Rect(x, y, w, 182 * s), new Color(0.05f, 0.03f, 0.03f, 0.7f));
        Fill(new Rect(x, y, w, 4 * s), gold);

        Text(new Rect(x + 18 * s, y + 14 * s, 200 * s, 24 * s), "HEALTH", (int)(18 * s), gold, TextAnchor.MiddleLeft);
        Rect bar = new Rect(x + 18 * s, y + 42 * s, w - 36 * s, 24 * s);
        Fill(new Rect(bar.x - 2 * s, bar.y - 2 * s, bar.width + 4 * s, bar.height + 4 * s), new Color(0.35f, 0.25f, 0.1f));
        Fill(bar, new Color(0.12f, 0.02f, 0.02f));
        Color hc = Color.Lerp(new Color(0.85f, 0.05f, 0.05f), new Color(0.25f, 0.75f, 0.2f), hp);
        Fill(new Rect(bar.x, bar.y, bar.width * hp, bar.height), hc);
        Fill(new Rect(bar.x, bar.y, bar.width * hp, bar.height * 0.4f), new Color(1f, 1f, 1f, 0.15f));
        Text(bar, Health + " / " + maxHealth, (int)(17 * s), Color.white, TextAnchor.MiddleCenter);

        Text(new Rect(x + 18 * s, y + 80 * s, 200 * s, 24 * s), "ARTIFACTS", (int)(18 * s), gold, TextAnchor.MiddleLeft);
        for (int i = 0; i < artifactsNeeded; i++)
        {
            Rect gem = new Rect(x + 34 * s + i * 54 * s, y + 124 * s, 28 * s, 28 * s);
            Matrix4x4 old = GUI.matrix;
            GUIUtility.RotateAroundPivot(45f, gem.center);
            Fill(new Rect(gem.x - 3 * s, gem.y - 3 * s, gem.width + 6 * s, gem.height + 6 * s), new Color(0.35f, 0.25f, 0.1f));
            Fill(gem, i < Artifacts ? new Color(1f, 0.8f, 0.2f) : new Color(0.12f, 0.1f, 0.1f));
            GUI.matrix = old;
        }

        int seconds = Mathf.CeilToInt(timeLeft);
        Color timeColor = timeLeft < 60f ? Color.Lerp(Color.white, new Color(1f, 0.15f, 0.1f), pulse) : Color.white;
        Text(new Rect(x + w - 200 * s, y + 80 * s, 182 * s, 24 * s), "TIME", (int)(18 * s), gold, TextAnchor.MiddleRight);
        Text(new Rect(x + w - 200 * s, y + 108 * s, 182 * s, 56 * s), (seconds / 60) + ":" + (seconds % 60).ToString("00"), (int)(46 * s), timeColor, TextAnchor.MiddleRight);

        // ----- message at the bottom -----
        if (Time.unscaledTime < messageUntil && !(Won || Lost))
        {
            float fadeIn = Mathf.Clamp01((Time.unscaledTime - messageStart) / 0.2f);
            float fadeOut = Mathf.Clamp01(messageUntil - Time.unscaledTime);
            float a = Mathf.Min(fadeIn, fadeOut);
            float mw = Mathf.Min(Screen.width * 0.85f, (message.Length * 15 + 90) * s);
            Rect box = new Rect((Screen.width - mw) / 2f, Screen.height - 170 * s, mw, 64 * s);
            Fill(box, new Color(0.04f, 0.03f, 0.03f, 0.78f * a));
            Fill(new Rect(box.x, box.y, box.width, 3 * s), new Color(gold.r, gold.g, gold.b, a));
            Fill(new Rect(box.x, box.yMax - 3 * s, box.width, 3 * s), new Color(gold.r, gold.g, gold.b, a));
            Text(box, message, (int)(26 * s), new Color(1f, 0.95f, 0.85f, a), TextAnchor.MiddleCenter);
        }

        // ----- win / lose screen -----
        if (Won || Lost)
        {
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.7f));
            Color tc = Won ? new Color(1f, 0.85f, 0.25f) : new Color(0.95f, 0.1f, 0.1f);
            Fill(new Rect(0, Screen.height / 2f - 110 * s, Screen.width, 3 * s), tc);
            Fill(new Rect(0, Screen.height / 2f + 70 * s, Screen.width, 3 * s), tc);
            Text(new Rect(0, Screen.height / 2f - 100 * s, Screen.width, 110 * s), Won ? "YOU ESCAPED!" : "GAME OVER", (int)(96 * s), tc, TextAnchor.MiddleCenter);
            string reason = Won ? "The temple lets you go." : (timeLeft <= 0f ? "The time ran out." : "The temple has claimed you.");
            Text(new Rect(0, Screen.height / 2f + 10 * s, Screen.width, 50 * s), reason, (int)(30 * s), new Color(0.9f, 0.9f, 0.9f), TextAnchor.MiddleCenter);
            Text(new Rect(0, Screen.height / 2f + 90 * s, Screen.width, 50 * s), "Press R to try again", (int)(28 * s), gold, TextAnchor.MiddleCenter);
        }
    }
}