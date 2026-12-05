using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.LifeEnergy.Abstractions;
using CrazyWizardNotes.Plants.Abstractions;
using System;
using UNet.Core.Abstractions;

namespace CrazyWizardNotes.Plants.Realization
{
    /// <summary>
    /// Компонент растения. Растёт бесконечно со спадающей скоростью. Съедобно.
    /// </summary>
    public class Plant : IPlant, IEatable, IHasLifeEnergy, IHandlesCustomUpdate
    {
        public float Growth { get; set; } = 0.1f;
        public float MaxGrowth { get; protected set; } = float.MaxValue;

        public float LifeEnergy { get; set; } = 50f;
        public float MaxLifeEnergy { get; protected set; } = 100f;

        public float CaloriesMax { get; protected set; } = 10f;
        public float CaloriesLeft { get; protected set; } = 10f;

        /// <summary>
        /// Сложность жевания: выше = труднее (деревья высокий, фрукты низкий).
        /// </summary>
        public float ChewHardness { get; protected set; } = 1f;

        public float OnCustomUpdateDelay => 1f;

        public Plant(float chewHardness = 1f, float calories = 10f)
        {
            ChewHardness = chewHardness;
            CaloriesMax = CaloriesLeft = calories;
        }

        public virtual void OnCustomUpdate()
        {
            // Рост со спадающей скоростью, зависит от LifeEnergy
            var growthSpeed = 0.05f * (LifeEnergy / MaxLifeEnergy) / (1f + Growth * 0.01f);
            Growth += growthSpeed;

            // Энергия стремится к максимуму если живо
            if (IsAlive)
            {
                LifeEnergy = Math.Min(MaxLifeEnergy, LifeEnergy + 0.5f);
            }
            else
            {
                LifeEnergy = Math.Max(0f, LifeEnergy - 1f);
            }

            // Регенерация калорий если съедено
            if (CaloriesLeft < CaloriesMax)
            {
                CaloriesLeft = Math.Min(CaloriesMax, CaloriesLeft + 0.2f * (LifeEnergy / MaxLifeEnergy));
            }
        }

        public float EatThis(ICanEat eater)
        {
            if (eater == null || CaloriesLeft <= 0)
                return 0;

            var bite = Math.Min(CaloriesLeft, eater.CaloriesPerBite / ChewHardness);
            CaloriesLeft -= bite;
            return bite;
        }

        public bool IsAlive => LifeEnergy > 0f;
    }
}
