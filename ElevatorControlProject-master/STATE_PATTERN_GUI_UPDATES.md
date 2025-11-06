# STATE DESIGN PATTERN IMPLEMENTATION

## Overview
The elevator system uses State Design Pattern to manage different operational states.

## States Implemented

### 1. **Idle State**
- Elevator stopped at a floor
- Doors open
- Waiting for user input
- Variables: `arrived_ground = true` or `arrived_first = true`

### 2. **Moving Up State**
- Elevator in motion going upward
- Doors closed
- Timer active: `timer_going_up.Enabled = true`
- Variable: `go_up = true`

### 3. **Moving Down State**
- Elevator in motion going downward
- Doors closed
- Timer active: `timer_going_down.Enabled = true`
- Variable: `go_down = true`

### 4. **Emergency Stop State**
- All movement halted
- Doors opening for safety
- Alarm displayed
- Button color: RED
- Timers disabled

### 5. **Door Opening State**
- Transition state
- Door animation running
- Timer: `timer_doors_open_gr` or `timer_doors_open_first`

### 6. **Door Closing State**
- Transition state before movement
- Door animation running
- Timer: `timer_doors_close_gr` or `timer_doors_close_first`

## State Transitions

```
Idle (Ground) → Door Closing → Moving Up → Door Opening → Idle (First)
Idle (First) → Door Closing → Moving Down → Door Opening → Idle (Ground)
Any State → Emergency Stop → Door Opening → Idle
```

## Code Example
```csharp
// State flags
bool go_up = false;
bool go_down = false;
bool arrived_ground = false;
bool arrived_first = false;

// State transition methods
private void going_up()  // Transition to Moving Up state
private void going_down()  // Transition to Moving Down state
private void doors_open_ground()  // Door Opening state
private void doors_close_ground()  // Door Closing state
```

## Benefits
- **Clear state management** - Easy to track elevator position
- **Prevents invalid operations** - Can't move while doors open
- **Safety enforcement** - Emergency stop overrides all states
- **Maintainable code** - States are encapsulated in methods

---

# GUI UPDATES

## Real-time Visual Feedback

### 1. **Button State Updates**
```csharp
// Button color changes based on state
firstfloorbutton.BackColor = Color.Blue;   // Active
stopbutton.BackColor = Color.Red;          // Emergency
button.BackColor = Color.White;            // Normal
```

### 2. **Display Panel Updates**
```csharp
// Current floor indicator
panel_display.Image = Resources.letterG;   // Ground floor
panel_display.Image = Resources.number1;   // First floor
panel_display.Image = Resources.arrowUP;   // Moving up
panel_display.Image = Resources.arrowDOWN; // Moving down
panel_display.Image = Resources.alarm;     // Emergency
```

### 3. **Elevator Position Animation**
```csharp
// Smooth movement via timer (15ms interval)
Elevator_image.Top -= 1;  // Move up
Elevator_image.Top += 1;  // Move down
```

### 4. **Door Animation**
```csharp
// Left door moves left, right door moves right
groundleftdoor.Left -= 1;   // Open
groundrightdoor.Left += 1;  // Open
groundleftdoor.Left += 1;   // Close
groundrightdoor.Left -= 1;  // Close
```

### 5. **Event Log Updates**
```csharp
// Real-time log display
event_box.Items.Add(date + "\t\t" + time + "\t\t" + action);

// Background thread updates
event_box.Invoke((MethodInvoker)(() => event_box.Items.Clear()));
```

### 6. **Multi-Display Synchronization**
```csharp
// All three displays update simultaneously
panel_display.Image = Resources.number1;
ground_display.Image = Resources.number1;
first_display.Image = Resources.number1;
```

## Update Mechanisms

### Timer-Based Updates
- **timer_going_up** (15ms) - Smooth upward animation
- **timer_going_down** (15ms) - Smooth downward animation
- **timer_doors_open** (15ms) - Door opening animation
- **timer_doors_close** (15ms) - Door closing animation

### Event-Driven Updates
- Button clicks trigger immediate visual feedback
- State changes update multiple UI elements
- BackgroundWorker for non-blocking database operations

### Key Features
✅ **Responsive** - Updates happen in real-time (15ms)
✅ **Synchronized** - Multiple displays update together
✅ **Non-blocking** - Database operations don't freeze UI
✅ **Visual Feedback** - Color changes, icons, animations
✅ **Status Indicators** - Always shows current state
