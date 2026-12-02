using CrazyWizardNotes.CreaturesBehaviors.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class RestChoiceTask : ICreatureChoiceTask
    {
        private RestChoiceParams Params { get; }
        private bool IsSaid { get; set; }

        public RestChoiceTask(RestChoiceParams param)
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