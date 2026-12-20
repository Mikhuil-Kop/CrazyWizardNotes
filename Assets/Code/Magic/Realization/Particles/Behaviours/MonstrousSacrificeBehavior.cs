using CrazyWizardNotes.Nature.Abstractions;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Magic.Realization.Particles
{
    /// <summary>
    /// Чудовищная жертва: в мертвое существо втыкается крест, распространяющий отрицательную LifeEnergy.
    /// </summary>
    public class MonstrousSacrificeBehavior : PindownSpellBase
    {
        public MonstrousSacrificeBehavior(IPhysicsService physicsService, IHasSpacePoint hasSpacePoint)
            : base(physicsService, hasSpacePoint)
        {
        }

        protected override void OnPinned(IActor target, ICustomParticleBehaviorContext context)
        {
            if (target.Is<IHasLifeEnergy>(out var energy) && !energy.IsAlive)
            {
                UnityEngine.Debug.Log("Monstrous Sacrifice: cross pinned into corpse");
            }
            else
            {
                IsPinned = false;
            }
        }

        protected override void OnUnpinned()
        {
            UnityEngine.Debug.Log("Cross pulled out");
        }

        public override void OnUpdate(ICustomParticleBehaviorContext context)
        {
            base.OnUpdate(context);

            if (IsPinned)
            {
                var nearby = PhysicsService.GetActors(new PhysicsConditionParams
                {
                    ShapeCenter = PinPosition,
                    ShapeSize = new Vector2D(4f, 4f),
                    ShapeType = PhysicsShapeType.Circle,
                });

                foreach (var actor in nearby.WithComponents<IHasLifeEnergy>())
                {
                    var energy = actor.Component1;
                    if (energy != null)
                    {
                        energy.LifeEnergy = System.Math.Max(0f, energy.LifeEnergy - 2f * context.DeltaTime);
                    }
                }
            }
        }
    }
}
