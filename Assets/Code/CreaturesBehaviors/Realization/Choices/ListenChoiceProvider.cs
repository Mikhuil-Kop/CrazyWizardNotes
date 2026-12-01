using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using System.Collections.Generic;
using UNet.Core.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class ListenChoiceProvider : ICreatureChoiceProvider
    {
        private IActor Creature { get; }

        public ListenChoiceProvider(IUServiceProvider serviceProvider, IActor creature)
        {
            Creature = creature;
        }

        public IEnumerable<ICreatureChoiceInfo> GetChoices()
        {
            var result = new ListenChoiceInfo(new()
            {
                Services = new()
                {
                },
                Creature = new()
                {
                    Actor = Creature,
                    CanListen = Creature.As<ICanListen>(),
                }
            });

            return new[] { result };
        }
    }
}