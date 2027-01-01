namespace CrazyWizardNotes.Plants.Realization
{
    /// <summary>
    /// Фрукт. Легко жевать. Тоже растение.
    /// </summary>
    public class Fruit : Plant
    {
        public Fruit() : base(chewHardness: 0.3f, calories: 15f)
        {
            MaxLifeEnergy = 30f;
            LifeEnergy = 15f;
            Growth = 0.5f;
        }
    }
}
