using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.LifeEnergy.Abstractions;
using UNet;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Magic.Realization.Particles
{
    /// <summary>
    /// Базовое заклинание для "прибивания гвоздя" свайпом сверху вниз.
    /// На цели появляется гвоздь, который можно выдернуть потягиванием вверх.
    /// </summary>
    public abstract class PindownSpellBase : CustomParticleBehaviourBase
    {
        protected IPhysicsService PhysicsService { get; }
        protected IHasSpacePoint HasSpacePoint { get; }

        protected bool IsPinned { get; set; }
        protected IActor PinnedTarget { get; set; }
        protected Vector2D PinPosition { get; set; }

        protected PindownSpellBase(IPhysicsService physicsService, IHasSpacePoint hasSpacePoint)
        {
            PhysicsService = physicsService;
            HasSpacePoint = hasSpacePoint;
        }

        public override void OnBendUpdate(ICustomParticleBehaviorContext context)
        {
            if (context.State.IsBending && context.State.BendingTargetPoint.HasValue)
            {
                // Проверка свайпа сверху вниз
                var current = HasSpacePoint.SpacePoint.Position;
                var target = context.State.BendingTargetPoint.Value.Position;

                if (target.Y < current.Y - 0.5f && !IsPinned)
                {
                    TryPin(context);
                }
                else if (target.Y > current.Y + 0.5f && IsPinned)
                {
                    Unpin();
                }
            }
        }

        protected virtual void TryPin(ICustomParticleBehaviorContext context)
        {
            var actors = PhysicsService.GetActors(new PhysicsConditionParams
            {
                ShapeCenter = HasSpacePoint.SpacePoint,
                ShapeSize = new Vector2D(1f, 1f),
                ShapeType = PhysicsShapeType.Circle,
            });

            // Найти целевой объект (существо)
            foreach (var actor in actors)
            {
                if (actor.Is<ICreature>() || actor.Is<IHasLifeEnergy>())
                {
                    PinnedTarget = actor;
                    IsPinned = true;
                    PinPosition = HasSpacePoint.SpacePoint.Position;
                    OnPinned(actor, context);
                    break;
                }
            }
        }

        protected virtual void Unpin()
        {
            IsPinned = false;
            OnUnpinned();
            PinnedTarget = null;
        }

        protected abstract void OnPinned(IActor target, ICustomParticleBehaviorContext context);
        protected abstract void OnUnpinned();
    }
}
