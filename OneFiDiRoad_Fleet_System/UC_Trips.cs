using OneFiDiRoad_Fleet_System;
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

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_Trips : UserControl
    {
        // CLASS VARIABLES

        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;

        private int selectedTripID = 0;
        private Trip originalSelectedTrip = null;

        private bool tripControlsReady = false;

        private bool isLoadingTripOptions = false;
        private int? currentUserID = null;
        private string currentUserName = string.Empty;
        private string currentUserRole = string.Empty;
        private string currentUserFirstName = string.Empty;
        private string currentUserLastName = string.Empty;


        // CONSTRUCTOR
        public UC_Trips()
        {
            InitializeComponent();

            // PREVENT DATABASE ACCESS IN DESIGNER

            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime || DesignMode)
            {
                return;
            }

            // INITIALIZE ENTITY FRAMEWORK

            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            // DISPOSE DATABASE CONTEXT

            this.Disposed += (sender, e) =>
            {
                OneFiDiRoad.Dispose();
            };

            // APPLY SHARED APPLICATION THEME

            Theme.ApplyTheme(this);

            Theme.StyleDataGridView(DGV_Trips);
            PanelBorderStyle();


            this.BackColor =
                Theme.ColorTheme.SecondaryBackground2;

            // INITIALIZE TRIP CONTROLS

            InitializeTripControls();

            // INITIALIZE BUTTON STATES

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

            UpdateButtonStates();

            if (OneFiDiRoad != null && tripControlsReady)
            {
                PopulateDataGrid(TB_Search.Text);
            }

        }


        //================================================================
        // INITIALIZE TRIP CONTROLS
        //================================================================

        private void InitializeTripControls()
        {
            // VEHICLE COMBOBOX

            CB_Vehicle.DropDownStyle =
                ComboBoxStyle.DropDownList;

            CB_Vehicle.SelectedIndex = -1;


            // DRIVER COMBOBOX

            CB_Driver.DropDownStyle =
                ComboBoxStyle.DropDownList;

            CB_Driver.SelectedIndex = -1;

            CB_Driver.Enabled = false;


            // TRIP DATE

            DTP_TripDate.Format =
                DateTimePickerFormat.Custom;

            DTP_TripDate.CustomFormat = "dd/MM/yyyy";

            DTP_TripDate.ShowCheckBox = false;

            DTP_TripDate.MaxDate = DateTime.Today;

            DTP_TripDate.Value = DateTime.Today;


            // DESTINATION

            TB_Destination.Clear();
            TB_Destination.MaxLength = 100;

            // PURPOSE

            TB_Purpose.Clear();
            TB_Purpose.MaxLength = 255;

            // START ODOMETER

            NUD_StartOdometerKm.Minimum = 0;

            NUD_StartOdometerKm.Maximum = 9999999999.99M;

            NUD_StartOdometerKm.DecimalPlaces = 2;

            NUD_StartOdometerKm.ThousandsSeparator = true;

            NUD_StartOdometerKm.Increment = 1;

            NUD_StartOdometerKm.Value = 0;


            // END ODOMETER

            NUD_EndOdometerKm.Minimum = 0;

            NUD_EndOdometerKm.Maximum = 9999999999.99M;

            NUD_EndOdometerKm.DecimalPlaces = 2;

            NUD_EndOdometerKm.ThousandsSeparator = true;

            NUD_EndOdometerKm.Increment = 1;

            NUD_EndOdometerKm.Value = 0;


            // DISTANCE TRAVELLED

            TB_DistanceKm.ReadOnly = true;

            TB_DistanceKm.TabStop = false;

            TB_DistanceKm.Text = "0.00";


            // SEARCH

            TB_Search.Clear();

            TB_Search.MaxLength = 100;


            // DATAGRIDVIEW CONFIGURATION

            DGV_Trips.ReadOnly = true;

            DGV_Trips.AllowUserToAddRows = false;

            DGV_Trips.AllowUserToDeleteRows = false;

            DGV_Trips.AllowUserToResizeRows = false;

            DGV_Trips.MultiSelect = false;

            DGV_Trips.AutoGenerateColumns = true;

            DGV_Trips.RowHeadersVisible = false;

            DGV_Trips.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DGV_Trips.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;


            // TRIP COUNT

            //LB_TripCount.Text = "Total Trips: 0";


            // RESET SELECTED TRIP

            selectedTripID = 0;
        }

        //================================================================
        // UPDATE BUTTON STATES
        //================================================================

        private void UpdateButtonStates()
        {
            bool isStaff = string.Equals(
                currentUserRole,
                "Staff",
                StringComparison.OrdinalIgnoreCase);

            bool tripSelected = selectedTripID > 0;

            // MANAGEMENT BUTTONS

            BTN_AddTrip.Enabled =
                !isStaff && !tripSelected;

            BTN_UpdateTrip.Enabled =
                !isStaff && tripSelected;

            BTN_Clear.Enabled = true;

            BTN_Refresh.Enabled = true;

            // INPUT CONTROLS

            CB_Vehicle.Enabled = !isStaff && !tripSelected;

            CB_Driver.Enabled = false;

            DTP_TripDate.Enabled = !isStaff && !tripSelected;

            TB_Destination.Enabled = !isStaff;

            TB_Purpose.Enabled = !isStaff;

            NUD_StartOdometerKm.Enabled = !isStaff;

            NUD_EndOdometerKm.Enabled = !isStaff;

            // DISTANCE REMAINS READ-ONLY

            TB_DistanceKm.ReadOnly = true;
        }



        //================================================================
        // COMBOBOX DATA LOADING
        //================================================================


        private void LoadAvailableVehicles(int? includedVehicleID = null)
        {
            bool previousLoadingState = isLoadingTripOptions;
            isLoadingTripOptions = true;

            try
            {
                DateTime tripDate = DTP_TripDate.Value.Date;

                // Retrieve vehicles with valid assignments
                var vehicles = OneFiDiRoad.Vehicles
                    .AsNoTracking()
                    .Where(v =>
                        (includedVehicleID.HasValue &&
                         v.VehicleID == includedVehicleID.Value) ||

                        OneFiDiRoad.Assignments.Any(a =>
                            a.VehicleID == v.VehicleID &&
                            a.StartDate <= tripDate &&
                            (a.EndDate == null || a.EndDate >= tripDate)))
                    .OrderBy(v => v.RegistrationNumber)
                    .Select(v => new
                    {
                        v.VehicleID,
                        DisplayName = v.RegistrationNumber + " - " +
                                      v.Make + " " +
                                      v.Model
                    })
                    .ToList();

                // Reset ComboBox
                CB_Vehicle.DataSource = null;
                CB_Vehicle.DisplayMember = "DisplayName";
                CB_Vehicle.ValueMember = "VehicleID";

                // Bind the actual vehicle records
                CB_Vehicle.DataSource = vehicles;
                CB_Vehicle.SelectedIndex = -1;

                // Restore vehicle when editing an existing trip
                if (includedVehicleID.HasValue)
                {
                    CB_Vehicle.SelectedValue = includedVehicleID.Value;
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
            finally
            {
                isLoadingTripOptions = previousLoadingState;
            }

            // Load the driver after vehicle binding is complete
            LoadAssignedDrivers();
        }


        //================================================================
        // LOAD ASSIGNED DRIVER
        //================================================================

        private void LoadAssignedDrivers()
        {
            CB_Driver.DataSource = null;
            CB_Driver.SelectedIndex = -1;
            CB_Driver.Enabled = false;

            if (CB_Vehicle.SelectedIndex < 0 ||
                CB_Vehicle.SelectedValue == null ||
                CB_Vehicle.SelectedValue is DataRowView)
            {
                return;
            }

            try
            {
                int vehicleID;

                if (!int.TryParse(
                    Convert.ToString(CB_Vehicle.SelectedValue),
                    out vehicleID))
                {
                    return;
                }

                DateTime tripDate = DTP_TripDate.Value.Date;

                var drivers =
                    (from a in OneFiDiRoad.Assignments.AsNoTracking()
                     join d in OneFiDiRoad.Drivers.AsNoTracking()
                         on a.DriverID equals d.DriverID
                     where a.VehicleID == vehicleID &&
                           a.StartDate <= tripDate &&
                           (a.EndDate == null || a.EndDate >= tripDate)
                     select new
                     {
                         d.DriverID,
                         DisplayName = d.FirstName + " " +
                                       d.LastName + " - " +
                                       d.LicenceNumber
                     })
                    .Distinct()
                    .ToList();

                if (drivers.Count == 0)
                {
                    MessageBox.Show(
                        "No driver assignment was found for this vehicle " +
                        "on the selected trip date.",
                        "No Driver Assignment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (drivers.Count > 1)
                {
                    MessageBox.Show(
                        "Multiple drivers were found for this vehicle " +
                        "on the selected date. Please review your assignments.",
                        "Assignment Conflict",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                CB_Driver.DisplayMember = "DisplayName";
                CB_Driver.ValueMember = "DriverID";
                CB_Driver.DataSource = drivers;
                CB_Driver.SelectedIndex = 0;
                CB_Driver.Enabled = false;
            }
            catch (Exception ex)
            {
                CB_Driver.DataSource = null;
                CB_Driver.Enabled = false;

                MessageBox.Show(
                    "Error loading assigned driver:\n" +
                    ex.GetBaseException().Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }




        //================================================================
        // POPULATE AND SEARCH TRIPS DATAGRIDVIEW
        //================================================================

        private void PopulateDataGrid(string searchText = "")
        {
            try
            {
                searchText = (searchText ?? string.Empty)
                    .Trim()
                    .ToLower();

                // RETRIEVE TRIP RECORDS

                var query =
                    from t in OneFiDiRoad.Trips.AsNoTracking()

                    join v in OneFiDiRoad.Vehicles
                        on t.VehicleID equals v.VehicleID

                    join d in OneFiDiRoad.Drivers
                        on t.DriverID equals d.DriverID

                    select new
                    {
                        t.TripID,
                        t.VehicleID,
                        t.DriverID,

                        v.RegistrationNumber,
                        v.Make,
                        v.Model,

                        d.FirstName,
                        d.LastName,

                        DriverName =
                            d.FirstName + " " + d.LastName,

                        t.TripDate,
                        t.Destination,
                        t.Purpose,
                        t.StartOdometerKm,
                        t.EndOdometerKm,
                        t.DistanceKm
                    };


                // STAFF FILTER
                // Staff users can only see their own trips.

                if (string.Equals(
                    currentUserRole,
                    "Staff",
                    StringComparison.OrdinalIgnoreCase))
                {
                    string firstName = currentUserFirstName.Trim();
                    string lastName = currentUserLastName.Trim();

                    query = query.Where(t =>
                        t.FirstName == firstName &&
                        t.LastName == lastName);
                }


                // APPLY SEARCH FILTER

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(t =>

                        t.RegistrationNumber.ToLower()
                            .Contains(searchText) ||

                        t.Make.ToLower()
                            .Contains(searchText) ||

                        t.Model.ToLower()
                            .Contains(searchText) ||

                        t.FirstName.ToLower()
                            .Contains(searchText) ||

                        t.LastName.ToLower()
                            .Contains(searchText) ||

                        t.DriverName.ToLower()
                            .Contains(searchText) ||

                        t.Destination.ToLower()
                            .Contains(searchText) ||

                        t.Purpose.ToLower()
                            .Contains(searchText));
                }


                // ORDER RECORDS

                var trips = query
                    .OrderByDescending(t => t.TripDate)
                    .ThenByDescending(t => t.TripID)
                    .ToList();


                // BIND TO DATAGRIDVIEW

                DGV_Trips.DataSource = trips;

                // FORMAT GRID

                FormatTripGrid();

                // HIDE INTERNAL NAME COLUMNS

                DGV_Trips.Columns["FirstName"].Visible = false;
                DGV_Trips.Columns["LastName"].Visible = false;

                // CLEAR AUTOMATIC SELECTION

                DGV_Trips.ClearSelection();
                DGV_Trips.CurrentCell = null;
            }
            catch (Exception ex)
            {
                DGV_Trips.DataSource = null;

                MessageBox.Show(
                    "Error loading trips:\n" +
                    ex.GetBaseException().Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //================================================================
        // FORMAT TRIPS DATAGRIDVIEW
        //================================================================

        private void FormatTripGrid()
        {
            if (DGV_Trips.Columns.Count == 0)
            {
                return;
            }


            // HIDE INTERNAL DATABASE IDS

            DGV_Trips.Columns["TripID"].Visible = false;

            DGV_Trips.Columns["VehicleID"].Visible = false;

            DGV_Trips.Columns["DriverID"].Visible = false;


            // COLUMN HEADERS

            DGV_Trips.Columns["RegistrationNumber"]
                .HeaderText = "Registration No.";

            DGV_Trips.Columns["Make"]
                .HeaderText = "Make";

            DGV_Trips.Columns["Model"]
                .HeaderText = "Model";

            DGV_Trips.Columns["DriverName"]
                .HeaderText = "Assigned Driver";

            DGV_Trips.Columns["TripDate"]
                .HeaderText = "Trip Date";

            DGV_Trips.Columns["Destination"]
                .HeaderText = "Destination";

            DGV_Trips.Columns["Purpose"]
                .HeaderText = "Purpose";

            DGV_Trips.Columns["StartOdometerKm"]
                .HeaderText = "Start Odometer (km)";

            DGV_Trips.Columns["EndOdometerKm"]
                .HeaderText = "End Odometer (km)";

            DGV_Trips.Columns["DistanceKm"]
                .HeaderText = "Distance (km)";


            // DATE FORMAT

            DGV_Trips.Columns["TripDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";


            // NUMERIC FORMATTING

            string[] numericColumns =
            {
        "StartOdometerKm",
        "EndOdometerKm",
        "DistanceKm"
    };

            foreach (string columnName in numericColumns)
            {
                DGV_Trips.Columns[columnName]
                    .DefaultCellStyle.Format = "N2";

                DGV_Trips.Columns[columnName]
                    .DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
            }


            // COLUMN WIDTHS

            DGV_Trips.Columns["RegistrationNumber"]
                .MinimumWidth = 110;

            DGV_Trips.Columns["DriverName"]
                .MinimumWidth = 130;

            DGV_Trips.Columns["Destination"]
                .MinimumWidth = 150;

            DGV_Trips.Columns["Purpose"]
                .MinimumWidth = 150;

            DGV_Trips.Columns["DistanceKm"]
                .MinimumWidth = 110;


            // GENERAL GRID SETTINGS

            DGV_Trips.ReadOnly = true;

            DGV_Trips.MultiSelect = false;

            DGV_Trips.RowHeadersVisible = false;

            DGV_Trips.AllowUserToAddRows = false;

            DGV_Trips.AllowUserToDeleteRows = false;

            DGV_Trips.AllowUserToResizeRows = false;

            DGV_Trips.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DGV_Trips.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }


        //================================================================
        // CALCULATE TRIP DISTANCE
        //================================================================

        private void CalculateDistance()
        {
            // RETRIEVE ODOMETER READINGS

            decimal startOdometer =
                NUD_StartOdometerKm.Value;

            decimal endOdometer =
                NUD_EndOdometerKm.Value;


            // VALIDATE ODOMETER READINGS

            if (endOdometer < startOdometer)
            {
                TB_DistanceKm.Text = "Invalid";

                TB_DistanceKm.ForeColor = Color.DarkRed;

                return;
            }


            // CALCULATE DISTANCE

            decimal distance =
                endOdometer - startOdometer;


            // DISPLAY CALCULATED DISTANCE

            TB_DistanceKm.Text =
                distance.ToString("N2");

            TB_DistanceKm.ForeColor = Color.DarkGreen;
        }

        //================================================================
        // VALIDATE TRIP FIELDS
        //================================================================

        private bool ValidateTripFields()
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


            // VALIDATE ASSIGNED DRIVER

            if (CB_Driver.SelectedIndex == -1 ||
                CB_Driver.SelectedValue == null)
            {
                MessageBox.Show(
                    "No valid driver is assigned to this vehicle.",
                    "Driver Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                CB_Vehicle.Focus();

                return false;
            }


            // VALIDATE TRIP DATE

            if (DTP_TripDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "The trip date cannot be in the future.",
                    "Invalid Trip Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DTP_TripDate.Focus();

                return false;
            }


            // VALIDATE DESTINATION

            if (string.IsNullOrWhiteSpace(TB_Destination.Text))
            {
                MessageBox.Show(
                    "Please enter the trip destination.",
                    "Destination Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                TB_Destination.Focus();

                return false;
            }


            // VALIDATE PURPOSE

            if (string.IsNullOrWhiteSpace(TB_Purpose.Text))
            {
                MessageBox.Show(
                    "Please enter the purpose of the trip.",
                    "Purpose Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                TB_Purpose.Focus();

                return false;
            }


            // VALIDATE NEGATIVE ODOMETER READINGS

            if (NUD_StartOdometerKm.Value < 0 ||
                NUD_EndOdometerKm.Value < 0)
            {
                MessageBox.Show(
                    "Odometer readings cannot be negative.",
                    "Invalid Odometer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VALIDATE ODOMETER SEQUENCE

            if (NUD_EndOdometerKm.Value <
                NUD_StartOdometerKm.Value)
            {
                MessageBox.Show(
                    "The ending odometer cannot be lower " +
                    "than the starting odometer.",
                    "Invalid Odometer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                NUD_EndOdometerKm.Focus();

                return false;
            }


            // PREVENT ZERO-DISTANCE TRIPS

            if (NUD_EndOdometerKm.Value ==
                NUD_StartOdometerKm.Value)
            {
                MessageBox.Show(
                    "The trip distance must be greater than zero.",
                    "Invalid Trip Distance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                NUD_EndOdometerKm.Focus();

                return false;
            }


            return true;
        }

        //================================================================
        // VALIDATE VEHICLE AND DRIVER ASSIGNMENT
        //================================================================

        private bool ValidateTripAssignment(
            int vehicleID,
            int driverID,
            DateTime tripDate)
        {
            // RETRIEVE MATCHING ASSIGNMENTS

            var assignments = OneFiDiRoad.Assignments

                .AsNoTracking()

                .Where(a =>

                    a.VehicleID == vehicleID &&

                    a.StartDate <= tripDate &&

                    (a.EndDate == null ||
                     a.EndDate >= tripDate))

                .Select(a => a.DriverID)
                .Distinct()
                .ToList();


            // VERIFY ASSIGNMENT EXISTS

            if (assignments.Count == 0)
            {
                MessageBox.Show(
                    "The selected vehicle does not have a valid " +
                    "assignment on the trip date.",
                    "Invalid Assignment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VERIFY NO ASSIGNMENT CONFLICT

            if (assignments.Count > 1)
            {
                MessageBox.Show(
                    "Multiple assignments exist for this vehicle " +
                    "on the selected trip date.",
                    "Assignment Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VERIFY ASSIGNED DRIVER

            if (assignments[0] != driverID)
            {
                MessageBox.Show(
                    "The selected driver is not assigned to " +
                    "this vehicle on the trip date.",
                    "Invalid Driver Assignment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            return true;
        }

        //================================================================
        // VALIDATE TRIP ODOMETER READINGS
        //================================================================

        private bool ValidateTripOdometer(
            int vehicleID,
            DateTime tripDate,
            decimal startOdometer,
            decimal endOdometer,
            int excludedTripID = 0)
        {
            // RETRIEVE VEHICLE

            var vehicle = OneFiDiRoad.Vehicles

                .AsNoTracking()

                .FirstOrDefault(v =>
                    v.VehicleID == vehicleID);


            // VERIFY VEHICLE EXISTS

            if (vehicle == null)
            {
                MessageBox.Show(
                    "The selected vehicle could not be found.",
                    "Vehicle Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VALIDATE AGAINST OPENING ODOMETER

            if (startOdometer < vehicle.OpeningOdometerKm)
            {
                MessageBox.Show(
                    "The starting odometer cannot be lower " +
                    "than the vehicle's opening odometer.\n\n" +

                    $"Opening Odometer: " +
                    $"{vehicle.OpeningOdometerKm:N2} km",

                    "Invalid Starting Odometer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                NUD_StartOdometerKm.Focus();

                return false;
            }


            // RETRIEVE EXISTING TRIPS

            var existingTrips = OneFiDiRoad.Trips

                .AsNoTracking()

                .Where(t =>

                    t.VehicleID == vehicleID &&

                    t.TripID != excludedTripID);


            // CHECK PREVIOUS TRIP RECORDS

            bool previousConflict = existingTrips.Any(t =>

                t.TripDate < tripDate &&

                t.EndOdometerKm > startOdometer);


            if (previousConflict)
            {
                MessageBox.Show(
                    "The starting odometer is lower than " +
                    "the ending odometer of a previous trip.",
                    "Previous Trip Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK FUTURE RECORDED TRIPS

            bool laterConflict = existingTrips.Any(t =>

                t.TripDate > tripDate &&

                t.StartOdometerKm < endOdometer);


            if (laterConflict)
            {
                MessageBox.Show(
                    "The ending odometer is higher than " +
                    "the starting odometer of a later trip.",
                    "Later Trip Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK SAME-DAY ODOMETER OVERLAP

            bool overlappingTrip = existingTrips.Any(t =>

                t.TripDate == tripDate &&

                startOdometer < t.EndOdometerKm &&

                endOdometer > t.StartOdometerKm);


            if (overlappingTrip)
            {
                MessageBox.Show(
                    "The odometer readings overlap with " +
                    "another trip recorded on the same date.",
                    "Overlapping Trip",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK PREVIOUS FUEL RECORDS

            bool previousFuelConflict = OneFiDiRoad.Fuels

                .AsNoTracking()

                .Any(f =>
                    f.VehicleID == vehicleID &&
                    f.FuelDate < tripDate &&
                    f.OdometerKm > startOdometer);

            if (previousFuelConflict)
            {
                MessageBox.Show(
                    "The starting odometer is lower than " +
                    "the odometer of a previous fuel record.",

                    "Fuel Odometer Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK LATER FUEL RECORDS

            bool laterFuelConflict = OneFiDiRoad.Fuels

                .AsNoTracking()

                .Any(f =>
                    f.VehicleID == vehicleID &&
                    f.FuelDate > tripDate &&
                    f.OdometerKm < endOdometer);

            if (laterFuelConflict)
            {
                MessageBox.Show(
                    "The ending odometer is higher than " +
                    "the odometer of a later fuel record.",

                    "Fuel Odometer Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK PREVIOUS MAINTENANCE RECORDS

            bool previousMaintenanceConflict =
                OneFiDiRoad.Maintenances

                .AsNoTracking()

                .Any(m =>
                    m.VehicleID == vehicleID &&
                    m.ServiceDate < tripDate &&
                    m.OdometerKm > startOdometer);

            if (previousMaintenanceConflict)
            {
                MessageBox.Show(
                    "The starting odometer is lower than " +
                    "the odometer of a previous maintenance record.",

                    "Maintenance Odometer Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK LATER MAINTENANCE RECORDS

            bool laterMaintenanceConflict =
                OneFiDiRoad.Maintenances

                .AsNoTracking()

                .Any(m =>
                    m.VehicleID == vehicleID &&
                    m.ServiceDate > tripDate &&
                    m.OdometerKm < endOdometer);

            if (laterMaintenanceConflict)
            {
                MessageBox.Show(
                    "The ending odometer is higher than " +
                    "the odometer of a later maintenance record.",

                    "Maintenance Odometer Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            return true;
        }

//================================================================
// VALIDATE TRIP BEFORE SAVING
//================================================================

private bool ValidateTripBeforeSave(
            int excludedTripID = 0)
        {
            // VALIDATE INPUT FIELDS

            if (!ValidateTripFields())
            {
                return false;
            }


            // RETRIEVE TRIP INFORMATION

            int vehicleID =
                Convert.ToInt32(CB_Vehicle.SelectedValue);

            int driverID =
                Convert.ToInt32(CB_Driver.SelectedValue);

            DateTime tripDate =
                DTP_TripDate.Value.Date;

            string destination =
                TB_Destination.Text.Trim();

            string purpose =
                TB_Purpose.Text.Trim();

            decimal startOdometer =
                NUD_StartOdometerKm.Value;

            decimal endOdometer =
                NUD_EndOdometerKm.Value;


            // VALIDATE ASSIGNMENT

            if (!ValidateTripAssignment(
                vehicleID,
                driverID,
                tripDate))
            {
                return false;
            }


            // CHECK DUPLICATE TRIP

            if (IsDuplicateTrip(
                vehicleID,
                driverID,
                tripDate,
                destination,
                purpose,
                startOdometer,
                endOdometer,
                excludedTripID))
            {
                MessageBox.Show(
                    "An identical trip record already exists.",
                    "Duplicate Trip",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VALIDATE ODOMETER READINGS

            if (!ValidateTripOdometer(
                vehicleID,
                tripDate,
                startOdometer,
                endOdometer,
                excludedTripID))
            {
                return false;
            }


            return true;
        }

        //================================================================
        // CLEAR TRIP FIELDS
        //================================================================

        private void ClearTripFields(bool focusVehicle = true)
        {
            isLoadingTripOptions = true;

            try
            {
                // RESET SELECTED TRIP

                selectedTripID = 0;
                originalSelectedTrip = null;

                // RESET TRIP DATE

                DTP_TripDate.MaxDate = DateTime.Today;

                DTP_TripDate.Value = DateTime.Today;


                // CLEAR TRIP INFORMATION

                TB_Destination.Clear();

                TB_Purpose.Clear();


                // RESET ODOMETER READINGS

                NUD_StartOdometerKm.Value = 0;

                NUD_EndOdometerKm.Value = 0;


                // RESET DISTANCE

                TB_DistanceKm.Text = "0.00";

                TB_DistanceKm.ForeColor = Color.DarkGreen;


                // CLEAR DRIVER

                CB_Driver.DataSource = null;

                CB_Driver.SelectedIndex = -1;

                CB_Driver.Enabled = false;
            }
            finally
            {
                isLoadingTripOptions = false;
            }


            // RELOAD AVAILABLE VEHICLES

            LoadAvailableVehicles();


            // CLEAR DATAGRIDVIEW SELECTION

            DGV_Trips.ClearSelection();

            DGV_Trips.CurrentCell = null;


            // UPDATE BUTTON STATES

            UpdateButtonStates();


            // FOCUS VEHICLE COMBOBOX

            if (focusVehicle)
            {
                CB_Vehicle.Focus();
            }
        }

        //================================================================
        // CHECK FOR DUPLICATE TRIP
        //================================================================

        private bool IsDuplicateTrip(
            int vehicleID,
            int driverID,
            DateTime tripDate,
            string destination,
            string purpose,
            decimal startOdometer,
            decimal endOdometer,
            int excludedTripID = 0)
        {
            return OneFiDiRoad.Trips

                .AsNoTracking()

                .Any(t =>

                    t.TripID != excludedTripID &&

                    t.VehicleID == vehicleID &&

                    t.DriverID == driverID &&

                    t.TripDate == tripDate &&

                    t.Destination == destination &&

                    t.Purpose == purpose &&

                    t.StartOdometerKm == startOdometer &&

                    t.EndOdometerKm == endOdometer);
        }


        //================================================================
// START ODOMETER VALUE CHANGED
//================================================================

private void NUD_StartOdometerKm_ValueChanged(
    object sender, EventArgs e)
{
    if (!tripControlsReady ||
        isLoadingTripOptions)
    {
        return;
    }

    CalculateDistance();
}


//================================================================
// END ODOMETER VALUE CHANGED
//================================================================

private void NUD_EndOdometerKm_ValueChanged(
    object sender, EventArgs e)
{
    if (!tripControlsReady ||
        isLoadingTripOptions)
    {
        return;
    }

    CalculateDistance();
}


        //================================================================
        // COMBOBOX EVENTS
        //================================================================

        private void CB_Vehicle_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            // PREVENT PREMATURE EVENT EXECUTION

            if (!tripControlsReady ||
                isLoadingTripOptions)
            {
                return;
            }


            // LOAD ASSIGNED DRIVER

            LoadAssignedDrivers();
        }

        //================================================================
        // DATE PICKER EVENTS
        //================================================================

        private void DTP_TripDate_ValueChanged(
            object sender, EventArgs e)
        {
            // PREVENT PREMATURE EVENT EXECUTION

            if (!tripControlsReady ||
                isLoadingTripOptions)
            {
                return;
            }


            // RELOAD VEHICLES FOR SELECTED DATE

            LoadAvailableVehicles();
        }

        private void UC_Trips_Load(
    object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime ||
                DesignMode ||
                OneFiDiRoad == null)
            {
                return;
            }

            // LOAD VEHICLES

            LoadAvailableVehicles();

            // LOAD TRIP RECORDS

            PopulateDataGrid();

            // UPDATE MANAGEMENT BUTTONS

            UpdateButtonStates();

            // ENABLE CONTROL EVENTS

            tripControlsReady = true;

            // INITIALIZE DISTANCE CALCULATION

            CalculateDistance();
        }


        //================================================================
        // ADD TRIP
        //================================================================

        private void BTN_AddTrip_Click(
            object sender, EventArgs e)
        {
            if (string.Equals(
           currentUserRole,
           "Staff",
           StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "You do not have permission to modify trip records. " +
                    "Please contact Management.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // PREVENT ADDING WHILE EDITING

            if (selectedTripID > 0)
            {
                MessageBox.Show(
                    "Please clear the selected trip before " +
                    "adding a new record.",
                    "Trip Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // VALIDATE INPUT FIELDS

            if (!ValidateTripFields())
            {
                return;
            }


            // RETRIEVE TRIP INFORMATION

            int vehicleID =
                Convert.ToInt32(CB_Vehicle.SelectedValue);

            int driverID =
                Convert.ToInt32(CB_Driver.SelectedValue);

            DateTime tripDate =
                DTP_TripDate.Value.Date;

            string destination =
                TB_Destination.Text.Trim();

            string purpose =
                TB_Purpose.Text.Trim();

            decimal startOdometer =
                NUD_StartOdometerKm.Value;

            decimal endOdometer =
                NUD_EndOdometerKm.Value;

            decimal distance =
                endOdometer - startOdometer;


            // CONFIRM TRIP INFORMATION

            DialogResult result = MessageBox.Show(

                "Are you sure you want to add this trip?\n\n" +

                $"Vehicle: {CB_Vehicle.Text}\n" +

                $"Driver: {CB_Driver.Text}\n" +

                $"Trip Date: {tripDate:dd/MM/yyyy}\n" +

                $"Destination: {destination}\n" +

                $"Purpose: {purpose}\n" +

                $"Start Odometer: {startOdometer:N2} km\n" +

                $"End Odometer: {endOdometer:N2} km\n" +

                $"Distance: {distance:N2} km",

                "Confirm New Trip",

                MessageBoxButtons.YesNo,

                MessageBoxIcon.Question,

                MessageBoxDefaultButton.Button2);


            if (result != DialogResult.Yes)
            {
                return;
            }


            // DECLARE TRIP ENTITY

            Trip trip = null;


            try
            {
                // BEGIN DATABASE TRANSACTION

                using (var transaction =
                    OneFiDiRoad.Database.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    // PERFORM FINAL VALIDATION

                    if (!ValidateTripBeforeSave())
                    {
                        transaction.Rollback();

                        return;
                    }


                    // CREATE NEW TRIP ENTITY

                    trip = new Trip
                    {
                        VehicleID = vehicleID,

                        DriverID = driverID,

                        TripDate = tripDate,

                        Destination = destination,

                        Purpose = purpose,

                        StartOdometerKm = startOdometer,

                        EndOdometerKm = endOdometer
                    };


                    // ADD TRIP TO ENTITY FRAMEWORK

                    OneFiDiRoad.Trips.Add(trip);


                    // SAVE DATABASE CHANGES

                    OneFiDiRoad.SaveChanges();


                    // COMMIT TRANSACTION

                    transaction.Commit();
                }
            }
            catch (DbUpdateException ex)
            {
                // REMOVE FAILED ENTITY FROM TRACKING

                if (trip != null)
                {
                    OneFiDiRoad.Entry(trip).State =
                        System.Data.Entity.EntityState.Detached;
                }


                MessageBox.Show(
                    "Unable to save the trip:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            catch (Exception ex)
            {
                // REMOVE FAILED ENTITY FROM TRACKING

                if (trip != null)
                {
                    OneFiDiRoad.Entry(trip).State =
                        System.Data.Entity.EntityState.Detached;
                }


                MessageBox.Show(
                    "An error occurred while adding the trip:\n" +
                    ex.GetBaseException().Message,

                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }


            // DISPLAY SUCCESS MESSAGE

            MessageBox.Show(
                "Trip added successfully.",

                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);


            // RESET SEARCH AND REFRESH RECORDS

                RefreshTripRecords();
            }


        //================================================================
        // SELECT TRIP FROM DATAGRIDVIEW
        //================================================================

        private void DGV_Trips_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // IGNORE COLUMN HEADER CLICKS

            if (e.RowIndex < 0)
            {
                return;
            }


            try
            {
                // RETRIEVE SELECTED ROW

                DataGridViewRow row =
                    DGV_Trips.Rows[e.RowIndex];


                // VERIFY TRIP ID

                if (row.Cells["TripID"].Value == null)
                {
                    return;
                }


                // RETRIEVE TRIP ID

                int tripID = Convert.ToInt32(
                    row.Cells["TripID"].Value);


                // RETRIEVE TRIP FROM DATABASE

                var trip = OneFiDiRoad.Trips

                    .AsNoTracking()

                    .FirstOrDefault(t =>
                        t.TripID == tripID);


                // VERIFY TRIP EXISTS

                if (trip == null)
                {
                    MessageBox.Show(
                        "The selected trip could not be found.",
                        "Trip Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    PopulateDataGrid();

                    ClearTripFields();

                    return;
                }


                // TEMPORARILY DISABLE LOOKUP EVENTS

                isLoadingTripOptions = true;

                try
                {
                    // RESTORE TRIP DATE

                    DTP_TripDate.Value =
                        trip.TripDate;


                    // RESTORE TRIP INFORMATION

                    TB_Destination.Text =
                        trip.Destination;

                    TB_Purpose.Text =
                        trip.Purpose;


                    // RESTORE ODOMETER READINGS

                    NUD_StartOdometerKm.Value =
                        trip.StartOdometerKm;

                    NUD_EndOdometerKm.Value =
                        trip.EndOdometerKm;
                }
                finally
                {
                    isLoadingTripOptions = false;
                }


                // RESTORE VEHICLE AND ASSIGNED DRIVER

                LoadAvailableVehicles(trip.VehicleID);


                // VERIFY HISTORICAL DRIVER ASSIGNMENT

                if (CB_Driver.SelectedValue == null ||
                    Convert.ToInt32(CB_Driver.SelectedValue)
                        != trip.DriverID)
                {
                    MessageBox.Show(
                        "The original driver assignment for " +
                        "this trip could not be restored.\n\n" +
                        "Please review the vehicle's " +
                        "assignment records.",

                        "Assignment Conflict",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    ClearTripFields();

                    return;
                }


                // STORE SELECTED TRIP ID

                selectedTripID = trip.TripID;

                originalSelectedTrip = trip;

                // RECALCULATE DISTANCE

                CalculateDistance();


                // UPDATE MANAGEMENT BUTTONS

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                ClearTripFields();

                MessageBox.Show(
                    "Error selecting trip:\n" +
                    ex.GetBaseException().Message,

                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        //================================================================
        // UPDATE TRIP
        //================================================================

        private void BTN_UpdateTrip_Click(
            object sender, EventArgs e)
        {
            if (string.Equals(
            currentUserRole,
            "Staff",
            StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "You do not have permission to modify trip records. " +
                    "Please contact Management.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // VERIFY TRIP IS SELECTED

            if (selectedTripID <= 0)
            {
                MessageBox.Show(
                    "Please select a trip to update.",
                    "No Trip Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // VALIDATE INPUT FIELDS

            if (!ValidateTripFields())
            {
                return;
            }


            // RETRIEVE UPDATED INFORMATION

            int vehicleID =
                Convert.ToInt32(CB_Vehicle.SelectedValue);

            int driverID =
                Convert.ToInt32(CB_Driver.SelectedValue);

            DateTime tripDate =
                DTP_TripDate.Value.Date;

            string destination =
                TB_Destination.Text.Trim();

            string purpose =
                TB_Purpose.Text.Trim();

            decimal startOdometer =
                NUD_StartOdometerKm.Value;

            decimal endOdometer =
                NUD_EndOdometerKm.Value;

            decimal distance =
                endOdometer - startOdometer;


            // DECLARE TRIP ENTITY

            Trip trip = null;


            try
            {
                // RETRIEVE EXISTING TRIP

                var existingTrip = OneFiDiRoad.Trips

                    .AsNoTracking()

                    .FirstOrDefault(t =>
                        t.TripID == selectedTripID);


                // VERIFY TRIP EXISTS

                if (existingTrip == null)
                {
                    MessageBox.Show(
                        "The selected trip could not be found.",
                        "Trip Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    PopulateDataGrid();

                    ClearTripFields();

                    return;
                }

                // CHECK FOR CHANGES SINCE ORIGINAL SELECTION

                if (HasTripChanged(
                    originalSelectedTrip, existingTrip))
                {
                    MessageBox.Show(
                        "This trip was modified by another user.\n\n" +
                        "Please refresh and select the trip again.",

                        "Concurrent Update",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Warning);

                    return;
                }


                // CHECK WHETHER CHANGES WERE MADE

                bool noChanges =

                    existingTrip.VehicleID == vehicleID &&

                    existingTrip.DriverID == driverID &&

                    existingTrip.TripDate == tripDate &&

                    existingTrip.Destination == destination &&

                    existingTrip.Purpose == purpose &&

                    existingTrip.StartOdometerKm ==
                        startOdometer &&

                    existingTrip.EndOdometerKm ==
                        endOdometer;


                if (noChanges)
                {
                    MessageBox.Show(
                        "No changes were made to this trip.",
                        "No Changes Detected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }


                // CONFIRM UPDATE

                DialogResult result = MessageBox.Show(

                    "Are you sure you want to update this trip?\n\n" +

                    $"Vehicle: {CB_Vehicle.Text}\n" +

                    $"Driver: {CB_Driver.Text}\n" +

                    $"Trip Date: {tripDate:dd/MM/yyyy}\n" +

                    $"Destination: {destination}\n" +

                    $"Purpose: {purpose}\n" +

                    $"Start Odometer: {startOdometer:N2} km\n" +

                    $"End Odometer: {endOdometer:N2} km\n" +

                    $"Distance: {distance:N2} km",

                    "Confirm Trip Update",

                    MessageBoxButtons.YesNo,

                    MessageBoxIcon.Question,

                    MessageBoxDefaultButton.Button2);


                if (result != DialogResult.Yes)
                {
                    return;
                }


                // BEGIN DATABASE TRANSACTION

                using (var transaction =
                    OneFiDiRoad.Database.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    // RETRIEVE TRACKED TRIP ENTITY

                    trip = OneFiDiRoad.Trips

                        .FirstOrDefault(t =>
                            t.TripID == selectedTripID);


                    if (trip == null)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "The selected trip no longer exists.",
                            "Trip Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }


                    // RELOAD LATEST DATABASE VALUES

                    OneFiDiRoad.Entry(trip).Reload();


                    // CHECK FOR CONCURRENT CHANGES

                    bool recordChanged =

                        trip.VehicleID != existingTrip.VehicleID ||

                        trip.DriverID != existingTrip.DriverID ||

                        trip.TripDate != existingTrip.TripDate ||

                        trip.Destination != existingTrip.Destination ||

                        trip.Purpose != existingTrip.Purpose ||

                        trip.StartOdometerKm !=
                            existingTrip.StartOdometerKm ||

                        trip.EndOdometerKm !=
                            existingTrip.EndOdometerKm;


                    if (recordChanged)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "This trip was modified by another user. " +
                            "Please refresh and select it again.",
                            "Concurrent Update",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }


                    // VALIDATE UPDATED TRIP

                    if (!ValidateTripBeforeSave(selectedTripID))
                    {
                        transaction.Rollback();

                        return;
                    }


                    // UPDATE TRIP INFORMATION

                    trip.VehicleID = vehicleID;

                    trip.DriverID = driverID;

                    trip.TripDate = tripDate;

                    trip.Destination = destination;

                    trip.Purpose = purpose;

                    trip.StartOdometerKm = startOdometer;

                    trip.EndOdometerKm = endOdometer;


                    // SAVE DATABASE CHANGES

                    OneFiDiRoad.SaveChanges();


                    // COMMIT TRANSACTION

                    transaction.Commit();
                }
            }
            catch (DbUpdateException ex)
            {
                // REMOVE FAILED ENTITY FROM TRACKING

                if (trip != null)
                {
                    OneFiDiRoad.Entry(trip).State =
                        System.Data.Entity.EntityState.Detached;
                }

                MessageBox.Show(
                    "Unable to update the trip:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            catch (Exception ex)
            {
                if (trip != null)
                {
                    OneFiDiRoad.Entry(trip).State =
                        System.Data.Entity.EntityState.Detached;
                }

                MessageBox.Show(
                    "An error occurred while updating the trip:\n" +
                    ex.GetBaseException().Message,

                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }


            // DISPLAY SUCCESS MESSAGE

            MessageBox.Show(
                "Trip updated successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);



             // RESET SEARCH AND REFRESH RECORDS

             RefreshTripRecords();
             }

            //================================================================
            // SEARCH TRIPS
            //================================================================

            private void TB_Search_TextChanged(
            object sender, EventArgs e)
            {
                if (!tripControlsReady ||
                    isLoadingTripOptions ||
                    OneFiDiRoad == null)
                {
                    return;
                }

                // CLEAR SELECTED TRIP IF NECESSARY

                if (selectedTripID > 0 ||
                    originalSelectedTrip != null)
                {
                    ClearTripFields(false);
                }

                // RETRIEVE MATCHING TRIPS

                PopulateDataGrid(TB_Search.Text.Trim());
            }

                private void RefreshTripRecords(
                bool focusVehicle = true)
                {
                    // RESET TRIP INPUT FIELDS

                    ClearTripFields(false);

                    // RESET SEARCH AND RELOAD RECORDS

                    if (!string.IsNullOrEmpty(TB_Search.Text))
                    {
                        TB_Search.Clear();
                    }
                    else
                    {
                        PopulateDataGrid();
                    }

                    if (focusVehicle)
                    {
                        CB_Vehicle.Focus();
                    }
                }


        //================================================================
        // CLEAR TRIP INFORMATION
        //================================================================

                private void BTN_Clear_Click(
                    object sender, EventArgs e)
                {
                    RefreshTripRecords();
                }

        //================================================================
        // REFRESH TRIP RECORDS
        //================================================================

        private void BTN_Refresh_Click(
            object sender, EventArgs e)
        {
         // RESET SEARCH AND REFRESH RECORDS

             RefreshTripRecords();
        }

        //================================================================
        // TRIP DISTANCE CONDITIONAL FORMATTING
        //================================================================

        private void DGV_Trips_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }


            // FORMAT DISTANCE COLUMN ONLY

            if (DGV_Trips.Columns[e.ColumnIndex].Name
                != "DistanceKm")
            {
                return;
            }


            // HANDLE MISSING VALUES

            if (e.Value == null || e.Value == DBNull.Value)
            {
                e.Value = "N/A";

                e.CellStyle.ForeColor = Color.DimGray;

                e.FormattingApplied = true;

                return;
            }


            // RETRIEVE DISTANCE

            decimal distance;

            if (!decimal.TryParse(
                e.Value.ToString(), out distance))
            {
                return;
            }


            // POSITIVE DISTANCE

            if (distance > 0)
            {
                e.CellStyle.BackColor = Color.Honeydew;

                e.CellStyle.ForeColor = Color.DarkGreen;
            }


            // ZERO DISTANCE

            else if (distance == 0)
            {
                e.CellStyle.BackColor = Color.LightYellow;

                e.CellStyle.ForeColor = Color.DarkOrange;
            }


            // NEGATIVE DISTANCE

            else
            {
                e.CellStyle.BackColor = Color.MistyRose;

                e.CellStyle.ForeColor = Color.DarkRed;
            }
        }


        //================================================================
        // COMPARE TRIP RECORDS
        //================================================================

        private bool HasTripChanged(Trip original, Trip current)
        {
            if (original == null || current == null)
            {
                return true;
            }

            return

                original.TripID != current.TripID ||

                original.VehicleID != current.VehicleID ||

                original.DriverID != current.DriverID ||

                original.TripDate != current.TripDate ||

                original.Destination != current.Destination ||

                original.Purpose != current.Purpose ||

                original.StartOdometerKm !=
                    current.StartOdometerKm ||

                original.EndOdometerKm !=
                    current.EndOdometerKm;
        }

        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(PL_TripsUserHead);
            Theme.StylePanelBorders(panel4);
            Theme.StylePanelBorders(panel5);
            Theme.StylePanelBorders(panel6);

        }
    }
}
