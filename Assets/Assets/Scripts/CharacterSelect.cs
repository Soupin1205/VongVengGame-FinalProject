using System.Collections.Generic;
using UnityEngine;

// Lets the player pick a character before the game starts.
// Put it on PlayerArmature. Fill the list in the Inspector.
public class CharacterSelect : MonoBehaviour
{
    [System.Serializable]
    public class Choice
    {
        public string displayName = "Character";
        public GameObject[] parts;   // the model (for the robot: Geometry and Skeleton)
        public Avatar avatar;        // leave empty: it is read from the model
    }

    public Animator playerAnimator;   // the Animator on PlayerArmature
    public Choice[] choices;
    public float characterHeight = 1.8f;   // in meters; the robot is about this tall

    int index;
    bool choosing = true;
    MonoBehaviour controller;
    Quaternion startRotation;
    Transform cameraRoot;
    Quaternion cameraRotation;
    Avatar robotAvatar;
    Texture2D white;

    void Start()
    {
        if (playerAnimator == null) playerAnimator = GetComponent<Animator>();
        if (playerAnimator == null)
        {
            Debug.LogError("CharacterSelect: put this script on PlayerArmature, or drag PlayerArmature into Player Animator.");
            enabled = false;
            return;
        }

        // an empty list is filled automatically from the models inside PlayerArmature
        if (choices == null || choices.Length == 0) choices = AutoFill();
        if (choices.Length == 0)
        {
            Debug.LogError("CharacterSelect: no characters found. Drag the character models onto PlayerArmature in the Hierarchy.");
            enabled = false;
            return;
        }

        // every character must be an object in the Hierarchy, not a file from the Project window
        foreach (Choice c in choices)
        {
            bool ok = c.parts != null && c.parts.Length > 0;
            if (ok)
                foreach (GameObject part in c.parts)
                    if (part == null || !part.scene.IsValid()) ok = false;
            if (!ok)
            {
                Debug.LogError("CharacterSelect: '" + c.displayName + "' has an empty slot or a Project file. Drag the model from the Hierarchy, under PlayerArmature.");
                enabled = false;
                return;
            }
        }

        // put every added model exactly on the player (the robot's own parts are left alone)
        foreach (Choice c in choices)
            foreach (GameObject part in c.parts)
            {
                if (part.name == "Geometry" || part.name == "Skeleton" || part.transform.parent != playerAnimator.transform) continue;
                Debug.Log(part.name + " was at local position " + part.transform.localPosition + ", moved to 0, 0, 0");
                part.transform.localPosition = Vector3.zero;
                part.transform.localRotation = Quaternion.identity;
                SetHeight(part);
            }

        robotAvatar = playerAnimator.avatar;
        startRotation = playerAnimator.transform.rotation;
        cameraRoot = playerAnimator.transform.Find("PlayerCameraRoot");
        if (cameraRoot != null) cameraRotation = cameraRoot.rotation;

        foreach (MonoBehaviour m in playerAnimator.GetComponents<MonoBehaviour>())
            if (m.GetType().Name == "ThirdPersonController") controller = m;

        // read each model's avatar, then switch the model's own Animator off
        for (int i = 0; i < choices.Length; i++)
        {
            Choice c = choices[i];
            if (c.parts == null || c.parts.Length == 0) continue;

            Animator own = c.parts[0].GetComponent<Animator>();
            if (own != null && own != playerAnimator)
            {
                if (c.avatar == null && own.avatar != null && own.avatar.isHuman) c.avatar = own.avatar;
                own.enabled = false;
            }
            if (c.avatar == null)
            {
                if (i > 0) Debug.LogError(c.displayName + ": set the model's Rig to Humanoid (Rig tab, Animation Type, Apply).");
                c.avatar = robotAvatar;
            }
        }

        foreach (Choice c in choices)   // turn old pink materials into URP materials, keeping the pictures
            foreach (GameObject part in c.parts)
                if (part != null) FixMaterials(part);

        white = new Texture2D(1, 1);
        white.SetPixel(0, 0, Color.white);
        white.Apply();

        index = Mathf.Clamp(PlayerPrefs.GetInt("character", 0), 0, choices.Length - 1);
        Apply(index);
        playerAnimator.transform.Rotate(0, 180f, 0);   // face the camera
        if (cameraRoot != null) cameraRoot.rotation = cameraRotation;

        Time.timeScale = 0f;
        if (controller != null) controller.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // scales a model up or down until it is characterHeight tall
    void SetHeight(GameObject model)
    {
        model.SetActive(true);
        SkinnedMeshRenderer[] meshes = model.GetComponentsInChildren<SkinnedMeshRenderer>();
        if (meshes.Length == 0) return;

        Bounds b = meshes[0].bounds;
        foreach (SkinnedMeshRenderer m in meshes) b.Encapsulate(m.bounds);
        if (b.size.y > 0.001f) model.transform.localScale *= characterHeight / b.size.y;
    }

    // Mixamo models arrive with old "Standard" materials, which look pink in URP.
    // This copies their picture, color and normal map onto a URP Lit material.
    void FixMaterials(GameObject root)
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) return;

        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            Material[] mats = r.materials;
            bool changed = false;
            for (int i = 0; i < mats.Length; i++)
            {
                Material old = mats[i];
                if (old == null || old.shader == null || old.shader.name.StartsWith("Universal Render Pipeline")) continue;

                Material m = new Material(lit);
                m.name = old.name;
                if (old.HasProperty("_MainTex")) m.SetTexture("_BaseMap", old.GetTexture("_MainTex"));
                if (old.HasProperty("_Color")) m.SetColor("_BaseColor", old.GetColor("_Color"));
                if (old.HasProperty("_BumpMap") && old.GetTexture("_BumpMap") != null)
                {
                    m.SetTexture("_BumpMap", old.GetTexture("_BumpMap"));
                    m.EnableKeyword("_NORMALMAP");
                }
                m.SetFloat("_Smoothness", 0.2f);
                mats[i] = m;
                changed = true;
            }
            if (changed) r.materials = mats;
        }
    }

    Choice[] AutoFill()
    {
        List<Choice> list = new List<Choice>();
        List<GameObject> robot = new List<GameObject>();

        foreach (Transform child in playerAnimator.transform)
        {
            if (child.name == "Geometry" || child.name == "Skeleton") { robot.Add(child.gameObject); continue; }
            if (child.name == "PlayerCameraRoot") continue;
            if (child.GetComponentInChildren<SkinnedMeshRenderer>(true) == null) continue;

            Choice c = new Choice();
            c.displayName = child.name.Replace("_", " ");
            c.parts = new GameObject[] { child.gameObject };
            list.Add(c);
        }

        if (robot.Count > 0)
        {
            Choice r = new Choice();
            r.displayName = "Robot";
            r.parts = robot.ToArray();
            list.Insert(0, r);
        }
        return list.ToArray();
    }

    void Apply(int i)
    {
        index = i;
        for (int j = 0; j < choices.Length; j++)
            foreach (GameObject part in choices[j].parts)
                if (part != null) part.SetActive(j == i);

        if (choices[i].avatar != null) playerAnimator.avatar = choices[i].avatar;
        playerAnimator.Rebind();
        playerAnimator.Update(0f);
    }

    void Begin()
    {
        choosing = false;
        PlayerPrefs.SetInt("character", index);
        PlayerPrefs.Save();
        playerAnimator.transform.rotation = startRotation;
        if (cameraRoot != null) cameraRoot.rotation = cameraRotation;
        Time.timeScale = 1f;
        if (controller != null) controller.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!choosing) return;

        playerAnimator.transform.Rotate(0, 40f * Time.unscaledDeltaTime, 0);   // slow turntable
        if (cameraRoot != null) cameraRoot.rotation = cameraRotation;   // the camera stays still

        // Starter Assets locks the mouse again when the window gets focus, so free it every frame
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // keys are read from GUI events, which still arrive while the game is paused
    void ReadKeys()
    {
        Event e = Event.current;
        if (e.type != EventType.KeyDown) return;

        int n = choices.Length;
        int number = e.keyCode - KeyCode.Alpha1;

        if (number >= 0 && number < n && number < 9) Apply(number);
        else if (e.keyCode == KeyCode.D || e.keyCode == KeyCode.RightArrow) Apply((index + 1) % n);
        else if (e.keyCode == KeyCode.A || e.keyCode == KeyCode.LeftArrow) Apply((index + n - 1) % n);
        else if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter || e.keyCode == KeyCode.Space) Begin();
        else return;
        e.Use();
    }

    Rect ButtonRect(int i, float s)
    {
        int n = choices.Length;
        float bw = 260 * s, bh = 70 * s, gap = 20 * s;
        float total = n * bw + (n - 1) * gap;
        float x0 = (Screen.width - total) / 2f;
        float y = Screen.height - 250 * s;
        return new Rect(x0 + i * (bw + gap), y, bw, bh);
    }

    Rect StartRect(float s)
    {
        float y = Screen.height - 250 * s;
        return new Rect((Screen.width - 380 * s) / 2f, y + 105 * s, 380 * s, 66 * s);
    }

    void Fill(Rect r, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(r, white);
        GUI.color = Color.white;
    }

    void Text(Rect r, string text, int size, Color color)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = size;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.clipping = TextClipping.Overflow;
        style.normal.textColor = color;
        style.hover.textColor = color;
        GUI.Label(r, text, style);
    }

    void OnGUI()
    {
        if (!choosing) return;

        ReadKeys();
        if (!choosing) return;

        float s = Screen.height / 1080f;
        Color gold = new Color(0.9f, 0.7f, 0.25f);

        Fill(new Rect(0, 0, Screen.width, 170 * s), new Color(0.03f, 0.02f, 0.02f, 0.75f));
        Fill(new Rect(0, 170 * s, Screen.width, 3 * s), gold);
        Text(new Rect(0, 30 * s, Screen.width, 80 * s), "CHOOSE YOUR EXPLORER", (int)(60 * s), gold);
        Text(new Rect(0, 106 * s, Screen.width, 40 * s), "Click a name, or A / D, arrow keys or 1 - " + choices.Length + "   -   Enter to start", (int)(24 * s), new Color(0.9f, 0.9f, 0.9f));

        Text(new Rect(0, 185 * s, Screen.width, 50 * s), BestTime.BestText(), (int)(30 * s), gold);

        int n = choices.Length;
        float y = Screen.height - 250 * s;

        Fill(new Rect(0, y - 30 * s, Screen.width, 250 * s), new Color(0.03f, 0.02f, 0.02f, 0.75f));
        Fill(new Rect(0, y - 30 * s, Screen.width, 3 * s), gold);

        for (int i = 0; i < n; i++)
        {
            Rect r = ButtonRect(i, s);
            bool on = i == index;
            Fill(r, on ? gold : new Color(0.3f, 0.25f, 0.15f));
            Fill(new Rect(r.x + 4 * s, r.y + 4 * s, r.width - 8 * s, r.height - 8 * s), on ? new Color(0.25f, 0.18f, 0.05f) : new Color(0.08f, 0.06f, 0.06f));
            Text(r, choices[i].displayName, (int)(28 * s), on ? Color.white : new Color(0.75f, 0.7f, 0.6f));
            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) Apply(i);
        }

        Rect start = StartRect(s);
        Fill(start, gold);
        Text(start, "START  (Enter)", (int)(30 * s), new Color(0.1f, 0.06f, 0.02f));

        if (n < 2)
            Text(new Rect(0, y - 80 * s, Screen.width, 40 * s), "Only 1 character found: drag more models onto PlayerArmature", (int)(26 * s), Color.red);

        if (GUI.Button(start, GUIContent.none, GUIStyle.none)) Begin();
    }
}