using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;


namespace OneFiDiRoad_Fleet_System
{
    public partial class MainWindow : Form
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
        private readonly Login _loginForm;
        private readonly User _userinfo;
        private UserControl currentScreen;
        private bool isLoggingOut = false;
        public Label VehiclesLabel => LB_Vehicles;
        public Label DriversLabel => LB_Drivers;
        public Label TripsLabel => LB_Trips;
        public Label FuelLabel => LB_Fuel;
        public Label ServiceScheduleLabel => LB_ServiceSchedule;
       

        public MainWindow(Login loginForm, User userinfo)
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(MainWindow_FormClosing);
            this.FormClosed += MainWindow_FormClosed;
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();
            _loginForm = loginForm;
            _userinfo = userinfo;


            DecideHomeScreen();


            Theme.ApplyTheme(this);
            Theme.EnableDarkTitleBar(this);
            

            

            //======================================================================================================================================================
            //Mouse enter and leave events for labels to highlight them
            //LB_Home.MouseEnter += (s, e) => Utils.AnimateLabelStart(LB_Home);
            //LB_Home.MouseLeave += (s, e) => Utils.AnimateLabelStop(LB_Home);
            LB_Home.MouseEnter += (s, e) => Utils.HighlightLabel(LB_Home);
            LB_Home.MouseLeave += (s, e) => Utils.RestoreLabel(LB_Home);

            //
            //LB_Vehicles.MouseEnter += (s, e) =>Utils.AnimateLabelStart(LB_Vehicles);
            //LB_Vehicles.MouseLeave += (s, e) => Utils.AnimateLabelStop(LB_Vehicles);
            LB_Vehicles.MouseEnter += (s, e) => Utils.HighlightLabel(LB_Vehicles);
            LB_Vehicles.MouseLeave += (s, e) => Utils.RestoreLabel(LB_Vehicles);

            //
            //LB_Drivers.MouseEnter += (s, e) => Utils.AnimateLabelStart(LB_Drivers);
            //LB_Drivers.MouseLeave += (s, e) => Utils.AnimateLabelStop(LB_Drivers);
            LB_Drivers.MouseEnter += (s, e) => Utils.HighlightLabel(LB_Drivers);
            LB_Drivers.MouseLeave += (s, e) => Utils.RestoreLabel(LB_Drivers);

            //
            //LB_Assingments.MouseEnter += (s, e) => Utils.AnimateLabelStart(LB_Assingments);
            //LB_Assingments.MouseLeave += (s, e) => Utils.AnimateLabelStop(LB_Assingments);
            LB_Assignments.MouseEnter += (s, e) => Utils.HighlightLabel(LB_Assignments);
            LB_Assignments.MouseLeave += (s, e) => Utils.RestoreLabel(LB_Assignments);

            //
            //LB_Trips.MouseEnter += (s, e) => Utils.AnimateLabelStart(LB_Trips);
            //LB_Trips.MouseLeave += (s, e) => Utils.AnimateLabelStop(LB_Trips);
            LB_Trips.MouseEnter += (s, e) => Utils.HighlightLabel(LB_Trips);
            LB_Trips.MouseLeave += (s, e) => Utils.RestoreLabel(LB_Trips);

            //
            //LB_Fuel.MouseEnter += (s, e) => Utils.AnimateLabelStart(LB_Fuel);
            //LB_Fuel.MouseLeave += (s, e) => Utils.AnimateLabelStop(LB_Fuel);
            LB_Fuel.MouseEnter += (s, e) => Utils.HighlightLabel(LB_Fuel);
            LB_Fuel.MouseLeave += (s, e) => Utils.RestoreLabel(LB_Fuel);

            //
            LB_Maintenance.MouseEnter += (e, s) => Utils.HighlightLabel(LB_Maintenance);
            LB_Maintenance.MouseLeave += (e, s) => Utils.RestoreLabel(LB_Maintenance);

            //
            LB_ServiceSchedule.MouseEnter += (e, s) => Utils.HighlightLabel(LB_ServiceSchedule);
            LB_ServiceSchedule.MouseLeave += (e, s) => Utils.RestoreLabel(LB_ServiceSchedule);

            //
            LB_Incidents.MouseEnter += (e, s) => Utils.HighlightLabel(LB_Incidents);
            LB_Incidents.MouseLeave += (E, S) => Utils.RestoreLabel(LB_Incidents);

            //
            LB_AccountInfo.MouseEnter += (e, s) => Utils.HighlightLabel(LB_AccountInfo);
            LB_AccountInfo.MouseLeave += (e, s) => Utils.RestoreLabel(LB_AccountInfo);

