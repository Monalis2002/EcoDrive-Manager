namespace EcoDrive.Data
{
    /// <summary>
    /// Dynamic graph structure for representing delivery routes and city connections.
    /// Implements weighted directed graph using adjacency list.
    /// </summary>
    public class LogisticsGraph
    {
        private Dictionary<string, List<(string destination, double distance)>> adjacencyList;

        public LogisticsGraph()
        {
            adjacencyList = new Dictionary<string, List<(string, double)>>();
        }

        /// <summary>
        /// Add a city vertex to the graph.
        /// </summary>
        public void AddCity(string cityName)
        {
            if (!adjacencyList.ContainsKey(cityName))
                adjacencyList[cityName] = new List<(string, double)>();
        }

        /// <summary>
        /// Add a delivery route between two cities with distance.
        /// </summary>
        public void AddRoute(string fromCity, string toCity, double distanceKm)
        {
            AddCity(fromCity);
            AddCity(toCity);

            // Check for duplicate routes
            if (!adjacencyList[fromCity].Any(r => r.destination == toCity))
                adjacencyList[fromCity].Add((toCity, distanceKm));
        }

        /// <summary>
        /// Get all adjacent cities from a given city.
        /// </summary>
        public List<(string, double)>? GetAdjacentCities(string cityName)
        {
            return adjacencyList.ContainsKey(cityName) ? adjacencyList[cityName] : null;
        }

        /// <summary>
        /// Get shortest distance between two cities using BFS.
        /// </summary>
        public double GetShortestDistance(string startCity, string endCity)
        {
            if (!adjacencyList.ContainsKey(startCity) || !adjacencyList.ContainsKey(endCity))
                return -1;

            var distances = new Dictionary<string, double>();
            var queue = new Queue<string>();

            foreach (var city in adjacencyList.Keys)
                distances[city] = double.MaxValue;

            distances[startCity] = 0;
            queue.Enqueue(startCity);

            while (queue.Count > 0)
            {
                string current = queue.Dequeue();

                foreach (var (nextCity, dist) in adjacencyList[current])
                {
                    double newDistance = distances[current] + dist;
                    if (newDistance < distances[nextCity])
                    {
                        distances[nextCity] = newDistance;
                        queue.Enqueue(nextCity);
                    }
                }
            }

            return distances[endCity] == double.MaxValue ? -1 : distances[endCity];
        }

        /// <summary>
        /// Get all cities in the graph.
        /// </summary>
        public List<string> GetAllCities()
        {
            return adjacencyList.Keys.ToList();
        }

        /// <summary>
        /// Get total number of routes in the graph.
        /// </summary>
        public int GetRouteCount()
        {
            return adjacencyList.Values.Sum(routes => routes.Count);
        }

        public override string ToString()
        {
            return $"LogisticsGraph - Cities: {adjacencyList.Count}, Routes: {GetRouteCount()}";
        }
    }
}
