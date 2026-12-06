using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class InCaveController : MonoBehaviour
{
    [SerializeField] CinemachineCamera followCamera;
    [SerializeField] CinemachineCamera caveCamera;
    [SerializeField] ParticleSystem fogParticle;

    Light2D globalLight;
    GameObject GV; 
    Volume volume;
    Vignette vignette;


    float firstVignette;
    float firstGlobalLightPower;
    float camFirstZoom;
    bool entered, exited;
    bool isInCave;
    void Start() { 
        entered = false; 
        exited = false; 
        GV = GameObject.FindGameObjectWithTag("GV_2").gameObject; 
        volume = GV.GetComponent<Volume>(); volume.profile.TryGet(out vignette); 
        firstVignette = vignette.intensity.value;
        globalLight = GameObject.FindGameObjectWithTag("GlobalLight").gameObject.GetComponent<Light2D>();
        firstGlobalLightPower = globalLight.intensity;
        isInCave = false;
    } 
        
    void Update() { 
        EnteredCave(); 
        ExitedCave();

    } 

    private void OnTriggerEnter2D(Collider2D collision) 
    { 
        if (collision.CompareTag("Player")) 
        { 
            entered = true;
            exited = false;
            isInCave = true;
        }
    } 
    private void OnTriggerExit2D(Collider2D collision) 
    {
        if (collision.CompareTag("Player"))
        {
            exited = true;
            entered = false;
            isInCave = false;
        }
    } 
    void EnteredCave() {
        if (!entered || exited) return; 
       
            vignette.intensity.value += 0.001f;
            globalLight.intensity -= 0.00001f;

        fogParticle.Stop();
        caveCamera.gameObject.SetActive(true);
        followCamera.gameObject.SetActive(false);
         

        if (globalLight.intensity >= 0.4f) {

            globalLight.intensity = 0.4f;
           }

        if (vignette.intensity.value >= 0.25f) 
        { 
            vignette.intensity.value = 0.25f; 
            entered = false;
        } 

    }
    void ExitedCave()
    {
        if (!exited || entered)
            return;

        fogParticle.Play();
        vignette.intensity.value -= 0.001f;
        globalLight.intensity += 0.001f;

        
        caveCamera.gameObject.SetActive(false);
        followCamera.gameObject.SetActive(true);


        if (globalLight.intensity >= firstGlobalLightPower)
        {

            globalLight.intensity = firstGlobalLightPower;
        }


        if (vignette.intensity.value <= firstVignette)
        {
            vignette.intensity.value = firstVignette;
            entered = false;
        }

    }

    public bool IsInCave()
    {
        return isInCave;
    }
}
