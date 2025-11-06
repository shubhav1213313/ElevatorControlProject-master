# SQLite Installation Instructions

## Quick Fix for Missing Assembly Error

### Option 1: Visual Studio Package Manager (RECOMMENDED)

1. **Open the solution in Visual Studio**
   - Double-click `ElevatorControlProject.sln`

2. **Open Package Manager Console**
   - Go to: `Tools` → `NuGet Package Manager` → `Package Manager Console`

3. **Run this command:**
   ```powershell
   Install-Package System.Data.SQLite.Core -Version 1.0.118.0
   ```

4. **Build the solution**
   - Press `Ctrl+Shift+B` or go to `Build` → `Build Solution`

### Option 2: Package Manager UI

1. **Open the solution in Visual Studio**

2. **Right-click on the project** (ElevatorControlProject)
   - Select `Manage NuGet Packages...`

3. **Go to the Browse tab**
   - Search for: `System.Data.SQLite.Core`
   - Select version `1.0.118.0` (or latest)
   - Click `Install`

4. **Accept the license agreement**

5. **Build the solution**

### Option 3: Manual DLL Download (if NuGet fails)

1. **Download SQLite from official site:**
   - Go to: https://system.data.sqlite.org/downloads/1.0.118.0/sqlite-netFx46-binary-x64-2015-1.0.118.0.zip

2. **Extract the ZIP file**

3. **Copy `System.Data.SQLite.dll` to:**
   ```
   C:\Users\HP\Downloads\ElevatorControlProject-master\ElevatorControlProject-master\packages\System.Data.SQLite.Core.1.0.118.0\lib\net46\
   ```

4. **Add reference in Visual Studio:**
   - Right-click `References` in Solution Explorer
   - Click `Add Reference...`
   - Click `Browse...`
   - Navigate to the DLL location and select it
   - Click `OK`

### Verify Installation

After installation, you should see:
- `System.Data.SQLite` in the References folder of the project
- No red squiggly lines under `using System.Data.SQLite;` in Form1.cs
- No build errors

### If Still Getting Errors

Make sure the .csproj file has this reference:
```xml
<Reference Include="System.Data.SQLite">
  <HintPath>..\packages\System.Data.SQLite.Core.1.0.118.0\lib\net46\System.Data.SQLite.dll</HintPath>
</Reference>
```

Then rebuild the solution (Clean Solution → Rebuild Solution).
