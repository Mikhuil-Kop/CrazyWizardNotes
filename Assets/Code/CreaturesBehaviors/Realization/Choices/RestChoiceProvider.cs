using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using System.Collections.Generic;
using System.Linq;
using UNet.Core.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class RestChoiceProvider : ICreatureChoiceProvider
    {
        private IActor Creature { get; }

        public RestChoiceProvider(IUServiceProvider serviceProvider, IActor creature)
        {
            Creature = creature;
        }

        public IEnumerable<ICreatureChoiceInfo> GetChoices()
        {
            foreach (var time in Enumerable.Range(1, 5))
            {
                yield return new RestChoiceInfo(new()
                {
                    Services = new()
                    {
                    },
                    Creature = new()
                    {
                        Actor = Creature,
                        CanRest = Creature.As<ICanRest>(),
                    },
                    RestTime = time * 3f,
                });

            }
        }
    }
}