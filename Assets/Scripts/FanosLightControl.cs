using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FanosLightControl : MonoBehaviour
{
    [SerializeField] private float speed = 0.05f;

    private float min;
    private float max;
    private bool lightUp = true;

    private Light2D light2D;

    void Start()
    {
        light2D = GetComponent<Light2D>();

        min = light2D.intensity - 0.02f;
        max = light2D.intensity + 0.02f;
    }

    void Update()
    {
        if (lightUp)
        {
            light2D.intensity += speed * Time.deltaTime;

            if (light2D.intensity >= max)
                lightUp = false;
        }
        else
        {
            light2D.intensity -= speed * Time.deltaTime;

            if (light2D.intensity <= min)
                lightUp = true;
        }
    }
}
