namespace CrazyWizardNotes.Mind.Abstractions
{
    /// <summary>
    /// Интерфейс для существ с разумом/сознанием.
    /// </summary>
    public interface IHasMind
    {
        /// <summary>
        /// Включен ли разум. false лишает сознания.
        /// </summary>
        bool MindIsEnabled { get; set; }
    }
}
