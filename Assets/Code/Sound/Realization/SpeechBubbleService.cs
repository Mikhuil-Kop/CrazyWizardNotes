using System;
using UnityEngine;
using UnityEngine.Pool;
using UNet.Sound.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Sound.Realization
{
    public class SpeechBubbleService
    {
        private readonly ISoundService soundService;
        private readonly ObjectPool<SpeechBubbleView> pool;
        private readonly SpeechBubbleView prefab;
        private readonly float yOffset = 1.5f;

        public SpeechBubbleService(ISoundService soundService, SpeechBubbleView prefab)
        {
            this.soundService = soundService;
            this.prefab = prefab;

            pool = new ObjectPool<SpeechBubbleView>(
                createFunc: Create,
                actionOnGet: v => { },
                actionOnRelease: v => v.gameObject.SetActive(false),
                actionOnDestroy: v => UnityEngine.Object.Destroy(v.gameObject),
                collectionCheck: true,
                defaultCapacity: 8,
                maxSize: 32
            );

            soundService.OnSoundRecieved += OnSoundRecieved;
        }

        private SpeechBubbleView Create()
        {
            var instance = UnityEngine.Object.Instantiate(prefab);
            instance.gameObject.SetActive(false);
            return instance;
        }

        private void OnSoundRecieved(OnSoundRecievedEventArgs args)
        {
            if (args.Source == null || string.IsNullOrEmpty(args.Sound))
                return;

            var bubble = pool.Get();
            var worldPos = ToVector3(args.Source.SoundSourcePosition) + Vector3.up * yOffset;

            bubble.Show(args.Sound, worldPos, Mathf.Clamp(args.Sound.Length * 0.05f + 1f, 1.5f, 4f),
                () => pool.Release(bubble));
        }

        private static Vector3 ToVector3(SpacePoint point)
        {
            // Adapt to your Vector2D (X/Y → X/Y or X/Z)
            return new Vector3(point.Position.X, point.Position.Y, 0f);
        }
    }
}
