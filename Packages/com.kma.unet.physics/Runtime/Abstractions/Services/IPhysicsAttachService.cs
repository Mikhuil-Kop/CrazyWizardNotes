using System;
using System.Collections.Generic;
using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IPhysicsAttachService
    {
        bool TryGetOwnerLink(IActor attachment, out IAttachmentLink link);
        bool TryGetAttachmentsLinks(IActor owner, out IReadOnlyList<IAttachmentLink> link);
        bool TryAttach(IActor owner, IActor attachment, out IAttachmentLink link);
        bool TryDetach(IAttachmentLink link);
    }

    public static class PhysicsAttachServiceExtensions
    {
        public static IAttachmentLink GetOwnerLink(this IPhysicsAttachService service, IActor attachment)
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            if (attachment == null) throw new ArgumentNullException(nameof(attachment));

            return service.TryGetOwnerLink(attachment, out var link)
                ? link
                : null;
        }

        public static IAttachmentLink GetOwnerLinkRequired(this IPhysicsAttachService service, IActor attachment)
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            if (attachment == null) throw new ArgumentNullException(nameof(attachment));

            if (!service.TryGetOwnerLink(attachment, out var link) || link == null)
                throw new InvalidOperationException("Attachment is not attached to any owner.");

            return link;
        }

        public static IReadOnlyList<IAttachmentLink> GetAttachmentLinks(this IPhysicsAttachService service, IActor owner)
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            if (owner == null) throw new ArgumentNullException(nameof(owner));

            return service.TryGetAttachmentsLinks(owner, out var links) && links != null
                ? links
                : Array.Empty<IAttachmentLink>();
        }

        public static IReadOnlyList<IAttachmentLink> GetAttachmentLinksRequired(this IPhysicsAttachService service, IActor owner)
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            if (owner == null) throw new ArgumentNullException(nameof(owner));

            if (!service.TryGetAttachmentsLinks(owner, out var links) || links == null)
                throw new InvalidOperationException("Owner has no attachments.");

            return links;
        }
    }
}