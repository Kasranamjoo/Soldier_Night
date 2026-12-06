using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CaveLightSC : MonoBehaviour
{
    [Header("Intensity")]
    [SerializeField] float minIntensity = 3f;
    [SerializeField] float maxIntensity = 5f;

    [Header("Falloff")]
    [SerializeField] float minFalloff = 0.48f;
    [SerializeField] float maxFalloff = 0.6f;

    [Header("Change Speed")]
    [SerializeField] float changeSpeed = 2f;

    private Light2D light2D;

    private float targetIntensity;
    private float targetFalloff;

    void Start()
    {
        light2D = GetComponent<Light2D>();

        targetIntensity = Random.Range(minIntensity, maxIntensity);
        targetFalloff = Random.Range(minFalloff, maxFalloff);
    }

    void Update()
    {
        light2D.intensity = Mathf.Lerp(
            light2D.intensity,
            targetIntensity,
            changeSpeed * Time.deltaTime
        );

        light2D.falloffIntensity = Mathf.Lerp(
            light2D.falloffIntensity,
            targetFalloff,
            changeSpeed * Time.deltaTime
        );

        // Wenn das Ziel fast erreicht ist → neues zufälliges Ziel
        if (Mathf.Abs(light2D.intensity - targetIntensity) < 0.05f)
        {
            targetIntensity = Random.Range(minIntensity, maxIntensity);
        }

        if (Mathf.Abs(light2D.falloffIntensity - targetFalloff) < 0.01f)
        {
            targetFalloff = Random.Range(minFalloff, maxFalloff);
        }
    }

}
