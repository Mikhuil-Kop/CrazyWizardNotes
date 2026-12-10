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
                CollectivityMult = 0f,
                ProbabilityMult = 1f,
                TimeDelayMod = Params.RestTime + 1f,

                Needs = new Needs()
                {
                    Rest = Params.RestTime * Params.Creature.CanRest.RestEnergyRegain,
                },
            };
        }
    }
}