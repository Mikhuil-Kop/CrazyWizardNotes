using CrazyWizardNotes.LifeEnergy.Abstractions;
using CrazyWizardNotes.Mind.Abstractions;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Magic.Realization.Particles
{
    /// <summary>
    /// Агнец: живое существо теряет сознание, зависает, получает и распределяет LifeEnergy.
    /// </summary>
    public class LambBehavior : PindownSpellBase
    {
        public LambBehavior(IPhysicsService physicsService, IHasSpacePoint hasSpacePoint)
            : base(physicsService, hasSpacePoint)
        {
        }

        protected override void OnPinned(IActor target, ICustomParticleBehaviorContext context)
        {
            if (target.Is<IHasMind>(out var mind))
            {
                mind.MindIsEnabled = false;
            }

            // Зависание: отключить физику движения или применить силу
            UnityEngine.Debug.Log("Lamb pinned: consciousness disabled");
        }

        protected override void OnUnpinned()
        {
            if (PinnedTarget != null && PinnedTarget.Is<IHasMind>(out var mind))
            {
                mind.MindIsEnabled = true;
            }
        }

        public override void OnUpdate(ICustomParticleBehaviorContext context)
        {
            base.OnUpdate(context);

            if (IsPinned && PinnedTarget != null)
            {
                if (PinnedTarget.Is<IHasLifeEnergy>(out var energy) && energy.IsAlive)
                {
                    // Прилив энергии
                    energy.LifeEnergy = System.Math.Min(energy.MaxLifeEnergy, energy.LifeEnergy + 3f * context.DeltaTime);

                    // Распределяет вокруг
                    var nearby = PhysicsService.GetActors(new PhysicsConditionParams
                    {
                        ShapeCenter = PinPosition,
                        ShapeSize = new Vector2D(3f, 3f),
                        ShapeType = PhysicsShapeType.Circle,
                    });

                    foreach (var actor in nearby.WithComponents<IHasLifeEnergy>())
                    {
                        if (actor.Actor != PinnedTarget && actor.Component1 != null)
                        {
                            actor.Component1.LifeEnergy = System.Math.Min(actor.Component1.MaxLifeEnergy,
                                actor.Component1.LifeEnergy + 1f * context.DeltaTime);
                        }
                    }
                }
            }
        }
    }
}
