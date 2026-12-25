using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IHoldable
    {
        event OnHoldEventHandler OnHoldableHold;
        event OnReleaseEventHandler OnHoldableRelease;

        bool IsHeld => CurrentHolder != null;
        IActor CurrentHolder { get; }

        bool HoldableCanBeHeldBy(IActor holder);
        void HoldableApplyHold(IApplyHoldContext context);
        void HoldableApplyRelease(IApplyReleaseContext context);
    }
}
