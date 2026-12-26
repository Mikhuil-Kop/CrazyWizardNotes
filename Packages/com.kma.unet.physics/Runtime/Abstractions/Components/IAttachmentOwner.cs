using System.Collections.Generic;
using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IAttachmentOwner
    {
        event AttachEventHandler AttachmentAttached;
        event DetachEventHandler AttachmentDetached;

        IReadOnlyCollection<IAttachmentLink> Attachments { get; }
        bool AnyAttached => Attachments.Count > 0;
        Vector2D AttachmentsOffset { get; }

        bool CanAttach(IActor attachment);
        void AttachAttachment(IAttachmentLink link);
        void DetachAttachment(IAttachmentLink link);
    }
}
