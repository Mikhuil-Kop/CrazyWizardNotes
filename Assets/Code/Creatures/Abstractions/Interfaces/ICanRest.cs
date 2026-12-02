using UNet.Core.Abstractions;

namespace CrazyWizardNotes.Creatures.Abstractions
{
    public interface ICanRest
    {
        public event OnRestStartedEventHandler OnRestStarted;
        public event OnRestUpdatedEventHandler OnRestUpdated;
        public event OnRestEndedEventHandler OnRestEnded;
        public void StartRest();
        public void EndRest();
    }

    public delegate void OnRestStartedEventHandler(IActor actor);
    public delegate void OnRestUpdatedEventHandler(IActor actor, float restDeltaTime);
    public delegate void OnRestEndedEventHandler(IActor actor, float fullRestTime);
}
