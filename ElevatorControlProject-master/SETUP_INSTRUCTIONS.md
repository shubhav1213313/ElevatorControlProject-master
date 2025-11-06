# Vertical Transport System - Setup Instructions

## Overview
This is a Windows Forms application that simulates a vertical transport system (elevator) with a two-floor building. The application has been modernized to use **SQLite** instead of Microsoft Access for logging system events.

## Changes Made
1. **Database Migration**: Converted from MS Access (`.accdb`) to SQLite (`.db`)
2. **Namespace Renamed**: `ElevatorControlProject` → `VerticalTransportSystem`
3. **Main Form Renamed**: `Form1` → `MainControlPanel`
4. **Assembly Renamed**: Output is now `VerticalTransportSystem.exe`
5. **Database File**: `TransportLog.db` (auto-created in bin folder)
6. **OOP Comments**: Added detailed comments explaining encapsulation, inheritance, polymorphism, and abstraction throughout the codebase

## Prerequisites
- Visual Studio 2019 or later (or VS 2017 with .NET Framework 4.7.2+)
- .NET Framework 4.7.2 or higher
- System.Data.SQLite NuGet package

## Installation Steps

### 1. Restore NuGet Packages
Open the solution in Visual Studio and restore packages:
```
Tools → NuGet Package Manager → Manage NuGet Packages for Solution
```
Or use Package Manager Console:
```powershell
Install-Package System.Data.SQLite.Core -Version 1.0.118.0
```

### 2. Build the Project
```
Build → Build Solution (Ctrl+Shift+B)
```

### 3. Run the Application
```
Debug → Start Debugging (F5)
```

## How It Works
- The application creates a SQLite database file (`TransportLog.db`) automatically on first run
- The database stores event logs (Date, Time, Action) for elevator operations
- Main controls:
  - **Floor buttons (G, 1)**: Call elevator to ground or first floor
  - **Door controls (< >, > <)**: Open/close elevator doors manually
  - **STOP button**: Emergency stop
  - **Display Log**: Shows historical event log from database
  - **Clear Log**: Clears the on-screen event list (not the database)

## Database Schema
```sql
CREATE TABLE SystemEvents (
    Date TEXT,
    Time TEXT,
    Action TEXT
);
```

## Troubleshooting

### SQLite DLL Missing
If you see errors about missing SQLite DLL:
1. Right-click project → Manage NuGet Packages
2. Search for `System.Data.SQLite.Core`
3. Install the package

### Database Not Found
The app creates the database automatically. If issues persist:
- Check the `bin/Debug` folder for `TransportLog.db`
- Ensure write permissions for the application folder

### Build Errors
- Clean solution: `Build → Clean Solution`
- Rebuild: `Build → Rebuild Solution`
- Check that all namespace references use `VerticalTransportSystem`

## File Structure
```
ElevatorControlProject/
├── MainControlPanel (Form1.cs) - Main UI form
├── Program.cs - Application entry point
├── TransportLog.db - SQLite database (auto-created)
├── LiftDBDataSet.Designer.cs - Legacy typed dataset
└── Properties/
    ├── AssemblyInfo.cs - Assembly metadata
    ├── Resources.Designer.cs - Embedded resources
    └── Settings.Designer.cs - Configuration settings
```

## License
This is a modified educational project for learning OOP concepts and Windows Forms development.

## Notes
- The original MS Access database is no longer used
- All database operations now use SQLite with ADO.NET
- The application is fully functional without external database dependencies
- OOP concepts are documented inline throughout the source code
