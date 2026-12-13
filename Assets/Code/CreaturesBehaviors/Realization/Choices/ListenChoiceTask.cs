using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using static CrazyWizardNotes.CreaturesBehaviors.Realization.CreatureChoiceTools;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class ListenChoiceTask : ICreatureChoiceTask
    {
        private ListenChoiceParams Params { get; }
        private bool IsSaid { get; set; }

        public ListenChoiceTask(ListenChoiceParams param)
        {
            Params = param;
        }

        public bool IsCompleted => false;

        public void OnTaskUpdate(float deltaTime)
        {
        }

        public void OnTaskFixedUpdate(float deltaTime)
        {
        }

        public void OnTaskStart() { }
        public void OnTaskEnd() { }
        public void Dispose() { }
    }
}