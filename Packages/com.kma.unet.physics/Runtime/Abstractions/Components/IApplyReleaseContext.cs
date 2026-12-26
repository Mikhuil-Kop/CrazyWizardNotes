using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IApplyReleaseContext
    {
        public HolderTuple Holder { get; }
        public HoldableTuple Holdable { get; }

        public readonly struct HolderTuple
        {
            public IActor Actor { get; }
            public IAttachment Holder { get; }
        }

        public readonly struct HoldableTuple
        {
            public IActor Actor { get; }
            public IAttachmentOwner Holdable { get; }
        }
    }
}
