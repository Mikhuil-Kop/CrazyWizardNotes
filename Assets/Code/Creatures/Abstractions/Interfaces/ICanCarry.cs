using UNet.Core.Abstractions;

namespace CrazyWizardNotes.Creatures.Abstractions
{
    public interface ICanCarry
    {
        public void StartCarry(IActor target);
    }
}
