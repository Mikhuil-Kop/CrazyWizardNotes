namespace CrazyWizardNotes.CreaturesBehaviors.Abstractions
{
    public struct NeedsValue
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
        /// Модификатор. Определяет, спустя сколько времени эффекты окажут влияние.
        /// </summary>
        public float TimeDelayMod { get; set; }

        #region Физиология

        public float Air { get; set; }
        public float Water { get; set; }
        public float Food { get; set; }
        public float Sleep { get; set; }
        public float Temperature { get; set; }
        public float Pleasure { get; set; }

        #endregion Физиология

        #region Безопасность

        public float Safety { get; set; }

        #endregion Безопасность

        #region Социум

        /// <summary>
        /// Насколько действие реализует потребность в общении. Меньше 0 - изоляция. Больше 0 - общение.
        /// </summary>
        public float Communication { get; set; }

        /// <summary>
        /// Насколько действие реализует потребность в любви. Меньше 0 - отказ. Больше 0 - любовь.
        /// </summary>
        public float Love { get; set; }

        /// <summary>
        /// Насколько действие реализует потребность в спокойствии. Меньше 0 - агрессия. Больше 0 - спокойствие.
        /// </summary>
        public float Calmness { get; set; }

        /// <summary>
        /// Насколько действие реализует потребность в радости. Меньше 0 - грусть. Больше 0 - радость.
        /// </summary>
        public float Cheerfulness { get; set; }

        #endregion Социум

        #region Обучение

        public float Learning { get; set; }

        #endregion

        #region Созидание

        public float Creativity { get; set; }
        public float Aesthetics { get; set; }
        public float Nature { get; set; }
        
        #endregion
    }
}
