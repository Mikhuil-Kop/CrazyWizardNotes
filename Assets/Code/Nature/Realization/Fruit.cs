using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.Nature.Abstractions;
using System;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Nature.Realization
{
    public class Fruit : IFruit, IEatable, IHasLifeEnergy, IHandlesCustomUpdate
    {
        private LifeEnergyComponent LifeEnergy { get; }
        private IHasParent HasParent { get; }

        public float LifeEnergy { get => LifeEnergy.LifeEnergy; set => LifeEnergy.LifeEnergy = value; }
        public float MaxLifeEnergy => LifeEnergy.MaxLifeEnergy;
        public bool IsAlive => LifeEnergy.IsAlive;

        public float CaloriesMax { get; private set; } = 15f;
        public float CaloriesLeft { get; private set; } = 15f;

        public bool IsAttachedToParent => HasParent?.Parent != null;

        public float OnCustomUpdateDelay => 1f;

        private float Nourishment { get; set; }
        private float RotProgress { get; set; }

        public Fruit(LifeEnergyConfig energyConfig, IHasParent hasParent)
        {
            LifeEnergy = new LifeEnergyComponent(energyConfig);
            HasParent = hasParent;
        }

        public void Nourish(float amount)
        {
            if (IsAttachedToParent)
            {
                Nourishment += amount;
                LifeEnergy.LifeEnergy = Math.Min(MaxLifeEnergy, LifeEnergy.LifeEnergy + amount * 0.5f);
            }
        }

        public void Detach()
        {
            if (HasParent != null)
                HasParent.Parent = null;
            // Вызов физики для включения симуляции будет в PhysicalObject
        }

        public void OnCustomUpdate()
        {
            if (IsAttachedToParent)
            {
                // Растёт пока прикреплён
                if (Nourishment > 0)
                {
                    // рост логика
                    Nourishment = Math.Max(0, Nourishment - 0.1f);
                }
            }
            else
            {
                // Гниёт и увядает
                RotProgress += 0.05f;
                LifeEnergy.LifeEnergy = Math.Max(0, LifeEnergy.LifeEnergy - 1f);
                if (CaloriesLeft > 0)
                    CaloriesLeft = Math.Max(0, CaloriesLeft - 0.5f);
            }

            LifeEnergy.OnCustomUpdate();
        }

        public float EatThis(ICanEat eater)
        {
            if (eater == null || CaloriesLeft <= 0)
                return 0;

            var bite = Math.Min(CaloriesLeft, eater.CaloriesPerBite / 0.3f);
            CaloriesLeft -= bite;
            return bite;
        }
    }
}
