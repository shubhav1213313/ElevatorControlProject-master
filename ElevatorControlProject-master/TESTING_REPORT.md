# SOFTWARE TESTING REPORT
## Vertical Transport System - Elevator Control Project

---

## PROJECT OVERVIEW

**Project Name:** Vertical Transport System (Elevator Simulation)  
**Technology Stack:** C#, .NET Framework 4.7.2, Windows Forms, SQLite Database  
**Test Date:** November 6, 2025  
**Tested By:** [Your Name]  
**Application Type:** Desktop GUI Application  

---

## TABLE OF CONTENTS

1. White Box Testing
   - Test Case WB-01: Timer Movement Logic
   - Test Case WB-02: Conditional Door Control Logic
   - Test Case WB-03: Database Transaction Logic

2. Black Box Testing
   - Test Case BB-01: Floor Navigation Functionality
   - Test Case BB-02: Emergency Stop Function
   - Test Case BB-03: Event Log Management

3. Test Results Summary
4. Defects/Issues Found
5. Recommendations

---

# 1. WHITE BOX TESTING

## Test Case WB-01: Timer Movement Logic (Going Up)

### **Objective:**
Verify the elevator movement logic in the `timer_going_up_Tick()` method correctly moves the elevator image and stops at the target floor.

### **Code Under Test:**
```csharp
private void timer_going_up_Tick(object sender, EventArgs e)
{
    if (Elevator_image.Top >= y_up)
    {
        Elevator_image.Top -= 1;  // Move up by decreasing Y coordinate
    }
    else
    {
        timer_going_up.Enabled = false;  // Stop timer when reached
        firstfloorbutton.BackColor = Color.White;
        liftfirstfloorbutton.BackColor = Color.White;
        stopbutton.BackColor = Color.White;
        doors_open_first();  // Open doors at destination
        arrived_first = true;
        // Update displays...
    }
}
```

### **Test Data:**
| Variable | Initial Value | Target Value | Expected Behavior |
|----------|--------------|--------------|-------------------|
| `Elevator_image.Top` | 380 (ground) | 50 (first floor) | Decreases by 1 each tick |
| `y_up` | 50 | 50 | Threshold for stopping |
| `timer_going_up.Interval` | 15 ms | 15 ms | Controls animation speed |

### **Path Coverage:**
- **Path 1:** `Elevator_image.Top >= y_up` → TRUE → Continue moving
- **Path 2:** `Elevator_image.Top >= y_up` → FALSE → Stop and open doors

### **Expected Results:**
✅ Elevator moves smoothly from position 380 to 50  
✅ Timer stops when position reaches 50  
✅ `arrived_first` flag set to `true`  
✅ Doors open automatically  
✅ Display shows floor "1" icon  

### **Actual Results:**
[INSERT SCREENSHOT: Elevator at mid-position during upward movement]

**Status:** ☐ Pass  ☐ Fail  ☐ Partial

**Notes:**
_[Add observations about animation smoothness, timing accuracy, etc.]_

---

## Test Case WB-02: Conditional Door Control Logic

### **Objective:**
Verify the conditional branching logic in door control methods correctly identifies the current floor and executes the appropriate door operation.

### **Code Under Test:**
```csharp
private void open_doors_button_Click(object sender, EventArgs e)
{
    if (arrived_ground == true)
    {
        doors_open_ground();
    }
    else if (arrived_first == true)
    {
        doors_open_first();
    }
}

private void close_doors_button_Click(object sender, EventArgs e)
{
    if (arrived_ground == true)
    {
        doors_close_ground();
    }
    else if (arrived_first == true)
    {
        doors_close_first();
    }
}
```

### **Test Scenarios:**

#### **Scenario 1: At Ground Floor**
| Variable | Value | Expected Method Called |
|----------|-------|----------------------|
| `arrived_ground` | true | `doors_open_ground()` |
| `arrived_first` | false | N/A |

#### **Scenario 2: At First Floor**
| Variable | Value | Expected Method Called |
|----------|-------|----------------------|
| `arrived_ground` | false | N/A |
| `arrived_first` | true | `doors_open_first()` |

#### **Scenario 3: Between Floors (Edge Case)**
| Variable | Value | Expected Behavior |
|----------|-------|-------------------|
| `arrived_ground` | false | No action |
| `arrived_first` | false | No action |

### **Decision Table:**

