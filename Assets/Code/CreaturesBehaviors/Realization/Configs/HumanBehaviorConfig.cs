using System;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    [Serializable]
    public class HumanBehaviorConfig
    {
        /// <summary>Скорость падения сытости (в секунду).</summary>
        public float FoodDecayRate = 0.008f;

        /// <summary>Скорость падения гидратации (в секунду).</summary>
        public float WaterDecayRate = 0.012f;

        /// <summary>Скорость падения отдыха (в секунду).</summary>
        public float RestDecayRate = 0.005f;

        /// <summary>Скорость падения социальной удовлетворённости (в секунду).</summary>
        public float SocialDecayRate = 0.003f;

        /// <summary>Скорость сближения настроения со средним Contentment.</summary>
        public float MoodLerpSpeed = 0.1f;

        /// <summary>Скорость роста Anger при стрессе, если персонаж склонен злиться.</summary>
        public float AngerGainRate = 0.04f;

        /// <summary>Скорость затухания Anger.</summary>
        public float AngerDecayRate = 0.02f;

        /// <summary>Скорость роста Sadness при стрессе, если персонаж склонен грустить.</summary>
        public float SadnessGainRate = 0.03f;

        /// <summary>Скорость затухания Sadness.</summary>
        public float SadnessDecayRate = 0.015f;

        /// <summary>Скорость роста изоляции при низкой социальной удовлетворённости.</summary>
        public float IsolationGainRate = 0.01f;

        /// <summary>Прирост RestContentment за секунду отдыха.</summary>
        public float RestRecoveryRate = 0.05f;

        /// <summary>Скорость восстановления настроения во время отдыха.</summary>
        public float RestMoodRecovery = 0.15f;

        /// <summary>Целевое настроение при отдыхе.</summary>
        public float RestMoodTarget = 0.75f;

        /// <summary>Склонность к злости (0–1). Влияет на рост Anger при стрессе.</summary>
        public float BecomesAngry = 0.5f;

        /// <summary>Склонность к грусти (0–1). Влияет на рост Sadness при стрессе.</summary>
        public float BecomesSad = 0.5f;

        /// <summary>Размер случайного разброса оценки выбора (weirdness).</summary>
        public float Weirdness = 0.1f;

        /// <summary>Насколько сильно влияет ProbabilityMult на итоговую оценку (азартность).</summary>
        public float RiskTaking = 1f;
    }
}