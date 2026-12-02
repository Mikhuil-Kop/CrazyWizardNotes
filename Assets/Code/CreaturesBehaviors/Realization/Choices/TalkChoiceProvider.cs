using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class TalkChoiceProvider : ICreatureChoiceProvider
    {
        private IUServiceProvider ServiceProvider { get; }
        private IActorsCollectionService ActorsService { get; }
        private IActor Creature { get; }
        private Func<TalkSentence, ChoiceNeeds> Opinion { get; }
        private IList<TalkSentence> Topics { get; }

        public TalkChoiceProvider(IUServiceProvider serviceProvider, IActor creature, Func<TalkSentence, ChoiceNeeds> opinion = null)
        {
            ServiceProvider = serviceProvider;
            Creature = creature;
            Opinion = opinion;

            ActorsService = serviceProvider.GetService<IActorsCollectionService>();
            Topics = GetTopics().ToList();
        }

        public IEnumerable<ICreatureChoiceInfo> GetChoices()
        {
            return ActorsService.GetAll()
                .WithComponents<ICanTalk, IHasSpacePoint>()
                .Where(x => x.AllComponentsPresent && x.Actor != Creature)
                .Select(x => GetChoiceParam(x.Actor))
                .SelectMany(x => Topics.Select(t => GetChoiceCombined(x, t)));
        }

        private ICreatureChoiceInfo GetChoiceCombined(TalkChoiceParams choice, TalkSentence sentence)
        {
            return new TalkChoiceInfo(new()
            {
                Services = choice.Services,
                Creature = choice.Creature,
                Target = choice.Target,
                Sentence = sentence,
                SentenceOpinion = Opinion
            });
        }

        private TalkChoiceParams GetChoiceParam(IActor target)
        {
            return new TalkChoiceParams
            {
                Services = new()
                {
                    PhysicsService = ServiceProvider.GetRequiredService<IPhysicsService>()
                },

                Creature = new()
                {
                    Actor = Creature,
                    CanTalk = Creature.As<ICanTalk>(),
                    CanWalk = Creature.As<ICanWalk>(),
                    HasSpacePoint = Creature.As<IHasSpacePoint>(),
                },

                Target = new()
                {
                    Actor = target,
                    CanTalk = target.As<ICanTalk>(),
                    Destroyable = target.As<IDestroyable>(),
                    HasSpacePoint = target.As<IHasSpacePoint>(),
                }
            };
        }

        private IEnumerable<TalkSentence> GetTopics()
        {
            var e = Enum.GetValues(typeof(TalkSentenceType)).Cast<TalkSentenceType>();
            return e.Select(t => new TalkSentence { Type = t });
        }
    }
}