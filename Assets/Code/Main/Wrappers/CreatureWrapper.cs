using System;
using System.Collections.Generic;
using System.Linq;

namespace CrazyWizardNotes.Main.Wrappers
{
    public class CreatureWrapper : TypedWrapperBase
    {
        public Elements.Realization.MaterialConfigScriptable MaterialConfigScript;
        public CreaturesBehaviors.Realization.HumanBehaviorConfig HumanBehaviorConfig;

        protected override IEnumerable<object> GetObjects()
        {
            return new object[]
            {
                MaterialConfigScript.Value,
                HumanBehaviorConfig,
            };
        }

        protected override IEnumerable<Type> GetWrappedTypes()
        {
            return new[]
            {
                typeof(UNet.Sound.Realization.SoundSource),
                typeof(UNet.Sound.Realization.SoundReceiver),
                typeof(UNet.Core.Realization.Destroyable),
                typeof(UNet.Physics.Realization.PhysicalObject),
                typeof(Creatures.Realization.Creature),
                typeof(Creatures.Realization.SpeechBubbleWorker),
                typeof(CreaturesBehaviors.Realization.CreatureBehaviorHandler),
                typeof(CreaturesBehaviors.Realization.HumanCreatureBehavior),
            }
            .Concat(Elements.Realization.ElementsWrapping.GetComponentsForPhysicalObject())
            .Concat(Elements.Realization.ElementsWrapping.GetWorkersForPhysicalObject());
        }
    }
}
