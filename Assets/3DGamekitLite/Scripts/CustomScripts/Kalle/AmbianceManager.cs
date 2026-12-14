using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public enum AmbianceType
{
    None, Jungle, Cave
}
public class AmbianceManager : MonoBehaviour

{
    public static AmbianceManager Instance { get; private set; }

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayAmbiance(AmbianceType ambType)
    {
        currentAmbiance = ambType;
        Debug.Log("Current ambiance is:");
    }
}
