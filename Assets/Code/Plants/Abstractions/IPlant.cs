namespace CrazyWizardNotes.Plants.Abstractions
{
    /// <summary>
    /// Базовый интерфейс растения.
    /// </summary>
    public interface IPlant
    {
        /// <summary>
        /// Текущий размер/стадия роста.
        /// </summary>
        float Growth { get; set; }

        /// <summary>
        /// Максимальный размер (бесконечный рост со спадающей скоростью).
        /// </summary>
        float MaxGrowth { get; }
    }
}