| Test # | arrived_ground | arrived_first | Open Button Pressed | Expected Action |
|--------|----------------|---------------|---------------------|-----------------|
| 1 | TRUE | FALSE | YES | doors_open_ground() |
| 2 | FALSE | TRUE | YES | doors_open_first() |
| 3 | FALSE | FALSE | YES | No operation |
| 4 | TRUE | TRUE | YES | doors_open_ground() (first condition) |

### **Expected Results:**
✅ Correct doors open/close based on elevator position  
✅ No errors when elevator is between floors  
✅ Both conditions never true simultaneously  

### **Actual Results:**
[INSERT SCREENSHOT: Door open at ground floor]
[INSERT SCREENSHOT: Door open at first floor]

**Status:** ☐ Pass  ☐ Fail  ☐ Partial

**Notes:**
_[Document any unexpected behavior or edge cases discovered]_

---

## Test Case WB-03: Database Transaction Logic

### **Objective:**
Verify the SQLite database insertion logic in `insertdata()` method correctly creates the database, table schema, and inserts event records.

### **Code Under Test:**
```csharp
private void insertdata(string action)
{
    string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TransportLog.db");
    string connStr = $"Data Source={dbPath};Version=3;";
    string date = DateTime.Now.ToShortDateString();
    string time = DateTime.Now.ToLongTimeString();

    try
    {
        using (var conn = new SQLiteConnection(connStr))
        {
            conn.Open();
            // Ensure table exists
            using (var cmdCreate = new SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS SystemEvents (Date TEXT, Time TEXT, Action TEXT);", 
                conn))
            {
                cmdCreate.ExecuteNonQuery();
            }

            string dbcommand = "INSERT INTO SystemEvents (Date, Time, Action) VALUES (@date, @time, @action);";
            using (var comm_insert = new SQLiteCommand(dbcommand, conn))
            {
                comm_insert.Parameters.AddWithValue("@date", date);
                comm_insert.Parameters.AddWithValue("@time", time);
                comm_insert.Parameters.AddWithValue("@action", action);
                comm_insert.ExecuteNonQuery();
            }
            conn.Close();
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Failed to insert log: " + ex.Message);
    }
}
```

### **Test Data:**
| Test # | Action Parameter | Expected Date Format | Expected Time Format |
|--------|------------------|---------------------|---------------------|
| 1 | "Lift moving Up" | MM/DD/YYYY | HH:MM:SS AM/PM |
| 2 | "Opening doors - ground floor" | MM/DD/YYYY | HH:MM:SS AM/PM |
| 3 | "Lift stopped by emergency!" | MM/DD/YYYY | HH:MM:SS AM/PM |

### **Database Schema Verification:**
```sql
CREATE TABLE IF NOT EXISTS SystemEvents (
    Date TEXT,
    Time TEXT,
    Action TEXT
);
```

