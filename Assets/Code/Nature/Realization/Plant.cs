using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.Nature.Abstractions;
using System;
using System.Collections.Generic;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Nature.Realization
{
    public class Plant : IPlant, IEatable, IHasLifeEnergy, IHandlesCustomUpdate
    {
        private PlantConfig Config { get; }
        private LifeEnergyComponent LifeEnergy { get; }
        private List<IFruit> AttachedFruits { get; } = new();

        public float Growth { get; set; } = 0.1f;
        public float MaxGrowth => float.MaxValue;

        public float LifeEnergy { get => LifeEnergy.LifeEnergy; set => LifeEnergy.LifeEnergy = value; }
        public float MaxLifeEnergy => LifeEnergy.MaxLifeEnergy;
        public bool IsAlive => LifeEnergy.IsAlive;

        public float CaloriesMax { get; private set; }
        public float CaloriesLeft { get; private set; }

        public float OnCustomUpdateDelay => 1f;

        public Plant(PlantConfig config)
        {
            Config = config;
            LifeEnergy = new LifeEnergyComponent(config.LifeEnergyConfig);
            CaloriesMax = CaloriesLeft = config.Calories;
        }

        public void AttachFruit(IFruit fruit)
        {
            if (!AttachedFruits.Contains(fruit))
                AttachedFruits.Add(fruit);
        }

        public void OnCustomUpdate()
        {
            var growthSpeed = Config.GrowthRate * (LifeEnergy.LifeEnergy / MaxLifeEnergy) / (1f + Growth * 0.01f);
            Growth += growthSpeed;

            LifeEnergy.OnCustomUpdate();

            if (CaloriesLeft < CaloriesMax)
            {
                CaloriesLeft = Math.Min(CaloriesMax, CaloriesLeft + 0.2f * (LifeEnergy.LifeEnergy / MaxLifeEnergy));
            }

            if (Config.ProducesFruits && IsAlive && Growth > Config.FruitProductionThreshold)
            {
                // Напитка присоединённых фруктов
                foreach (var fruit in AttachedFruits)
                {
                    fruit.Nourish(Config.FruitProductionRate * (LifeEnergy.LifeEnergy / MaxLifeEnergy));
                }
            }
        }

        public float EatThis(ICanEat eater)
        {
            if (eater == null || CaloriesLeft <= 0)
                return 0;

            var bite = Math.Min(CaloriesLeft, eater.CaloriesPerBite / Config.ChewHardness);
            CaloriesLeft -= bite;
            return bite;
        }
    }
}
