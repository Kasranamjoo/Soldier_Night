using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class StopLightControl : MonoBehaviour
{
    [SerializeField] float lightTimer = 2f;
    [SerializeField] bool is2Light;
    
    Light2D light;

    float firstIntensity;
    float startTime;
    bool isShotDown = true;
    void Start()
    {
        light = GetComponent<Light2D>();
        firstIntensity = light.intensity;
        if (!is2Light)
            startTime = Random.Range(0.2f, 1f);
        else startTime = 0;

    }

    void Update()
    {
        if (startTime > 0)
        {
            startTime -= Time.deltaTime;
        }

        else { 
           if (isShotDown)
           {  
           
               StartCoroutine(TurnOff());
           }
           else
           {
            
               StartCoroutine(TurnOn());
           }
        }

    }


    IEnumerator TurnOff()
    {
        light.intensity = 0f;
        yield return new WaitForSeconds(lightTimer);
        isShotDown = false;

    }
    IEnumerator TurnOn()
    {
        light.intensity = firstIntensity;
        yield return new WaitForSeconds(lightTimer);
        isShotDown = true;
    }
}
