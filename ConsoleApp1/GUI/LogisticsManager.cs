using System.Text;
using EcoDrive.Core;
using EcoDrive.Data;

namespace EcoDrive.GUI
{
    /// <summary>
    /// Central manager for the EcoDrive logistics system.
    /// Orchestrates vehicles, packages, routes, and optimization algorithms.
    /// </summary>
    public class LogisticsManager
    {
        private DynamicLinkedList<Vehicle> vehicles;
        private DynamicLinkedList<Package> packages;
        private LogisticsGraph routeGraph;

        public LogisticsManager()
        {
            vehicles = new DynamicLinkedList<Vehicle>();
            packages = new DynamicLinkedList<Package>();
            routeGraph = new LogisticsGraph();
        }

        /// <summary>
        /// Add a vehicle to the fleet.
        /// </summary>
        public void AddVehicle(Vehicle vehicle)
        {
            vehicles.AddLast(vehicle);
        }

        /// <summary>
        /// Add a package to the inventory.
        /// </summary>
        public void AddPackage(Package package)
        {
            packages.AddLast(package);
        }

        /// <summary>
        /// Add a delivery route between cities.
        /// </summary>
        public void AddRoute(string fromCity, string toCity, double distanceKm)
        {
            routeGraph.AddRoute(fromCity, toCity, distanceKm);
        }

        /// <summary>
        /// Get all vehicles.
        /// </summary>
        public List<Vehicle> GetVehicles()
        {
            return vehicles.ToArray().ToList();
        }

        /// <summary>
        /// Get all packages.
        /// </summary>
        public List<Package> GetPackages()
        {
            return packages.ToArray().ToList();
        }

        /// <summary>
        /// Get vehicle count.
        /// </summary>
        public int GetVehiclesCount() => vehicles.Count;

        /// <summary>
        /// Get package count.
        /// </summary>
        public int GetPackagesCount() => packages.Count;

        /// <summary>
        /// Get route count.
        /// </summary>
        public int GetRoutesCount() => routeGraph.GetRouteCount();

        /// <summary>
        /// Optimize package distribution across vehicles using recursive algorithm.
        /// </summary>
        public void OptimizePackageDistribution()
        {
            var vehicleArray = vehicles.ToArray();
            var packageArray = packages.ToArray();

            if (vehicleArray.Length == 0 || packageArray.Length == 0)
                return;

            // Simple greedy assignment based on vehicle capacity
            foreach (var vehicle in vehicleArray)
            {
                foreach (var package in packageArray)
                {
                    if (package.Status == PackageStatus.Pending)
                    {
                        if (vehicle.AddPackage(package))
                        {
                            package.Status = PackageStatus.InTransit;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Sort packages by weight using QuickSort.
        /// </summary>
        public void SortPackagesByWeight()
        {
            var packageArray = packages.ToArray();
            if (packageArray.Length > 1)
            {
                LogisticsAlgorithms.QuickSortByWeight(packageArray, 0, packageArray.Length - 1);
            }
        }

        /// <summary>
        /// Calculate total shipping costs for all vehicles.
        /// </summary>
        public double CalculateTotalShippingCosts()
        {
            double totalCost = 0;
            var vehicleArray = vehicles.ToArray();

            foreach (var vehicle in vehicleArray)
            {
                if (vehicle.Packages.Count > 0)
                {
                    double averageDistance = 100; // Default distance
                    double vehicleCost = LogisticsAlgorithms.CalculateTotalShippingCost(
                        vehicle.Packages.ToArray(), vehicle, averageDistance);
                    totalCost += vehicleCost;
                }
            }

            return totalCost;
        }

        /// <summary>
        /// Find shortest route between two cities.
        /// </summary>
        public double FindShortestRoute(string origin, string destination)
        {
            return routeGraph.GetShortestDistance(origin, destination);
        }

        /// <summary>
        /// Generate comprehensive system report.
        /// </summary>
        public string GenerateSystemReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════════════");
            sb.AppendLine("         EcoDrive-Manager System Report");
            sb.AppendLine("═══════════════════════════════════════════════════════════");
            sb.AppendLine();

            // Vehicle Summary
            sb.AppendLine("📊 FLEET OVERVIEW:");
            sb.AppendLine($"  Total Vehicles: {vehicles.Count}");
            var vehicleArray = vehicles.ToArray();
            double totalCapacity = vehicleArray.Sum(v => v.MaxCapacityKg);
            double totalLoad = vehicleArray.Sum(v => v.Packages.Sum(p => p.WeightKg));
            sb.AppendLine($"  Total Capacity: {totalCapacity:F2} kg");
            sb.AppendLine($"  Current Load: {totalLoad:F2} kg");
            sb.AppendLine($"  Utilization: {(totalLoad / totalCapacity * 100):F1}%");
            sb.AppendLine();

            // Package Summary
            sb.AppendLine("📦 INVENTORY STATUS:");
            sb.AppendLine($"  Total Packages: {packages.Count}");
            var packageArray = packages.ToArray();
            var pendingCount = packageArray.Count(p => p.Status == PackageStatus.Pending);
            var intransitCount = packageArray.Count(p => p.Status == PackageStatus.InTransit);
            var deliveredCount = packageArray.Count(p => p.Status == PackageStatus.Delivered);
            sb.AppendLine($"  Pending: {pendingCount} | In Transit: {intransitCount} | Delivered: {deliveredCount}");
            sb.AppendLine();

            // Route Summary
            sb.AppendLine("🗺️ ROUTE NETWORK:");
            var cities = routeGraph.GetAllCities();
            sb.AppendLine($"  Total Cities: {cities.Count}");
            sb.AppendLine($"  Total Routes: {routeGraph.GetRouteCount()}");
            sb.AppendLine($"  Cities: {string.Join(", ", cities)}");
            sb.AppendLine();

            // Cost Analysis
            sb.AppendLine("💰 COST ANALYSIS:");
            double totalCosts = CalculateTotalShippingCosts();
            sb.AppendLine($"  Total Shipping Cost: ${totalCosts:F2}");
            sb.AppendLine($"  Average Cost per Package: ${(totalCosts / (packages.Count > 0 ? packages.Count : 1)):F2}");
            sb.AppendLine();

            sb.AppendLine("═══════════════════════════════════════════════════════════");

            return sb.ToString();
        }
    }
}