### **Test Steps:**
1. Delete `TransportLog.db` if exists (test fresh creation)
2. Run application and perform action (e.g., click floor button)
3. Check if database file created in `bin\Debug\` folder
4. Open database with SQLite viewer
5. Verify table schema matches specification
6. Verify record inserted with correct data
7. Perform multiple actions and verify all logged

### **Expected Results:**
✅ Database file created automatically on first action  
✅ Table schema matches specification  
✅ Records inserted with current timestamp  
✅ No SQL injection vulnerabilities (parameterized queries)  
✅ Exception handling prevents crashes  
✅ Connection properly closed after operation  

### **Actual Results:**
[INSERT SCREENSHOT: Database file in Windows Explorer]
[INSERT SCREENSHOT: SQLite database viewer showing table structure]
[INSERT SCREENSHOT: Records in SystemEvents table]

**Status:** ☐ Pass  ☐ Fail  ☐ Partial

**Database File Location:** `bin\Debug\TransportLog.db`

**Notes:**
_[Add notes about database performance, file size, record count after testing]_

---

# 2. BLACK BOX TESTING

## Test Case BB-01: Floor Navigation Functionality

### **Objective:**
Verify that clicking floor selection buttons correctly moves the elevator to the requested floor with proper visual feedback and event logging.

### **Test Scenario:**
User requests elevator to move from ground floor to first floor using the control panel.

### **Preconditions:**
- Application launched successfully
- Elevator positioned at ground floor
- Doors in closed state
- No previous actions in progress

### **Test Steps:**

| Step | Action | Expected Result |
|------|--------|----------------|
| 1 | Launch application | Elevator visible at ground floor, doors closed |
| 2 | Observe initial state | Ground floor display shows "G", doors closed |
| 3 | Click "1" button on control panel | Button turns BLUE, both control panel and inside elevator buttons highlight |
| 4 | Observe door behavior | Ground floor doors close smoothly |
| 5 | Observe elevator movement | Elevator image moves upward continuously |
| 6 | Observe display during movement | Display shows UP arrow (↑) on all panels |
| 7 | Wait for arrival at first floor | Elevator stops at first floor position |
| 8 | Observe door behavior | First floor doors open automatically |
| 9 | Check display | Display shows "1" on all panels |
| 10 | Check button state | Button returns to WHITE color |
| 11 | Click "Display Log" | Log shows: "Closing doors - ground floor", "Lift moving Up", "Opening doors - first floor" |

### **Expected Results:**

**Visual Indicators:**
✅ Button highlight (BLUE) during operation  
✅ Smooth animation (no flickering)  
✅ Door animation synchronized  
✅ Display icons update correctly (G → ↑ → 1)  

**Functional Behavior:**
✅ Doors close before movement  
✅ Elevator reaches correct position  
✅ Doors open after arrival  
✅ Cannot trigger movement while in motion  

**Event Logging:**
✅ All actions logged to database  
✅ Timestamps accurate  
✅ Actions in correct sequence  

### **Actual Results:**
[INSERT SCREENSHOT 1: Initial state - Elevator at ground floor]
[INSERT SCREENSHOT 2: Button pressed - Blue highlight visible]
[INSERT SCREENSHOT 3: Elevator mid-movement - Arrow display showing]
[INSERT SCREENSHOT 4: Arrival - Elevator at first floor, doors open]
[INSERT SCREENSHOT 5: Event log showing sequence]

**Status:** ☐ Pass  ☐ Fail  ☐ Partial

**Performance Metrics:**
- Time to complete journey: _____ seconds
- Animation smoothness: ☐ Smooth ☐ Jerky ☐ Acceptable
- Response time after button click: _____ ms

**Notes:**
_[Document any issues: timing problems, visual glitches, incorrect behavior]_

---

## Test Case BB-02: Emergency Stop Function

### **Objective:**
Verify the emergency STOP button immediately halts elevator operation and activates safety protocols (door opening and alarm display).

### **Test Scenario:**
User activates emergency stop while elevator is moving between floors.

### **Preconditions:**
- Application running
- Elevator currently in motion (moving up or down)
- No previous emergency stop active

### **Test Steps:**

| Step | Action | Expected Result |
|------|--------|----------------|
| 1 | Click "1" button to start upward movement | Elevator begins moving up |
| 2 | Wait until elevator is mid-way between floors | Elevator visible between ground and first floor |
| 3 | Click red "STOP" button | Immediate response |
| 4 | Observe elevator movement | Elevator stops immediately (no coasting) |
| 5 | Observe STOP button | Button turns RED |
| 6 | Check all displays | Alarm icon (🚨) appears on panel display, ground display, and first floor display |
| 7 | Check door state | Doors begin opening for safety |
| 8 | Check button responsiveness | Other floor buttons disabled/non-responsive |
| 9 | Click "Display Log" | Log entry shows "Lift stopped by emergency!" |
| 10 | Try to resume normal operation | Verify safety protocols prevent immediate restart |

### **Expected Results:**

**Safety Features:**
✅ Instant stop (no momentum delay)  
✅ Doors open automatically  
✅ Visual alarm indication on all displays  
✅ Movement timers disabled  
✅ Cannot resume until safety reset  

**User Feedback:**
✅ STOP button color change to RED  
✅ Alarm icons visible and clear  
✅ Event logged with emergency flag  

**System State:**
✅ All movement timers stopped  
✅ `timer_going_up.Enabled = false`  
✅ `timer_going_down.Enabled = false`  
✅ `timer_doors_open_gr.Enabled = true`  
✅ `timer_doors_open_first.Enabled = true`  

### **Actual Results:**
[INSERT SCREENSHOT 1: Elevator mid-movement before stop]
[INSERT SCREENSHOT 2: STOP button pressed - Red button and alarm icons]
[INSERT SCREENSHOT 3: Doors opening during emergency]
[INSERT SCREENSHOT 4: Event log showing emergency stop entry]

**Status:** ☐ Pass  ☐ Fail  ☐ Partial

**Critical Safety Check:**
- Stop response time: _____ ms (should be < 100ms)
- Doors open within: _____ seconds (should be < 2 seconds)

**Notes:**
_[Document critical safety concerns, if doors don't open, if stop is delayed, etc.]_

---

## Test Case BB-03: Event Log Management

### **Objective:**
Verify the event logging system correctly records all elevator operations and provides proper display/clear functionality.

### **Test Scenario:**
Perform multiple elevator operations and verify comprehensive logging with database persistence.

### **Preconditions:**
- Application running
- Fresh database or known initial state
- Event log panel visible

### **Test Steps:**

| Step | Action | Expected Result |
|------|--------|----------------|
| 1 | Perform action: Go to first floor | Action completes successfully |
| 2 | Perform action: Open doors manually | Doors open |
| 3 | Perform action: Close doors manually | Doors close |
| 4 | Perform action: Go to ground floor | Elevator returns to ground |
| 5 | Perform action: Emergency stop | Stop activated |
| 6 | Click "Display Log" button | Log panel populates with all events |
| 7 | Verify log entries | Each action has Date, Time, and Action columns |
| 8 | Check entry format | Format: "MM/DD/YYYY    HH:MM:SS AM/PM    Action description" |
| 9 | Count log entries | Should have minimum 8 entries (doors close/open, movements, stop) |
| 10 | Click "Clear Log" button | On-screen log cleared |
| 11 | Verify screen | Event log panel is empty |
| 12 | Click "Display Log" again | All previous events reload from database |
| 13 | Close and reopen application | Previous session logs still available |

### **Expected Log Entries (Sample):**
```
Date          Time           Action
11/06/2025    10:23:45 AM    Closing doors - ground floor
11/06/2025    10:23:47 AM    Lift moving Up
11/06/2025    10:23:52 AM    Opening doors - first floor
11/06/2025    10:24:10 AM    Opening doors - first floor
11/06/2025    10:24:15 AM    Closing doors - first floor
11/06/2025    10:24:20 AM    Lift moving Down
11/06/2025    10:24:25 AM    Opening doors - ground floor
11/06/2025    10:24:30 AM    Lift stopped by emergency!
```

### **Expected Results:**

**Data Integrity:**
✅ All actions logged with no missing entries  
✅ Timestamps accurate and sequential  
✅ Action descriptions clear and descriptive  
✅ No duplicate entries  

**Display Functionality:**
✅ "Display Log" loads all historical data  
✅ Log entries formatted with proper spacing  
✅ Scrollbar appears when many entries  
✅ Recent entries at bottom (or top, based on design)  

**Clear Functionality:**
✅ "Clear Log" removes on-screen display  
✅ "Clear Log" does NOT delete database records  
✅ Database persistence verified  
✅ Can restore cleared log  

**Database Persistence:**
✅ Logs survive application restart  
✅ Database file grows appropriately  
✅ No data corruption  

### **Actual Results:**
[INSERT SCREENSHOT 1: Empty log panel on startup]
[INSERT SCREENSHOT 2: Log panel after "Display Log" with multiple entries]
[INSERT SCREENSHOT 3: Zoomed view showing Date/Time/Action format]
[INSERT SCREENSHOT 4: Empty panel after "Clear Log"]
[INSERT SCREENSHOT 5: Database viewer showing persistent records]

**Status:** ☐ Pass  ☐ Fail  ☐ Partial

**Performance Metrics:**
- Time to load 100 records: _____ seconds
- Database file size after 100 operations: _____ KB

**Notes:**
_[Add notes about log readability, performance with large datasets, any formatting issues]_

---

# 3. TEST RESULTS SUMMARY

## White Box Testing Summary

| Test Case | Description | Status | Critical Issues | Notes |
|-----------|-------------|--------|----------------|-------|
| WB-01 | Timer Movement Logic | ☐ Pass ☐ Fail | ☐ Yes ☐ No | |
| WB-02 | Conditional Door Logic | ☐ Pass ☐ Fail | ☐ Yes ☐ No | |
| WB-03 | Database Transaction | ☐ Pass ☐ Fail | ☐ Yes ☐ No | |

**Code Coverage:**
- Lines Covered: _____ / _____ (_____%)
- Branches Covered: _____ / _____ (_____%)
- Methods Tested: _____ / _____

## Black Box Testing Summary

| Test Case | Description | Status | Critical Issues | User Impact |
|-----------|-------------|--------|----------------|-------------|
| BB-01 | Floor Navigation | ☐ Pass ☐ Fail | ☐ Yes ☐ No | ☐ High ☐ Medium ☐ Low |
| BB-02 | Emergency Stop | ☐ Pass ☐ Fail | ☐ Yes ☐ No | ☐ High ☐ Medium ☐ Low |
| BB-03 | Event Log Management | ☐ Pass ☐ Fail | ☐ Yes ☐ No | ☐ High ☐ Medium ☐ Low |

**Overall Application Health:**
- Total Tests Executed: 6
- Tests Passed: _____
- Tests Failed: _____
- Tests Partially Passed: _____
- Critical Defects: _____
- Major Defects: _____
- Minor Defects: _____

---

# 4. DEFECTS/ISSUES FOUND

## Defect Report Template

### Defect ID: DEF-001
**Severity:** ☐ Critical  ☐ Major  ☐ Minor  ☐ Cosmetic  
**Priority:** ☐ High  ☐ Medium  ☐ Low  
**Status:** ☐ Open  ☐ In Progress  ☐ Fixed  ☐ Closed

**Title:** _[Brief description]_

**Description:**
_[Detailed description of the issue]_

**Steps to Reproduce:**
1. 
2. 
3. 

**Expected Result:**
_[What should happen]_

**Actual Result:**
_[What actually happens]_

**Screenshot/Evidence:**
[INSERT SCREENSHOT]

**Impact:**
_[How this affects users or system functionality]_

**Suggested Fix:**
_[Optional: recommendations for fixing]_

---

### Defect ID: DEF-002
[Repeat template for each defect found]

---

# 5. RECOMMENDATIONS

## High Priority Recommendations

### 1. Safety Features
- [ ] Add visual confirmation when emergency stop is deactivated
- [ ] Implement timeout for door open state (auto-close after X seconds)
- [ ] Add overload sensor simulation

### 2. User Experience
- [ ] Add sound effects for button clicks and door operations
- [ ] Implement floor indicator lights (show destination floor)
- [ ] Add queue system for multiple floor requests

### 3. Code Quality
- [ ] Add input validation for edge cases
- [ ] Implement proper error logging to file
- [ ] Add unit tests for critical methods

## Medium Priority Recommendations

### 4. Database Management
- [ ] Add database maintenance (archive old logs)
- [ ] Implement log export to CSV/PDF
- [ ] Add search/filter functionality for logs

### 5. Performance
- [ ] Optimize timer intervals for smoother animation
- [ ] Implement lazy loading for large log datasets
- [ ] Add caching for frequently accessed data

## Low Priority Enhancements

### 6. Additional Features
- [ ] Multi-floor support (more than 2 floors)
- [ ] Multiple elevator simulation
- [ ] User authentication system
- [ ] Remote monitoring dashboard

---

# 6. CONCLUSION

## Test Summary
_[Provide overall assessment of the application]_

**Strengths:**
- 
- 
- 

**Weaknesses:**
- 
- 
- 

**Readiness Assessment:**
☐ Ready for Production  
☐ Ready with Minor Fixes  
☐ Requires Major Fixes  
☐ Not Ready - Significant Issues  

**Overall Quality Score:** _____ / 10

---

## Sign-off

**Tested By:** ______________________  
**Date:** November 6, 2025  
**Signature:** ______________________  

**Reviewed By:** ______________________  
**Date:** ______________________  
**Signature:** ______________________  

---

## APPENDIX A: Screenshots Reference

1. Screenshot 1: Initial Application Launch
2. Screenshot 2: Elevator at Ground Floor
3. Screenshot 3: Button Pressed State
4. Screenshot 4: Elevator Mid-Movement
5. Screenshot 5: Elevator at First Floor
6. Screenshot 6: Door Open Animation
7. Screenshot 7: Door Close Animation
8. Screenshot 8: Emergency Stop Activated
9. Screenshot 9: Alarm Display Icons
10. Screenshot 10: Event Log - Empty
11. Screenshot 11: Event Log - Populated
12. Screenshot 12: Database File Structure
13. Screenshot 13: Database Records View
14. Screenshot 14: Display Indicators (G, 1, arrows)

---

## APPENDIX B: Test Environment

**Hardware:**
- Processor: 
- RAM: 
- Display Resolution: 

**Software:**
- Operating System: Windows [version]
- .NET Framework: 4.7.2
- Visual Studio: [version]
- SQLite Version: 3.x

**Application Version:**
- Build: 
- Configuration: Debug / Release
- Database Schema Version: 1.0

---

**END OF REPORT**
