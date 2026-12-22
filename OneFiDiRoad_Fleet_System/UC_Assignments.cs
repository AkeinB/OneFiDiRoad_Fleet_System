using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static OneFiDiRoad_Fleet_System.Theme;

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_Assignments : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
        private int selectedAssignmentID = 0;
        private int? currentUserID = null;
        private string currentUserName = string.Empty;
        private string currentUserRole = string.Empty;
        private string currentUserFirstName = string.Empty;
        private string currentUserLastName = string.Empty;
        private bool selectedAssignmentIsOpen = false;


        public UC_Assignments()
        {
            InitializeComponent();

            // Initialize Entity Framework
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            // Apply shared application theme
            Theme.ApplyTheme(this);
            PanelBorderStyle();
            Theme.StyleDataGridView(DGV_Assignments);

            this.BackColor =
                Theme.ColorTheme.SecondaryBackground2;

            // Initialize controls
            InitializeAssignmentControls();

            // Initialize button states
            UpdateButtonStates();

           
        }

        public void SetCurrentUser(
            int userID,
            string userName,
            string userRole,
            string firstName,
            string lastName)
        {
            currentUserID = userID;
            currentUserName = userName;

            currentUserRole = userRole;
            currentUserFirstName = firstName;
            currentUserLastName = lastName;

            if (selectedAssignmentID == 0)
            {
                TB_AssignedBy.Text = userName;
            }

            UpdateButtonStates();
        }
        private void UC_Assignments_Load(object sender, EventArgs e)
        {
            LoadAssignmentOptions();

            PopulateDataGrid();

            UpdateButtonStates();

            assignmentControlsReady = true;
        }
        private bool assignmentControlsReady = false;
        

        private void InitializeAssignmentControls()
        {
            // VEHICLE COMBOBOX

            CB_Vehicle.DropDownStyle =
                ComboBoxStyle.DropDownList;

            CB_Vehicle.SelectedIndex = -1;


            // DRIVER COMBOBOX

            CB_Driver.DropDownStyle =
                ComboBoxStyle.DropDownList;

            CB_Driver.SelectedIndex = -1;


            // START DATE

            DTP_StartDate.Format =
                DateTimePickerFormat.Custom;

            DTP_StartDate.CustomFormat = "dd/MM/yyyy";

            DTP_StartDate.ShowCheckBox = false;

            DTP_StartDate.Value = DateTime.Today;


            // END DATE

            DTP_EndDate.Format =
                DateTimePickerFormat.Custom;

            DTP_EndDate.CustomFormat = "dd/MM/yyyy";

            DTP_EndDate.ShowCheckBox = true;

            DTP_EndDate.Value = DateTime.Today;

            DTP_EndDate.Checked = false;

            DTP_EndDate.Enabled = false;


            // ASSIGNED BY

            TB_AssignedBy.Clear();

            TB_AssignedBy.ReadOnly = true;

            TB_AssignedBy.TabStop = false;


            // SEARCH

            TB_Search.Clear();


            // DATAGRIDVIEW CONFIGURATION

            DGV_Assignments.ReadOnly = true;

            DGV_Assignments.AllowUserToAddRows = false;

            DGV_Assignments.AllowUserToDeleteRows = false;

            DGV_Assignments.AllowUserToResizeRows = false;

            DGV_Assignments.MultiSelect = false;

            DGV_Assignments.AutoGenerateColumns = true;

            DGV_Assignments.RowHeadersVisible = false;

            DGV_Assignments.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DGV_Assignments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;


            // ASSIGNMENT COUNT

            LB_AssignmentCount.Text =
                "Total Assignments: 0";


            // RESET SELECTED ASSIGNMENT

            selectedAssignmentID = 0;
        }
        private void ClearAssignmentFields(
            bool focusVehicle = true)
        {
            // Reset selected assignment

            selectedAssignmentID = 0;

            selectedAssignmentIsOpen = false;


            // Restore available vehicles and drivers

            LoadAssignmentOptions();


            // Reset ComboBox selections

            CB_Vehicle.SelectedIndex = -1;

            CB_Driver.SelectedIndex = -1;


            // Reset dates

            DTP_StartDate.Value = DateTime.Today;

            DTP_EndDate.Value = DateTime.Today;

            DTP_EndDate.Checked = false;

            DTP_EndDate.Enabled = false;


            // Restore logged-in user

            TB_AssignedBy.Text = currentUserName;


            // Clear DataGridView selection

            DGV_Assignments.ClearSelection();
            DGV_Assignments.CurrentCell = null;

            // Update management buttons

            UpdateButtonStates();


            // Restore focus

            if (focusVehicle)
            {
                CB_Vehicle.Focus();
            }
        }

        private void RefreshAssignments()
        {
            if (!string.IsNullOrEmpty(TB_Search.Text))
            {
                TB_Search.Clear();

                CB_Vehicle.Focus();
            }
            else
            {
                PopulateDataGrid();

                ClearAssignmentFields();
            }
        }

        private void UpdateButtonStates()
        {
            bool isStaff = currentUserRole.Equals(
                "Staff",
                StringComparison.OrdinalIgnoreCase);

            bool assignmentSelected = selectedAssignmentID > 0;
            bool userAvailable = currentUserID.HasValue;
            bool openAssignment = assignmentSelected && selectedAssignmentIsOpen;

            // Staff users have view-only access
            BTN_AssignDriver.Enabled =
                !isStaff && !assignmentSelected && userAvailable;

            BTN_UpdateAssignment.Enabled =
                !isStaff && openAssignment && userAvailable;

            BTN_EndAssignment.Enabled =
                !isStaff && openAssignment && userAvailable;

            // These buttons remain available to everyone
            BTN_Clear.Enabled = true;
            BTN_Refresh.Enabled = true;

            // Staff cannot modify assignment details
            CB_Vehicle.Enabled =
                !isStaff && (!assignmentSelected || openAssignment);

            CB_Driver.Enabled =
                !isStaff && (!assignmentSelected || openAssignment);

            DTP_StartDate.Enabled =
                !isStaff && (!assignmentSelected || openAssignment);

            DTP_EndDate.Enabled =
                !isStaff && openAssignment && userAvailable;

            TB_AssignedBy.ReadOnly = true;
        }

        //================================================================
        // ASSIGNMENT VALIDATION
        //================================================================


        private bool ValidateEndAssignmentFields()
        {
            // VERIFY ASSIGNMENT SELECTION

            if (selectedAssignmentID <= 0)
            {
                MessageBox.Show(
                    "Please select an assignment to end.",
                    "No Assignment Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VERIFY ASSIGNMENT STATUS

            if (!selectedAssignmentIsOpen)
            {
                MessageBox.Show(
                    "This assignment has already ended.",
                    "Assignment Ended",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VERIFY LOGGED-IN USER

            if (!currentUserID.HasValue)
            {
                MessageBox.Show(
                    "Unable to identify the logged-in user.",
                    "User Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VERIFY END DATE SELECTION

            if (!DTP_EndDate.Checked)
            {
                MessageBox.Show(
                    "Please select an assignment end date.",
                    "End Date Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DTP_EndDate.Focus();

                return false;
            }


            // PREVENT FUTURE END DATES

            if (DTP_EndDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "The assignment end date cannot be in the future.",
                    "Invalid End Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DTP_EndDate.Focus();

                return false;
            }

            return true;
        }

        private bool ValidateAssignmentAvailability(
            int vehicleID,
            int driverID,
            DateTime startDate,
            int excludedAssignmentID = 0)
        {
            // VERIFY VEHICLE

            var vehicle = OneFiDiRoad.Vehicles
                .AsNoTracking()
                .FirstOrDefault(v =>
                    v.VehicleID == vehicleID);

            if (vehicle == null ||
                vehicle.Status != "Active")
            {
                MessageBox.Show(
                    "The selected vehicle is not active.",
                    "Vehicle Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VERIFY DRIVER

            var driver = OneFiDiRoad.Drivers
                .AsNoTracking()
                .FirstOrDefault(d =>
                    d.DriverID == driverID);

            if (driver == null ||
                driver.Status != "Active")
            {
                MessageBox.Show(
                    "The selected driver is not active.",
                    "Driver Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VERIFY DRIVER'S LICENCE

            DateTime? licenceExpiryDate =
                driver.LicenceExpiryDate;

            if (!licenceExpiryDate.HasValue ||
                licenceExpiryDate.Value.Date < DateTime.Today ||
                licenceExpiryDate.Value.Date < startDate.Date)
            {
                MessageBox.Show(
                    "The selected driver does not have a valid licence.",
                    "Invalid Driver Licence",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VERIFY LOGGED-IN USER

            if (!currentUserID.HasValue ||
                !OneFiDiRoad.Users.Any(u =>
                    u.UserID == currentUserID.Value &&
                    u.IsActive == true))
            {
                MessageBox.Show(
                    "The logged-in user is invalid or inactive.",
                    "User Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK VEHICLE AVAILABILITY

            bool vehicleAssigned =
                OneFiDiRoad.Assignments.Any(a =>

                    a.AssignmentID != excludedAssignmentID &&

                    a.VehicleID == vehicleID &&

                    (a.EndDate == null ||
                     a.EndDate > startDate));

            if (vehicleAssigned)
            {
                MessageBox.Show(
                    "The selected vehicle has an existing or overlapping assignment.",
                    "Vehicle Already Assigned",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK DRIVER AVAILABILITY

            bool driverAssigned =
                OneFiDiRoad.Assignments.Any(a =>

                    a.AssignmentID != excludedAssignmentID &&

                    a.DriverID == driverID &&

                    (a.EndDate == null ||
                     a.EndDate > startDate));

            if (driverAssigned)
            {
                MessageBox.Show(
                    "The selected driver has an existing or overlapping assignment.",
                    "Driver Already Assigned",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }
        private bool HasRelatedOperationalRecords(
            Assignment assignment)
        {
            // CHECK TRIP RECORDS

            bool hasTrips = OneFiDiRoad.Trips.Any(t =>

                t.VehicleID == assignment.VehicleID &&

                t.DriverID == assignment.DriverID &&

                t.TripDate >= assignment.StartDate);


            // CHECK FUEL RECORDS

            bool hasFuelRecords = OneFiDiRoad.Fuels.Any(f =>

                f.VehicleID == assignment.VehicleID &&

                f.DriverID == assignment.DriverID &&

                f.FuelDate >= assignment.StartDate);


            // CHECK INCIDENT RECORDS

            bool hasIncidents = OneFiDiRoad.Incidents.Any(i =>

                i.VehicleID == assignment.VehicleID &&

                i.DriverID == assignment.DriverID &&

                i.IncidentDate >= assignment.StartDate);


            return hasTrips ||
                   hasFuelRecords ||
                   hasIncidents;
        }

        private bool HasOperationalRecordsAfterEndDate(
            Assignment assignment,
            DateTime endDate)
        {
            // INCLUDE THE ENTIRE END DATE

            DateTime nextDay =
                endDate.Date.AddDays(1);


            // CHECK TRIP RECORDS

            bool hasTrips = OneFiDiRoad.Trips.Any(t =>

                t.VehicleID == assignment.VehicleID &&

                t.DriverID == assignment.DriverID &&

                t.TripDate >= assignment.StartDate &&

                t.TripDate >= nextDay);


            // CHECK FUEL RECORDS

            bool hasFuelRecords = OneFiDiRoad.Fuels.Any(f =>

                f.VehicleID == assignment.VehicleID &&

                f.DriverID == assignment.DriverID &&

                f.FuelDate >= assignment.StartDate &&

                f.FuelDate >= nextDay);


            // CHECK INCIDENT RECORDS

            bool hasIncidents = OneFiDiRoad.Incidents.Any(i =>

                i.VehicleID == assignment.VehicleID &&

                i.DriverID == assignment.DriverID &&

                i.IncidentDate >= assignment.StartDate &&

                i.IncidentDate >= nextDay);


            return hasTrips ||
                   hasFuelRecords ||
                   hasIncidents;
        }


        //================================================================
        // COMBOBOX DATA LOADING
        //================================================================
        private void LoadAvailableVehicles(int? includedVehicleID = null)
             {
            try
            {
                var vehicles = OneFiDiRoad.Vehicles
                    .AsNoTracking()

                    .Where(v =>

                        v.VehicleID == includedVehicleID ||

                        (v.Status == "Active" &&

                        !OneFiDiRoad.Assignments.Any(a =>
                            a.VehicleID == v.VehicleID &&
                            a.EndDate == null)))

                    .OrderBy(v => v.RegistrationNumber)

                    .Select(v => new
                    {
                        v.VehicleID,

                        DisplayName =
                            v.RegistrationNumber + " - " +
                            v.Make + " " +
                            v.Model
                    })

                    .ToList();


                CB_Vehicle.DataSource = null;

                CB_Vehicle.DisplayMember = "DisplayName";

                CB_Vehicle.ValueMember = "VehicleID";

                CB_Vehicle.DataSource = vehicles;

                CB_Vehicle.SelectedIndex = -1;


                // Select existing assigned vehicle

                if (includedVehicleID.HasValue)
                {
                    CB_Vehicle.SelectedValue =
                        includedVehicleID.Value;
                }
            }
            catch (Exception ex)
            {
                CB_Vehicle.DataSource = null;

                MessageBox.Show(
                    "Error loading vehicles:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
            private void LoadAvailableDrivers(int? includedDriverID = null)
             {
            try
            {
                DateTime today = DateTime.Today;

                var drivers = OneFiDiRoad.Drivers
                    .AsNoTracking()

                    .Where(d =>

                        d.DriverID == includedDriverID ||

                        (d.Status == "Active" &&

                        d.LicenceExpiryDate >= today &&

                        !OneFiDiRoad.Assignments.Any(a =>
                            a.DriverID == d.DriverID &&
                            a.EndDate == null)))

                    .OrderBy(d => d.FirstName)

                    .ThenBy(d => d.LastName)

                    .Select(d => new
                    {
                        d.DriverID,

                        DisplayName =
                            d.FirstName + " " +
                            d.LastName + " - " +
                            d.LicenceNumber
                    })

                    .ToList();


                CB_Driver.DataSource = null;

                CB_Driver.DisplayMember = "DisplayName";

                CB_Driver.ValueMember = "DriverID";

                CB_Driver.DataSource = drivers;

                CB_Driver.SelectedIndex = -1;


                // Select existing assigned driver

                if (includedDriverID.HasValue)
                {
                    CB_Driver.SelectedValue =
                        includedDriverID.Value;
                }
            }
            catch (Exception ex)
            {
                CB_Driver.DataSource = null;

                MessageBox.Show(
                    "Error loading drivers:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadAssignmentOptions()
        {
            LoadAvailableVehicles();

            LoadAvailableDrivers();
        }

        //================================================================
        // DATAGRIDVIEW DATA LOADING
        //================================================================

        public void PopulateDataGrid(string searchText = "")
        {
            try
            {
                searchText = (searchText ?? string.Empty)
                    .Trim()
                    .ToLower();

                // RETRIEVE ASSIGNMENT RECORDS

                var query =
                    from a in OneFiDiRoad.Assignments.AsNoTracking()

                    join v in OneFiDiRoad.Vehicles
                        on a.VehicleID equals v.VehicleID

                    join d in OneFiDiRoad.Drivers
                        on a.DriverID equals d.DriverID

                    join u in OneFiDiRoad.Users
                        on a.AssignedBy equals (int?)u.UserID
                        into assignedUsers

                    from u in assignedUsers.DefaultIfEmpty()

                    select new
                    {
                        a.AssignmentID,

                        a.VehicleID,

                        a.DriverID,

                        a.AssignedBy,

                        v.RegistrationNumber,

                        v.Make,

                        v.Model,

                        d.FirstName,

                        d.LastName,

                        DriverName =
                            d.FirstName + " " + d.LastName,

                        d.LicenceNumber,

                        a.StartDate,

                        a.EndDate,

                        AssignedByName =
                            u == null ? "N/A" : u.UserName,

                        Status =
                            a.EndDate == null
                                ? "Open"
                                : "Ended"
                    };


                // STAFF FILTER
                // Staff users can only see their own driver assignments.

                if (currentUserRole.Equals(
                    "Staff",
                    StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(a =>
                        a.FirstName == currentUserFirstName &&
                        a.LastName == currentUserLastName);
                }


                // APPLY SEARCH FILTER

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    if (searchText == "open")
                    {
                        query = query.Where(a =>
                            a.EndDate == null);
                    }
                    else if (searchText == "ended")
                    {
                        query = query.Where(a =>
                            a.EndDate != null);
                    }
                    else
                    {
                        query = query.Where(a =>

                            a.RegistrationNumber
                                .ToLower().Contains(searchText) ||

                            a.Make
                                .ToLower().Contains(searchText) ||

                            a.Model
                                .ToLower().Contains(searchText) ||

                            (a.Make + " " + a.Model)
                                .ToLower().Contains(searchText) ||

                            a.DriverName
                                .ToLower().Contains(searchText) ||

                            a.LicenceNumber
                                .ToLower().Contains(searchText) ||

                            a.AssignedByName
                                .ToLower().Contains(searchText) ||

                            a.Status
                                .ToLower().Contains(searchText));
                    }
                }


                // ORDER AND DISPLAY RECORDS

                var assignments = query
                    .OrderByDescending(a => a.StartDate)
                    .ToList();

                DGV_Assignments.DataSource = assignments;

                FormatAssignmentGrid();

                // Update record count if applicable
                // Keep your existing count-label logic here.
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading assignments:\n" + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        //================================================================
        // SEARCH ASSIGNMENTS
        //================================================================

        private void SearchAssignments(string searchText)
        {
            // CLEAR PREVIOUS ASSIGNMENT SELECTION

            ClearAssignmentFields(false);


            // LOAD MATCHING ASSIGNMENTS

            PopulateDataGrid(searchText);
        }

        private void FormatAssignmentGrid()
        {
            if (DGV_Assignments.Columns.Count == 0)
                return;


            // HIDE INTERNAL ID COLUMNS

            DGV_Assignments.Columns["AssignmentID"]
                .Visible = false;

            DGV_Assignments.Columns["VehicleID"]
                .Visible = false;

            DGV_Assignments.Columns["DriverID"]
                .Visible = false;

            DGV_Assignments.Columns["AssignedBy"]
                .Visible = false;

            DGV_Assignments.Columns["FirstName"]
                .Visible = false;

            DGV_Assignments.Columns["LastName"]
                .Visible = false;


            // COLUMN HEADERS

            DGV_Assignments.Columns["RegistrationNumber"]
                .HeaderText = "Registration Number";

            DGV_Assignments.Columns["Make"]
                .HeaderText = "Vehicle Make";

            DGV_Assignments.Columns["Model"]
                .HeaderText = "Vehicle Model";

            DGV_Assignments.Columns["DriverName"]
                .HeaderText = "Driver Name";

            DGV_Assignments.Columns["LicenceNumber"]
                .HeaderText = "Licence Number";

            DGV_Assignments.Columns["StartDate"]
                .HeaderText = "Start Date";

            DGV_Assignments.Columns["EndDate"]
                .HeaderText = "End Date";

            DGV_Assignments.Columns["AssignedByName"]
                .HeaderText = "Assigned By";

            DGV_Assignments.Columns["Status"]
                .HeaderText = "Assignment Status";


            // DATE FORMATTING

            DGV_Assignments.Columns["StartDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            DGV_Assignments.Columns["EndDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";


            // NULL VALUE FORMATTING

            DGV_Assignments.Columns["EndDate"]
                .DefaultCellStyle.NullValue = "Not Ended";

            DGV_Assignments.Columns["AssignedByName"]
                .DefaultCellStyle.NullValue = "N/A";


            // STATUS FORMATTING

            DGV_Assignments.Columns["Status"]
                .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

            DGV_Assignments.Columns["Status"]
                .MinimumWidth = 110;

            DGV_Assignments.AutoSizeColumnsMode =
               DataGridViewAutoSizeColumnsMode.Fill;
        }

        //================================================================
        // DATAGRIDVIEW EVENTS
        //================================================================

        private void DGV_Assignments_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // Ignore column headers and invalid rows

            if (e.RowIndex < 0 ||
                e.RowIndex >= DGV_Assignments.Rows.Count)
            {
                return;
            }

            try
            {
                DataGridViewRow row =
                    DGV_Assignments.Rows[e.RowIndex];


                // Retrieve selected AssignmentID

                selectedAssignmentID =
                    Convert.ToInt32(
                        row.Cells["AssignmentID"].Value);


                // Retrieve VehicleID

                int vehicleID =
                    Convert.ToInt32(
                        row.Cells["VehicleID"].Value);


                // Retrieve DriverID

                int driverID =
                    Convert.ToInt32(
                        row.Cells["DriverID"].Value);


                // Load and select assigned vehicle

                LoadAvailableVehicles(vehicleID);


                // Load and select assigned driver

                LoadAvailableDrivers(driverID);


                // Populate Start Date

                DTP_StartDate.Value =
                    Convert.ToDateTime(
                        row.Cells["StartDate"].Value);


                // Retrieve End Date

                object endDate =
                    row.Cells["EndDate"].Value;


                if (endDate == null ||
                    endDate == DBNull.Value)
                {
                    DTP_EndDate.Value = DateTime.Today;

                    DTP_EndDate.Checked = false;

                    selectedAssignmentIsOpen = true;
                }
                else
                {
                    DTP_EndDate.Value =
                        Convert.ToDateTime(endDate);

                    DTP_EndDate.Checked = true;

                    selectedAssignmentIsOpen = false;
                }


                // Populate original assigned-by username

                TB_AssignedBy.Text =
                    Convert.ToString(
                        row.Cells["AssignedByName"].Value);


                // Ensure ComboBox records loaded correctly

                if (CB_Vehicle.SelectedIndex == -1 ||
                    CB_Driver.SelectedIndex == -1)
                {
                    ClearAssignmentFields(false);

                    return;
                }


                // Update management buttons

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                ClearAssignmentFields(false);

                MessageBox.Show(
                    "Error selecting assignment:\n" +
                    ex.GetBaseException().Message,

                    "Selection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //================================================================
        // ASSIGNMENT STATUS FORMATTING
        //================================================================

        private void DGV_Assignments_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            // IGNORE INVALID CELLS

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;


            // VERIFY STATUS COLUMN

            if (DGV_Assignments.Columns[e.ColumnIndex].Name
                != "Status")
            {
                return;
            }


            // VERIFY CELL VALUE

            if (e.Value == null || e.Value == DBNull.Value)
                return;


            string status = e.Value.ToString();


            // RESET DEFAULT COLOURS

            e.CellStyle.BackColor =
                DGV_Assignments.DefaultCellStyle.BackColor;

            e.CellStyle.ForeColor =
                DGV_Assignments.DefaultCellStyle.ForeColor;


            // APPLY STATUS COLOURS

            switch (status)
            {
                case "Open":

                    e.CellStyle.BackColor = System.Drawing.Color.Honeydew;

                    e.CellStyle.ForeColor = System.Drawing.Color.DarkGreen;

                    e.CellStyle.SelectionBackColor = System.Drawing.Color.Honeydew;

                    e.CellStyle.SelectionForeColor = System.Drawing.Color.DarkGreen;

                    break;


                case "Ended":

                    e.CellStyle.BackColor = System.Drawing.Color.Gainsboro;

                    e.CellStyle.ForeColor = System.Drawing.Color.DimGray;

                    e.CellStyle.SelectionBackColor = System.Drawing.Color.Gainsboro;

                    e.CellStyle.SelectionForeColor = System.Drawing.Color.DimGray;

                    break;
            }


            // CENTRE STATUS TEXT

            e.CellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        //================================================================
        // SEARCH EVENTS
        //================================================================

        private void TB_Search_TextChanged(
    object sender, EventArgs e)
        {
            if (!assignmentControlsReady)
                return;

            SearchAssignments(TB_Search.Text);
        }


        //================================================================
        // BUTTON EVENTS
        //================================================================

        private void BTN_AssignDriver_Click(
            object sender, EventArgs e)
        {
            // Prevent inserting while viewing an assignment

            if (selectedAssignmentID != 0)
            {
                MessageBox.Show(
                    "Please clear the selected assignment first.",
                    "Assignment Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // Validate input fields

            if (!ValidateAssignmentFields())
                return;


            Assignment assignment = null;

            try
            {
                // Retrieve selected values

                int vehicleID =
                    Convert.ToInt32(CB_Vehicle.SelectedValue);

                int driverID =
                    Convert.ToInt32(CB_Driver.SelectedValue);

                DateTime startDate =
                    DTP_StartDate.Value.Date;


                // Confirm assignment

                DialogResult result = MessageBox.Show(

                    "Are you sure you want to create this assignment?\n\n" +

                    "Vehicle: " + CB_Vehicle.Text + "\n" +

                    "Driver: " + CB_Driver.Text + "\n" +

                    "Start Date: " +
                    startDate.ToString("dd/MM/yyyy") + "\n" +

                    "Assigned By: " + currentUserName,

                    "Confirm Assignment",

                    MessageBoxButtons.YesNo,

                    MessageBoxIcon.Question,

                    MessageBoxDefaultButton.Button2);


                if (result != DialogResult.Yes)
                    return;


                // Begin database transaction

                using (var transaction =
                    OneFiDiRoad.Database.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    // Recheck availability before saving

                    if (!ValidateAssignmentAvailability(
                        vehicleID,
                        driverID,
                        startDate))
                    {
                        transaction.Rollback();

                        return;
                    }


                    // Create assignment record

                    assignment = new Assignment
                    {
                        VehicleID = vehicleID,

                        DriverID = driverID,

                        AssignedBy = currentUserID.Value,

                        StartDate = startDate,

                        EndDate = null
                    };


                    // Save assignment

                    OneFiDiRoad.Assignments.Add(assignment);

                    OneFiDiRoad.SaveChanges();


                    // RETRIEVE DRIVER INFORMATION SEPARATELY

                    var driver = OneFiDiRoad.Drivers
                        .Where(d => d.DriverID == driverID)
                        .Select(d => new
                        {
                            d.FirstName,
                            d.LastName,
                            d.Email
                        })
                        .FirstOrDefault();


                    // SEND EMAIL

                    if (driver != null && !string.IsNullOrWhiteSpace(driver.Email))
                    {
                        string driverName = driver.FirstName;

                        string locationFrom = "Assignments";

                        Task sendEmail = EmailSender.SendEmail(driverName, driver.Email, locationFrom);


                    }
                        // Commit transaction

                        transaction.Commit();
                    
                }
            }
            catch (DbUpdateException ex)
            {
                if (assignment != null)
                {
                    OneFiDiRoad.Entry(assignment).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Unable to save assignment:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            catch (Exception ex)
            {
                if (assignment != null)
                {
                    OneFiDiRoad.Entry(assignment).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Error creating assignment:\n" +
                    ex.GetBaseException().Message,

                    "Assignment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }


            // Display success message

            MessageBox.Show(
                "Driver assigned to vehicle successfully!",

                "Assignment Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);


            // Refresh interface

            RefreshAssignments();
        }

        private bool ValidateAssignmentFields()
        {
            // VALIDATE VEHICLE

            if (CB_Vehicle.SelectedIndex == -1 ||
                CB_Vehicle.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a vehicle.",
                    "Vehicle Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                CB_Vehicle.Focus();

                return false;
            }


            // VALIDATE DRIVER

            if (CB_Driver.SelectedIndex == -1 ||
                CB_Driver.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a driver.",
                    "Driver Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                CB_Driver.Focus();

                return false;
            }


            // VALIDATE LOGGED-IN USER

            if (!currentUserID.HasValue)
            {
                MessageBox.Show(
                    "Unable to identify the logged-in user.",
                    "User Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VALIDATE START DATE

            if (DTP_StartDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "The assignment start date cannot be in the future.",
                    "Invalid Start Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DTP_StartDate.Focus();

                return false;
            }


            return true;
        }



        private void BTN_UpdateAssignment_Click(
            object sender, EventArgs e)
        {
            // VERIFY ASSIGNMENT SELECTION

            if (selectedAssignmentID <= 0)
            {
                MessageBox.Show(
                    "Please select an assignment to update.",
                    "No Assignment Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // PREVENT UPDATING ENDED ASSIGNMENTS

            if (!selectedAssignmentIsOpen)
            {
                MessageBox.Show(
                    "Ended assignments cannot be modified.",
                    "Update Restricted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // VALIDATE INPUT FIELDS

            if (!ValidateAssignmentFields())
                return;


            Assignment assignment = null;

            try
            {
                // RETRIEVE SELECTED VALUES

                int vehicleID =
                    Convert.ToInt32(CB_Vehicle.SelectedValue);

                int driverID =
                    Convert.ToInt32(CB_Driver.SelectedValue);

                DateTime startDate =
                    DTP_StartDate.Value.Date;


                // CONFIRM UPDATE

                DialogResult result = MessageBox.Show(

                    "Are you sure you want to update this assignment?\n\n" +

                    "Vehicle: " + CB_Vehicle.Text + "\n" +

                    "Driver: " + CB_Driver.Text + "\n" +

                    "Start Date: " +
                    startDate.ToString("dd/MM/yyyy"),

                    "Confirm Assignment Update",

                    MessageBoxButtons.YesNo,

                    MessageBoxIcon.Question,

                    MessageBoxDefaultButton.Button2);


                if (result != DialogResult.Yes)
                    return;


                // BEGIN DATABASE TRANSACTION

                using (var transaction =
                    OneFiDiRoad.Database.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    // RETRIEVE EXISTING ASSIGNMENT

                    assignment = OneFiDiRoad.Assignments
                        .FirstOrDefault(a =>
                            a.AssignmentID ==
                            selectedAssignmentID);


                    if (assignment == null)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "The selected assignment no longer exists.",
                            "Assignment Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }


                    // RELOAD CURRENT DATABASE VALUES

                    OneFiDiRoad.Entry(assignment).Reload();


                    // VERIFY ASSIGNMENT IS STILL OPEN

                    if (assignment.EndDate != null)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "This assignment has already ended.",
                            "Update Restricted",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }


                    // CHECK WHETHER VALUES HAVE CHANGED

                    bool hasChanges =

                        assignment.VehicleID != vehicleID ||

                        assignment.DriverID != driverID ||

                        assignment.StartDate.Date != startDate;


                    if (!hasChanges)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "No changes were made to the assignment.",
                            "No Changes",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        return;
                    }


                    // PROTECT OPERATIONAL RECORDS

                    if (HasRelatedOperationalRecords(assignment))
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "This assignment has related trip, fuel " +
                            "or incident records.\n\n" +

                            "Please end the current assignment " +
                            "and create a new assignment instead.",

                            "Update Restricted",

                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }


                    // VALIDATE AVAILABILITY

                    if (!ValidateAssignmentAvailability(
                        vehicleID,
                        driverID,
                        startDate,
                        selectedAssignmentID))
                    {
                        transaction.Rollback();

                        return;
                    }


                    // UPDATE ASSIGNMENT PROPERTIES

                    assignment.VehicleID = vehicleID;

                    assignment.DriverID = driverID;

                    assignment.StartDate = startDate;


                    // AssignedBy remains unchanged.
                    // EndDate remains unchanged.


                    // SAVE DATABASE CHANGES

                    OneFiDiRoad.SaveChanges();


                    // COMMIT TRANSACTION

                    transaction.Commit();
                }
            }
            catch (DbUpdateException ex)
            {
                if (assignment != null)
                {
                    OneFiDiRoad.Entry(assignment).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Unable to update assignment:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            catch (Exception ex)
            {
                if (assignment != null)
                {
                    OneFiDiRoad.Entry(assignment).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Error updating assignment:\n" +
                    ex.GetBaseException().Message,

                    "Assignment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }


            // DISPLAY SUCCESS MESSAGE

            MessageBox.Show(
                "Assignment updated successfully!",

                "Update Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);


            // REFRESH INTERFACE

            RefreshAssignments();
        }
        private void BTN_EndAssignment_Click(
            object sender, EventArgs e)
        {
            // VALIDATE INPUT FIELDS

            if (!ValidateEndAssignmentFields())
                return;


            DateTime endDate =
                DTP_EndDate.Value.Date;


            // CONFIRM END ASSIGNMENT

            DialogResult result = MessageBox.Show(

                "Are you sure you want to end this assignment?\n\n" +

                "End Date: " +
                endDate.ToString("dd/MM/yyyy") + "\n\n" +

                "The saved assignment will be ended. " +

                "Any unsaved changes to the vehicle, " +
                "driver or start date will not be saved.\n\n" +

                "The assignment history will be preserved.",

                "Confirm End Assignment",

                MessageBoxButtons.YesNo,

                MessageBoxIcon.Question,

                MessageBoxDefaultButton.Button2);


            if (result != DialogResult.Yes)
                return;


            Assignment assignment = null;

            try
            {
                // BEGIN DATABASE TRANSACTION

                using (var transaction =
                    OneFiDiRoad.Database.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    // VERIFY LOGGED-IN USER

                    bool validUser =
                        OneFiDiRoad.Users.Any(u =>

                            u.UserID == currentUserID.Value &&

                            u.IsActive == true);

                    if (!validUser)
                    {
                        throw new InvalidOperationException(
                            "The logged-in user is invalid or inactive.");
                    }


                    // RETRIEVE EXISTING ASSIGNMENT

                    assignment = OneFiDiRoad.Assignments
                        .FirstOrDefault(a =>

                            a.AssignmentID ==
                            selectedAssignmentID);


                    if (assignment == null)
                    {
                        throw new InvalidOperationException(
                            "The selected assignment no longer exists.");
                    }


                    // RELOAD CURRENT DATABASE VALUES

                    OneFiDiRoad.Entry(assignment).Reload();


                    // VERIFY ASSIGNMENT IS STILL OPEN

                    if (assignment.EndDate != null)
                    {
                        throw new InvalidOperationException(
                            "This assignment has already ended.");
                    }


                    // VALIDATE AGAINST SAVED START DATE

                    if (endDate < assignment.StartDate.Date)
                    {
                        throw new InvalidOperationException(
                            "The end date cannot be before " +
                            "the assignment start date.");
                    }


                    // PROTECT OPERATIONAL RECORDS

                    if (HasOperationalRecordsAfterEndDate(
                        assignment, endDate))
                    {
                        throw new InvalidOperationException(

                            "Trip, fuel or incident records exist " +
                            "after the selected end date.\n\n" +

                            "Please select an appropriate end date.");
                    }


                    // END THE ASSIGNMENT

                    assignment.EndDate = endDate;


                    // SAVE DATABASE CHANGES

                    OneFiDiRoad.SaveChanges();


                    // COMMIT TRANSACTION

                    transaction.Commit();
                }
            }
            catch (InvalidOperationException ex)
            {
                if (assignment != null)
                {
                    OneFiDiRoad.Entry(assignment).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    ex.Message,

                    "End Assignment Restricted",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            catch (DbUpdateException ex)
            {
                if (assignment != null)
                {
                    OneFiDiRoad.Entry(assignment).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Unable to end assignment:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            catch (Exception ex)
            {
                if (assignment != null)
                {
                    OneFiDiRoad.Entry(assignment).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Error ending assignment:\n" +
                    ex.GetBaseException().Message,

                    "Assignment Error",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }


            // DISPLAY SUCCESS MESSAGE

            MessageBox.Show(
                "Assignment ended successfully!",

                "Assignment Ended",

                MessageBoxButtons.OK,
                MessageBoxIcon.Information);


            // REFRESH INTERFACE

            RefreshAssignments();
        }

        //================================================================
        // CLEAR ASSIGNMENT
        //================================================================

        private void BTN_Clear_Click(
            object sender, EventArgs e)
        {
            // CLEAR SEARCH IF ACTIVE

            if (!string.IsNullOrEmpty(TB_Search.Text))
            {
                TB_Search.Clear();

                CB_Vehicle.Focus();
            }
            else
            {
                ClearAssignmentFields();
            }
        }

        //================================================================
        // REFRESH ASSIGNMENTS
        //================================================================

        private void BTN_Refresh_Click(
    object sender, EventArgs e)
        {
            RefreshAssignments();
        }
       
        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(PL_AssignmentHead);
            Theme.StylePanelBorders(panel2);
            Theme.StylePanelBorders(panel3);
            Theme.StylePanelBorders(panel4);
            Theme.StylePanelBorders(panel5);
            Theme.StylePanelBorders(panel6);

        }
    }
}
