using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using Gamekit3D.GameCommands;
using UnityEditor;

public class AmbianceTrigger : MonoBehaviour
{
    public enum Action
    {
        Play,
        Stop
    }
    
    [System.Serializable]
    public struct AmbianceSettings
    {
        public AmbianceType ambType;
        public Action action;
    }

    public AmbianceSettings[] triggerEnterSettings;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (AmbianceSettings i in triggerEnterSettings)
            {
                switch (i.action)
                {
                    case Action.Play:
                        AmbianceManager.Instance.PlayAudio(i.ambType);
                        break;
                    case Action.Stop:
                        AmbianceManager.Instance.StopAudio(i.ambType);
                        break;
                }
            }
        }
    }
}


    
