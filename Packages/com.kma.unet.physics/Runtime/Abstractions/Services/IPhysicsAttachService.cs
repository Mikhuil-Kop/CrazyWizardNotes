using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IPhysicsAttachService
    {
        bool TryAttach(IActor owner, IActor attachment);
    }
}