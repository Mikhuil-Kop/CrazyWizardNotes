using CrazyWizardNotes.CreaturesBehaviors.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public sealed class TalkChoiceInfo : ICreatureChoiceInfo
    {
        private TalkChoiceParams Params { get; }

        public TalkChoiceInfo(TalkChoiceParams param)
        {
            Params = param;
        }

        public ICreatureChoiceTask GetChoiceTask()
        {
            return new TalkChoiceTask(Params);
        }

        public ChoiceValue GetChoiceValue()
        {
            return new ChoiceNeeds()
            {
                SelfishnessMult = 1f,
                CollectivityMult = 1f,
                ProbabilityMult = 1f,
                TimeDelayMod = Params.Distance.Magnitude / Params.AverageWalkSpeed,

                Needs = Params.SentenceOpinion.Invoke(Params.Sentence)
            };
        }
    }
}