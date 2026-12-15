using UnityEngine;

// Put on Gate_Final. It opens when all artifacts are collected.
// Walk past the gate toward the temple to win.
public class FinalGate : MonoBehaviour
{
    public float openSpeed = 3f;
    public float winZ = 126f;

    bool open;
    float nextHint;
    float startY;
    Transform player;

    void Start()
    {
        startY = transform.position.y;
        var p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        if (!open && gm.Artifacts >= gm.artifactsNeeded)
        {
            open = true;
            gm.Say("The final gate is open!");
        }

        if (!open && player != null && Time.time > nextHint &&
            Vector3.Distance(player.position, transform.position) < 5f)
        {
            nextHint = Time.time + 4f;
            gm.Say("The gate is locked. Find all " + gm.artifactsNeeded + " artifacts.");
        }

        if (open && transform.position.y < startY + 6f)
            transform.position += Vector3.up * openSpeed * Time.deltaTime;

        if (open && player != null && player.position.z > winZ) gm.Win();
    }
}