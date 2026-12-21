using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_FuelManagement : UserControl
    {
        // CLASS VARIABLES

        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;

        private int selectedFuelRecordID = 0;

        private Fuel originalSelectedFuel = null;

        private bool fuelControlsReady = false;

        private bool isLoadingFuelOptions = false;

        // CURRENT LOGGED-IN USER
        private int? currentUserID = null;

        private string currentUserName = string.Empty;


        //================================================================
        // CONSTRUCTOR
        //================================================================

        public UC_FuelManagement()
        {
            InitializeComponent();

            // PREVENT RUNTIME CODE IN DESIGNER

            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime || DesignMode)
            {
                return;
            }

            // INITIALIZE ENTITY FRAMEWORK

            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            // DISPOSE DATABASE CONTEXT WITH USERCONTROL

            this.Disposed += (sender, e) =>
            {
                OneFiDiRoad.Dispose();
            };

            // APPLY SHARED APPLICATION THEME

            Theme.ApplyTheme(this);

            Theme.StyleDataGridView(DGV_Fuel);

            this.BackColor =
                Theme.ColorTheme.SecondaryBackground2;

            // INITIALIZE FUEL CONTROLS

            InitializeFuelControls();

            // UPDATE BUTTON STATES

            UpdateButtonStates();
        }

        //================================================================
        // SET CURRENT LOGGED-IN USER
        //================================================================

        public void SetCurrentUser(
                int userID,
                string userName)
                    {
            // RESET CURRENT USER

            currentUserID = null;

            currentUserName = string.Empty;

            TB_EnteredBy.Clear();


            // VERIFY DATABASE CONTEXT

            if (OneFiDiRoad == null)
            {
                return;
            }


            try
            {
                // VERIFY USER EXISTS AND IS ACTIVE

                var user = OneFiDiRoad.Users

                    .AsNoTracking()

                    .FirstOrDefault(u =>

                        u.UserID == userID &&

                        u.IsActive == true);


                // PREVENT INVALID USER ACCESS

                if (user == null)
                {
                    MessageBox.Show(
                        "The current user could not be verified " +
                        "or the account is inactive.",

                        "Invalid User",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }


                // STORE CURRENT USER INFORMATION

                currentUserID = user.UserID;

                currentUserName = user.UserName;


                // DISPLAY LOGGED-IN USER

                TB_EnteredBy.Text = currentUserName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error verifying the current user:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // UPDATE MANAGEMENT BUTTONS

                UpdateButtonStates();
            }
        }

        //================================================================
        // DISPLAY CURRENT USER
        //================================================================

        private void DisplayCurrentUser()
        {
            if (currentUserID.HasValue)
            {
                TB_EnteredBy.Text = currentUserName;
            }
            else
            {
                TB_EnteredBy.Text = "No authenticated user";
            }
        }

        //================================================================
        // FUEL USERCONTROL LOAD
        //================================================================

        private void UC_Fuel_Load(
            object sender, EventArgs e)
        {
            // PREVENT DATABASE ACCESS IN DESIGNER

            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime ||
                DesignMode ||
                OneFiDiRoad == null)
            {
                return;
            }


            // LOAD AVAILABLE VEHICLES

            LoadAvailableVehicles();


            // LOAD EXISTING FUEL RECORDS

            PopulateDataGrid();


            // DISPLAY CURRENT USER

            DisplayCurrentUser();


            // UPDATE BUTTON STATES

            UpdateButtonStates();


            // ENABLE CONTROL EVENTS

            fuelControlsReady = true;


            // INITIALIZE COST PER LITRE

            CalculateCostPerLitre();

            PanelBorderStyle();
        }

        //================================================================
        // INITIALIZE FUEL CONTROLS
        //================================================================

        private void InitializeFuelControls()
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


            // FUEL DATE

            DTP_FuelDate.Format =
                DateTimePickerFormat.Custom;

            DTP_FuelDate.CustomFormat = "dd/MM/yyyy";

            DTP_FuelDate.ShowCheckBox = false;

            DTP_FuelDate.MaxDate = DateTime.Today;

            DTP_FuelDate.Value = DateTime.Today;


            // FUEL STATION

            TB_FuelStation.Clear();


            // LITRES

            NUD_Litres.Minimum = 0;

            NUD_Litres.Maximum = 999999.99M;

            NUD_Litres.DecimalPlaces = 2;

            NUD_Litres.ThousandsSeparator = true;

            NUD_Litres.Increment = 1;

            NUD_Litres.Value = 0;


            // TOTAL COST JMD

            NUD_TotalCostJMD.Minimum = 0;

            NUD_TotalCostJMD.Maximum = 9999999999.99M;

            NUD_TotalCostJMD.DecimalPlaces = 2;

            NUD_TotalCostJMD.ThousandsSeparator = true;

            NUD_TotalCostJMD.Increment = 100;

            NUD_TotalCostJMD.Value = 0;


            // ODOMETER READING

            NUD_OdometerKm.Minimum = 0;

            NUD_OdometerKm.Maximum = 9999999999.99M;

            NUD_OdometerKm.DecimalPlaces = 2;

            NUD_OdometerKm.ThousandsSeparator = true;

            NUD_OdometerKm.Increment = 1;

            NUD_OdometerKm.Value = 0;


            // FULL TANK

            CHK_FullTank.Checked = false;


            // RECEIPT NUMBER

            TB_ReceiptNumber.Clear();


            // PAYMENT METHOD

            CB_PaymentMethod.DropDownStyle =
                ComboBoxStyle.DropDownList;

            CB_PaymentMethod.Items.Clear();

            CB_PaymentMethod.Items.AddRange(
                new object[]
                {
                    "Cash",
                    "Debit Card",
                    "Credit Card",
                    "Company Account",
                    "Other"
                });

            CB_PaymentMethod.SelectedIndex = -1;


            // COST PER LITRE

            TB_CostPerLitreJMD.ReadOnly = true;

            TB_CostPerLitreJMD.TabStop = false;

            TB_CostPerLitreJMD.Text = "0.00";

            TB_CostPerLitreJMD.TextAlign =
                HorizontalAlignment.Right;

            TB_CostPerLitreJMD.ForeColor =
                Color.DimGray;


            // ENTERED BY

            TB_EnteredBy.ReadOnly = true;

            TB_EnteredBy.TabStop = false;

            TB_EnteredBy.Clear();


            // SEARCH

            TB_Search.Clear();

            TB_Search.MaxLength = 100;


            // DATAGRIDVIEW CONFIGURATION

            DGV_Fuel.ReadOnly = true;

            DGV_Fuel.AllowUserToAddRows = false;

            DGV_Fuel.AllowUserToDeleteRows = false;

            DGV_Fuel.AllowUserToResizeRows = false;

            DGV_Fuel.MultiSelect = false;

            DGV_Fuel.AutoGenerateColumns = true;

            DGV_Fuel.RowHeadersVisible = false;

            DGV_Fuel.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DGV_Fuel.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;


            // FUEL RECORD COUNT

            LB_FuelCount.Text = "Total Fuel Records: 0";


            // RESET SELECTED FUEL RECORD

            selectedFuelRecordID = 0;
        }

        //================================================================
        // UPDATE BUTTON STATES
        //================================================================

        private void UpdateButtonStates()
        {
            bool fuelSelected =
                selectedFuelRecordID > 0;

            bool userAuthenticated =
                currentUserID.HasValue;


            // MANAGEMENT BUTTONS

            BTN_AddFuel.Enabled =
                !fuelSelected && userAuthenticated;

            BTN_UpdateFuel.Enabled =
                fuelSelected && userAuthenticated;

            BTN_Clear.Enabled = true;

            BTN_Refresh.Enabled = true;


            // INPUT CONTROLS

            CB_Vehicle.Enabled = true;

            CB_Driver.Enabled = false;

            DTP_FuelDate.Enabled = true;

            TB_FuelStation.Enabled = true;

            NUD_Litres.Enabled = true;

            NUD_TotalCostJMD.Enabled = true;

            NUD_OdometerKm.Enabled = true;

            CHK_FullTank.Enabled = true;

            TB_ReceiptNumber.Enabled = true;

            CB_PaymentMethod.Enabled = true;


            // READ-ONLY CONTROLS

            TB_CostPerLitreJMD.ReadOnly = true;

            TB_EnteredBy.ReadOnly = true;
        }

        //================================================================
        // LOAD AVAILABLE VEHICLES
        //================================================================

        private void LoadAvailableVehicles(
            int? includedVehicleID = null)
        {
            bool previousLoadingState =
            isLoadingFuelOptions;

            isLoadingFuelOptions = true;

            try
            {
                DateTime fuelDate =
                    DTP_FuelDate.Value.Date;

                // RETRIEVE VEHICLES WITH VALID ASSIGNMENTS

                var vehicles = OneFiDiRoad.Vehicles

                    .AsNoTracking()

                    .Where(v =>

                        v.VehicleID == includedVehicleID ||

                        OneFiDiRoad.Assignments.Any(a =>

                            a.VehicleID == v.VehicleID &&

                            a.StartDate <= fuelDate &&

                            (a.EndDate == null ||
                             a.EndDate >= fuelDate)))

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

                // CONFIGURE VEHICLE COMBOBOX

                CB_Vehicle.DataSource = null;

                CB_Vehicle.DisplayMember = "DisplayName";

                CB_Vehicle.ValueMember = "VehicleID";

                CB_Vehicle.DataSource = vehicles;

                CB_Vehicle.SelectedIndex = -1;

                // RESTORE EXISTING VEHICLE IF REQUIRED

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
            finally
            {
                isLoadingFuelOptions = false;
            }

            // LOAD CORRESPONDING DRIVER

            LoadAssignedDrivers();
        }

        //================================================================
        // LOAD ASSIGNED DRIVER
        //================================================================

        private void LoadAssignedDrivers()
        {
            // RESET DRIVER COMBOBOX

            CB_Driver.DataSource = null;

            CB_Driver.SelectedIndex = -1;

            CB_Driver.Enabled = false;

            // VERIFY VEHICLE SELECTION

            if (CB_Vehicle.SelectedIndex == -1 ||
                CB_Vehicle.SelectedValue == null)
            {
                return;
            }

            try
            {
                int vehicleID =
                    Convert.ToInt32(CB_Vehicle.SelectedValue);

                DateTime fuelDate =
                    DTP_FuelDate.Value.Date;

                // RETRIEVE DRIVER ASSIGNMENTS

                var drivers =

                    (from a in OneFiDiRoad.Assignments.AsNoTracking()

                     join d in OneFiDiRoad.Drivers
                         on a.DriverID equals d.DriverID

                     where a.VehicleID == vehicleID &&

                           a.StartDate <= fuelDate &&

                           (a.EndDate == null ||
                            a.EndDate >= fuelDate)

                     select new
                     {
                         d.DriverID,

                         DisplayName =
                             d.FirstName + " " +
                             d.LastName + " - " +
                             d.LicenceNumber
                     })

                     .ToList();

                // VERIFY ASSIGNMENT EXISTS

                if (drivers.Count == 0)
                {
                    MessageBox.Show(
                        "No driver was assigned to this vehicle " +
                        "on the selected fuel date.",

                        "No Driver Assignment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // PREVENT CONFLICTING ASSIGNMENTS

                if (drivers.Count > 1)
                {
                    MessageBox.Show(
                        "Multiple assignments were found for " +
                        "this vehicle on the selected date.\n\n" +
                        "Please review the assignment records.",

                        "Assignment Conflict",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // CONFIGURE DRIVER COMBOBOX

                CB_Driver.DisplayMember = "DisplayName";

                CB_Driver.ValueMember = "DriverID";

                CB_Driver.DataSource = drivers;

                // AUTOMATICALLY SELECT ASSIGNED DRIVER

                CB_Driver.SelectedIndex = 0;

                // PREVENT MANUAL DRIVER CHANGES

                CB_Driver.Enabled = false;
            }
            catch (Exception ex)
            {
                CB_Driver.DataSource = null;

                MessageBox.Show(
                    "Error loading assigned driver:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //================================================================
        // POPULATE FUEL DATAGRIDVIEW
        //================================================================

        private void PopulateDataGrid(string searchText = "")
        {
            try
            {
                searchText =
                    (searchText ?? "").Trim().ToLower();


                // RETRIEVE FUEL RECORDS

                var fuelRecords =

                    (from f in OneFiDiRoad.Fuels.AsNoTracking()

                     join v in OneFiDiRoad.Vehicles
                         on f.VehicleID equals v.VehicleID

                     join d in OneFiDiRoad.Drivers
                         on f.DriverID equals d.DriverID

                     join u in OneFiDiRoad.Users
                         on f.EnteredBy equals (int?)u.UserID
                         into fuelUsers

                     from u in fuelUsers.DefaultIfEmpty()


                         // SEARCH FILTER

                     where searchText == "" ||

                           v.RegistrationNumber.ToLower()
                               .Contains(searchText) ||

                           v.Make.ToLower()
                               .Contains(searchText) ||

                           v.Model.ToLower()
                               .Contains(searchText) ||

                           d.FirstName.ToLower()
                               .Contains(searchText) ||

                           d.LastName.ToLower()
                               .Contains(searchText) ||

                           (d.FirstName + " " + d.LastName)
                               .ToLower().Contains(searchText) ||

                           (f.FuelStation != null &&
                            f.FuelStation.ToLower()
                                .Contains(searchText)) ||

                           (f.ReceiptNumber != null &&
                            f.ReceiptNumber.ToLower()
                                .Contains(searchText)) ||

                           (f.PaymentMethod != null &&
                            f.PaymentMethod.ToLower()
                                .Contains(searchText)) ||

                           (u != null &&
                            u.UserName.ToLower()
                                .Contains(searchText))


                     // DISPLAY NEWEST RECORDS FIRST

                     orderby f.FuelDate descending,
                             f.FuelRecordID descending


                     // SELECT DISPLAY COLUMNS

                     select new
                     {
                         f.FuelRecordID,

                         f.VehicleID,

                         f.DriverID,

                         v.RegistrationNumber,

                         v.Make,

                         v.Model,

                         DriverName =
                             d.FirstName + " " + d.LastName,

                         f.FuelDate,

                         f.FuelStation,

                         f.Litres,

                         f.TotalCostJMD,

                         f.CostPerLitreJMD,

                         f.OdometerKm,

                         f.FullTank,

                         f.ReceiptNumber,

                         f.PaymentMethod,

                         EnteredByName =
                             u != null
                                 ? u.UserName
                                 : "N/A"
                     })

                     .ToList();


                // BIND RECORDS TO DATAGRIDVIEW

                DGV_Fuel.DataSource = fuelRecords;

                // CALCULATE FUEL SUMMARY

                int totalFuelRecords =
                    fuelRecords.Count;

                decimal totalLitres =
                    fuelRecords.Sum(f => (decimal?)f.Litres) ?? 0M;

                decimal totalFuelCost =
                    fuelRecords.Sum(f => (decimal?)f.TotalCostJMD) ?? 0M;


                // DISPLAY SUMMARY INFORMATION

                LB_TotalFuelRecords.Text =
                    totalFuelRecords.ToString("N0");

                LB_TotalLitres.Text =
                    $"{totalLitres:N2} L";

                LB_TotalFuelCost.Text =
                    $"J${totalFuelCost:N2}";


                // FORMAT DATAGRIDVIEW

                FormatFuelGrid();


                // REMOVE AUTOMATIC ROW SELECTION

                DGV_Fuel.ClearSelection();

                DGV_Fuel.CurrentCell = null;


                // DISPLAY RECORD COUNT

                if (string.IsNullOrEmpty(searchText))
                {
                    LB_FuelCount.Text =
                        $"Total Fuel Records: {fuelRecords.Count}";
                }
                else
                {
                    LB_FuelCount.Text =
                        $"Showing {fuelRecords.Count} Fuel Record(s)";
                }
            }
            catch (Exception ex)
            {
                DGV_Fuel.DataSource = null;

                LB_TotalFuelRecords.Text = "N/A";

                LB_TotalLitres.Text = "N/A";

                LB_TotalFuelCost.Text = "N/A";

                LB_FuelCount.Text =
                    "Unable to load fuel records";

                MessageBox.Show(
                    "Error loading fuel records:\n" +
                    ex.GetBaseException().Message,

                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //================================================================
        // FORMAT FUEL DATAGRIDVIEW
        //================================================================

        private void FormatFuelGrid()
        {
            if (DGV_Fuel.Columns.Count == 0)
            {
                return;
            }


            // HIDE DATABASE IDENTIFIERS

            DGV_Fuel.Columns["FuelRecordID"].Visible = false;

            DGV_Fuel.Columns["VehicleID"].Visible = false;

            DGV_Fuel.Columns["DriverID"].Visible = false;


            // FRIENDLY COLUMN HEADINGS

            DGV_Fuel.Columns["RegistrationNumber"]
                .HeaderText = "Registration";

            DGV_Fuel.Columns["Make"]
                .HeaderText = "Make";

            DGV_Fuel.Columns["Model"]
                .HeaderText = "Model";

            DGV_Fuel.Columns["DriverName"]
                .HeaderText = "Driver";

            DGV_Fuel.Columns["FuelDate"]
                .HeaderText = "Fuel Date";

            DGV_Fuel.Columns["FuelStation"]
                .HeaderText = "Fuel Station";

            DGV_Fuel.Columns["Litres"]
                .HeaderText = "Litres";

            DGV_Fuel.Columns["TotalCostJMD"]
                .HeaderText = "Total Cost (JMD)";

            DGV_Fuel.Columns["CostPerLitreJMD"]
                .HeaderText = "Cost/Litre (JMD)";

            DGV_Fuel.Columns["OdometerKm"]
                .HeaderText = "Odometer (km)";

            DGV_Fuel.Columns["FullTank"]
                .HeaderText = "Full Tank";

            DGV_Fuel.Columns["ReceiptNumber"]
                .HeaderText = "Receipt No.";

            DGV_Fuel.Columns["PaymentMethod"]
                .HeaderText = "Payment Method";

            DGV_Fuel.Columns["EnteredByName"]
                .HeaderText = "Entered By";


            // DATE FORMATTING

            DGV_Fuel.Columns["FuelDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";


            // NUMERIC FORMATTING

            DGV_Fuel.Columns["Litres"]
                .DefaultCellStyle.Format = "N2";

            DGV_Fuel.Columns["OdometerKm"]
                .DefaultCellStyle.Format = "N2";


            // CURRENCY FORMATTING

            DGV_Fuel.Columns["TotalCostJMD"]
                .DefaultCellStyle.Format = "'J$'#,##0.00";

            DGV_Fuel.Columns["CostPerLitreJMD"]
                .DefaultCellStyle.Format = "'J$'#,##0.00";


            // ALIGN NUMERIC VALUES

            DGV_Fuel.Columns["Litres"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            DGV_Fuel.Columns["TotalCostJMD"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            DGV_Fuel.Columns["CostPerLitreJMD"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            DGV_Fuel.Columns["OdometerKm"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;


            // ALIGN FULL TANK COLUMN

            DGV_Fuel.Columns["FullTank"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // HANDLE NULL VALUES

            DGV_Fuel.Columns["ReceiptNumber"]
                .DefaultCellStyle.NullValue = "N/A";

            DGV_Fuel.Columns["CostPerLitreJMD"]
                .DefaultCellStyle.NullValue = "N/A";


            // GENERAL DATAGRIDVIEW SETTINGS

            DGV_Fuel.ReadOnly = true;

            DGV_Fuel.MultiSelect = false;

            DGV_Fuel.AllowUserToAddRows = false;

            DGV_Fuel.AllowUserToDeleteRows = false;

            DGV_Fuel.RowHeadersVisible = false;

            DGV_Fuel.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DGV_Fuel.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;

            //============================================================
            // FINAL DATAGRIDVIEW APPEARANCE
            //============================================================

            DGV_Fuel.ColumnHeadersHeight = 40;

            DGV_Fuel.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            DGV_Fuel.RowTemplate.Height = 35;

            DGV_Fuel.AllowUserToResizeRows = false;

            DGV_Fuel.AllowUserToOrderColumns = true;

            DGV_Fuel.DefaultCellStyle.Padding =
                new Padding(3);

            DGV_Fuel.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // APPLY HEIGHT TO EXISTING ROWS

            foreach (DataGridViewRow row in DGV_Fuel.Rows)
            {
                row.Height = 35;
            }
        }

        //================================================================
        // CALCULATE COST PER LITRE
        //================================================================

        private void CalculateCostPerLitre()
        {
            // RETRIEVE INPUT VALUES

            decimal litres =
                NUD_Litres.Value;

            decimal totalCost =
                NUD_TotalCostJMD.Value;


            // PREVENT INVALID CALCULATIONS

            if (litres <= 0 || totalCost <= 0)
            {
                TB_CostPerLitreJMD.Text = "0.00";

                TB_CostPerLitreJMD.ForeColor =
                    Color.DimGray;

                return;
            }


            // CALCULATE COST PER LITRE

            decimal costPerLitre =
                totalCost / litres;


            // DISPLAY CALCULATED VALUE

            TB_CostPerLitreJMD.Text =
                costPerLitre.ToString("N2");


            // INDICATE VALID CALCULATION

            TB_CostPerLitreJMD.ForeColor =
                Color.DarkGreen;
        }


        //================================================================
        // VALIDATE FUEL INPUT FIELDS
        //================================================================
        private bool ValidateFuelFields()
        {
            // VALIDATE CURRENT USER

            if (!currentUserID.HasValue)
            {
                MessageBox.Show(
                    "No authenticated user was found.",

                    "Authentication Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VALIDATE VEHICLE

            if (CB_Vehicle.SelectedIndex == -1 ||
                CB_Vehicle.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a vehicle.",

                    "Validation Error",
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
                    "No valid driver is assigned to this vehicle.",

                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VALIDATE FUEL DATE

            if (DTP_FuelDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "The fuel date cannot be in the future.",

                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DTP_FuelDate.Focus();

                return false;
            }


            // VALIDATE FUEL STATION

            if (string.IsNullOrWhiteSpace(TB_FuelStation.Text))
            {
                MessageBox.Show(
                    "Please enter the fuel station.",

                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                TB_FuelStation.Focus();

                return false;
            }


            // VALIDATE LITRES

            if (NUD_Litres.Value <= 0)
            {
                MessageBox.Show(
                    "The fuel quantity must be greater than zero.",

                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                NUD_Litres.Focus();

                return false;
            }


            // VALIDATE TOTAL COST

            if (NUD_TotalCostJMD.Value <= 0)
            {
                MessageBox.Show(
                    "The total fuel cost must be greater than zero.",

                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                NUD_TotalCostJMD.Focus();

                return false;
            }


            // VALIDATE ODOMETER

            if (NUD_OdometerKm.Value < 0)
            {
                MessageBox.Show(
                    "The odometer reading cannot be negative.",

                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                NUD_OdometerKm.Focus();

                return false;
            }


            // VALIDATE PAYMENT METHOD

            if (CB_PaymentMethod.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(CB_PaymentMethod.Text))
            {
                MessageBox.Show(
                    "Please select a payment method.",

                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                CB_PaymentMethod.Focus();

                return false;
            }


            // ALL INPUT FIELDS ARE VALID

            return true;
        }

        //================================================================
        // VALIDATE VEHICLE AND DRIVER ASSIGNMENT
        //================================================================

        private bool ValidateFuelAssignment()
        {
            int vehicleID =
                Convert.ToInt32(CB_Vehicle.SelectedValue);

            int driverID =
                Convert.ToInt32(CB_Driver.SelectedValue);

            DateTime fuelDate =
                DTP_FuelDate.Value.Date;


            // RETRIEVE MATCHING ASSIGNMENTS

            var assignments = OneFiDiRoad.Assignments

                .AsNoTracking()

                .Where(a =>

                    a.VehicleID == vehicleID &&

                    a.StartDate <= fuelDate &&

                    (a.EndDate == null ||
                     a.EndDate >= fuelDate))

                .ToList();


            // VERIFY ASSIGNMENT EXISTS

            if (assignments.Count == 0)
            {
                MessageBox.Show(
                    "No valid assignment exists for this vehicle " +
                    "on the selected fuel date.",

                    "Assignment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK FOR CONFLICTING ASSIGNMENTS

            if (assignments.Count > 1)
            {
                MessageBox.Show(
                    "Multiple assignments exist for this vehicle " +
                    "on the selected date.",

                    "Assignment Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VERIFY CORRECT DRIVER

            if (assignments[0].DriverID != driverID)
            {
                MessageBox.Show(
                    "The selected driver does not match the " +
                    "vehicle's assigned driver.",

                    "Assignment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            return true;
        }

        //================================================================
        // VALIDATE FUEL ODOMETER READING
        //================================================================

        private bool ValidateFuelOdometer(
            int excludedFuelRecordID = 0)
        {
            int vehicleID =
                Convert.ToInt32(CB_Vehicle.SelectedValue);

            DateTime fuelDate =
                DTP_FuelDate.Value.Date;

            decimal odometer =
                NUD_OdometerKm.Value;


            // RETRIEVE VEHICLE INFORMATION

            var vehicle = OneFiDiRoad.Vehicles

                .AsNoTracking()

                .FirstOrDefault(v =>
                    v.VehicleID == vehicleID);


            // VERIFY VEHICLE EXISTS

            if (vehicle == null)
            {
                MessageBox.Show(
                    "The selected vehicle could not be found.",

                    "Vehicle Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // CHECK OPENING ODOMETER

            if (odometer < vehicle.OpeningOdometerKm)
            {
                MessageBox.Show(
                    "The odometer reading cannot be below " +
                    "the vehicle's opening odometer.\n\n" +

                    $"Opening Odometer: " +
                    $"{vehicle.OpeningOdometerKm:N2} km",

                    "Invalid Odometer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                NUD_OdometerKm.Focus();

                return false;
            }


            //============================================================
            // CHECK PREVIOUS TRIPS
            //============================================================

            bool previousTripConflict = OneFiDiRoad.Trips

                .AsNoTracking()

                .Any(t =>

                    t.VehicleID == vehicleID &&

                    t.TripDate < fuelDate &&

                    t.EndOdometerKm > odometer);


            if (previousTripConflict)
            {
                MessageBox.Show(
                    "The odometer reading is below the mileage " +
                    "recorded in a previous trip.",

                    "Trip Mileage Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            //============================================================
            // CHECK LATER TRIPS
            //============================================================

            bool laterTripConflict = OneFiDiRoad.Trips

                .AsNoTracking()

                .Any(t =>

                    t.VehicleID == vehicleID &&

                    t.TripDate > fuelDate &&

                    t.StartOdometerKm < odometer);


            if (laterTripConflict)
            {
                MessageBox.Show(
                    "The odometer reading exceeds the starting " +
                    "mileage of a later trip.",

                    "Trip Mileage Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            //============================================================
            // CHECK PREVIOUS FUEL RECORDS
            //============================================================

            bool previousFuelConflict = OneFiDiRoad.Fuels

                .AsNoTracking()

                .Any(f =>

                    f.VehicleID == vehicleID &&

                    f.FuelRecordID != excludedFuelRecordID &&

                    f.FuelDate < fuelDate &&

                    f.OdometerKm > odometer);


            if (previousFuelConflict)
            {
                MessageBox.Show(
                    "The odometer reading is below the mileage " +
                    "recorded in a previous fuel transaction.",

                    "Fuel Mileage Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            //============================================================
            // CHECK LATER FUEL RECORDS
            //============================================================

            bool laterFuelConflict = OneFiDiRoad.Fuels

                .AsNoTracking()

                .Any(f =>

                    f.VehicleID == vehicleID &&

                    f.FuelRecordID != excludedFuelRecordID &&

                    f.FuelDate > fuelDate &&

                    f.OdometerKm < odometer);


            if (laterFuelConflict)
            {
                MessageBox.Show(
                    "The odometer reading exceeds the mileage " +
                    "recorded in a later fuel transaction.",

                    "Fuel Mileage Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            //============================================================
            // CHECK PREVIOUS MAINTENANCE RECORDS
            //============================================================

            bool previousMaintenanceConflict =
                OneFiDiRoad.Maintenances

                .AsNoTracking()

                .Any(m =>

                    m.VehicleID == vehicleID &&

                    m.ServiceDate < fuelDate &&

                    m.OdometerKm > odometer);


            if (previousMaintenanceConflict)
            {
                MessageBox.Show(
                    "The odometer reading is below the mileage " +
                    "recorded during a previous maintenance service.",

                    "Maintenance Mileage Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            //============================================================
            // CHECK LATER MAINTENANCE RECORDS
            //============================================================

            bool laterMaintenanceConflict =
                    OneFiDiRoad.Maintenances

                    .AsNoTracking()

                    .Any(m =>

                        m.VehicleID == vehicleID &&

                        m.ServiceDate > fuelDate &&

                        m.OdometerKm < odometer);


            if (laterMaintenanceConflict)
            {
                MessageBox.Show(
                    "The odometer reading exceeds the mileage " +
                    "recorded during a later maintenance service.",

                    "Maintenance Mileage Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // ALL ODOMETER CHECKS PASSED

            return true;
        }


        //================================================================
        // CHECK FOR DUPLICATE FUEL RECORD
        //================================================================

        private bool IsDuplicateFuelRecord(
                int excludedFuelRecordID = 0)
                    {
                        int vehicleID =
                            Convert.ToInt32(CB_Vehicle.SelectedValue);

                        int driverID =
                            Convert.ToInt32(CB_Driver.SelectedValue);

                        DateTime fuelDate =
                            DTP_FuelDate.Value.Date;

                        string fuelStation =
                            TB_FuelStation.Text.Trim();

                        decimal litres =
                            NUD_Litres.Value;

                        decimal totalCost =
                            NUD_TotalCostJMD.Value;

                        decimal odometer =
                            NUD_OdometerKm.Value;

                        bool fullTank =
                            CHK_FullTank.Checked;

                        string paymentMethod =
                            CB_PaymentMethod.Text.Trim();

                        string receiptNumber =
                            string.IsNullOrWhiteSpace(TB_ReceiptNumber.Text)

                                ? null

                                : TB_ReceiptNumber.Text.Trim();


            // CHECK FOR IDENTICAL TRANSACTION

            return OneFiDiRoad.Fuels

                .AsNoTracking()

                .Any(f =>

                    f.FuelRecordID != excludedFuelRecordID &&

                    f.VehicleID == vehicleID &&

                    f.DriverID == driverID &&

                    f.FuelDate == fuelDate &&

                    f.FuelStation == fuelStation &&

                    f.Litres == litres &&

                    f.TotalCostJMD == totalCost &&

                    f.OdometerKm == odometer &&

                    f.FullTank == fullTank &&

                    f.PaymentMethod == paymentMethod &&

                    f.ReceiptNumber == receiptNumber);
        }

        //================================================================
        // VALIDATE FUEL RECORD BEFORE SAVING
        //================================================================

        private bool ValidateFuelBeforeSave(
            int excludedFuelRecordID = 0)
        {
            // VALIDATE INPUT FIELDS

            if (!ValidateFuelFields())
            {
                return false;
            }


            // VERIFY CURRENT USER IS STILL ACTIVE

            bool validUser = OneFiDiRoad.Users

                .AsNoTracking()

                .Any(u =>

                    u.UserID == currentUserID.Value &&

                    u.IsActive == true);


            if (!validUser)
            {
                MessageBox.Show(
                    "Your user account is invalid or inactive.",

                    "Authentication Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // VALIDATE DRIVER ASSIGNMENT

            if (!ValidateFuelAssignment())
            {
                return false;
            }


            // VALIDATE ODOMETER READING

            if (!ValidateFuelOdometer(excludedFuelRecordID))
            {
                return false;
            }


            // CHECK FOR DUPLICATE RECORD

            if (IsDuplicateFuelRecord(excludedFuelRecordID))
            {
                MessageBox.Show(
                    "An identical fuel transaction already exists.",

                    "Duplicate Fuel Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }


            // ALL VALIDATION CHECKS PASSED

            return true;
        }

        //================================================================
        // CLEAR FUEL INPUT FIELDS
        //================================================================

        private void ClearFuelFields(bool focusVehicle = true)
        {
            isLoadingFuelOptions = true;

            try
            {
                // RESET SELECTED FUEL RECORD

                selectedFuelRecordID = 0;

                originalSelectedFuel = null;


                // RESET FUEL DATE

                DTP_FuelDate.MaxDate = DateTime.Today;

                DTP_FuelDate.Value = DateTime.Today;


                // CLEAR FUEL INFORMATION

                TB_FuelStation.Clear();

                NUD_Litres.Value = 0;

                NUD_TotalCostJMD.Value = 0;

                NUD_OdometerKm.Value = 0;

                CHK_FullTank.Checked = false;

                TB_ReceiptNumber.Clear();

                CB_PaymentMethod.SelectedIndex = -1;


                // RESET COST PER LITRE

                TB_CostPerLitreJMD.Text = "0.00";

                TB_CostPerLitreJMD.ForeColor = Color.DimGray;


                // RESET DRIVER INFORMATION

                CB_Driver.DataSource = null;

                CB_Driver.SelectedIndex = -1;

                CB_Driver.Enabled = false;
            }
            finally
            {
                isLoadingFuelOptions = false;
            }


            // RELOAD AVAILABLE VEHICLES

            LoadAvailableVehicles();


            // RESTORE CURRENT LOGGED-IN USER

            DisplayCurrentUser();


            // CLEAR DATAGRIDVIEW SELECTION

            DGV_Fuel.ClearSelection();

            DGV_Fuel.CurrentCell = null;


            // RESTORE BUTTON STATES

            UpdateButtonStates();


            // RESTORE KEYBOARD FOCUS

            if (focusVehicle)
            {
                CB_Vehicle.Focus();
            }
        }

        //================================================================
        // ADD FUEL RECORD
        //================================================================

        private void BTN_AddFuel_Click(
            object sender, EventArgs e)
        {
            // PREVENT ADDING WHILE A RECORD IS SELECTED

            if (selectedFuelRecordID > 0)
            {
                MessageBox.Show(
                    "Please clear the selected fuel record " +
                    "before adding a new one.",

                    "Fuel Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // VALIDATE BASIC INPUT FIELDS

            if (!ValidateFuelFields())
            {
                return;
            }


            // RETRIEVE INPUT VALUES

            int vehicleID =
                Convert.ToInt32(CB_Vehicle.SelectedValue);

            int driverID =
                Convert.ToInt32(CB_Driver.SelectedValue);

            DateTime fuelDate =
                DTP_FuelDate.Value.Date;

            string fuelStation =
                TB_FuelStation.Text.Trim();

            decimal litres =
                NUD_Litres.Value;

            decimal totalCost =
                NUD_TotalCostJMD.Value;

            decimal odometer =
                NUD_OdometerKm.Value;

            bool fullTank =
                CHK_FullTank.Checked;

            string receiptNumber =
                string.IsNullOrWhiteSpace(TB_ReceiptNumber.Text)

                    ? null

                    : TB_ReceiptNumber.Text.Trim();

            string paymentMethod =
                CB_PaymentMethod.Text.Trim();

            decimal costPerLitre =
                totalCost / litres;
            //============================================================
            // CONFIRM FUEL TRANSACTION
            //============================================================

            DialogResult confirmation = MessageBox.Show(

                    "Please confirm the following fuel transaction:\n\n" +

                    $"Vehicle: {CB_Vehicle.Text}\n" +

                    $"Driver: {CB_Driver.Text}\n" +

                    $"Fuel Date: {fuelDate:dd/MM/yyyy}\n" +

                    $"Fuel Station: {fuelStation}\n" +

                    $"Litres: {litres:N2} L\n" +

                    $"Total Cost: J${totalCost:N2}\n" +

                    $"Cost Per Litre: J${costPerLitre:N2}\n" +

                    $"Odometer: {odometer:N2} km\n" +

                    $"Full Tank: {(fullTank ? "Yes" : "No")}\n" +

                    $"Receipt Number: {receiptNumber ?? "N/A"}\n" +

                    $"Payment Method: {paymentMethod}\n" +

                    $"Entered By: {currentUserName}\n\n" +

                    "Do you want to save this fuel record?",

                    "Confirm Fuel Record",

                    MessageBoxButtons.YesNo,

                    MessageBoxIcon.Question,

                    MessageBoxDefaultButton.Button2);


            // CANCEL IF USER SELECTS NO

            if (confirmation != DialogResult.Yes)
            {
                return;
            }


            // DECLARE FUEL ENTITY

            Fuel fuel = null;


            try
            {
                //========================================================
                // BEGIN DATABASE TRANSACTION
                //========================================================

                using (var transaction =
                    OneFiDiRoad.Database.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    // VALIDATE ALL DATABASE REQUIREMENTS

                    if (!ValidateFuelBeforeSave())
                    {
                        transaction.Rollback();

                        return;
                    }


                    //====================================================
                    // CREATE NEW FUEL ENTITY
                    //====================================================

                    fuel = new Fuel
                    {
                        VehicleID = vehicleID,

                        DriverID = driverID,

                        FuelDate = fuelDate,

                        FuelStation = fuelStation,

                        Litres = litres,

                        TotalCostJMD = totalCost,

                        OdometerKm = odometer,

                        FullTank = fullTank,

                        ReceiptNumber = receiptNumber,

                        PaymentMethod = paymentMethod,

                        EnteredBy = currentUserID.Value
                    };


                    // ADD FUEL ENTITY

                    OneFiDiRoad.Fuels.Add(fuel);


                    // SAVE DATABASE CHANGES

                    OneFiDiRoad.SaveChanges();


                    // COMMIT TRANSACTION

                    transaction.Commit();
                }
            }
            catch (DbUpdateException ex)
            {
                // REMOVE FAILED ENTITY FROM TRACKING

                if (fuel != null)
                {
                    OneFiDiRoad.Entry(fuel).State =
                        System.Data.Entity.EntityState.Detached;
                }


                // DISPLAY DATABASE ERROR

                MessageBox.Show(

                    "Unable to save the fuel record.\n\n" +

                    ex.GetBaseException().Message,

                    "Database Error",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error);

                return;
            }
            catch (Exception ex)
            {
                // REMOVE FAILED ENTITY FROM TRACKING

                if (fuel != null)
                {
                    OneFiDiRoad.Entry(fuel).State =
                        System.Data.Entity.EntityState.Detached;
                }


                // DISPLAY GENERAL ERROR

                MessageBox.Show(

                    "An error occurred while adding the fuel record.\n\n" +

                    ex.GetBaseException().Message,

                    "Application Error",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error);

                return;
            }


            // SUCCESS MESSAGE

            MessageBox.Show(
                "Fuel record added successfully!",
                "Fuel Management",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);


            // REFRESH FUEL RECORDS

            RefreshFuelRecords();
        }


        //================================================================
        // SELECT FUEL RECORD FROM DATAGRIDVIEW
        //================================================================

        private void DGV_Fuel_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // PREVENT PREMATURE EVENT EXECUTION

            if (!fuelControlsReady ||
                isLoadingFuelOptions ||
                OneFiDiRoad == null)
            {
                return;
            }


            // PREVENT COLUMN HEADER SELECTION

            if (e.RowIndex < 0 ||
                e.RowIndex >= DGV_Fuel.Rows.Count)
            {
                return;
            }


            try
            {
                // RESET PREVIOUS SELECTION

                selectedFuelRecordID = 0;

                originalSelectedFuel = null;


                // RETRIEVE SELECTED ROW

                DataGridViewRow row =
                    DGV_Fuel.Rows[e.RowIndex];


                // VERIFY FUEL RECORD ID EXISTS

                if (row.Cells["FuelRecordID"].Value == null ||
                    row.Cells["FuelRecordID"].Value == DBNull.Value)
                {
                    ClearFuelFields(false);

                    return;
                }


                // RETRIEVE FUEL RECORD ID

                int fuelRecordID =
                    Convert.ToInt32(
                        row.Cells["FuelRecordID"].Value);


                //========================================================
                // RETRIEVE ORIGINAL FUEL RECORD
                //========================================================

                var fuel = OneFiDiRoad.Fuels

                    .AsNoTracking()

                    .FirstOrDefault(f =>

                        f.FuelRecordID == fuelRecordID);


                // VERIFY RECORD EXISTS

                if (fuel == null)
                {
                    MessageBox.Show(
                        "The selected fuel record could not be found.",

                        "Fuel Management",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    PopulateDataGrid(TB_Search.Text);

                    ClearFuelFields(false);

                    return;
                }


                //========================================================
                // RESTORE FUEL DATE
                //========================================================

                isLoadingFuelOptions = true;

                DTP_FuelDate.Value =
                    fuel.FuelDate.Date;


                //========================================================
                // RESTORE VEHICLE AND ASSIGNED DRIVER
                //========================================================

                LoadAvailableVehicles(fuel.VehicleID);


                // SUPPRESS EVENTS WHILE POPULATING FIELDS

                isLoadingFuelOptions = true;


                // VERIFY VEHICLE WAS RESTORED

                if (CB_Vehicle.SelectedValue == null ||
                    Convert.ToInt32(CB_Vehicle.SelectedValue)
                        != fuel.VehicleID)
                {
                    MessageBox.Show(
                        "Unable to restore the vehicle associated " +
                        "with this fuel record.",

                        "Vehicle Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    ClearFuelFields(false);

                    return;
                }


                // VERIFY ORIGINAL DRIVER ASSIGNMENT

                if (CB_Driver.SelectedValue == null ||
                    Convert.ToInt32(CB_Driver.SelectedValue)
                        != fuel.DriverID)
                {
                    MessageBox.Show(
                        "The original driver assignment could " +
                        "not be restored.\n\n" +

                        "Please review the vehicle assignment records.",

                        "Assignment Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    ClearFuelFields(false);

                    return;
                }


                //========================================================
                // RESTORE FUEL INFORMATION
                //========================================================

                TB_FuelStation.Text =
                    fuel.FuelStation ?? string.Empty;


                NUD_Litres.Value =
                    fuel.Litres;


                NUD_TotalCostJMD.Value =
                    fuel.TotalCostJMD;


                NUD_OdometerKm.Value =
                    fuel.OdometerKm;


                CHK_FullTank.Checked =
                    fuel.FullTank;


                //========================================================
                // RESTORE RECEIPT NUMBER
                //========================================================

                TB_ReceiptNumber.Text =
                    fuel.ReceiptNumber ?? string.Empty;


                //========================================================
                // RESTORE PAYMENT METHOD
                //========================================================

                int paymentIndex =
                    CB_PaymentMethod.FindStringExact(
                        fuel.PaymentMethod ?? string.Empty);


                if (paymentIndex < 0)
                {
                    MessageBox.Show(
                        "The original payment method is not " +
                        "available in the payment options.",

                        "Payment Method Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    ClearFuelFields(false);

                    return;
                }


                CB_PaymentMethod.SelectedIndex =
                    paymentIndex;


                //========================================================
                // DISPLAY ORIGINAL USER WHO ENTERED RECORD
                //========================================================

                TB_EnteredBy.Text = "N/A";


                if (fuel.EnteredBy.HasValue)
                {
                    var enteredByUser = OneFiDiRoad.Users

                        .AsNoTracking()

                        .FirstOrDefault(u =>

                            u.UserID == fuel.EnteredBy.Value);


                    if (enteredByUser != null)
                    {
                        TB_EnteredBy.Text =
                            enteredByUser.UserName;
                    }
                }


                //========================================================
                // STORE SELECTED RECORD INFORMATION
                //========================================================

                selectedFuelRecordID =
                    fuel.FuelRecordID;


                originalSelectedFuel =
                    fuel;


                // RECALCULATE COST PER LITRE

                CalculateCostPerLitre();


                // UPDATE MANAGEMENT BUTTONS

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                // RESET SELECTION AFTER ERROR

                selectedFuelRecordID = 0;

                originalSelectedFuel = null;


                MessageBox.Show(
                    "Error selecting fuel record:\n\n" +

                    ex.GetBaseException().Message,

                    "Fuel Management Error",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error);


                ClearFuelFields(false);
            }
            finally
            {
                // RESTORE NORMAL CONTROL EVENTS

                isLoadingFuelOptions = false;
            }
        }


        //================================================================
        // LITRES VALUE CHANGED
        //================================================================

        private void NUD_Litres_ValueChanged(
            object sender, EventArgs e)
        {
            // PREVENT PREMATURE CALCULATIONS

            if (!fuelControlsReady ||
                isLoadingFuelOptions)
            {
                return;
            }


            // RECALCULATE COST PER LITRE

            CalculateCostPerLitre();
        }

        //================================================================
        // TOTAL FUEL COST VALUE CHANGED
        //================================================================

        private void NUD_TotalCostJMD_ValueChanged(
            object sender, EventArgs e)
        {
            // PREVENT PREMATURE CALCULATIONS

            if (!fuelControlsReady ||
                isLoadingFuelOptions)
            {
                return;
            }


            // RECALCULATE COST PER LITRE

            CalculateCostPerLitre();
        }

        //================================================================
        // VEHICLE SELECTION CHANGED
        //================================================================

        private void CB_Vehicle_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            // PREVENT PREMATURE EVENT EXECUTION

            if (!fuelControlsReady ||
                isLoadingFuelOptions)
            {
                return;
            }

            // LOAD ASSIGNED DRIVER

            LoadAssignedDrivers();
        }

        //================================================================
        // FUEL DATE VALUE CHANGED
        //================================================================

        private void DTP_FuelDate_ValueChanged(
            object sender, EventArgs e)
        {
            // PREVENT PREMATURE EVENT EXECUTION

            if (!fuelControlsReady ||
                isLoadingFuelOptions)
            {
                return;
            }

            // RELOAD VEHICLES FOR SELECTED DATE

            LoadAvailableVehicles();
        }

        //================================================================
        // CHECK WHETHER FUEL RECORD HAS CHANGED
        //================================================================

        private bool HasFuelRecordChanged(
            Fuel originalFuel, Fuel currentFuel)
        {
            if (originalFuel == null || currentFuel == null)
            {
                return true;
            }

            return

                originalFuel.FuelRecordID !=
                    currentFuel.FuelRecordID ||

                originalFuel.VehicleID !=
                    currentFuel.VehicleID ||

                originalFuel.DriverID !=
                    currentFuel.DriverID ||

                originalFuel.FuelDate !=
                    currentFuel.FuelDate ||

                originalFuel.FuelStation !=
                    currentFuel.FuelStation ||

                originalFuel.Litres !=
                    currentFuel.Litres ||

                originalFuel.TotalCostJMD !=
                    currentFuel.TotalCostJMD ||

                originalFuel.OdometerKm !=
                    currentFuel.OdometerKm ||

                originalFuel.FullTank !=
                    currentFuel.FullTank ||

                originalFuel.ReceiptNumber !=
                    currentFuel.ReceiptNumber ||

                originalFuel.PaymentMethod !=
                    currentFuel.PaymentMethod ||

                originalFuel.EnteredBy !=
                    currentFuel.EnteredBy;
        }

        //================================================================
        // UPDATE FUEL RECORD
        //================================================================

        private void BTN_UpdateFuel_Click(
            object sender, EventArgs e)
        {
            // VERIFY RECORD SELECTION

            if (selectedFuelRecordID <= 0 ||
                originalSelectedFuel == null)
            {
                MessageBox.Show(
                    "Please select a fuel record to update.",

                    "Fuel Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // VALIDATE INPUT FIELDS

            if (!ValidateFuelFields())
            {
                return;
            }


            // DECLARE FUEL ENTITY

            Fuel fuel = null;


            try
            {
                //========================================================
                // RETRIEVE MODIFIED INPUT VALUES
                //========================================================

                int vehicleID =
                    Convert.ToInt32(CB_Vehicle.SelectedValue);

                int driverID =
                    Convert.ToInt32(CB_Driver.SelectedValue);

                DateTime fuelDate =
                    DTP_FuelDate.Value.Date;

                string fuelStation =
                    TB_FuelStation.Text.Trim();

                decimal litres =
                    NUD_Litres.Value;

                decimal totalCost =
                    NUD_TotalCostJMD.Value;

                decimal odometer =
                    NUD_OdometerKm.Value;

                bool fullTank =
                    CHK_FullTank.Checked;

                string receiptNumber =
                    string.IsNullOrWhiteSpace(TB_ReceiptNumber.Text)

                        ? null

                        : TB_ReceiptNumber.Text.Trim();

                string paymentMethod =
                    CB_PaymentMethod.Text.Trim();

                decimal costPerLitre =
                    totalCost / litres;


                //========================================================
                // CREATE PROPOSED FUEL RECORD
                //========================================================

                Fuel modifiedFuel = new Fuel
                {
                    FuelRecordID = selectedFuelRecordID,

                    VehicleID = vehicleID,

                    DriverID = driverID,

                    FuelDate = fuelDate,

                    FuelStation = fuelStation,

                    Litres = litres,

                    TotalCostJMD = totalCost,

                    OdometerKm = odometer,

                    FullTank = fullTank,

                    ReceiptNumber = receiptNumber,

                    PaymentMethod = paymentMethod,

                    EnteredBy = originalSelectedFuel.EnteredBy
                };


                //========================================================
                // CHECK WHETHER ANY INFORMATION WAS MODIFIED
                //========================================================

                if (!HasFuelRecordChanged(
                    originalSelectedFuel, modifiedFuel))
                {
                    MessageBox.Show(
                        "No changes were detected in the selected " +
                        "fuel record.",

                        "No Changes Detected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }


                //========================================================
                // RETRIEVE CURRENT DATABASE RECORD
                //========================================================

                var currentFuel = OneFiDiRoad.Fuels

                    .AsNoTracking()

                    .FirstOrDefault(f =>

                        f.FuelRecordID == selectedFuelRecordID);


                // VERIFY RECORD STILL EXISTS

                if (currentFuel == null)
                {
                    MessageBox.Show(
                        "The selected fuel record no longer exists.",

                        "Record Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    PopulateDataGrid(TB_Search.Text);

                    ClearFuelFields(false);

                    return;
                }


                // CHECK FOR CHANGES MADE BY ANOTHER USER

                if (HasFuelRecordChanged(
                    originalSelectedFuel, currentFuel))
                {
                    MessageBox.Show(
                        "This fuel record has been modified by " +
                        "another user.\n\n" +

                        "Please select the record again before " +
                        "making further changes.",

                        "Concurrent Modification",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    PopulateDataGrid(TB_Search.Text);

                    ClearFuelFields(false);

                    return;
                }


                //========================================================
                // VALIDATE MODIFIED FUEL INFORMATION
                //========================================================

                if (!ValidateFuelBeforeSave(selectedFuelRecordID))
                {
                    return;
                }


                //========================================================
                // CONFIRM FUEL RECORD UPDATE
                //========================================================

                DialogResult confirmation = MessageBox.Show(

                    "Please confirm the updated fuel information:\n\n" +

                    $"Vehicle: {CB_Vehicle.Text}\n" +

                    $"Driver: {CB_Driver.Text}\n" +

                    $"Fuel Date: {fuelDate:dd/MM/yyyy}\n" +

                    $"Fuel Station: {fuelStation}\n" +

                    $"Litres: {litres:N2} L\n" +

                    $"Total Cost: J${totalCost:N2}\n" +

                    $"Cost Per Litre: J${costPerLitre:N2}\n" +

                    $"Odometer: {odometer:N2} km\n" +

                    $"Full Tank: {(fullTank ? "Yes" : "No")}\n" +

                    $"Receipt Number: {receiptNumber ?? "N/A"}\n" +

                    $"Payment Method: {paymentMethod}\n" +

                    $"Originally Entered By: {TB_EnteredBy.Text}\n" +

                    $"Updating User: {currentUserName}\n\n" +

                    "Do you want to update this fuel record?",

                    "Confirm Fuel Update",

                    MessageBoxButtons.YesNo,

                    MessageBoxIcon.Question,

                    MessageBoxDefaultButton.Button2);


                if (confirmation != DialogResult.Yes)
                {
                    return;
                }


                //========================================================
                // BEGIN DATABASE TRANSACTION
                //========================================================

                using (var transaction =
                    OneFiDiRoad.Database.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    // RETRIEVE FRESH DATABASE RECORD

                    var latestFuel = OneFiDiRoad.Fuels

                        .AsNoTracking()

                        .FirstOrDefault(f =>

                            f.FuelRecordID == selectedFuelRecordID);


                    // CHECK FOR CONCURRENT MODIFICATION

                    if (latestFuel == null ||
                        HasFuelRecordChanged(
                            originalSelectedFuel, latestFuel))
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "The fuel record was changed or removed " +
                            "before the update could be completed.\n\n" +

                            "Please select the record again.",

                            "Concurrent Modification",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        PopulateDataGrid(TB_Search.Text);

                        ClearFuelFields(false);

                        return;
                    }


                    // REVALIDATE DATABASE REQUIREMENTS

                    if (!ValidateFuelBeforeSave(selectedFuelRecordID))
                    {
                        transaction.Rollback();

                        return;
                    }


                    //====================================================
                    // RETRIEVE TRACKED FUEL ENTITY
                    //====================================================

                    fuel = OneFiDiRoad.Fuels

                        .FirstOrDefault(f =>

                            f.FuelRecordID == selectedFuelRecordID);


                    if (fuel == null)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "The selected fuel record could not be found.",

                            "Fuel Management",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }


                    // REFRESH TRACKED ENTITY FROM DATABASE

                    OneFiDiRoad.Entry(fuel).Reload();


                    //====================================================
                    // UPDATE FUEL INFORMATION
                    //====================================================

                    fuel.VehicleID = vehicleID;

                    fuel.DriverID = driverID;

                    fuel.FuelDate = fuelDate;

                    fuel.FuelStation = fuelStation;

                    fuel.Litres = litres;

                    fuel.TotalCostJMD = totalCost;

                    fuel.OdometerKm = odometer;

                    fuel.FullTank = fullTank;

                    fuel.ReceiptNumber = receiptNumber;

                    fuel.PaymentMethod = paymentMethod;


                    // IMPORTANT:
                    // DO NOT MODIFY FuelRecordID
                    // DO NOT MODIFY EnteredBy
                    // DO NOT MODIFY CostPerLitreJMD


                    // SAVE DATABASE CHANGES

                    OneFiDiRoad.SaveChanges();


                    // COMMIT TRANSACTION

                    transaction.Commit();
                }
            }
            catch (DbUpdateException ex)
            {
                // REMOVE FAILED ENTITY FROM TRACKING

                if (fuel != null)
                {
                    OneFiDiRoad.Entry(fuel).State =
                        System.Data.Entity.EntityState.Detached;
                }


                MessageBox.Show(

                    "Unable to update the fuel record.\n\n" +

                    ex.GetBaseException().Message,

                    "Database Error",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error);

                return;
            }
            catch (Exception ex)
            {
                // REMOVE FAILED ENTITY FROM TRACKING

                if (fuel != null)
                {
                    OneFiDiRoad.Entry(fuel).State =
                        System.Data.Entity.EntityState.Detached;
                }


                MessageBox.Show(

                    "An error occurred while updating " +
                    "the fuel record.\n\n" +

                    ex.GetBaseException().Message,

                    "Application Error",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error);

                return;
            }


            // SUCCESS MESSAGE

            MessageBox.Show(
                "Fuel record updated successfully!",
                "Fuel Management",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);


            // REFRESH FUEL RECORDS

            RefreshFuelRecords();
        }

        //================================================================
        // SEARCH FUEL RECORDS
        //================================================================

        private void TB_Search_TextChanged(
            object sender, EventArgs e)
        {
            if (!fuelControlsReady ||
                isLoadingFuelOptions ||
                OneFiDiRoad == null)
            {
                return;
            }

            string searchText =
                TB_Search.Text.Trim();


            // RESET SELECTED RECORD IF NECESSARY

            if (selectedFuelRecordID > 0 ||
                originalSelectedFuel != null)
            {
                ClearFuelFields(false);
            }


            // FILTER FUEL RECORDS

            PopulateDataGrid(searchText);
        }

        //================================================================
        // REFRESH FUEL RECORDS
        //================================================================

        private void RefreshFuelRecords()
        {
            // PREVENT PREMATURE EXECUTION

            if (!fuelControlsReady ||
                OneFiDiRoad == null)
            {
                return;
            }


            // TEMPORARILY SUPPRESS CONTROL EVENTS

            isLoadingFuelOptions = true;

            try
            {
                // RESET SEARCH FILTER

                TB_Search.Clear();
            }
            finally
            {
                isLoadingFuelOptions = false;
            }


            // RELOAD FUEL RECORDS FROM DATABASE

            PopulateDataGrid();


            // RESET INPUT FIELDS

            ClearFuelFields();
        }
        //================================================================
        // CLEAR BUTTON
        //================================================================

        private void BTN_Clear_Click(
            object sender, EventArgs e)
        {
            // PREVENT PREMATURE EXECUTION

            if (!fuelControlsReady ||
                OneFiDiRoad == null)
            {
                return;
            }


            // CHECK WHETHER SEARCH FILTER IS ACTIVE

            if (!string.IsNullOrEmpty(TB_Search.Text))
            {
                RefreshFuelRecords();
            }
            else
            {
                ClearFuelFields();
            }
        }

        //================================================================
        // REFRESH BUTTON
        //================================================================

        private void BTN_Refresh_Click(
            object sender, EventArgs e)
        {
            RefreshFuelRecords();
        }

        //================================================================
        // FUEL DATAGRIDVIEW CELL FORMATTING
        //================================================================

        private void DGV_Fuel_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            // PREVENT INVALID ROW OR COLUMN ACCESS

            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                e.ColumnIndex >= DGV_Fuel.Columns.Count)
            {
                return;
            }


            // RETRIEVE COLUMN NAME

            string columnName =
                DGV_Fuel.Columns[e.ColumnIndex].Name;


            //============================================================
            // FORMAT FULL TANK STATUS
            //============================================================

            if (columnName == "FullTank" &&
                e.Value is bool)
            {
                bool fullTank = (bool)e.Value;

                if (fullTank)
                {
                    e.CellStyle.BackColor =
                        Color.Honeydew;

                    e.CellStyle.ForeColor =
                        Color.DarkGreen;
                }
                else
                {
                    e.CellStyle.BackColor =
                        Color.LemonChiffon;

                    e.CellStyle.ForeColor =
                        Color.DarkOrange;
                }
            }


            //============================================================
            // FORMAT COST PER LITRE
            //============================================================

            if (columnName == "CostPerLitreJMD" &&
                e.Value != null &&
                e.Value != DBNull.Value)
            {
                decimal costPerLitre;

                if (decimal.TryParse(
                    e.Value.ToString(), out costPerLitre))
                {
                    if (costPerLitre > 0)
                    {
                        e.CellStyle.ForeColor =
                            Color.DarkGreen;

                        e.CellStyle.BackColor =
                            Color.Honeydew;
                    }
                    else
                    {
                        e.CellStyle.ForeColor =
                            Color.DarkRed;

                        e.CellStyle.BackColor =
                            Color.MistyRose;
                    }
                }
            }


            //============================================================
            // FORMAT MISSING RECEIPT NUMBER
            //============================================================

            if (columnName == "ReceiptNumber")
            {
                if (e.Value == null ||
                    e.Value == DBNull.Value ||
                    string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    e.Value = "N/A";

                    e.CellStyle.ForeColor =
                        Color.DimGray;

                    e.FormattingApplied = true;
                }
            }

        }
        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(panel1);
            Theme.StylePanelBorders(panel2);
            Theme.StylePanelBorders(panel6);
            Theme.StylePanelBorders(PL_FuelHead);
            Theme.StylePanelBorders(PL_FuelInformation);
            Theme.StylePanelBorders(PL_PaymentInformation);
            Theme.StylePanelBorders(PL_TotalFuelRecords);

        }
    }
}
