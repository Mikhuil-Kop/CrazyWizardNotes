namespace CrazyWizardNotes.Nature.Abstractions
{
    /// <summary>
    /// Фрукт. Питается от родителя-растения.
    /// </summary>
    public interface IFruit
    {
        bool IsAttachedToParent { get; }
        void Nourish(float amount);
        void Detach();
    }
}
