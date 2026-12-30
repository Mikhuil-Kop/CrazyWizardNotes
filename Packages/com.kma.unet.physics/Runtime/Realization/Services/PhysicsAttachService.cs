using System.Collections.Generic;
using System.Linq;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;
using ILogger = UNet.Core.Abstractions.ILogger;

namespace UNet.Physics.Realization
{
    public class PhysicsAttachService : IPhysicsAttachService, IHandlesLateUpdate
    {
        private ILogger Logger { get; }
        private IMultiKeyDictionary<AttachmentLink> Links { get; }
        private IMultiKeyDictionaryIndex<IActor, AttachmentLink> ByOwner { get; }
        private IMultiKeyDictionaryIndex<IActor, AttachmentLink> ByAttachment { get; }

        public PhysicsAttachService(ILogger logger)
        {
            Logger = logger;
            Links = new MultiKeyDictionary<AttachmentLink>();

            ByAttachment = Links.CreateIndex(link => link.Attachment.Actor);
            ByOwner = Links.CreateIndex(link => link.Owner.Actor);
        }

        public bool TryGetOwnerLink(IActor attachment, out IAttachmentLink link)
        {
            if (attachment == null)
            {
                link = null;
                return false;
            }

            link = ByAttachment[attachment].FirstOrDefault();
            return link != null;
        }

        public bool TryGetAttachmentsLinks(IActor owner, out IReadOnlyList<IAttachmentLink> links)
        {
            if (owner == null)
            {
                links = null;
                return false;
            }

            links = ByOwner[owner].ToArray<IAttachmentLink>();
            return links != null && links.Count > 0;
        }

        public bool TryAttach(IActor owner, IActor attachment, out IAttachmentLink result)
        {
            if (owner == null || attachment == null || owner == attachment)
            {
                result = null;
                return false;
            }

            var link = ByAttachment[attachment].FirstOrDefault();

            if (link == null)
            {
                link = new AttachmentLink
                {
                    ParentPhysicsAttachService = this,
                    Attachment = new()
                    {
                        Actor = attachment,
                        HasSpacePoint = attachment.As<IHasSpacePoint>(),
                        Redirection = attachment.As<IHasPhysicsRedirection>(),
                        Simulated = attachment.As<ISimulated>(),
                    },
                    Owner = new()
                    {
                        Actor = owner,
                        HasSpacePoint = owner.As<IHasSpacePoint>(),
                        Physical = owner.As<IPhysical>(),
                    },
                    Params = new()
                    {
                        Offset = Vector2D.Up + Vector2D.Random * 0.25f
                    }
                };

                if (link.Attachment.HasSpacePoint == null || link.Owner.HasSpacePoint == null)
                {
                    result = null;
                    return false;
                }

                Links.Add(link);
            }
            else
            {
                //link.Params.* = ;
            }

            result = link;
            return true;
        }

        public bool TryDetach(IAttachmentLink link)
        {
            if (link == null)
            {
                return false;
            }

            if (link is not AttachmentLink stored)
            {
                return false;
            }

            if (!ReferenceEquals(stored.ParentPhysicsAttachService, this))
            {
                return false;
            }

            if (!Links.Remove(stored))
            {
                return false;
            }

            stored.InvokeDetached(new()
            {

            });

            return true;
        }

        public void OnLateUpdate(float deltaTime)
        {
            // Очистка

            Links.RemoveAll(x => !x.Owner.Actor.Exists || !x.Attachment.Actor.Exists);

            // Смещение

            foreach (var link in Links)
            {
                link.Attachment.Simulated.Simulated = false;
                link.Attachment.Redirection.PhysicsRedirectionTarget = link.Owner.Physical;
                link.Attachment.HasSpacePoint.SpacePoint = link.Owner.HasSpacePoint.SpacePoint + link.Params.Offset;
            }
        }

        private class AttachmentLink : IAttachmentLink
        {
            internal PhysicsAttachService ParentPhysicsAttachService { get; set; }
            internal OwnerStruct Owner { get; set; }
            internal AttachmentStruct Attachment { get; set; }
            internal ParamsStruct Params { get; set; }

            IActor IAttachmentLink.Owner => Owner.Actor;
            IActor IAttachmentLink.Attachment => Attachment.Actor;

            public event DetachEventHandler Detached;
            internal void InvokeDetached(DetachEventArgs args) => Detached?.Invoke(args);
            public void Detach() => ParentPhysicsAttachService.TryDetach(this);

            internal struct OwnerStruct
            {
                internal IActor Actor { get; set; }
                internal IHasSpacePoint HasSpacePoint { get; set; }
                internal IPhysical Physical { get; set; }
            }

            internal struct AttachmentStruct
            {
                internal IActor Actor { get; set; }
                internal IHasSpacePoint HasSpacePoint { get; set; }
                internal IHasPhysicsRedirection Redirection { get; set; }
                internal ISimulated Simulated { get; set; }
            }

            internal struct ParamsStruct
            {
                public Vector2D Offset { get; internal set; }
            }
        }
    }
}