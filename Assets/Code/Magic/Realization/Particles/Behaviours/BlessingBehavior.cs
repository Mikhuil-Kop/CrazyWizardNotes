using CrazyWizardNotes.LifeEnergy.Abstractions;
using System.Linq;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Magic.Realization.Particles
{
    /// <summary>
    /// Благословение: при отпускании создаёт зону, повышающую LifeEnergy.
    /// </summary>
    public class BlessingBehavior : CustomParticleBehaviourBase
    {
        private IPhysicsService PhysicsService { get; }
        private IHasSpacePoint HasSpacePoint { get; }

        private bool ZoneActive { get; set; }
        private float ZoneDuration { get; set; }

        public BlessingBehavior(IPhysicsService physicsService, IHasSpacePoint hasSpacePoint)
        {
            PhysicsService = physicsService;
            HasSpacePoint = hasSpacePoint;
        }

        public override void OnBendEnd(ICustomParticleBehaviorContext context)
        {
            // Хлопок и активация зоны
            ZoneActive = true;
            ZoneDuration = 10f;
            context.IsBendEnabled = false;
        }

        public override void OnUpdate(ICustomParticleBehaviorContext context)
        {
            if (!ZoneActive)
                return;

            ZoneDuration -= context.DeltaTime;
            if (ZoneDuration <= 0)
            {
                context.IsVanishRequested = true;
                return;
            }

            var actors = PhysicsService.GetActors(new PhysicsConditionParams
            {
                ShapeCenter = HasSpacePoint.SpacePoint,
                ShapeSize = new Vector2D(5f, 5f),
                ShapeType = PhysicsShapeType.Circle,
            });

            foreach (var actor in actors.WithComponents<IHasLifeEnergy>())
            {
                var energy = actor.Component1;
                if (energy != null && energy.IsAlive)
                {
                    energy.LifeEnergy = System.Math.Min(energy.MaxLifeEnergy, energy.LifeEnergy + 2f * context.DeltaTime);
                }
            }
        }
    }
}
