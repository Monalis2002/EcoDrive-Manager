# Quick Start Guide - EcoDrive-Manager

## 🚀 Installation & Running

### Prerequisites
- .NET 9.0 SDK or later
- Windows OS (WPF requirement)
- Visual Studio Code or Visual Studio

### Step 1: Build the Project
```powershell
cd c:\Users\Pc\Downloads\pseint\ConsoleApp1
dotnet build
```

### Step 2: Run the Application
```powershell
dotnet run
```

The WPF application window will appear with:
- ✅ Fleet statistics (4 vehicles loaded)
- ✅ Inventory display (5 packages loaded)
- ✅ System logs and real-time updates
- ✅ Interactive control buttons

---

## 🎮 Using the Application

### Button Functions

1. **Optimize Distribution**
   - Assigns all pending packages to available vehicles
   - Updates status and logs the action
   - Shows results in the system logs

2. **Sort Packages**
   - Executes QuickSort algorithm on package weights
   - Reorganizes inventory for efficient loading
   - Demonstrates recursive sorting

3. **Calculate Costs**
   - Computes total shipping costs for all vehicles
   - Displays cost breakdown
   - Updates the "Total Shipping Cost" label

4. **Find Best Route**
   - Calculates shortest path from Madrid to Barcelona
   - Uses graph-based pathfinding (BFS)
   - Shows distance in system logs

5. **Generate Report**
   - Creates comprehensive system analysis
   - Shows fleet utilization, costs, routes
   - Displays all statistics in results panel

6. **Clear Logs**
   - Resets the system log history
   - Removes all previous operation records

---

## 📊 Understanding the Display

### System Statistics Panel
- **Total Vehicles:** Count of all active vehicles
- **Total Packages:** Count of all packages in inventory
- **Total Routes:** Number of delivery routes available
- **Total Shipping Cost:** Real-time cost calculation
- **Fleet Vehicles:** List of all vehicles with current status

### Inventory Management Panel
Shows all packages with:
- Package ID
- Weight in kg
- Route (Origin → Destination)
- Current status (Pending/In Transit/Delivered)

### System Logs & Results
- **Top Section:** Real-time operation logs with timestamps
- **Bottom Section:** Detailed results from calculations

---

## 🔧 Example Workflow

1. Launch the application
2. View initial system state (4 vehicles, 5 packages loaded)
3. Click "Optimize Distribution" → See packages assigned to vehicles
4. Click "Sort Packages" → Packages reordered by weight
5. Click "Calculate Costs" → See total shipping cost displayed
6. Click "Find Best Route" → View optimal route calculation
7. Click "Generate Report" → Get comprehensive analysis

---

## 💾 Output Files

After running the application:
- **bin/Debug/net9.0-windows/** - Debug executable
- **bin/Release/net9.0-windows/** - Release executable
- **obj/** - Build artifacts

---

## 🐛 Troubleshooting

### Issue: Application won't start
**Solution:** Ensure .NET 9.0 is installed: `dotnet --version`

### Issue: Build errors
**Solution:** Clean and rebuild:
```powershell
dotnet clean
dotnet build
```

### Issue: WPF window appears blank
**Solution:** Wait 2-3 seconds for UI to fully render

### Issue: Buttons not responding
**Solution:** Restart the application, as WPF event handlers may need refresh

---

## 📚 Key Classes Reference

| Class | Purpose |
|-------|---------|
| `Vehicle` | Abstract base for trucks and vans |
| `Truck` / `Van` | Concrete vehicle implementations |
| `Package` | Abstract base for package types |
| `StandardPackage` / `PriorityPackage` | Concrete package types |
| `DynamicLinkedList<T>` | Manual memory-managed list |
| `LogisticsGraph` | Route network and pathfinding |
| `LogisticsAlgorithms` | Recursive sorting and optimization |
| `LogisticsManager` | System orchestration |
| `MainWindow` | WPF GUI interface |

---

## 📖 Learning Path

1. **Start:** Examine Core/Vehicle.cs - OOP concepts
2. **Continue:** Study Data/DynamicLinkedList.cs - Memory management
3. **Advance:** Review Core/LogisticsAlgorithms.cs - Recursive algorithms
4. **Integrate:** Look at GUI/LogisticsManager.cs - System coordination

---

## 🎓 Key Concepts Demonstrated

✅ **Object-Oriented Programming:** Vehicle/Package inheritance hierarchy  
✅ **Polymorphism:** Overridden cost calculation methods  
✅ **Function Overloading:** Multiple cost calculation signatures  
✅ **Recursion:** QuickSort, MergeSort, binary search algorithms  
✅ **Dynamic Memory:** Manual linked list implementation  
✅ **Data Structures:** Linked lists and weighted graphs  
✅ **Algorithms:** Sorting, searching, pathfinding  
✅ **GUI Programming:** WPF with real-time updates  

---

**Ready to run!** Execute `dotnet run` and see the EcoDrive-Manager in action! 🚀
