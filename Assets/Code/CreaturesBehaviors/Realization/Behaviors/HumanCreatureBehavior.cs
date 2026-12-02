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

        private IUServiceProvider ServiceProvider { get; }
        private IActor Actor { get; }
        public float OnCustomUpdateDelay => 0.5f;

        #endregion

        #region Поведение

        private bool BecomesAngry { get; set; }
        private bool BecomesSad { get; set; }
        private TalkSentenceType[] Likes { get; }
        private TalkSentenceType[] Dislikes { get; }

        #endregion

        #region Состояние

        // Sufficiency-переменные принимают значения от 0 до 1. 0 - потребность максимальная, 1 - потребность полностью удовлетворена.
        // Эти переменные перерасчитываются в зависимости от состояния компонентов существа и событий с ними.

        private float FoodSufficiency { get; set; }
        private float WaterSufficiency { get; set; }
        private float RestSufficiency { get; set; }
        private float SocialSufficiency { get; set; }

        // Настроение персонажа. Принимает от 0 до 1. Зависит от Sufficency-переменных и событий, происходящих с существом.

        private float Mood { get; set; }
        private float Anger { get; set; }
        private float Sadness { get; set; }
        private float Isolation { get; set; }

        // Итоговые множители.

        private Needs SelfishnessNeeds { get; }
        private Needs CollectivityNeeds { get; }

        #endregion

        #region Функционал

        public HumanCreatureBehavior(IUServiceProvider serviceProvider, IActor actor, ICanTalk canTalk, ICanRest canRest)
        {
            ServiceProvider = serviceProvider;
            Actor = actor;

            canTalk.OnTalkSaid += OnTalkSaid;
            canTalk.OnTalkHeard += OnTalkHeard;
            canRest.OnRestUpdated += OnRestUpdated;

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
            var randomMult = Random.Range(0.9f, 1.1f);

            return (s + c) * value.ProbabilityMult * timeMult * randomMult;
        }

        #endregion

        #region Реакция на мир

        protected override void OnNewChoice()
        {
            // Grok, допиши.
        }

        public void OnCustomUpdate()
        {
            var deltaTime = OnCustomUpdateDelay;

            // Grok, допиши.
        }

        private void OnTalkSaid(TalkSentence sentence)
        {
            // Grok, допиши.
        }

        private void OnTalkHeard(IActor talker, TalkSentence sentence)
        {
            // Grok, допиши.
        }

        private void OnRestUpdated(IActor actor, float restDeltaTime)
        {
            // Grok, допиши.
        }

        #endregion

        #region Маленькие математические функции

        private static float Prioritize(params float[] values)
        {
            return 1f;
            // Чем выше f, тем меньше приоритет у следующего уровня.
            var max = values.Max();

            return Mathf.Exp(-Mathf.Pow(Mathf.Max(max, 0f), 3f));
        }

        #endregion

        #region Уникальные выборы

        private ChoiceNeeds TalkSentenceOpinion(TalkSentence sentence)
        {
            if (Likes.Contains(sentence.Type))
            {
                return new ChoiceNeeds()
                {
                    Communication = float.MaxValue,
                };
            }
            else if (Dislikes.Contains(sentence.Type))
            {
                return new ChoiceNeeds()
                {
                    Communication = -100000f,
                };
            }
            else
            {
                return new ChoiceNeeds()
                {
                    Communication = 1f,
                };
            }
        }

        #endregion
    }
}
