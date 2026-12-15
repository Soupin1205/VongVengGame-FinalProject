using UnityEngine;

// Put on a flat cube on the floor. It hurts the player while they stand on it.
public class Trap : MonoBehaviour
{
    public int damage = 10;
    public float secondsBetweenHits = 1f;

    float nextHit;

    void Awake()
    {
        var c = GetComponent<Collider>();
        if (c != null) c.isTrigger = true;

        var r = GetComponent<Renderer>();
        if (r != null) r.material.color = new Color(0.8f, 0.1f, 0.1f);
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player") || Time.time < nextHit) return;
        nextHit = Time.time + secondsBetweenHits;
        if (GameManager.Instance != null) GameManager.Instance.Damage(damage);
    }
}