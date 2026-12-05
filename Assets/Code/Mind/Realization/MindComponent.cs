using CrazyWizardNotes.Mind.Abstractions;

namespace CrazyWizardNotes.Mind.Realization
{
    /// <summary>
    /// Компонент разума. Отключение лишает сознания.
    /// </summary>
    public class MindComponent : IHasMind
    {
        public bool MindIsEnabled { get; set; } = true;

        public MindComponent(bool enabled = true)
        {
            MindIsEnabled = enabled;
        }
    }
}
