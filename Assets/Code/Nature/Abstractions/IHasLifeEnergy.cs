namespace CrazyWizardNotes.Nature.Abstractions
{
    /// <summary>
    /// Интерфейс для объектов с жизненной энергией (природная сила).
    /// </summary>
    public interface IHasLifeEnergy
    {
        float LifeEnergy { get; set; }
        float MaxLifeEnergy { get; }

        bool IsAlive => LifeEnergy > 0f;
    }
}
