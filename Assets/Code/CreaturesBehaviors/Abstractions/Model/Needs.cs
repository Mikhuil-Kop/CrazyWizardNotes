namespace CrazyWizardNotes.CreaturesBehaviors.Abstractions
{
    public struct Needs
    {
        #region Физиология

        public float Air { get; set; }
        public float Water { get; set; }
        public float Food { get; set; }
        public float Rest { get; set; }
        public float Temperature { get; set; }
        public float Pleasure { get; set; }

        #endregion

        #region Безопасность

        public float Safety { get; set; }

        #endregion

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

        #endregion

        #region Обучение

        public float Learning { get; set; }

        #endregion

        #region Созидание

        public float Creativity { get; set; }
        public float Aesthetics { get; set; }
        public float Nature { get; set; }

        #endregion

        /// <summary>
        /// Скалярное произведение.
        /// </summary>
        public static float operator *(Needs a, Needs b)
        {
            return a.Air * b.Air
                 + a.Water * b.Water
                 + a.Food * b.Food
                 + a.Rest * b.Rest
                 + a.Temperature * b.Temperature
                 + a.Pleasure * b.Pleasure
                 + a.Safety * b.Safety
                 + a.Communication * b.Communication
                 + a.Love * b.Love
                 + a.Calmness * b.Calmness
                 + a.Cheerfulness * b.Cheerfulness
                 + a.Learning * b.Learning
                 + a.Creativity * b.Creativity
                 + a.Aesthetics * b.Aesthetics
                 + a.Nature * b.Nature;
        }
    }
}
