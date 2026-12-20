using CrazyWizardNotes.Plants.Abstractions;

namespace CrazyWizardNotes.Plants.Realization
{
    /// <summary>
    /// Куст. Производит фрукты. Легче жевать чем дерево.
    /// </summary>
    public class Bush : Plant
    {
        public float FruitProductionProgress { get; private set; }

        public Bush() : base(chewHardness: 2f, calories: 20f)
        {
            MaxLifeEnergy = 80f;
            LifeEnergy = 40f;
        }

        public override void OnCustomUpdate()
        {
            base.OnCustomUpdate();

            if (IsAlive && Growth > 0.5f)
            {
                FruitProductionProgress += 0.2f * (LifeEnergy / MaxLifeEnergy);
                if (FruitProductionProgress >= 1f)
                {
                    ProduceFruit();
                    FruitProductionProgress = 0f;
                }
            }
        }

        protected virtual void ProduceFruit()
        {
            UnityEngine.Debug.Log("Bush produced a fruit");
        }
    }
}
