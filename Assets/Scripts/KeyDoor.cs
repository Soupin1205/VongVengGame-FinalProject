using UnityEngine;

// Put on a cube that blocks a doorway. It opens when the player owns the artifact.
public class KeyDoor : MonoBehaviour
{
    public string requiredArtifact = "Golden Key";
    public float openSpeed = 3f;

    bool open;
    float startY;
    float nextHint;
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

        if (!open && gm.Has(requiredArtifact))
        {
            open = true;
            gm.Say("The door opens.");
        }

        if (!open && player != null && Time.time > nextHint &&
            Vector3.Distance(player.position, transform.position) < 5f)
        {
            nextHint = Time.time + 4f;
            gm.Say("The door is locked. You need the " + requiredArtifact + ".");
        }

        if (open && transform.position.y < startY + 6f)
            transform.position += Vector3.up * openSpeed * Time.deltaTime;
    }
}