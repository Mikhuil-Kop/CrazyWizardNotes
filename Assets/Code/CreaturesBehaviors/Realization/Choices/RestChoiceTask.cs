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

        public void OnTaskStart()
        {
            Params.Creature.CanRest.StartRest(Params.RestTime);
        }
        
        public void OnTaskEnd()
        {
            Params.Creature.CanRest.EndRest();
        }

        public void OnTaskUpdate(float deltaTime) { }
        public void OnTaskFixedUpdate(float deltaTime) { }
        public void Dispose() { }
    }
}