using System;

namespace CrazyWizardNotes.LifeEnergy.Abstractions
{
    /// <summary>
    /// Интерфейс для объектов с жизненной энергией.
    /// </summary>
    public interface IHasLifeEnergy
    {
        float LifeEnergy { get; set; }
        float MaxLifeEnergy { get; }

        /// <summary>
        /// Жив ли объект. При LifeEnergy <= 0 считается мертвым.
        /// </summary>
        bool IsAlive => LifeEnergy > 0f;
    }
}
