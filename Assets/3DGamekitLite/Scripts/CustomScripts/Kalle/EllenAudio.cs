using UnityEngine;
using FMOD.Studio;
using FMODUnity;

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
}
