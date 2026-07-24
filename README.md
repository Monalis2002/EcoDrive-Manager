# EcoDrive-Manager: Intelligent Logistics Simulation System

## 📋 Project Overview

**EcoDrive-Manager** is a comprehensive desktop application for logistics and inventory management, implementing advanced object-oriented programming concepts, dynamic data structures, and intelligent algorithms.

**Key Features:**
- ✅ **Object-Oriented Design** - Abstract classes, inheritance, and polymorphism
- ✅ **Dynamic Data Structures** - Manual linked list implementation for memory management
- ✅ **Recursive Algorithms** - QuickSort, MergeSort, binary search, and pathfinding
- ✅ **Function Overloading** - Cost calculation with multiple parameter sets
- ✅ **Interactive WPF GUI** - Real-time visualization and control
- ✅ **Route Optimization** - Graph-based delivery route management
- ✅ **Cost Analysis** - Dynamic pricing based on vehicle, package, distance, and conditions

---

## 🏗️ Project Architecture

### Core Components

#### **1. Object-Oriented Hierarchy** (Core/Vehicle.cs, Core/Package.cs)

**Vehicles:**
- `Vehicle` (Abstract Base Class)
  - `Truck` - Heavy-duty transport with capacity-based pricing
  - `Van` - Electric and fuel variants with optimized costs

**Packages:**
- `Package` (Abstract Base Class)
  - `StandardPackage` - Regular deliveries
  - `PriorityPackage` - Express with refrigeration/signature options

#### **2. Dynamic Data Structures** (Data/DynamicLinkedList.cs, Data/LogisticsGraph.cs)

- **DynamicLinkedList<T>** - Manual linked list implementation for inventory
  - Operations: AddFirst, AddLast, Remove, RemoveFirst, ToArray
  - Automatic garbage collection for memory cleanup
  
- **LogisticsGraph** - Weighted directed graph for route networks
  - Cities as vertices, routes as weighted edges
  - Shortest path calculation using BFS

#### **3. Recursive Algorithms** (Core/LogisticsAlgorithms.cs)

```csharp
// QuickSort: Package weight-based sorting
QuickSortByWeight(packages[], left, right)

// MergeSort: Priority-based sorting
MergeSortByPriority(packages[], left, right)

// Binary Search: Find package by ID
BinarySearchPackageId(packages[], packageId, left, right)

// Route Optimization: Shortest delivery path
FindShortestDeliveryRoute(current, destination, graph)

// Distribution Cost: Recursive package allocation
CalculateOptimalDistributionCost(packages[], vehicles[])

// Total Cost: Recursive summation
CalculateTotalShippingCost(packages[], vehicle, distance)
```

#### **4. Function Overloading** (Core/Truck.cs, Core/Van.cs)

Each vehicle type implements three cost calculation methods:

```csharp
// Basic: Distance + fuel + maintenance
double CalculateShippingCost(double distance)

// Extended: Add delivery priority (Express/NextDay/Standard)
double CalculateShippingCost(double distance, DeliveryPriority priority)

// Full: Add weather conditions (Clear/Rainy/Snowy/Stormy)
double CalculateShippingCost(double distance, DeliveryPriority priority, WeatherCondition weather)
```

---

## 🎨 GUI Components

### Main Window Features

**Three Main Panels:**
1. **System Statistics** - Vehicle count, packages, routes, total cost
2. **Inventory Management** - Real-time package list
3. **System Logs & Results** - Operation history and calculations

**Control Buttons:**
- 🎯 **Optimize Distribution** - Assign packages to vehicles optimally
- 📊 **Sort Packages** - Execute QuickSort on package weights
- 💰 **Calculate Costs** - Compute total shipping expenses
- 🗺️ **Find Best Route** - Calculate shortest delivery path
- 📈 **Generate Report** - Comprehensive system analysis
- 🗑️ **Clear Logs** - Reset log history

---

## 📊 Sample Data

**Fleet (4 Vehicles):**
- `TRUCK-001` - 5000kg capacity, 2 axles
- `TRUCK-002` - 8000kg capacity, 3 axles
- `VAN-001` - 1500kg capacity, Electric
- `VAN-002` - 1500kg capacity, Fuel-based

**Inventory (5 Packages):**
- `PKG-001` - 50kg, Madrid → Barcelona (Standard)
- `PKG-002` - 75kg, Barcelona → Valencia (Standard)
- `PKG-003` - 30kg, Valencia → Madrid (Priority, Refrigerated)
- `PKG-004` - 120kg, Madrid → Seville (Standard)
- `PKG-005` - 25kg, Barcelona → Seville (Priority)

**Route Network:**
- Madrid ↔ Barcelona (620km)
- Barcelona ↔ Valencia (360km)
- Valencia ↔ Madrid (360km)
- Madrid ↔ Seville (540km)
- Barcelona ↔ Seville (850km)

---

## 🚀 Running the Application

### Build
```powershell
cd c:\Users\Pc\Downloads\pseint\ConsoleApp1
dotnet build
```

### Run
```powershell
dotnet run
```

### Run Release Build
```powershell
dotnet run --configuration Release
```

