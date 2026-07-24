namespace EcoDrive.Core
{
    /// <summary>
    /// Abstract base class for all transport vehicles in the system.
    /// Demonstrates abstraction, encapsulation, and polymorphism.
    /// </summary>
    public abstract class Vehicle
    {
        public string VehicleId { get; protected set; }
        public string Name { get; protected set; }
        public double MaxCapacityKg { get; protected set; }
        public double CurrentLoadKg { get; private set; }
        public double FuelCostPerKm { get; protected set; }
        public VehicleStatus Status { get; set; }
        public List<Package> Packages { get; private set; }

        protected Vehicle(string vehicleId, string name, double maxCapacity, double fuelCost)
        {
            VehicleId = vehicleId;
            Name = name;
            MaxCapacityKg = maxCapacity;
            FuelCostPerKm = fuelCost;
            CurrentLoadKg = 0;
            Status = VehicleStatus.Idle;
            Packages = new List<Package>();
        }

        /// <summary>
        /// Adds a package to the vehicle if capacity allows.
        /// </summary>
        public bool AddPackage(Package package)
        {
            if (CurrentLoadKg + package.WeightKg <= MaxCapacityKg)
            {
                Packages.Add(package);
                CurrentLoadKg += package.WeightKg;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Removes a package from the vehicle.
        /// </summary>
        public bool RemovePackage(Package package)
        {
            if (Packages.Remove(package))
            {
                CurrentLoadKg -= package.WeightKg;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Abstract method for calculating shipping cost.
        /// Demonstrates polymorphism - each vehicle type calculates differently.
        /// </summary>
        public abstract double CalculateShippingCost(double distance);

        /// <summary>
        /// Overloaded cost calculation with priority (extended parameters).
        /// Demonstrates function overloading.
        /// </summary>
        public abstract double CalculateShippingCost(double distance, DeliveryPriority priority);

        /// <summary>
        /// Overloaded cost calculation with weather contingency.
        /// Demonstrates function overloading with multiple signatures.
        /// </summary>
        public abstract double CalculateShippingCost(double distance, DeliveryPriority priority, WeatherCondition weather);

        public override string ToString()
        {
            return $"{Name} (ID: {VehicleId}) - Load: {CurrentLoadKg:F2}/{MaxCapacityKg:F2} kg - Status: {Status}";
        }
    }

    public enum VehicleStatus
    {
        Idle,
        InTransit,
        Loading,
        Unloading,
        Maintenance
    }
}
