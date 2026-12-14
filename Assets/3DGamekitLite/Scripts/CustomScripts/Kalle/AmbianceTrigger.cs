using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using Gamekit3D.GameCommands;

public class AmbianceTrigger : MonoBehaviour
{

    public AmbianceType enterAmbiance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AmbianceManager.Instance.PlayAmbiance(enterAmbiance);
        }
    }
}