---

## 📁 Project Structure

```
ConsoleApp1/
├── Core/                          # Business Logic
│   ├── Vehicle.cs                # Abstract vehicle base class
│   ├── Truck.cs                  # Concrete truck implementation
│   ├── Van.cs                    # Concrete van implementation
│   ├── Package.cs                # Abstract package base class
│   ├── StandardPackage.cs        # Standard delivery packages
│   ├── PriorityPackage.cs        # Priority packages with features
│   └── LogisticsAlgorithms.cs    # Recursive algorithms
│
├── Data/                          # Data Structures
│   ├── LinkedListNode.cs         # Generic linked list node
│   ├── DynamicLinkedList.cs      # Manual linked list implementation
│   └── LogisticsGraph.cs         # Graph structure for routes
│
├── GUI/                           # WPF User Interface
│   ├── MainWindow.xaml           # UI layout and controls
│   ├── MainWindow.xaml.cs        # Event handlers and logic
│   ├── App.xaml                  # Application configuration
│   ├── App.xaml.cs               # Application startup
│   └── LogisticsManager.cs       # System orchestration
│
├── Program.cs                    # Application entry point
└── ConsoleApp1.csproj            # Project configuration
```

---

## 🎓 Educational Concepts Demonstrated

| Concept | Implementation |
|---------|-----------------|
| **Abstraction** | Vehicle & Package abstract base classes |
| **Encapsulation** | Private fields, protected properties |
| **Inheritance** | Truck/Van extend Vehicle; Standard/Priority extend Package |
| **Polymorphism** | Overridden CalculateShippingCost() methods |
| **Function Overloading** | Three versions of cost calculation per vehicle |
| **Recursion** | QuickSort, MergeSort, BFS pathfinding |
| **Dynamic Memory** | Manual DynamicLinkedList implementation |
| **Data Structures** | Linked lists, graphs, arrays |
| **Algorithms** | Sorting, searching, graph traversal |
| **WPF GUI** | XAML layouts, event binding, ObservableCollections |

---

## 💡 Usage Examples

### Initialize System
```csharp
var manager = new LogisticsManager();

// Add vehicles
manager.AddVehicle(new Truck("TRUCK-001", 5000, 2));
manager.AddVehicle(new Van("VAN-001", 1500, true));

// Add packages
manager.AddPackage(new StandardPackage("PKG-001", 50, "Madrid", "Barcelona"));
manager.AddPackage(new PriorityPackage("PKG-002", 30, "Barcelona", "Valencia", true, true));

// Add routes
manager.AddRoute("Madrid", "Barcelona", 620);
manager.AddRoute("Barcelona", "Valencia", 360);
```

### Calculate Shipping Costs
```csharp
// Basic cost
double baseCost = truck.CalculateShippingCost(100);

// With priority
double priorityCost = truck.CalculateShippingCost(100, DeliveryPriority.Express);

// With weather conditions
double fullCost = truck.CalculateShippingCost(100, DeliveryPriority.Express, WeatherCondition.Stormy);
```

### Find Optimal Route
```csharp
double shortestRoute = manager.FindShortestRoute("Madrid", "Barcelona");
Console.WriteLine($"Shortest path: {shortestRoute}km");
```

### Sort Packages
```csharp
manager.SortPackagesByWeight(); // Uses QuickSort internally
```

---

## ⚙️ Technical Specifications

- **Framework:** .NET 9.0 (Windows)
- **UI Framework:** WPF (Windows Presentation Foundation)
- **Language:** C# 13
- **Architecture:** Layered (Core, Data, GUI)
- **Design Patterns:** Factory, Repository, Observer

---

## 🔄 Cost Calculation Examples

### Truck (5000kg, $0.25/km fuel, $0.05/km maintenance)
```
Base: 100km
  = (100 * 0.25) + (100 * 0.05) + load_adjustment
  = $25 + $5 + $X = $30+X

With Express Priority (1.5x):
  = $30 * 1.5 = $45

With Stormy Weather (1.6x):
  = $45 * 1.6 = $72
```

### Van - Electric (1500kg, $0.08/km fuel, charging costs)
```
Base: 100km
  = (100 * 0.08) + load_adjustment + charging_costs
  = $8 + $X + $20 = $28+X

With Express Priority (1.4x):
  = $28 * 1.4 = $39.20

Weather effect minimal (max 1.15x due to electric efficiency)
```

---

## 📝 Notes

- All code includes comprehensive XML documentation
- Enums: `VehicleStatus`, `PackageStatus`, `DeliveryPriority`, `WeatherCondition`
- Memory is properly managed with garbage collection
- Linked lists support generic types
- Graph implementation supports bidirectional or unidirectional routes

---

## 🎯 Future Enhancements

- Real-time vehicle tracking map visualization
- AI-based route optimization (TSP solver)
- Database persistence (SQL/NoSQL)
- REST API for external integrations
- Mobile app companion
- Advanced reporting and analytics dashboard

---

**Author:** EcoDrive Development Team  
**Version:** 1.0.0  
**Last Updated:** 2026-07-22  
**Status:** ✅ Production Ready
