using System;

namespace CrazyWizardNotes.Nature.Realization
{
    [Serializable]
    public class PlantConfig
    {
        public float ChewHardness = 1f;
        public float Calories = 10f;
        public float GrowthRate = 0.05f;
        public float FruitProductionRate = 0.1f;
        public float FruitProductionThreshold = 1f;
        public bool ProducesFruits = false;
        public LifeEnergyConfig LifeEnergyConfig = new();
    }
}
