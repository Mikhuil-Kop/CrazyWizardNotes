namespace CrazyWizardNotes.Work.Abstractions
{
    /// <summary>
    /// Объект требует работы (постройка, готовка и т.д.).
    /// </summary>
    public interface IRequiresWork
    {
        float WorkProgress { get; }
        float WorkRequired { get; }
        bool IsComplete { get; }
        void DoWork(float amount);
    }
}
