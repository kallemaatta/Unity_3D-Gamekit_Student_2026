using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public enum AmbianceType
{
    None, Jungle, Cave, Weather
}

public class AmbianceManager : MonoBehaviour

{
    public static AmbianceManager Instance { get; private set; }

    [Header("Ambiance Emitter")] 
    [SerializeField] private StudioEventEmitter ambianceOutsideEmitter;
    [SerializeField] private StudioEventEmitter ambianceInsideEmitter;
    [SerializeField] private StudioEventEmitter ambianceWeatherEmitter;
    [SerializeField] private StudioEventEmitter emitter;

    public AmbianceType currentAmbiance = AmbianceType.None;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        DontDestroyOnLoad(this);
    }

    private void Update()
    {
        transform.position = GameObject.FindWithTag("Player").transform.position;
    }

    private void GetAmbiance(AmbianceType ambType)
    {
        switch (ambType)
        {
            case AmbianceType.Jungle:
                emitter = ambianceOutsideEmitter;
                break;
            case AmbianceType.Cave:
                emitter = ambianceInsideEmitter;
                break;
        }
    }

    public void PlayAudio(AmbianceType ambType)
    {
        GetAmbiance(ambType);
        if (!emitter.IsActive)
            emitter.Play();
        else
            emitter.Stop();
        }

    public void StopAudio(AmbianceType ambType)
    {
        Debug.Log("Stop: " + ambType);
    }

    public void PlayAmbiance(AmbianceType ambType)
    {
        StudioEventEmitter previousEmitter = emitter;
        GetAmbiance(ambType);
        if (previousEmitter == emitter)
        {
            return;
        }

        if (previousEmitter != null)
        {
            previousEmitter.Stop();
        }

        emitter.Play();
    }
    
    
    }


