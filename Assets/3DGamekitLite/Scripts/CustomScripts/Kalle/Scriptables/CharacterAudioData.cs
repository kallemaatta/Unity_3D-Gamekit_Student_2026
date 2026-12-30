using UnityEngine;
using FMOD.Studio;
using FMODUnity; 

[CreateAssetMenu(fileName = "CharacterAudioData", menuName = "Scriptable Objects/CharacterAudioData")]
public class CharacterAudioData : ScriptableObject
{
    [Header("Movement sounds")] 
    public EventReference footstepEvent;
    public EventReference jumpEvent;
    public EventReference landEvent;

    [Header("Attack sounds")] 
    public EventReference meleeEvent;
    public EventReference rangedEvent;

    [Header("Damage sounds")] 
    public EventReference damageEvent;

    [Header("Enemy sounds")] 
    public EventReference walkEvent;
    public EventReference deathEvent;
    public EventReference spitEvent;
    public EventReference biteEvent;

    [Header("Grenadier sounds")] 
    public EventReference grenadeEvent;
    public EventReference punchEvent;
    public EventReference lightningEvent;
    public EventReference grenadierDamageEvent;
    public EventReference grenadierWalkEvent;
    public EventReference grenadierDeathEvent;
}
