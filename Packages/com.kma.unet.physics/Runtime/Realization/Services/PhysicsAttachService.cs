using System;
using System.Collections.Generic;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;
using ILogger = UNet.Core.Abstractions.ILogger;

namespace UNet.Physics.Realization
{
    public class PhysicsAttachService : IPhysicsAttachService, IHandlesLateUpdate
    {
        private ILogger Logger { get; }
        private LinkedList<AttachmentLink> Links { get; }

        public PhysicsAttachService(ILogger logger)
        {
            Logger = logger;
            Links = new LinkedList<AttachmentLink>();
        }

        public void OnLateUpdate(float deltaTime)
        {
            Links.RemoveAll(x => x.Attachment);

            foreach (var link in Links)
            {

            }
        }

        public bool TryAttach(IActor owner, IActor attachment)
        {
            if (owner == null) return false;
            if (attachment == null) return false;

            var holderHold = owner.As<IAttachment>();
            var holdableHold = attachment.As<IAttachmentOwner>();

            if (holderHold == null) return false;
            if (holdableHold == null) return false;

            if (holdableHold.IsHeld)
            {
                return false;
            }

            if (!holdableHold.HoldableCanBeHeldBy(holder) || !holderHold.CanAttach(holdable))
            {
                return false;
            }

            var context = new ApplyHoldContext()
            {
                Holder = new()
                {
                    Actor = holder,
                    Holder = holderHold,
                },
                Holdable = new()
                {
                    Actor = holdable,
                    Holdable = holdableHold,
                }
            };

            try
            {
                holderHold.HolderApplyHold(context);
                holdableHold.HoldableApplyHold(context);
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "Error on applying hold. Hold must be canceled!");
                return false;
            }

            return true;
        }

        private class AttachmentLink : IAttachmentLink
        {
            internal AttachmentOwnerStruct AttachmentOwner { get; set; }
            internal AttachmentStruct Attachment { get; set; }

            IActor IAttachmentLink.AttachmentOwner => AttachmentOwner.Actor;
            IActor IAttachmentLink.Attachment => Attachment.Actor;

            public event AttachEventHandler Attached;
            public event DetachEventHandler Detached;

            internal void InvokeAttached(AttachEventArgs args) => Attached?.Invoke(args);
            internal void InvokeAttached(DetachEventArgs args) => Detached?.Invoke(args);

            internal struct AttachmentOwnerStruct
            {
                internal IActor Actor { get; set; }
                internal IAttachmentOwner AttachmentOwner { get; set; }
            }

            internal struct AttachmentStruct
            {
                internal IActor Actor { get; set; }
                internal IAttachment Attachment { get; set; }
            }
        }
    }
}