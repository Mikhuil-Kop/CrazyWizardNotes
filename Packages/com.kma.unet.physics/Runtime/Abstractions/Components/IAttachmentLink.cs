using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IAttachmentLink
    {
        event AttachEventHandler Attached;
        event DetachEventHandler Detached;

        IActor AttachmentOwner { get; }
        IActor Attachment { get; }
    }
}
