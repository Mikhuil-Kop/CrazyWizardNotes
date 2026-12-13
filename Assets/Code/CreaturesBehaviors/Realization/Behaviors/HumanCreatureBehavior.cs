using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using UNet.Core.Abstractions;
using Mathf = UnityEngine.Mathf;
using Random = UnityEngine.Random;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public class HumanCreatureBehavior : CreatureBehaviorBase, IHandlesCustomUpdate
    {
        #region Поля

        private ILogger Logger { get; }
        private IUServiceProvider ServiceProvider { get; }
        private IActor Actor { get; }
        private ICanTalk CanTalk { get; }
        private ICanRest CanRest { get; }
        private HumanBehaviorConfig Config { get; }
        public float OnCustomUpdateDelay => 0.5f;

        #endregion

        #region Поведение

        private TalkSentenceType[] Likes { get; }
        private TalkSentenceType[] Dislikes { get; }

        #endregion

        #region Состояние

        private float FoodContentment { get; set; }
        private float WaterContentment { get; set; }
        private float RestContentment { get; set; }
        private float SocialContentment { get; set; }

        private float Mood { get; set; }
        private float Anger { get; set; }
        private float Sadness { get; set; }
        private float Isolation { get; set; }

        private Needs SelfishnessNeeds { get; set; }
        private Needs CollectivityNeeds { get; set; }

        #endregion

        #region Функционал

        public HumanCreatureBehavior(
            ILogger logger,
            IUServiceProvider serviceProvider,
            IActor actor,
            ICanTalk canTalk,
            ICanRest canRest,
            HumanBehaviorConfig config)
        {
            Logger = logger;
            ServiceProvider = serviceProvider;
            Actor = actor;
            CanTalk = canTalk;
            CanRest = canRest;
            Config = config;

            canTalk.OnTalkSaid += OnTalkSaid;
            canTalk.OnTalkHeard += OnTalkHeard;

            var sentenceTypes = Enum.GetValues(typeof(TalkSentenceType)).Cast<TalkSentenceType>();
            Likes = sentenceTypes.RandomElements(2).ToArray();
            Dislikes = sentenceTypes.Except(Likes).RandomElements(2).ToArray();
        }

        protected override IEnumerable<ICreatureChoiceProvider> GetChoiceProviders()
        {
            return new ICreatureChoiceProvider[]
            {
                new EatChoiceProvider(ServiceProvider, Actor),
                new RestChoiceProvider(ServiceProvider, Actor),
                new ListenChoiceProvider(ServiceProvider, Actor),
                new TalkChoiceProvider(ServiceProvider, Actor, TalkSentenceOpinion),
            };
        }

        protected override float ValueToFloat(ChoiceValue choice)
        {
            if (choice.NeedsValues.Length == 0)
            {
                return 0f;
            }

            return choice.NeedsValues.Sum(NeedsValueToFloat);
        }

        protected virtual float NeedsValueToFloat(ChoiceNeeds value)
        {
            var s = value.SelfishnessMult == 0 ? 0 : value.SelfishnessMult * (value.Needs * SelfishnessNeeds);
            var c = value.CollectivityMult == 0 ? 0 : value.CollectivityMult * (value.Needs * CollectivityNeeds);

            var timeMult = 1f / (1f + value.TimeDelayMod);
            var randomMult = Random.Range(1f - Config.Weirdness, 1f + Config.Weirdness);
            var probability = Mathf.Lerp(1f, value.ProbabilityMult, Config.RiskTaking);

            return (s + c) * probability * timeMult * randomMult;
        }

        #endregion

        #region Реакция на мир

        protected override void OnNewChoice()
        {
            SelfishnessNeeds = new Needs
            {
                Food = 1f - FoodContentment,
                Water = 1f - WaterContentment,
                Rest =  1f - RestContentment,
                Communication = 1f - SocialContentment,
                Calmness = Anger,
                Cheerfulness = Sadness,
            };

            CollectivityNeeds = new Needs
            {
                Communication = 0.3f * (1f - SocialContentment),
            };
        }

        public void OnCustomUpdate()
        {
            var deltaTime = OnCustomUpdateDelay;

            FoodContentment = Mathf.Clamp01(FoodContentment - deltaTime * Config.FoodDecayRate);
            WaterContentment = Mathf.Clamp01(WaterContentment - deltaTime * Config.WaterDecayRate);
            //RestContentment = Mathf.Clamp01(RestContentment - deltaTime * Config.RestDecayRate);
            SocialContentment = Mathf.Clamp01(SocialContentment - deltaTime * Config.SocialDecayRate);

            RestContentment = CanRest.RestEnergy;

            var avg = (FoodContentment + WaterContentment + RestContentment + SocialContentment) * 0.25f;
            Mood = Mathf.Lerp(Mood, avg, deltaTime * Config.MoodLerpSpeed);

            var stress = 1f - avg;

            Anger = Mathf.Clamp01(
                Anger
                - deltaTime * Config.AngerDecayRate
                + deltaTime * Config.AngerGainRate * stress);

            Sadness = Mathf.Clamp01(
                Sadness
                - deltaTime * Config.SadnessDecayRate
                + deltaTime * Config.SadnessGainRate * stress);

            Isolation = Mathf.Clamp01(Isolation + deltaTime * Config.IsolationGainRate * (1f - SocialContentment));
        }

        private void OnTalkSaid(TalkSentence sentence)
        {
            SocialContentment = Mathf.Clamp01(SocialContentment + 0.15f);

            if (sentence.Shout)
            {
                Anger = Mathf.Clamp01(Anger - 0.2f);
                return;
            }

            if (sentence.Whine)
            {
                Sadness = Mathf.Clamp01(Sadness - 0.2f);
                return;
            }

            if (Likes.Contains(sentence.Type))
                Mood = Mathf.Clamp01(Mood + 0.1f);
            else if (Dislikes.Contains(sentence.Type))
                Mood = Mathf.Clamp01(Mood - 0.05f);
        }

        private void OnTalkHeard(IActor talker, TalkSentence sentence)
        {
            SocialContentment = Mathf.Clamp01(SocialContentment + 0.08f);

            if (sentence.Shout)
            {
                Mood = Mathf.Clamp01(Mood - 0.15f);
                Anger = Mathf.Clamp01(Anger + 0.1f);
                return;
            }

            if (sentence.Whine)
            {
                Mood = Mathf.Clamp01(Mood - 0.08f);
                Sadness = Mathf.Clamp01(Sadness + 0.05f);
                return;
            }

            if (Likes.Contains(sentence.Type))
                Mood = Mathf.Clamp01(Mood + 0.05f);
            else if (Dislikes.Contains(sentence.Type))
                Mood = Mathf.Clamp01(Mood - 0.03f);
        }

        #endregion

        #region Уникальные выборы

        private Needs TalkSentenceOpinion(TalkSentence sentence)
        {
            var needs = new Needs();

            if (Likes.Contains(sentence.Type))
                needs.Communication = 2f;
            else if (Dislikes.Contains(sentence.Type))
                needs.Communication = -1f;
            else
                needs.Communication = 0.3f;

            return needs;
        }

        #endregion
    }
}