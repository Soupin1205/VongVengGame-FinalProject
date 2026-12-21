using UnityEngine;
using UnityEngine.InputSystem;

// Put on a sphere or any object. Walk close and press E to collect it.
public class Artifact : MonoBehaviour
{
    public string artifactName = "Golden Key";
    public float pickupDistance = 2.5f;

    bool playerNear;

    void Awake()
    {
        // Replace the normal collider with a bigger trigger around the item
        var old = GetComponent<Collider>();
        if (old != null) Destroy(old);
        var trigger = gameObject.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = pickupDistance / Mathf.Max(0.01f, transform.lossyScale.x);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            if (GameManager.Instance != null) GameManager.Instance.Say("Press E to collect " + artifactName);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playerNear = false;
    }

    void Update()
    {
        transform.Rotate(0f, 60f * Time.deltaTime, 0f);

        if (playerNear && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            GameManager.Instance.AddArtifact(artifactName);
            Destroy(gameObject);
        }
    }
}