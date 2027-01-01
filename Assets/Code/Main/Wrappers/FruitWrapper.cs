using System;
using System.Collections.Generic;
using CrazyWizardNotes.Nature.Realization;

namespace CrazyWizardNotes.Main.Wrappers
{
    public class FruitWrapper : TypedWrapperBase
    {
        public LifeEnergyConfig EnergyConfig = new();

        protected override IEnumerable<object> GetObjects()
        {
            return new object[]
            {
                EnergyConfig
            };
        }

        protected override IEnumerable<Type> GetWrappedTypes()
        {
            return new[]
            {
                typeof(UNet.Core.Realization.Destroyable),
                typeof(UNet.Physics.Realization.PhysicalObject),
                typeof(Fruit),
                typeof(LifeEnergyComponent),
            };
        }
    }
}
