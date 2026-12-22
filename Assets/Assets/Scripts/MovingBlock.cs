using UnityEngine;

public class MovingBlock : MonoBehaviour
{
    public Transform player;      // PlayerArmature
    public Transform startPoint;  // where a hit player goes back to
    public float distance = 3f;   // how far it moves left and right
    public float speed = 2f;
    public float delay = 0f;      // use a different value for each block

    Vector3 center;

    void Start() { center = transform.position; }

    void Update()
    {
        float x = Mathf.Sin(Time.time * speed + delay) * distance;
        transform.position = center + Vector3.right * x;

        Vector3 gap = player.position - transform.position;
        bool hit = Mathf.Abs(gap.x) < 1.1f && Mathf.Abs(gap.z) < 1.1f
                   && gap.y < 0.4f;   // a high jump goes over the block

        if (hit)
        {
            CharacterController body = player.GetComponent<CharacterController>();
            body.enabled = false;
            player.position = startPoint.position;
            body.enabled = true;
            if (GameManager.Instance != null) GameManager.Instance.Damage(10);
        }
    }
}