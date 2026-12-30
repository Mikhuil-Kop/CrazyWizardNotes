namespace UNet.Physics.Abstractions
{
    public interface ISimulated
    {
        bool Simulated { get; set; }
    }

    public static class SimulatedExtensions
    {
        public static void SetSimulated(this ISimulated simulated, bool value)
        {
            if (simulated == null) throw new System.ArgumentNullException(nameof(simulated));

            simulated.Simulated = value;
        }
    }
}
