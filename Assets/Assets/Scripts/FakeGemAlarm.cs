using System.Collections;
using UnityEngine;

// Put on FakeGem. Touching it hurts the player, then wakes the hidden traps.
public class FakeGemAlarm : MonoBehaviour
{
    public int damage = 20;
    public float warningSeconds = 1f;    // time to run before the traps appear
    public GameObject[] wakeUp;          // traps to switch on: untick them in the Inspector first
    public AudioClip warningSound;       // optional

    bool used;

    void Awake()
    {
        var c = GetComponent<Collider>();
        if (c != null) c.isTrigger = true;
        else Debug.LogError("FakeGemAlarm: add a Box Collider to " + name);
    }

    void OnTriggerEnter(Collider other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;

        if (GameManager.Instance != null) GameManager.Instance.Damage(damage);
        if (warningSound != null) AudioSource.PlayClipAtPoint(warningSound, transform.position);
        StartCoroutine(WakeTraps());
    }

    IEnumerator WakeTraps()
    {
        yield return new WaitForSeconds(warningSeconds);
        foreach (GameObject item in wakeUp)
            if (item != null) item.SetActive(true);
    }
}
