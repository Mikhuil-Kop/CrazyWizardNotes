using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IApplyHoldContext
    {
        public HolderTuple Holder { get; }
        public HoldableTuple Holdable { get; }

        public struct HolderTuple
        {
            public IActor Actor { get; set; }
            public IAttachment Holder { get; set; }
        }

        public struct HoldableTuple
        {
            public IActor Actor { get; set; }
            public IAttachmentOwner Holdable { get; set; }
        }
    }
}
