using UnityEngine;
using UnityEngine.SceneManagement;

// Call BestTime.Win(); when the player wins, and BestTime.Hurt(); when the player takes damage.
// No need to put this on any object.
public class BestTime : MonoBehaviour
{
    static BestTime shown;

    float time;
    float best;
    bool newBest;
    static bool hurt;
    Texture2D star;

    // a new or restarted level starts with no damage
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Watch()
    {
        hurt = false;
        SceneManager.sceneLoaded += (scene, mode) => hurt = false;
    }

    public static void Hurt()
    {
        hurt = true;
    }

    // shown on the character screen
    public static string BestText()
    {
        float b = PlayerPrefs.GetFloat("bestTime", 0f);
        return b <= 0f ? "Best time: none yet" : "Best time to beat: " + Format(b);
    }

    public static void Win()
    {
        if (shown != null) return;   // only count the win once
        shown = new GameObject("BestTime").AddComponent<BestTime>();
        shown.Save();
    }

    void Save()
    {
        star = MakeStar(128);

        // game seconds since the scene loaded; it does not count while the game is paused
        time = Time.timeSinceLevelLoad;
        best = PlayerPrefs.GetFloat("bestTime", 0f);   // 0 means no win yet

        if (best <= 0f || time < best)
        {
            newBest = true;
            best = time;
            PlayerPrefs.SetFloat("bestTime", best);
            PlayerPrefs.Save();
        }
    }

    // draws a five-pointed star into a picture, so no image file or special font is needed
    static Texture2D MakeStar(int size)
    {
        Vector2[] p = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float angle = (90f + i * 36f) * Mathf.Deg2Rad;
            float radius = size * (i % 2 == 0 ? 0.5f : 0.21f);
            p[i] = new Vector2(size / 2f + Mathf.Cos(angle) * radius, size / 2f + Mathf.Sin(angle) * radius);
        }

        Texture2D t = new Texture2D(size, size);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                bool inside = false;
                for (int i = 0, j = 9; i < 10; j = i++)
                    if ((p[i].y > y) != (p[j].y > y) && x < (p[j].x - p[i].x) * (y - p[i].y) / (p[j].y - p[i].y) + p[i].x)
                        inside = !inside;
                t.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        t.Apply();
        return t;
    }

    static string Format(float seconds)
    {
        int t = Mathf.FloorToInt(seconds * 100f);
        return string.Format("{0}:{1:00}.{2:00}", t / 6000, t / 100 % 60, t % 100);
    }

    void OnGUI()
    {
        GUI.depth = -10;   // draw on top of other GUI screens

        float s = Screen.height / 1080f;
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = (int)(34 * s);
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.UpperCenter;
        style.padding.top = (int)(16 * s);
        style.normal.textColor = newBest ? new Color(1f, 0.8f, 0.25f) : Color.white;

        string text = "Your time: " + Format(time) + "\nBest time: " + Format(best);
        if (newBest) text = "NEW BEST!\n" + text;

        int stars = time < 180f ? 3 : time < 300f ? 2 : 1;   // under 3 minutes, under 5, or more
        if (!hurt) text += "\nPERFECT RUN!";

        Rect box = new Rect((Screen.width - 500 * s) / 2f, 120 * s, 500 * s, 300 * s);
        GUI.Box(box, text, style);

        // three stars: gold for earned, dark for not earned
        float size = 72 * s;
        for (int i = 0; i < 3; i++)
        {
            GUI.color = i < stars ? new Color(1f, 0.8f, 0.2f) : new Color(0.25f, 0.22f, 0.2f);
            GUI.DrawTexture(new Rect(box.center.x + (i - 1) * 90 * s - size / 2f, box.yMax - 88 * s, size, size), star);
        }
        GUI.color = Color.white;
    }
}