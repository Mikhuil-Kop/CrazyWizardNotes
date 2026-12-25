using System.Collections.Generic;
using UNet.Core.Abstractions;

namespace UNet.Physics.Abstractions
{
    public interface IHolder
    {
        event OnHoldEventHandler OnHolderHold;
        event OnReleaseEventHandler OnHolderRelease;

        bool HoldsAny => Held.Count > 0;
        IReadOnlyCollection<IActor> Held { get; }

        bool HolderCanHold(IActor holdable);
        void HolderApplyHold(IApplyHoldContext context);
        void HolderApplyRelease(IApplyReleaseContext context);
    }
}
