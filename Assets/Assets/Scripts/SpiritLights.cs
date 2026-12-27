using System.Collections;
using UnityEngine;

public class SpiritLights : MonoBehaviour
{
    Transform player;
    bool started;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        Vector3 p = player.position;
        if (!started && p.z > 6f && p.z < 20f && Mathf.Abs(p.x) < 6f)
        {
            started = true;
            StartCoroutine(LightUp());
        }
    }

    IEnumerator LightUp()
    {
        Color color = new Color(0.1f, 1f, 0.75f);
        for (int i = 0; i < 5; i++)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(orb.GetComponent<Collider>());
                orb.transform.position = new Vector3(side * 2.8f, 2.2f, 18f + i * 7f);
                orb.transform.localScale = Vector3.one * 0.3f;

                Material m = orb.GetComponent<Renderer>().material;
                m.color = color;
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", color * 4f);

                Light l = orb.AddComponent<Light>();
                l.color = color;
                l.intensity = 4f;
                l.range = 6f;
            }
            yield return new WaitForSeconds(0.35f);
        }
    }
}