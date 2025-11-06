using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.IO;
using System.Data.SQLite;
// NOTE: This project uses SQLite database for event logging.
// IMPORTANT: You must install System.Data.SQLite via NuGet Package Manager before building.
// See SQLITE_SETUP_GUIDE.md for detailed installation instructions.

namespace VerticalTransportSystem
{
    // OOP notes:
    // - Inheritance: Form1 inherits from System.Windows.Forms.Form, giving it GUI behavior.
    // - Encapsulation: fields like y_up, go_up are private implementation details kept inside this class.
    // - Abstraction: methods such as going_up(), doors_open_ground() provide higher-level operations hiding implementation details.
    // - Polymorphism: event handlers (e.g., timer ticks) are methods that match delegate signatures; different methods can be used interchangeably by the event system.
    public partial class MainControlPanel : Form
    {
        // used variables

        int y_up = 50;
        int y_down = 380;
        int x_left = 10;
        int x_right = 340;
        int x_left_cl = 68;
        int x_right_cl = 109;

        bool go_up = false;
        bool go_down = false;

        bool arrived_ground = false;
        bool arrived_first = false;

    // Database variable
        public DataSet ds = new DataSet();
        private bool filled;
        public MainControlPanel()
        {
            InitializeComponent();
        }

        //   timers for lift
        private void timer_going_down_Tick(object sender, EventArgs e)
        {
            if (Elevator_image.Top <= y_down)
            {
                Elevator_image.Top += 1;
            }
            else
            {
                timer_going_down.Enabled = false;
                liftgroundfloorbutton.BackColor = Color.White;
                groundfloorbutton.BackColor = Color.White;
                stopbutton.BackColor = Color.White;
                doors_open_ground();
                arrived_ground = true;
                close_doors_button.Enabled = true;
                open_doors_button.Enabled = true;
                groundfloorbutton.Enabled = true;
                firstfloorbutton.Enabled = true;

                panel_display.Image = global::VerticalTransportSystem.Properties.Resources.letterG;
                ground_display.Image = global::VerticalTransportSystem.Properties.Resources.letterG;
                first_display.Image = global::VerticalTransportSystem.Properties.Resources.letterG;
            }
        }

        private void timer_going_up_Tick(object sender, EventArgs e)
        {

            if (Elevator_image.Top >= y_up)
            {
                Elevator_image.Top -= 1;
            }
            else
            {
                timer_going_up.Enabled = false;
                firstfloorbutton.BackColor = Color.White;
                liftfirstfloorbutton.BackColor = Color.White;
                stopbutton.BackColor = Color.White;
                doors_open_first();
                arrived_first = true;
                close_doors_button.Enabled = true;
                open_doors_button.Enabled = true;
                groundfloorbutton.Enabled = true;
                firstfloorbutton.Enabled = true;

                panel_display.Image = global::VerticalTransportSystem.Properties.Resources.number1;
                ground_display.Image = global::VerticalTransportSystem.Properties.Resources.number1;
                first_display.Image = global::VerticalTransportSystem.Properties.Resources.number1;
            }

        }

        // timers for doors

