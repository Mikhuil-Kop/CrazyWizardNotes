using System.Collections.Generic;

namespace CrazyWizardNotes.Work.Abstractions
{
    /// <summary>
    /// Объект требует ресурсов (для постройки, готовки и т.д.).
    /// </summary>
    public interface IRequiresResources
    {
        IReadOnlyDictionary<string, int> RequiredResources { get; }
        IReadOnlyDictionary<string, int> ProvidedResources { get; }
        bool HasEnoughResources { get; }
        void ProvideResource(string resourceName, int amount);
    }
}
