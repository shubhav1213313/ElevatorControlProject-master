# SQLite Setup Guide for Visual Studio

## ✅ Step-by-Step Installation Instructions

### Method 1: Using NuGet Package Manager Console (RECOMMENDED - Fastest)

1. **Open the Solution in Visual Studio**
   - Double-click `ElevatorControlProject.sln`
   - Wait for the solution to fully load

2. **Open Package Manager Console**
   - Go to menu: `Tools` → `NuGet Package Manager` → `Package Manager Console`
   - A console window will open at the bottom of Visual Studio

3. **Run this command** (copy and paste):
   ```powershell
   Install-Package System.Data.SQLite.Core -Version 1.0.118.0
   ```

4. **Wait for installation** (15-30 seconds)
   - You'll see "Successfully installed..." message

5. **Build the Solution**
   - Press `Ctrl+Shift+B` or go to `Build` → `Build Solution`
   - All errors should disappear!

6. **Run the Application**
   - Press `F5` or click the green "Start" button
   - The app will create `TransportLog.db` automatically

---

### Method 2: Using NuGet Package Manager UI (Visual/Easy)

1. **Open Solution in Visual Studio**
   - Double-click `ElevatorControlProject.sln`

2. **Right-click on the Project**
   - In Solution Explorer (right side), find "ElevatorControlProject" project
   - Right-click on it
   - Select `Manage NuGet Packages...`

3. **Search for SQLite**
   - Click the `Browse` tab at the top
   - In the search box, type: `System.Data.SQLite.Core`
   - Press Enter

4. **Install the Package**
   - Click on `System.Data.SQLite.Core` in the results
   - On the right panel, select version `1.0.118.0` (or latest stable)
   - Click the blue `Install` button
   - Click `OK` on any dialog that appears
   - Click `I Accept` on the license agreement

5. **Wait for Installation**
   - Watch the output window for "Successfully installed" message

6. **Build and Run**
   - Press `Ctrl+Shift+B` to build
   - Press `F5` to run

---

### Method 3: Manual Installation (If NuGet is not working)

1. **Download SQLite Binary**
   - Go to: https://system.data.sqlite.org/index.html/doc/trunk/www/downloads.wiki
   - Download: `sqlite-netFx46-binary-x64-2015-1.0.118.0.zip`
   - Or search for "System.Data.SQLite download"

2. **Extract the ZIP**
   - Extract to a temporary folder
   - Find `System.Data.SQLite.dll` inside

3. **Create packages folder structure**
   ```
   ElevatorControlProject-master/
   └── packages/
       └── System.Data.SQLite.Core.1.0.118.0/
           └── lib/
               └── net46/
                   └── System.Data.SQLite.dll  (put DLL here)
   ```

4. **Add Reference in Visual Studio**
   - Right-click `References` in Solution Explorer
   - Click `Add Reference...`
   - Click `Browse...` button at bottom
   - Navigate to where you placed the DLL
   - Select `System.Data.SQLite.dll`
   - Click `OK`

5. **Build and Run**
   - Press `Ctrl+Shift+B` to build
   - Press `F5` to run

---

## Troubleshooting

### ❌ "The type or namespace name 'SQLite' does not exist"
**Solution:** The package isn't installed yet. Use Method 1 or 2 above.

### ❌ "Could not load file or assembly 'System.Data.SQLite'"
**Solution:** 
1. Clean the solution: `Build` → `Clean Solution`
2. Rebuild: `Build` → `Rebuild Solution`
3. Make sure the DLL is in the packages folder

### ❌ "Package restore failed"
**Solution:**
1. Go to `Tools` → `Options` → `NuGet Package Manager`
2. Check "Allow NuGet to download missing packages"
3. Right-click solution → `Restore NuGet Packages`

### ❌ NuGet Package Manager Console not visible
**Solution:**
- Go to `View` → `Other Windows` → `Package Manager Console`

---

## Verify Installation

After installation, you should see:

1. **In Solution Explorer:**
   - Expand `References`
   - You should see `System.Data.SQLite` listed

2. **In Code:**
   - Open `Form1.cs`
   - The line `using System.Data.SQLite;` should have NO red squiggles

3. **Build Output:**
   - When you build, no errors about missing SQLite

4. **When Running:**
   - A file named `TransportLog.db` will be created in `bin\Debug\`
   - The application will log all elevator events to this database

---

## What SQLite Does in This Project

- **Database File:** `TransportLog.db` (created automatically)
- **Table:** `SystemEvents`
- **Columns:** 
  - `Date` (TEXT) - Date of event
  - `Time` (TEXT) - Time of event  
  - `Action` (TEXT) - Description (e.g., "Lift moving Up")

- **Operations:**
  - INSERT: Every elevator action (door open/close, movement, etc.)
  - SELECT: When you click "Display Log" button
  - Auto-creates DB and table on first run

---

## Quick Check Command

After installation, run this in Package Manager Console:
```powershell
Get-Package | Where-Object {$_.Id -like "*SQLite*"}
```

You should see:
```
Id                         Version
--                         -------
System.Data.SQLite.Core    1.0.118.0
```

---

## Need Help?

If you're still getting errors after following these steps:

1. Close Visual Studio completely
2. Delete `bin` and `obj` folders from the project directory
3. Reopen Visual Studio
4. Follow Method 1 again
5. Build solution (Ctrl+Shift+B)

The application should now work perfectly! 🚀
