using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Buildings.Abstractions
{
    public interface IBuildingService
    {
        /// <summary>
        /// Создает каркас здания, который нужно достроить.
        /// </summary>
        IActor CreateBuilding(string buildingName, SpacePoint point);
    }
}
