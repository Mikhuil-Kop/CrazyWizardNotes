using CrazyWizardNotes.LifeEnergy.Abstractions;
using UNet.Core.Abstractions;
using System;

namespace CrazyWizardNotes.LifeEnergy.Realization
{
    /// <summary>
    /// Компонент жизненной энергии. Живые стремятся к максимуму, мертвые к 0.
    /// Высокий уровень ускоряет регенерацию, движение и т.д.
    /// </summary>
    public class LifeEnergyComponent : IHasLifeEnergy, IHandlesCustomUpdate
    {
        public float LifeEnergy { get; set; }
        public float MaxLifeEnergy { get; set; } = 100f;

        public float OnCustomUpdateDelay => 1f;

        public LifeEnergyComponent(float max = 100f, float current = 100f)
        {
            MaxLifeEnergy = max;
            LifeEnergy = current;
        }

        public void OnCustomUpdate()
        {
            if (IsAlive)
            {
                // Стремление к максимуму
                LifeEnergy = Math.Min(MaxLifeEnergy, LifeEnergy + 1f);
            }
            else
            {
                // Стремление к 0
                LifeEnergy = Math.Max(0f, LifeEnergy - 2f);
            }
        }

        public bool IsAlive => LifeEnergy > 0f;

        /// <summary>
        /// Множитель скорости для ходьбы, заживления ран и т.д. На основе уровня энергии.
        /// </summary>
        public float SpeedMultiplier => IsAlive ? Math.Clamp(LifeEnergy / MaxLifeEnergy, 0.2f, 2f) : 0f;

        public float HealingMultiplier => IsAlive ? LifeEnergy / MaxLifeEnergy : 0f;
    }
}
