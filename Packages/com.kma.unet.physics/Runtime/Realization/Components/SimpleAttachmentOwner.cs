using System.Collections.Generic;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace UNet.Physics.Realization
{
    public class SimpleAttachmentOwner : IAttachmentOwner
    {
        private LinkedList<IAttachmentLink> Attachments { get; set; }
        IReadOnlyCollection<IAttachmentLink> IAttachmentOwner.Attachments => Attachments;
        public Vector2D AttachmentsOffset => Vector2D.Up;

        public event AttachEventHandler AttachmentAttached;
        public event DetachEventHandler AttachmentDetached;

        public bool CanAttach(IActor attachment)
        {
            return true;
        }

        public void AttachAttachment(IAttachmentLink link)
        {
            Attachments.AddLast(link);
        }

        public void DetachAttachment(IAttachmentLink link)
        {
            Attachments.Remove(link);
        }
    }
}