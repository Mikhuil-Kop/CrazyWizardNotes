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
            var result = Params.SentenceOpinion.Invoke(Params.Sentence);

            result.SelfishnessMult = 1f;
            result.CollectivityMult = 1f;
            result.TimeDelayMod = Params.Distance.Magnitude / Params.AverageWalkSpeed;

            return result;
        }
    }
}