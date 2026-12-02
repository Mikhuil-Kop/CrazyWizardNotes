using CrazyWizardNotes.Creatures.Abstractions;
using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using UNet.Core.Abstractions;
using Mathf = UnityEngine.Mathf;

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

        private float Mood { get; set; }
        private float Anger { get; set; }
        private float Sadness { get; set; }
        private float Isolation { get; set; }

        private float ConversationHappened { get; set; }
        private float RestHappened { get; set; }

        private float PhysiologyNeeds { get; set; }
        private float SafetyNeeds { get; set; }
        private float SocialNeeds { get; set; }
        private float LearningNeeds { get; set; }
        private float CreationNeeds { get; set; }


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

        protected override void RecalcDataForChoices()
        {
            PhysiologyNeeds = 1f;
            SafetyNeeds = 1f;

            SocialNeeds = 1f;

            LearningNeeds = 1f;
            CreationNeeds = 1f;
        }

        protected override float ValueToFloat(ChoiceValue choice)
        {
            if (choice.NeedsValues.Length == 0)
            {
                return 0f;
            }

            return choice.NeedsValues.Sum(NeedsValueToFloat);
        }

        protected virtual float NeedsValueToFloat(NeedsValue value)
        {
            var physiologyNeeds = PhysiologyNeeds;
            var safetyNeeds = SafetyNeeds;
            var socialNeeds = SocialNeeds;
            var learningNeeds = LearningNeeds;
            var creationNeeds = CreationNeeds;

            // Базовое значение потребностей

            var physiologyValue =
                  value.Air
                + value.Water
                + value.Food
                + value.Rest
                + value.Temperature
                + value.Pleasure;

            var safetyValue =
                  value.Safety;

            var socialValue =
                  value.Communication
                + value.Love
                + value.Calmness * value.SelfishnessMult * Anger
                + value.Cheerfulness * value.SelfishnessMult * Sadness;

            var learningValue =
                  value.Learning;

            var creationValue =
                  value.Creativity
                + value.Aesthetics
                + value.Nature;

            // Расставление приоритетов по пирамиде Маслоу

            safetyValue *= Prioritize(physiologyNeeds);
            socialValue *= Prioritize(physiologyNeeds, safetyNeeds);
            learningValue *= Prioritize(physiologyNeeds, safetyNeeds, socialNeeds);
            creationValue *= Prioritize(physiologyNeeds, safetyNeeds, socialNeeds, learningNeeds);

            // Применение модификаторов

            // Объединение

            return physiologyValue + safetyValue + socialValue + learningValue + creationValue;
        }

        #endregion

        #region Реакция на мир

        public void OnCustomUpdate()
        {
            var deltaTime = OnCustomUpdateDelay;

            ConversationHappened = Math.Clamp(ConversationHappened - deltaTime * 0.1f, 0f, 100f);
            RestHappened = Math.Clamp(RestHappened - deltaTime * 0.05f, 0f, 100f);

            if (ConversationHappened <= 1f)
            {
                Mood -= deltaTime * 0.1f;
            }

            if (RestHappened <= 1f)
            {
                Mood -= deltaTime * 0.1f;
            }

            // Стабилизация
            Mood *= Math.Max(1f - deltaTime * 0.01f, 0f);
        }

        private void OnTalkSaid(TalkSentence sentence)
        {
            ConversationHappened += 1f;

            if (sentence.Shout)
            {
                Anger -= 20f;
                return;
            }

            if (sentence.Whine)
            {
                Sadness -= 20f;
                return;
            }

            if (Likes.Contains(sentence.Type))
            {
                Mood += 10f;
                return;
            }

            if (Dislikes.Contains(sentence.Type))
            {
                Mood += 10f;
                return;
            }
        }

        private void OnTalkHeard(IActor talker, TalkSentence sentence)
        {
            ConversationHappened += 1f;

            if (sentence.Shout)
            {
                Mood += 20f;
                return;
            }

            if (sentence.Whine)
            {
                Mood -= 10f;
                return;
            }

            if (Likes.Contains(sentence.Type))
            {
                Mood += 5f;
                return;
            }

            if (Dislikes.Contains(sentence.Type))
            {
                Mood -= 5f;
                return;
            }
        }

        private void OnRestUpdated(IActor actor, float restDeltaTime)
        {
            RestHappened = Math.Clamp(RestHappened + 1f * restDeltaTime, 0f, 100f);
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

        private NeedsValue TalkSentenceOpinion(TalkSentence sentence)
        {
            if (Likes.Contains(sentence.Type))
            {
                return new NeedsValue()
                {
                    Communication = float.MaxValue,
                };
            }
            else if (Dislikes.Contains(sentence.Type))
            {
                return new NeedsValue()
                {
                    Communication = -100000f,
                };
            }
            else
            {
                return new NeedsValue()
                {
                    Communication = 1f,
                };
            }
        }

        #endregion
    }
}
