using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IAttachmentLink
    {
        event DetachEventHandler Detached;

        IActor Owner { get; }
        IActor Attachment { get; }

        void Detach();
    }
}
