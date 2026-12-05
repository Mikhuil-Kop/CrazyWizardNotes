using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using CrazyWizardNotes.Work.Abstractions;
using System.Collections.Generic;
using System.Linq;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class DoWorkChoiceProvider : ICreatureChoiceProvider
    {
        private readonly IUServiceProvider _services;
        private readonly IActor _creature;

        public DoWorkChoiceProvider(IUServiceProvider services, IActor creature)
        {
            _services = services;
            _creature = creature;
        }

        public IEnumerable<ICreatureChoiceInfo> GetChoices()
        {
            var actors = _services.GetService<IActorsCollectionService>().GetAll();

            return actors
                .WithComponents<IRequiresWork, IHasSpacePoint>()
                .Where(x => x.AllComponentsPresent && !x.Actor.As<IRequiresWork>().IsComplete && x.Actor.As<IRequiresResources>()?.HasEnoughResources != false)
                .Select(x => (ICreatureChoiceInfo)new DoWorkChoiceInfo(x.Actor, _creature));
        }
    }

    public sealed class DoWorkChoiceInfo : ICreatureChoiceInfo
    {
        private readonly IActor _target;
        private readonly IActor _creature;

        public DoWorkChoiceInfo(IActor target, IActor creature)
        {
            _target = target;
            _creature = creature;
        }

        public ChoiceValue GetChoiceValue()
        {
            return new NeedsValue { Food = 0f, TimeDelayMod = 1f };
        }

        public ICreatureChoiceTask GetChoiceTask()
        {
            return new DoWorkChoiceTask(_target, _creature);
        }
    }

    public sealed class DoWorkChoiceTask : ICreatureChoiceTask
    {
        private readonly IActor _target;
        private readonly IActor _creature;

        public DoWorkChoiceTask(IActor target, IActor creature)
        {
            _target = target;
            _creature = creature;
        }

        public bool IsCompleted => _target.As<IRequiresWork>()?.IsComplete ?? true;

        public void OnTaskStart() { }
        public void OnTaskUpdate(float deltaTime)
        {
            // Если близко — работаем
            var requires = _target.As<IRequiresWork>();
            if (requires != null)
            {
                requires.DoWork(deltaTime * 10f); // скорость работы
            }
        }
        public void OnTaskFixedUpdate(float deltaTime)
        {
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
