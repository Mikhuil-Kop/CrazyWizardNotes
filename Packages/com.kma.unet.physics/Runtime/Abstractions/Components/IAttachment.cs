using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IAttachment
    {
        event AttachEventHandler Attached;
        event DetachEventHandler Detached;

        IAttachmentLink AttachmentOwner { get; }
        bool IsAttached => AttachmentOwner != null;

        bool CanBeAttached(IActor owner);
        void Attach(IAttachmentLink link);
        void Detach();
    }
}
