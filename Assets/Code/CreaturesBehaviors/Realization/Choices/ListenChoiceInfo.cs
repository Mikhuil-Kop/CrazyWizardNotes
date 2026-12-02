using CrazyWizardNotes.CreaturesBehaviors.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class ListenChoiceInfo : ICreatureChoiceInfo
    {
        private ListenChoiceParams Params { get; }

        public ListenChoiceInfo(ListenChoiceParams param)
        {
            Params = param;
        }

        public ICreatureChoiceTask GetChoiceTask()
        {
            return new ListenChoiceTask(Params);
        }

        public ChoiceValue GetChoiceValue()
        {
            return new ChoiceNeeds
            {
                SelfishnessMult = 0f,
                Communication = 1f,
            };
        }
    }
}