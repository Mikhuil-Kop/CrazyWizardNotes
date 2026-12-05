using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using CrazyWizardNotes.Work.Abstractions;
using System.Collections.Generic;
using System.Linq;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class ProvideResourcesChoiceProvider : ICreatureChoiceProvider
    {
        private readonly IUServiceProvider _services;
        private readonly IActor _creature;

        public ProvideResourcesChoiceProvider(IUServiceProvider services, IActor creature)
        {
            _services = services;
            _creature = creature;
        }

        public IEnumerable<ICreatureChoiceInfo> GetChoices()
        {
            var actors = _services.GetService<IActorsCollectionService>().GetAll();

            return actors
                .WithComponents<IRequiresResources, IHasSpacePoint>()
                .Where(x => x.AllComponentsPresent && !x.Actor.As<IRequiresResources>().HasEnoughResources)
                .Select(x => (ICreatureChoiceInfo)new ProvideResourcesChoiceInfo(x.Actor, _creature));
        }
    }

    public sealed class ProvideResourcesChoiceInfo : ICreatureChoiceInfo
    {
        private readonly IActor _target;
        private readonly IActor _creature;

        public ProvideResourcesChoiceInfo(IActor target, IActor creature)
        {
            _target = target;
            _creature = creature;
        }

        public ChoiceValue GetChoiceValue()
        {
            return new NeedsValue { Food = 0f, TimeDelayMod = 1f }; // упрощенно
        }

        public ICreatureChoiceTask GetChoiceTask()
        {
            return new ProvideResourcesChoiceTask(_target, _creature);
        }
    }

    public sealed class ProvideResourcesChoiceTask : ICreatureChoiceTask
    {
        private readonly IActor _target;
        private readonly IActor _creature;

        public ProvideResourcesChoiceTask(IActor target, IActor creature)
        {
            _target = target;
            _creature = creature;
        }

        public bool IsCompleted => _target.As<IRequiresResources>()?.HasEnoughResources ?? true;

        public void OnTaskStart() { }
        public void OnTaskUpdate(float deltaTime) { }
        public void OnTaskFixedUpdate(float deltaTime)
        {
            // Идти к цели и предоставить ресурсы если близко
            var walk = _creature.As<ICanWalk>();
            var point = _target.As<IHasSpacePoint>();
            if (walk != null && point != null)
            {
                walk.WalkTo(point.SpacePoint);
            }
        }
        public void OnTaskEnd() { }
        public void Dispose() { }
    }
}
