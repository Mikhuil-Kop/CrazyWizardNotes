using CrazyWizardNotes.LifeEnergy.Abstractions;
using System.Linq;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Magic.Realization.Particles
{
    /// <summary>
    /// Похищение жизни: при удержании поглощает LifeEnergy, при броске передаёт накопленное цели.
    /// </summary>
    public class LifeDrainBehavior : CustomParticleBehaviourBase
    {
        private IPhysicsService PhysicsService { get; }
        private IHasSpacePoint HasSpacePoint { get; }

        private float AccumulatedEnergy { get; set; }

        public LifeDrainBehavior(IPhysicsService physicsService, IHasSpacePoint hasSpacePoint)
        {
            PhysicsService = physicsService;
            HasSpacePoint = hasSpacePoint;
        }

        public override void OnUpdate(ICustomParticleBehaviorContext context)
        {
            if (context.State.IsBending)
            {
                // Поглощаем энергию рядом
                var actors = PhysicsService.GetActors(new PhysicsConditionParams
                {
                    ShapeCenter = HasSpacePoint.SpacePoint,
                    ShapeSize = new Vector2D(2f, 2f),
                    ShapeType = PhysicsShapeType.Circle,
                });

                foreach (var actor in actors.WithComponents<IHasLifeEnergy>())
                {
                    var energy = actor.Component1;
                    if (energy != null && energy.LifeEnergy > 0)
                    {
                        var drain = 5f * context.DeltaTime;
                        drain = System.Math.Min(drain, energy.LifeEnergy);
                        energy.LifeEnergy -= drain;
                        AccumulatedEnergy += drain;
                    }
                }
            }
            else if (context.State.WasReleased && AccumulatedEnergy > 0)
            {
                // При контакте или через время передать (упрощённо)
                if (context.State.CurFreeTime > 0.5f)
                {
                    TransferEnergy();
                    context.IsVanishRequested = true;
                }
            }
        }

        private void TransferEnergy()
        {
            var actors = PhysicsService.GetActors(new PhysicsConditionParams
            {
                ShapeCenter = HasSpacePoint.SpacePoint,
                ShapeSize = new Vector2D(1f, 1f),
                ShapeType = PhysicsShapeType.Circle,
            });

            foreach (var actor in actors.WithComponents<IHasLifeEnergy>())
            {
                var energy = actor.Component1;
                if (energy != null)
                {
                    energy.LifeEnergy = System.Math.Min(energy.MaxLifeEnergy, energy.LifeEnergy + AccumulatedEnergy);
                    AccumulatedEnergy = 0;
                    break;
                }
            }
        }
    }
}
