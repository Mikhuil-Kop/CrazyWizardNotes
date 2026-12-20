using CrazyWizardNotes.Creatures.Abstractions;
using UNet.Physics.Abstractions;
using UnityEngine;
using UnityEngine.Pool;

namespace CrazyWizardNotes.Creatures.Realization
{
    public class SpeechBubbleService : ISpeechBubbleService
    {
        private IPhysicsService PhysicsService { get; }
        private SpeechBubbleVisualizer Prefab { get; }
        private ObjectPool<SpeechBubbleVisualizer> Pool { get; }
        private Vector3 Offset { get; }

        public SpeechBubbleService(IPhysicsService physicsService, SpeechBubbleVisualizer prefab)
        {
            PhysicsService = physicsService;
            Prefab = prefab;
            Offset = new Vector3(0, 1.5f, 0);

            Pool = new ObjectPool<SpeechBubbleVisualizer>(
                createFunc: Create,
                actionOnGet: v => { },
                actionOnRelease: v => v.gameObject.SetActive(false),
                actionOnDestroy: v => Object.Destroy(v.gameObject),
                collectionCheck: true,
                defaultCapacity: 8,
                maxSize: 32
            );
        }

        private SpeechBubbleVisualizer Create()
        {
            var instance = Object.Instantiate(Prefab);
            instance.gameObject.SetActive(false);
            return instance;
        }

        public void ShowSpeechBubble(string text, SpacePoint point)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new System.ArgumentException("Argument must be not null nor whitespace.", nameof(text));
            }

            var bubble = Pool.Get();
            var time = Mathf.Clamp(text.Length * 0.05f + 1f, 1.5f, 4f);
            var pos = PhysicsService.GetPosition(point, point.ParentSpace) + Offset;

            bubble.Show(text, pos, time, () => Pool.Release(bubble));
        }
    }
}
