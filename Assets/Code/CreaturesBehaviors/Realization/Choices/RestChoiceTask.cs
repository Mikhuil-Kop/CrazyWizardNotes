using CrazyWizardNotes.CreaturesBehaviors.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class RestChoiceTask : ICreatureChoiceTask
    {
        private RestChoiceParams Params { get; }

        public RestChoiceTask(RestChoiceParams param)
        {
            Params = param;
        }

        public bool IsCompleted => false;

        public void OnTaskStart()
        {
            Params.Creature.CanRest.StartRest(Params.RestTime);
            UnityEngine.Debug.Log($"!!!Rest started for {Params.RestTime} seconds");
        }
        
        public void OnTaskEnd()
        {
            UnityEngine.Debug.Log($"!!!Rest ended for {Params.RestTime} seconds");
            Params.Creature.CanRest.EndRest();
        }

        public void OnTaskUpdate(float deltaTime) { }
        public void OnTaskFixedUpdate(float deltaTime) { }
        public void Dispose() { }
    }
}