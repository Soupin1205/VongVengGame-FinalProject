using UnityEngine;

public class FakeTreasure : MonoBehaviour
{
    public Transform player;      // PlayerArmature
    public Transform startPoint;  // where the player is sent back to
    public int damage = 20;

    void Update()
    {
        Vector3 gap = player.position - transform.position;
        gap.y = 0;
        if (gap.magnitude > 1.2f) return;

        CharacterController body = player.GetComponent<CharacterController>();
        body.enabled = false;
        player.position = startPoint.position;
        body.enabled = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Damage(Mathf.Min(damage, 10));
            GameManager.Instance.Say("It was a fake!");
        }
        Destroy(gameObject);
    }
}