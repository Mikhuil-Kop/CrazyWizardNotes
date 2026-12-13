using CrazyWizardNotes.Creatures.Abstractions;
using UNet.Core.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class ListenChoiceParams
    {
        public ServicesParams Services { get; internal set; }
        public CreatureParams Creature { get; internal set; }

        public class ServicesParams
        {
        }

        public class CreatureParams
        {
            public IActor Actor { get; internal set; }
            public ICanListen CanListen { get; internal set; }
        }
    }
}