using System;

namespace CrazyWizardNotes.Nature.Realization
{
    [Serializable]
    public class LifeEnergyConfig
    {
        public float MaxLifeEnergy = 100f;
        public float InitialLifeEnergy = 100f;
        public float RegenerationRate = 1f;
        public float DecayRate = 2f;
    }
}
