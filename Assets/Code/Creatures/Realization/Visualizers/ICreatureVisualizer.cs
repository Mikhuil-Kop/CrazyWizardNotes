using UNet;

namespace CrazyWizardNotes.Creatures.Realization
{
    public interface ICreatureVisualizer
    {
        public void SetAngle(Vector2D dest);
        public void StartAnimation(string animationName);
        public void NotifyWalk();
        public void NotifyRest();
    }
}
