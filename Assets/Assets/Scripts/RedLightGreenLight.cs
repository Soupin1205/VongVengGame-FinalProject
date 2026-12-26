using System.Collections;
using UnityEngine;

public class RedLightGreenLight : MonoBehaviour
{
    public Transform player;      // PlayerArmature
    public Transform startPoint;  // where a caught player goes back to
    public Light eyeLight;        // light on the statue
    public Transform statue;      // BigGuardian
    public float areaSize = 15f;  // half width of the room

    bool isRed, calmed, hadIdol;
    GameObject idol;
    Vector3 lastPosition;

    void Start()
    {
        idol = GameObject.Find("Guardian Statue");
        hadIdol = idol != null;
        lastPosition = player.position;
        StartCoroutine(ChangeLight());
    }

    IEnumerator ChangeLight()
    {
        while (true)
        {
            isRed = false;
            eyeLight.color = Color.green;
            statue.rotation = Quaternion.Euler(0, -90, 0); // looks away
            yield return new WaitForSeconds(Random.Range(2f, 5f));

            // warning, so the player has time to stop
            eyeLight.color = Color.yellow;
            yield return new WaitForSeconds(0.8f);

            eyeLight.color = Color.red;
            statue.rotation = Quaternion.Euler(0, 90, 0);  // faces the player
            lastPosition = player.position;
            isRed = true;
            yield return new WaitForSeconds(Random.Range(1.5f, 3f));
        }
    }

    void LateUpdate()
    {
        // once the small gold statue is taken, the big guardian goes to sleep and the way is free
        if (hadIdol && idol == null && !calmed)
        {
            calmed = true;
            StopAllCoroutines();
            isRed = false;
            eyeLight.color = Color.green;
            statue.rotation = Quaternion.Euler(0, -90, 0);
            if (GameManager.Instance != null) GameManager.Instance.Say("The guardian sleeps. Run to the final gate!");
        }
        if (calmed) return;

        Vector3 move = player.position - lastPosition;
        move.y = 0;
        float speed = move.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPosition = player.position;

        Vector3 fromCenter = player.position - transform.position;
        bool inRoom = Mathf.Abs(fromCenter.x) < areaSize && Mathf.Abs(fromCenter.z) < areaSize;

        if (isRed && inRoom && speed > 0.5f)
            SendBack();
    }

    void SendBack()
    {
        CharacterController body = player.GetComponent<CharacterController>();
        body.enabled = false;
        player.position = startPoint.position;
        body.enabled = true;
        if (GameManager.Instance != null) GameManager.Instance.Damage(10);

        lastPosition = player.position;
        isRed = false;
    }
}