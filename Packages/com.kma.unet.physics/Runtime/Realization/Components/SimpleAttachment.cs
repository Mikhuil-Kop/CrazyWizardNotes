using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace UNet.Physics.Realization
{
    public class SimpleAttachment : IAttachment
    {
        public IAttachmentLink AttachmentOwner { get; set; }

        public event AttachEventHandler Attached;
        public event DetachEventHandler Detached;

        public bool CanBeAttached(IActor owner)
        {
            return true;
        }

        public void Attach(IAttachmentLink link)
        {
            AttachmentOwner = link;

            Attached?.Invoke(new AttachEventArgs()
            {
                
            });
        }

        public void Detach()
        {
            AttachmentOwner = null;

            Detached?.Invoke(new DetachEventArgs()
            {

            });
        }
    }
}