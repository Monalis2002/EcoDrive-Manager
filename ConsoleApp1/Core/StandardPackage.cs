namespace EcoDrive.Core
{
    /// <summary>
    /// Standard delivery package with basic requirements.
    /// </summary>
    public class StandardPackage : Package
    {
        public const double BaseCostPerKg = 1.5;

        public StandardPackage(string packageId, double weightKg, string origin, string destination)
            : base(packageId, weightKg, origin, destination, "Standard Delivery")
        {
        }

        /// <summary>
        /// Calculate base cost for standard packages.
        /// </summary>
        public override double CalculateBaseCost()
        {
            return WeightKg * BaseCostPerKg;
        }
    }
}
