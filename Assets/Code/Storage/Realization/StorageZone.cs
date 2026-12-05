using CrazyWizardNotes.Storage.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Storage.Realization
{
    public sealed class StorageZone : IStorageZone
    {
        public ISpaceContainer StorageSpace { get; }
        public SpacePoint StoragePoint => new(StorageSpace, new Vector2D(100f, 100f));

        public StorageZone(ISpaceContainer storageSpace)
        {
            StorageSpace = storageSpace;
        }
    }
}
