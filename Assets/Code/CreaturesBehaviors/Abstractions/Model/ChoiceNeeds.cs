namespace CrazyWizardNotes.CreaturesBehaviors.Abstractions
{
    public struct ChoiceNeeds
    {
        /// <summary>
        /// Модификатор. Определяет, насколько сильно данные эффекты применимы к самому существу.
        /// </summary>
        public float SelfishnessMult { get; set; }

        /// <summary>
        /// Модификатор. Определяет, насколько сильно данные эффекты применимы к прочим существам.
        /// </summary>
        public float CollectivityMult { get; set; }

        /// <summary>
        /// Модификатор. Определяет, какова вероятность того, что данные эффекты будут применены.
        /// </summary>
        public float ProbabilityMult { get; set; }

        /// <summary>
        /// Модификатор. Определяет, спустя сколько времени эффекты окажут влияние.
        /// </summary>
        public float TimeDelayMod { get; set; }


        public Needs Needs { get; set; }
    }
}