            //
            LB_Reports.MouseEnter += (e, s) => Utils.HighlightLabel(LB_Reports);
            LB_Reports.MouseLeave += (e, s) => Utils.RestoreLabel(LB_Reports);

            //
            LB_LogOut.MouseEnter += (e, s) => Utils.HighlightLabel(LB_LogOut);
            LB_LogOut.MouseLeave += (e, s) => Utils.RestoreLabel(LB_LogOut);

            //
            LB_ManageUsers.MouseEnter += (e, s) => Utils.HighlightLabel(LB_ManageUsers);
            LB_ManageUsers.MouseLeave += (e, s) => Utils.RestoreLabel(LB_ManageUsers);

        }

        //Loads the main window and displays the user's name and role
        private void MainWindow_Load(object sender, EventArgs e)
        {
            // Display the user's name and role in the labels
            LB_DisplayUserName.Text = _userinfo.FirstName + " " + _userinfo.LastName;
            LB_DisplayUserRoles.Text = _userinfo.Role;

            //=======================================
            // checks User Role for role restrictions
            if (_userinfo.Role == "Staff")
            {
                LB_ManageUsers.Visible = false;
                LB_Reports.Visible = false;


                LB_Drivers.Visible = false;
                TLP_Navigation.RowStyles[2].SizeType = SizeType.Absolute;
                TLP_Navigation.RowStyles[2].Height = 0;


                LB_Vehicles.Visible = false;
                TLP_Navigation.RowStyles[3].SizeType = SizeType.Absolute;
                TLP_Navigation.RowStyles[3].Height = 0;


                LB_Maintenance.Visible = false;
                TLP_Navigation.RowStyles[7].SizeType = SizeType.Absolute;
                TLP_Navigation.RowStyles[7].Height = 0;


                LB_ServiceSchedule.Visible = false;
                TLP_Navigation.RowStyles[8].SizeType = SizeType.Absolute;
                TLP_Navigation.RowStyles[8].Height = 0;

                LB_Incidents.Visible = false;
                TLP_Navigation.RowStyles[9].SizeType = SizeType.Absolute;
                TLP_Navigation.RowStyles[9].Height = 0;

                LB_Fuel.Visible = false;
                TLP_Navigation.RowStyles[6].SizeType = SizeType.Absolute;
                TLP_Navigation.RowStyles[6].Height = 0;
            }

            if (_userinfo.Role == "Manager")
            {
               LB_ManageUsers.Visible = false;
            }


            if (_userinfo.PasswordHash == Utils.DefaultHashPassword())
            {
                DialogResult result = MessageBox.Show("You are using a Defualt Password, Please Update your password",
                    "Update Password",
                    MessageBoxButtons.OK);

                ShowScreen(new UC_AccountInformation(_userinfo), LB_AccountInfo);
            }

            // Set the background color of the Home label to indicate it's the active screen
            LB_Home.BackColor = Theme.ColorTheme.SecondaryBackground2;

            // Set the interval for the hover timer and attach the Tick event handler
            Utils.hoverTimer.Interval = 15;
            Utils.hoverTimer.Tick += Utils.HoverTimer_TickLabels;

            
        }

        // event handler to close open forms when the main window is closed
        public void MainWindow_FormClosing(
    object sender, FormClosingEventArgs e)
        {
            // SKIP EXIT CONFIRMATION WHEN LOGGING OUT

            if (isLoggingOut)
            {
                return;
            }

            // CONFIRM APPLICATION EXIT

            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void MainWindow_FormClosed(
    object sender, FormClosedEventArgs e)
        {
            // REMOVE SHARED TIMER EVENT

            Utils.hoverTimer.Tick -= Utils.HoverTimer_TickLabels;

            // DISPOSE CURRENT MANAGEMENT SCREEN

            if (currentScreen != null)
            {
                currentScreen.Dispose();
                currentScreen = null;
            }

            // DISPOSE DATABASE CONTEXT

            OneFiDiRoad?.Dispose();

            // VERIFY LOGIN FORM EXISTS

            if (_loginForm == null || _loginForm.IsDisposed)
            {
                return;
            }

            // DETERMINE WHETHER LOGGING OUT OR EXITING

            if (isLoggingOut)
            {
                _loginForm.ResetLoginForm();

                _loginForm.Show();

                _loginForm.Activate();
            }
            else
            {
                _loginForm.Close();
            }
        }

        private void LB_Home_Click(object sender, EventArgs e)
        {
            DecideHomeScreen();


        }

        
        private void LB_Vehicles_Click(object sender, EventArgs e)
        {
            ShowScreen(new UC_Vehicles(), LB_Vehicles);
            
        }

        private void LB_Drivers_Click(object sender, EventArgs e)
        {
            ShowScreen(new UC_Drivers(), LB_Drivers);
            
        }

        private void LB_Assingments_Click(object sender, EventArgs e)
        {
            // CREATE ASSIGNMENTS SCREEN

            UC_Assignments assignments = new UC_Assignments();

            // PASS LOGGED-IN USER INFORMATION

            assignments.SetCurrentUser(
                _userinfo.UserID,
                _userinfo.UserName,
                _userinfo.Role,
                _userinfo.FirstName,
                _userinfo.LastName);

            // DISPLAY ASSIGNMENTS SCREEN

            ShowScreen(assignments, LB_Assignments);
        }

        private void LB_Trips_Click(object sender, EventArgs e)
        {
            // CREATE TRIPS SCREEN

            UC_Trips trips = new UC_Trips();

            // PASS LOGGED-IN USER INFORMATION

            trips.SetCurrentUser(
                _userinfo.UserID,
                _userinfo.UserName,
                _userinfo.Role,
                _userinfo.FirstName,
                _userinfo.LastName);

            // DISPLAY ASSIGNMENTS SCREEN
            ShowScreen(trips, LB_Trips);
            
        }

        private void LB_Fuel_Click(object sender, EventArgs e)
        {
            // CREATE FUEL MANAGEMENT SCREEN

            UC_FuelManagement fuel = new UC_FuelManagement();

            // PASS LOGGED-IN USER INFORMATION

            fuel.SetCurrentUser(
                _userinfo.UserID,
                _userinfo.UserName);

            // DISPLAY FUEL MANAGEMENT SCREEN

            ShowScreen(fuel, LB_Fuel);
        }

        private void LB_Maintenance_Click(object sender, EventArgs e)
        {
            ShowScreen(new UC_Maintenance(), LB_Maintenance);
            
        }

        private void LB_ServiceSchedule_Click(object sender, EventArgs e)
        {
            ShowScreen(new UC_ServiceShedule(), LB_ServiceSchedule);
            
        }

        private void LB_Incidents_Click(object sender, EventArgs e)
        {
          
            ShowScreen(new DUD_DamageCost(), LB_Incidents);
             
        }
        private void LB_AccountInfo_Click(object sender, EventArgs e)
        {
            ShowScreen(new UC_AccountInformation(_userinfo), LB_AccountInfo);
        }
        private void LB_Reports_Click(object sender, EventArgs e)
        {
            ShowScreen(new UC_Reports(), LB_Reports);
        }
        private void LB_ManageUsers_Click(object sender, EventArgs e)
        {
            ShowScreen(new UC_ManageUsers(), LB_ManageUsers);
        }

        private void LB_LogOut_Click(object sender, EventArgs e)
        {
            // CONFIRM LOGOUT

            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            // IDENTIFY LOGOUT REQUEST

            isLoggingOut = true;

            // CLOSE CURRENT MAIN WINDOW

            this.Close();
        }
        //======================================================================================================================================================
        //helper method to show a new screen in the main content panel
        public void ShowScreen(UserControl newScreen, Label navLabel)
        {
            try
            {
                // Check if the new screen is the same as the current screen
                if (currentScreen?.GetType() == newScreen.GetType())
                    return;

                // Highlight the active label
                Utils.SetActiveLabel(navLabel);

                // Dispose of the current screen if it exists
                if (PL_MainContent.Controls.Count > 0)
                {
                    PL_MainContent.Controls[0].Dispose();
                }

                //Clear whatever screen is currently showing
                PL_MainContent.Controls.Clear();

                //Make the new screen stretch to fill the panel completely
                //newScreen.Dock = DockStyle.Fill;

                // Inject the new screen into the panel
                PL_MainContent.Controls.Add(newScreen);

                currentScreen = newScreen;
            }
            catch (Exception)
            {

                throw;
            }
            
           
        }

        public void DecideHomeScreen()
        {
            string role = _userinfo.Role?.Trim();

            if (string.Equals(
                role,
                "Staff",
                StringComparison.OrdinalIgnoreCase))
            {
                ShowScreen(
                    new HomeScreenStaff(_userinfo),
                    LB_Home);
            }
            else
            {
                ShowScreen(
                    new HomeScreen1(this),
                    LB_Home);
            }
        }

    }
}
