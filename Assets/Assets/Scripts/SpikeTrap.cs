using System.Collections;
using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    public Transform player;      // PlayerArmature
    public Transform spikes;      // the object that holds the spikes
    public float warning = 0.7f;  // time to run away
    public int damage = 15;

    Vector3 down;
    bool busy;

    void Start() { down = spikes.localPosition; }

    void Update()
    {
        if (!busy && PlayerOnTile()) StartCoroutine(Attack());
    }

    bool PlayerOnTile()
    {
        Vector3 gap = player.position - transform.position;
        return Mathf.Abs(gap.x) < 1f && Mathf.Abs(gap.z) < 1f && gap.y < 0.5f;
    }

    IEnumerator Attack()
    {
        busy = true;
        yield return new WaitForSeconds(warning);

        spikes.localPosition = down + Vector3.up * 1f;
        if (PlayerOnTile() && GameManager.Instance != null)
            GameManager.Instance.Damage(Mathf.Min(damage, 8));

        yield return new WaitForSeconds(1.5f);
        spikes.localPosition = down;

        yield return new WaitForSeconds(1f);
        busy = false;
    }
}