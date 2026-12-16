
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

namespace Gamekit3D.GameCommands
{
    public abstract class SimpleTransformer : GameCommandHandler
    {
        public enum LoopType
        {
            Once,
            PingPong,
            Repeat
        }

        public LoopType loopType;
        public float duration = 1;
        public AnimationCurve accelCurve;
        public bool activate = false;
        public SendGameCommand OnStartCommand, OnStopCommand;

        [Range(0, 1)]
        public float previewPosition;

        float time = 0f;
        float position = 0f;
        float direction = 1f;

        protected Platform m_Platform;

        private EventInstance eventInstance;
        public InteractableAudio interactableAudio;

        protected override void Awake()
        {
            base.Awake();
            m_Platform = GetComponentInChildren<Platform>();
        }

        public override void PerformInteraction()
        {
            if (activate)
                return;

            activate = true;

            if (interactableAudio != null)
                eventInstance = interactableAudio.DoorOpen(
                    eventInstance, gameObject);

            if (OnStartCommand != null)
                OnStartCommand.Send();

            Debug.Log("Start");
        }

        private void FixedUpdate()
        {
            if (!activate)
                return;

            if (duration <= 0f)
                duration = 0.01f;

            time += direction * Time.fixedDeltaTime / duration;

            switch (loopType)
            {
                case LoopType.Once:
                    LoopOnce();
                    break;

                case LoopType.PingPong:
                    LoopPingPong();
                    break;

                case LoopType.Repeat:
                    LoopRepeat();
                    break;
            }

            PerformTransform(position);
        }

        public virtual void PerformTransform(float position)
        {
        }

        void LoopPingPong()
        {
            position = Mathf.PingPong(time, 1f);
        }

        void LoopRepeat()
        {
            position = Mathf.Repeat(time, 1f);
        }

        void LoopOnce()
        {
            position = Mathf.Clamp01(time);

            if (position >= 1f || position <= 0f && direction < 0f)
            {
                activate = false;

                if (interactableAudio != null)
                    interactableAudio.DoorClose(eventInstance);

                if (OnStopCommand != null)
                    OnStopCommand.Send();

                direction *= -1f;
                Debug.Log("Stop");
            }
        }
    }
}

