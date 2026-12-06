using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GlobalEffectControl : MonoBehaviour
{
    Transform player;
    [SerializeField] float speed = 20f;

    [Header("LightStrike")]
    [SerializeField] ParticleSystem lightStrikeParticle;
    [SerializeField] AudioSource lightStrikeSFX;
    [SerializeField] Light2D lightStrikeLight;
    [SerializeField] float minTimePlay = 5f;
    [SerializeField] float maxTimePlay = 15f;
    [SerializeField] float lightStrikeParticleTimeDifference = 0.5f;
    [SerializeField] float lightLatancy = 0.5f;

    InCaveController inCaveController;

    float avgPlay;
    bool hasRondomIntensity = false;
    bool goUp = true;
    bool canLight = false;
    float maxIntesity;
    void Start()
    {
        inCaveController = FindFirstObjectByType<InCaveController>();
        player = GameObject.FindGameObjectWithTag("Player").gameObject.transform;
        transform.position = new Vector2(player.position.x , transform.position.y);
        avgPlay = Random.Range(minTimePlay , maxTimePlay);
        lightStrikeLight.intensity = 0f;
    }

    
    void Update()
    {

        if (transform.position.x != player.position.x)
        {
            Vector2 nextpos = new Vector2(player.position.x, transform.position.y);
            transform.position = Vector2.MoveTowards(transform.position, nextpos, speed * Time.deltaTime);
        }

        if (inCaveController.IsInCave())
            return;

            LightStrikePlay();

        if (canLight)
            LightStrikeLightBehave();
    }

    void LightStrikePlay()
    {
        if (avgPlay <= 0) 
        {
            StartCoroutine(PlayStrikeParticle());
            lightStrikeSFX.Play();
           avgPlay = Random.Range(minTimePlay, maxTimePlay);
        }
        else
        avgPlay -= Time.deltaTime;


    }
    IEnumerator PlayStrikeParticle()
    {
        yield return new WaitForSeconds(lightStrikeParticleTimeDifference);
        lightStrikeParticle.Play();
        yield return new WaitForSeconds(lightLatancy);
        canLight = true;

    }

    void LightStrikeLightBehave()
    {
        if(!canLight) return;


        if(!hasRondomIntensity)
        {
            hasRondomIntensity = true;
            maxIntesity = Random.Range(0.3f , 0.8f);
            goUp = true;
        }

        if (lightStrikeLight.intensity <= maxIntesity && goUp)
        {
            lightStrikeLight.intensity += 0.08f;
        }

        else
        {

            goUp = false;

            lightStrikeLight.intensity -= 0.1f;

            if (lightStrikeLight.intensity <=  0f)
            {
                lightStrikeLight.intensity = 0f;
                canLight = false;
                hasRondomIntensity = false;
                print("Done");
            }
                
        }
        lightStrikeLight.falloffIntensity = Random.Range(0.7f , 1f);
    }
}
