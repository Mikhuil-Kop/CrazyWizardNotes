using CrazyWizardNotes.CreaturesBehaviors.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class RestChoiceInfo : ICreatureChoiceInfo
    {
        private RestChoiceParams Params { get; }

        public RestChoiceInfo(RestChoiceParams param)
        {
            Params = param;
        }

        public ICreatureChoiceTask GetChoiceTask()
        {
            return new RestChoiceTask(Params);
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