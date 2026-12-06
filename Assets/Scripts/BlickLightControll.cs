using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class BlickLightControll : MonoBehaviour
{
    [SerializeField] float min = 0.1f;
    [SerializeField] float max = 1.1f;
    [SerializeField] float minSec = 0.05f;
    [SerializeField] float maxSec = 2f;

    Light2D light;

    private void Start()
    {
        light = GetComponent<Light2D>();
        StartCoroutine(LightBlick());
    }

    IEnumerator LightBlick()
    {
        while (true)
        {
            light.intensity = Random.Range(min, max);
            yield return new WaitForSeconds(Random.Range(minSec, maxSec));
        }
    }
}
