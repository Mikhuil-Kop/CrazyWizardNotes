using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using static CrazyWizardNotes.CreaturesBehaviors.Realization.CreatureChoiceTools;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class TalkChoiceTask : ICreatureChoiceTask
    {
        private TalkChoiceParams Params { get; }
        private bool IsSaid { get; set; }

        public TalkChoiceTask(TalkChoiceParams param)
        {
            Params = param;
        }

        public bool IsCompleted => IsSaid
            || (Params.Target.Destroyable?.IsDestroyed ?? false);

        public void OnTaskUpdate(float deltaTime)
        {
            if (Params.Distance < 2.5f)
            {
                TryTalk(Params.Creature.CanTalk, Params.Target.Actor, Params.Sentence);
            }
        }

        public void OnTaskFixedUpdate(float deltaTime)
        {
            if (Params.Distance > 2f)
            {
                TryWalk(Params.Creature.CanWalk, Params.Target.HasSpacePoint);
            }
        }

        public void OnTaskStart() { }
        public void OnTaskEnd() { }
        public void Dispose() { }
    }
}