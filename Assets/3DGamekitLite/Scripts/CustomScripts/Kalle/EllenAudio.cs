using System.Numerics;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using Vector3 = UnityEngine.Vector3;

public class EllenAudio : MonoBehaviour
{
    public CharacterAudioData ellenAudioData;

    private EventInstance meleeInstance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAttackPlay(int comboValue, GameObject meleeObj)
    {
        meleeInstance = RuntimeManager.CreateInstance(ellenAudioData.meleeEvent);
       
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);

        meleeInstance.setParameterByName("ComboValue", comboValue);

        meleeInstance.start();

        meleeInstance.release();
        meleeInstance.clearHandle();
        Debug.Log("Play Melee Combo: " + comboValue);
    }

    public void FootstepAudioPlay(GameObject footObj)
    {
        RaycastHit hit;
        if (Physics.Raycast(footObj.transform.position, Vector3.down, out hit, 1f))
        {
            Debug.Log("Footstep on: " + hit.collider.tag);
            Debug.DrawRay(footObj.transform.position, Vector3.down * 1, Color.green, 1f);

            EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.footstepEvent);
            RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
            switch (hit.collider.tag)
            {
                case "Grass":
                    eventInstance.setParameterByName("SurfaceType", 0f);
                    break;
                case "Dirt":
                    eventInstance.setParameterByName("SurfaceType", 1f);
                    break;
                default:
                    eventInstance.setParameterByName("SurfaceType", 0f);
                    break;
            }

            eventInstance.start();
            eventInstance.release();
        }
        else
        {
            Debug.Log("No hit!");
            Debug.DrawRay(footObj.transform.position, Vector3.down * 1, Color.red, 1f);
        }
    }

    public void JumpAudioPlay()
    {
        RuntimeManager.PlayOneShot(ellenAudioData.jumpEvent, transform.position);
    }

    public void LandAudioPlay()
    {
        RuntimeManager.PlayOneShot(ellenAudioData.landEvent, transform.position); 
    }

    public void DamageAudioPlay()
    {
        RuntimeManager.PlayOneShot(ellenAudioData.damageEvent, transform.position);
    }
    
    
    
}
