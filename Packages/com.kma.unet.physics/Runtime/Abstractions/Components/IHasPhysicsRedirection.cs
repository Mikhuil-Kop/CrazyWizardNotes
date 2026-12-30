namespace UNet.Physics.Abstractions
{
    public interface IHasPhysicsRedirection
    {
        IPhysical PhysicsRedirectionTarget { get; set; }
    }
}
