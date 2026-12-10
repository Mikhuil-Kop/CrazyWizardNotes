using UNet.Core.Abstractions;

namespace CrazyWizardNotes.Creatures.Abstractions
{
    public interface ICanRest
    {
        public float RestEnergy { get; }
        public float RestEnergyFade { get; }
        public float RestEnergyRegain { get; }
        public event OnRestStartedEventHandler OnRestStarted;
        public event OnRestUpdatedEventHandler OnRestUpdated;
        public event OnRestEndedEventHandler OnRestEnded;
        public void StartRest(float maxRestTime = float.MaxValue);
        public void EndRest();

    }

    public delegate void OnRestStartedEventHandler(IActor actor);
    public delegate void OnRestUpdatedEventHandler(IActor actor, float restDeltaTime);
    public delegate void OnRestEndedEventHandler(IActor actor, float fullRestTime);
}
