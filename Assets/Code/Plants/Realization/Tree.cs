using CrazyWizardNotes.Plants.Abstractions;
using System;

namespace CrazyWizardNotes.Plants.Realization
{
    /// <summary>
    /// Дерево. Сложно жевать. Производит фрукты.
    /// </summary>
    public class Tree : Plant
    {
        public float FruitProductionProgress { get; private set; }

        public Tree() : base(chewHardness: 5f, calories: 50f)
        {
            MaxLifeEnergy = 200f;
            LifeEnergy = 100f;
        }

        public override void OnCustomUpdate()
        {
            base.OnCustomUpdate();

            if (IsAlive && Growth > 1f)
            {
                FruitProductionProgress += 0.1f * (LifeEnergy / MaxLifeEnergy);
                if (FruitProductionProgress >= 1f)
                {
                    ProduceFruit();
                    FruitProductionProgress = 0f;
                }
            }
        }

        protected virtual void ProduceFruit()
        {
            // TODO: спавн фрукта рядом
            UnityEngine.Debug.Log("Tree produced a fruit");
        }
    }
}
