using CrazyWizardNotes.CreaturesBehaviors.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class EatChoiceInfo : ICreatureChoiceInfo
    {
        private EatChoiceParams Params { get; }

        public EatChoiceInfo(EatChoiceParams param)
        {
            Params = param;
        }

        public ICreatureChoiceTask GetChoiceTask()
        {
            return new EatChoiceTask(Params);
        }

        public ChoiceValue GetChoiceValue()
        {
            return new ChoiceNeeds()
            {
                SelfishnessMult = 1f,
                CollectivityMult = 0f,
                ProbabilityMult = 1f,
                TimeDelayMod = Params.Distance.Magnitude / Params.AverageWalkSpeed,

                Needs = new Needs()
                {
                    Food = Params.Target.Eatable?.CaloriesLeft ?? 0f / 1200f,
                },
            };
        }
    }
}