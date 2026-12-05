using CrazyWizardNotes.Storage.Abstractions;
using System.Collections.Generic;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Storage.Realization
{
    public sealed class StorageService : IStorage
    {
        private readonly IStorageZone _zone;
        private readonly HashSet<IActor> _stored = new();

        public StorageService(IStorageZone zone)
        {
            _zone = zone;
        }

        public bool TryAdd(IActor item)
        {
            if (item == null || _stored.Contains(item))
            {
                return false;
            }

            var hasSpace = item.As<IHasSpacePoint>();
            if (hasSpace == null)
            {
                return false;
            }

            // Переносим в специальную зону (100,100)
            hasSpace.SpacePoint = new SpacePoint(_zone.StorageSpace, new Vector2D(100f, 100f));
            _stored.Add(item);
            return true;
        }

        public bool TryRemove(IActor item)
        {
            return _stored.Remove(item);
        }

        public bool Contains(IActor item)
        {
            return _stored.Contains(item);
        }
    }
}
