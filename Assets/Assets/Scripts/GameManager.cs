using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Keeps health and artifacts, and draws a simple on-screen display.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int maxHealth = 100;
    public int artifactsNeeded = 3;

    public int Health { get; private set; }
    public int Artifacts { get; private set; }
    public bool Won { get; private set; }
    public bool Lost { get; private set; }

    readonly HashSet<string> collected = new HashSet<string>();

    public bool Has(string artifactName) { return collected.Contains(artifactName); }

    string message = "";
    float messageUntil;

    void Awake()
    {
        Instance = this;
        Health = maxHealth;
        Time.timeScale = 1f;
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
        if (Health == 0) { Lost = true; Time.timeScale = 0f; }
    }

    public void Win()
    {
        if (Won || Lost) return;
        Won = true;
        Time.timeScale = 0f;
    }

    public void Say(string text)
    {
        message = text;
        messageUntil = Time.unscaledTime + 3f;
    }

    void Update()
    {
        if ((Won || Lost) && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        var big = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
        big.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 15, 400, 35), "Health: " + Health + " / " + maxHealth, big);
        GUI.Label(new Rect(20, 45, 400, 35), "Artifacts: " + Artifacts + " / " + artifactsNeeded, big);

        if (Time.unscaledTime < messageUntil)
            GUI.Label(new Rect(20, 80, 600, 35), message, big);

        if (Won || Lost)
        {
            var title = new GUIStyle(big) { fontSize = 48, alignment = TextAnchor.MiddleCenter };
            title.normal.textColor = Won ? Color.yellow : Color.red;
            GUI.Label(new Rect(0, Screen.height / 2f - 60, Screen.width, 80),
                      Won ? "YOU ESCAPED!" : "GAME OVER", title);
            var small = new GUIStyle(big) { alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(0, Screen.height / 2f + 20, Screen.width, 40), "Press R to restart", small);
        }
    }
}