using UnityEngine;

public class KeyFloat : MonoBehaviour
{
    Vector3 start;

    void Start() { start = transform.position; }

    void Update()
    {
        transform.Rotate(0, 60 * Time.deltaTime, 0, Space.World);
        transform.position = start + Vector3.up * Mathf.Sin(Time.time * 2) * 0.2f;
    }
}