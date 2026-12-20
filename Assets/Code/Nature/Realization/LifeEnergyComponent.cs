using CrazyWizardNotes.Nature.Abstractions;
using UNet.Core.Abstractions;
using System;

namespace CrazyWizardNotes.Nature.Realization
{
    public class LifeEnergyComponent : IHasLifeEnergy, IHandlesCustomUpdate
    {
        private LifeEnergyConfig Config { get; }

        public float LifeEnergy { get; set; }
        public float MaxLifeEnergy => Config.MaxLifeEnergy;

        public float OnCustomUpdateDelay => 1f;

        public LifeEnergyComponent(LifeEnergyConfig config)
        {
            Config = config;
            LifeEnergy = config.InitialLifeEnergy;
        }

        public void OnCustomUpdate()
        {
            if (IsAlive)
            {
                LifeEnergy = Math.Min(MaxLifeEnergy, LifeEnergy + Config.RegenerationRate);
            }
            else
            {
                LifeEnergy = Math.Max(0f, LifeEnergy - Config.DecayRate);
            }
        }

        public bool IsAlive => LifeEnergy > 0f;

        public float SpeedMultiplier => IsAlive ? Math.Clamp(LifeEnergy / MaxLifeEnergy, 0.2f, 2f) : 0f;
        public float HealingMultiplier => IsAlive ? LifeEnergy / MaxLifeEnergy : 0f;
    }
}
