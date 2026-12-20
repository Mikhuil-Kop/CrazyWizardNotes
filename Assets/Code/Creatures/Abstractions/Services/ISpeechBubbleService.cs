using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Creatures.Abstractions
{
    public interface ISpeechBubbleService
    {
        void ShowSpeechBubble(string text, SpacePoint point);
    }
}