        private void timer_doors_open_gr_Tick(object sender, EventArgs e)
        {

            if (groundleftdoor.Left >= x_left && groundrightdoor.Left <= x_right)
            {
                groundleftdoor.Left -= 1;
                groundrightdoor.Left += 1;
            }
            else
            {
                timer_doors_open_gr.Enabled = false;
            }
        }
        private void timer_doors_close_gr_Tick(object sender, EventArgs e)
        {

            if (groundleftdoor.Left <= x_left_cl && groundrightdoor.Left >= x_right_cl)
            {
                groundleftdoor.Left += 1;
                groundrightdoor.Left -= 1;
            }
            else
            {
                timer_doors_close_gr.Enabled = false;

                if (go_up == true)
                {
                    timer_going_up.Enabled = true;
                    go_up = false;

                    panel_display.Image = global::VerticalTransportSystem.Properties.Resources.arrowUP;
                    ground_display.Image = global::VerticalTransportSystem.Properties.Resources.arrowUP;
                    first_display.Image = global::VerticalTransportSystem.Properties.Resources.arrowUP;
                }
            }
        }
        private void timer_doors_open_first_Tick(object sender, EventArgs e)
        {
            if (firstleftdoor.Left >= x_left && firstrightdoor.Left <= x_right)
            {
                firstleftdoor.Left -= 1;
                firstrightdoor.Left += 1;
            }
            else
            {
                timer_doors_open_gr.Enabled = false;
            }
        }
        private void timer_doors_close_first_Tick(object sender, EventArgs e)
        {
            if (firstleftdoor.Left <= x_left_cl && firstrightdoor.Left >= x_right_cl)
            {
                firstleftdoor.Left += 1;
                firstrightdoor.Left -= 1;
            }
            else
            {
                timer_doors_close_first.Enabled = false;
                if (go_down == true)
                {
                    timer_going_down.Enabled = true;
                    go_down = false;

                    panel_display.Image = global::VerticalTransportSystem.Properties.Resources.arrowDOWN;
                    ground_display.Image = global::VerticalTransportSystem.Properties.Resources.arrowDOWN;
                    first_display.Image = global::VerticalTransportSystem.Properties.Resources.arrowDOWN;
                }
            }
        }
        private void doors_close_ground()
        {
            insertdata("Closing doors - ground floor");
            timer_doors_close_gr.Enabled = true;
            timer_doors_open_gr.Enabled = false;
            
        }
        private void doors_open_ground()
        {
            insertdata("Opening doors - ground floor");
            timer_doors_close_gr.Enabled = false;
            timer_doors_open_gr.Enabled = true;
            
        }
        private void doors_close_first()
        {
            insertdata("Closing doors - first floor");
            timer_doors_close_first.Enabled = true;
            timer_doors_open_first.Enabled = false;
            
        }
        private void doors_open_first()
        {
            insertdata("Opening doors - first floor");
            timer_doors_close_first.Enabled = false;
            timer_doors_open_first.Enabled = true;
            
        }
        private void going_up()
        {
            go_up = true;
            doors_close_ground();
            arrived_ground = false;
            insertdata("Lift moving Up");

            close_doors_button.Enabled = false;
            open_doors_button.Enabled = false;
            groundfloorbutton.Enabled = false;
            firstfloorbutton.Enabled = false;

        }
        private void going_down()
        {
            go_down = true;
            doors_close_first();
            arrived_first = false;
            insertdata("Lift moving Down");

            close_doors_button.Enabled = false;
            open_doors_button.Enabled = false;
            groundfloorbutton.Enabled = false;
            firstfloorbutton.Enabled = false;
        }
        // control panel buttons
        private void firstfloorbutton_Click(object sender, EventArgs e)
        {
            firstfloorbutton.BackColor = Color.Blue;
            liftfirstfloorbutton.BackColor = Color.Blue;
            going_up();
        }
        private void groundfloorbutton_Click(object sender, EventArgs e)
        {
            groundfloorbutton.BackColor = Color.Blue;
            liftgroundfloorbutton.BackColor = Color.Blue;
            going_down();
        }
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
        private void stopbutton_Click(object sender, EventArgs e)
        {
            stopbutton.BackColor = Color.Red;
            insertdata("Lift stopped by emergency!");
            timer_going_down.Enabled = false;
            timer_going_up.Enabled = false;
            timer_doors_open_first.Enabled = true;
            timer_doors_open_gr.Enabled = true;
            panel_display.Image = global::VerticalTransportSystem.Properties.Resources.alarm;
            ground_display.Image = global::VerticalTransportSystem.Properties.Resources.alarm;
            first_display.Image = global::VerticalTransportSystem.Properties.Resources.alarm;
        }
        //  floor elevator buttons
        private void liftgroundfloorbutton_Click(object sender, EventArgs e)
        {
            liftgroundfloorbutton.BackColor = Color.Blue;
            groundfloorbutton.BackColor = Color.Blue;
            going_down();
        }
        private void liftfirstfloorbutton_Click(object sender, EventArgs e)
        {
            liftfirstfloorbutton.BackColor = Color.Blue;
            firstfloorbutton.BackColor = Color.Blue;
            going_up();
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            Close();
        }
        //*
        // Database coding part
        //*
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            // Load event log from SQLite database. Create the DB and table if they don't exist.
            try
            {
                string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TransportLog.db");
                bool create = !File.Exists(dbPath);
                string connStr = $"Data Source={dbPath};Version=3;";

                using (var conn = new SQLiteConnection(connStr))
                {
                    conn.Open();
                    if (create)
                    {
                        // Create the table
                        string createSql = "CREATE TABLE IF NOT EXISTS SystemEvents (Date TEXT, Time TEXT, Action TEXT);";
                        using (var cmdCreate = new SQLiteCommand(createSql, conn))
                        {
                            cmdCreate.ExecuteNonQuery();
                        }
                    }

                    // Read all rows
                    string selectSql = "SELECT Date, Time, Action FROM SystemEvents ORDER BY rowid;";
                    using (var cmd = new SQLiteCommand(selectSql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        // Build a fresh DataTable
                        DataTable dt = new DataTable("Table1");
                        dt.Columns.Add("Date", typeof(string));
                        dt.Columns.Add("Time", typeof(string));
                        dt.Columns.Add("Action", typeof(string));

                        while (reader.Read())
                        {
                            var row = dt.NewRow();
                            row["Date"] = reader[0]?.ToString();
                            row["Time"] = reader[1]?.ToString();
                            row["Action"] = reader[2]?.ToString();
                            dt.Rows.Add(row);
                        }

                        // Replace dataset contents
                        ds.Tables.Clear();
                        ds.Tables.Add(dt);
                        filled = true;
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to database: " + ex.Message);
            }

            // Update UI from background worker
            event_box.Invoke((MethodInvoker)(() => event_box.Items.Clear()));
            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    event_box.Invoke((MethodInvoker)(() => event_box.Items.Add(row["Date"] + "\t\t" + row["Time"] + "\t\t" + row["Action"])));
                }
            }
        }

        private void insertdata(string action)
        {
            // Insert a new log record into the SQLite database
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TransportLog.db");
            string connStr = $"Data Source={dbPath};Version=3;";
            string date = DateTime.Now.ToShortDateString();
            string time = DateTime.Now.ToLongTimeString();

            event_box.Items.Add(date + "\t\t" + time + "\t\t" + action);

            try
            {
                using (var conn = new SQLiteConnection(connStr))
                {
                    conn.Open();
                    // Ensure table exists
                    using (var cmdCreate = new SQLiteCommand("CREATE TABLE IF NOT EXISTS SystemEvents (Date TEXT, Time TEXT, Action TEXT);", conn))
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
        private void clearlogButton_Click(object sender, EventArgs e)
        {
            event_box.Items.Clear();
        }
        
        
        private void displaylogButton_Click(object sender, EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();
        }
    }
}

