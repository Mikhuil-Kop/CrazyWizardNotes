using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Storage.Abstractions
{
    /// <summary>
    /// Хранилище объектов. Объекты не удаляются из мира, а переносятся в специальную зону.
    /// </summary>
    public interface IStorage
    {
        bool TryAdd(IActor item);
        bool TryRemove(IActor item);
        bool Contains(IActor item);
    }

    public interface IStorageZone
    {
        ISpaceContainer StorageSpace { get; }
        SpacePoint StoragePoint { get; }
    }
}
