using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Gamekit3D
{
    [RequireComponent(typeof(Collider))]
    public class DeathVolume : MonoBehaviour
    {
        public GameObject audioObject;
        public InteractableAudio interactableAudio;

        void OnTriggerEnter(Collider other)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null && other.transform.root == player.transform.root)
            {
                var pc = player.GetComponent<PlayerController>();

                if (pc != null)
                {
                    if (audioObject != null && interactableAudio != null)
                    {
                        audioObject.transform.position = player.transform.position;
                        interactableAudio.AcidSplash(audioObject.transform);
                    }
                    
                    pc.Die(new Damageable.DamageMessage());
                }
            }
            
            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                Debug.Log("Entered deathvolume: " + other.name);

                var dam = other.GetComponent<Damageable>();

                if (dam != null)
                {
                    dam.OnDeath.Invoke();
                }
            }
        }

        void Reset()
        {
            if (LayerMask.LayerToName(gameObject.layer) == "Default")
                gameObject.layer = LayerMask.NameToLayer("Environment");

            var c = GetComponent<Collider>();

            if (c != null)
                c.isTrigger = true;
        }
    }
}