using System;
using System.Collections.Generic;
using CrazyWizardNotes.Nature.Realization;

namespace CrazyWizardNotes.Main.Wrappers
{
    public class PlantWrapper : TypedWrapperBase
    {
        public PlantConfig Config = new();

        protected override IEnumerable<object> GetObjects()
        {
            return new object[]
            {
                Config,
                new LifeEnergyConfig() // если нужно отдельно
            };
        }

        protected override IEnumerable<Type> GetWrappedTypes()
        {
            return new[]
            {
                typeof(UNet.Core.Realization.Destroyable),
                typeof(UNet.Physics.Realization.PhysicalObject),
                typeof(Plant),
                typeof(LifeEnergyComponent),
            };
        }
    }
}
