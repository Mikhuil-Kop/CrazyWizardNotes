using System;
using System.Collections.Generic;
using System.Linq;

namespace CrazyWizardNotes.Main.Wrappers
{
    public class CreatureWrapper : TypedWrapperBase
    {
        public Elements.Realization.MaterialConfigScriptable MaterialConfigScript;

        protected override IEnumerable<object> GetObjects()
        {
            return new[]
            {
                MaterialConfigScript.Value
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
                typeof(CreaturesBehaviors.Realization.CreatureBehaviorHandler),
                typeof(CreaturesBehaviors.Realization.HumanCreatureBehavior),
            }
            .Concat(Elements.Realization.ElementsWrapping.GetComponentsForPhysicalObject())
            .Concat(Elements.Realization.ElementsWrapping.GetWorkersForPhysicalObject());
        }
    }
}
