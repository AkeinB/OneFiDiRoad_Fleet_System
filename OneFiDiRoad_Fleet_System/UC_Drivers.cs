using OneFiDiRoad_Fleet_System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_Drivers : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;

        private int selectedVehicleID = 0;
        private int selectedDriverID;

        private void UC_Drivers_Load(object sender, EventArgs e)
        {
            PopulateDataGrid();
        }

        public UC_Drivers()
        {
            InitializeComponent();

            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            Theme.ApplyTheme(this);
            Theme.StyleDataGridView(DGV_Drivers);

            this.BackColor =
                Theme.ColorTheme.SecondaryBackground2;

            InitializeDriverControls();

            UpdateButtonStates();
        }

        private void ClearDriverFields(bool focusFirstName = true)
        {
            selectedDriverID = 0;

            // Personal information
            TB_FirstName.Clear();
            TB_LastName.Clear();
            TB_PhoneNumber.Clear();
            TB_Email.Clear();

            DTP_DateOfBirth.Value =
                DateTime.Today.AddYears(-18);

            DTP_DateHired.Value = DateTime.Today;

            // Licence information
            TB_LicenceNumber.Clear();

            CB_LicenceClass.SelectedIndex = -1;

            DTP_LicenceExpiryDate.Value = DateTime.Today;

            CB_Status.SelectedIndex = 0;

            // Emergency contact information
            TB_EmergencyContact.Clear();
            TB_EmergencyPhone.Clear();

            // Clear selected row
            DGV_Drivers.ClearSelection();

            // Reset management buttons
            UpdateButtonStates();

            // Return focus only when required
            if (focusFirstName)
            {
                TB_FirstName.Focus();
            }
        }

        public void PopulateDataGrid()
        {
            try
            {
                var drivers = OneFiDiRoad.Drivers
                    .OrderByDescending(d => d.DriverID)
                    .Select(d => new
                    {
                        d.DriverID,
                        d.FirstName,
                        d.LastName,
                        d.PhoneNumber,
                        d.Email,
                        d.DateOfBirth,
                        d.DateHired,
                        d.LicenceNumber,
                        d.LicenceClass,
                        d.LicenceExpiryDate,
                        d.EmergencyContact,
                        d.EmergencyPhone,
                        d.Status
                    })
                    .ToList();

                DGV_Drivers.DataSource = drivers;

                DGV_Drivers.Columns["DriverID"].Visible = false;

                DGV_Drivers.Columns["FirstName"]
                    .HeaderText = "First Name";

                DGV_Drivers.Columns["LastName"]
                    .HeaderText = "Last Name";

                DGV_Drivers.Columns["PhoneNumber"]
                    .HeaderText = "Phone Number";

                DGV_Drivers.Columns["Email"]
                    .HeaderText = "Email Address";

                DGV_Drivers.Columns["DateOfBirth"]
                    .HeaderText = "Date of Birth";

                DGV_Drivers.Columns["DateHired"]
                    .HeaderText = "Date Hired";

                DGV_Drivers.Columns["LicenceNumber"]
                    .HeaderText = "Licence Number";

                DGV_Drivers.Columns["LicenceClass"]
                    .HeaderText = "Licence Class";

                DGV_Drivers.Columns["LicenceExpiryDate"]
                    .HeaderText = "Licence Expiry Date";

                DGV_Drivers.Columns["EmergencyContact"]
                    .HeaderText = "Emergency Contact";

                DGV_Drivers.Columns["EmergencyPhone"]
                    .HeaderText = "Emergency Phone";

                DGV_Drivers.Columns["Status"]
                    .HeaderText = "Driver Status";

                FormatDriverGrid();

                DGV_Drivers.ClearSelection();

                LB_DriverCount.Text =
                    $"Total Drivers: {drivers.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading drivers: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void UpdateButtonStates()
        {
            bool driverSelected = selectedDriverID > 0;

            bool active = false;
            bool inactive = false;
            bool suspended = false;

            if (driverSelected)
            {
                var driver = OneFiDiRoad.Drivers
                    .AsNoTracking()
                    .FirstOrDefault(d =>
                        d.DriverID == selectedDriverID);

                if (driver != null)
                {
                    active = driver.Status == "Active";

                    inactive = driver.Status == "Inactive";

                    suspended = driver.Status == "Suspended";
                }
                else
                {
                    selectedDriverID = 0;
                    driverSelected = false;
                }
            }

            BTN_AddDriver.Enabled = !driverSelected;

            BTN_UpdateDriver.Enabled = driverSelected;

            BTN_DeactivateDriver.Enabled =
                driverSelected && active;

            BTN_ReactivateDriver.Enabled =
                driverSelected && (inactive || suspended);

            BTN_Clear.Enabled = true;

            BTN_Refresh.Enabled = true;
        }

        private void FormatDriverGrid()
        {
            // Ensure columns have been generated
            if (DGV_Drivers.Columns.Count == 0)
            {
                return;
            }

            // Hide primary key
            DGV_Drivers.Columns["DriverID"].Visible = false;

            // PERSONAL INFORMATION

            DGV_Drivers.Columns["FirstName"].HeaderText =
                "First Name";

            DGV_Drivers.Columns["LastName"].HeaderText =
                "Last Name";

            DGV_Drivers.Columns["PhoneNumber"].HeaderText =
                "Phone Number";

            DGV_Drivers.Columns["Email"].HeaderText =
                "Email Address";

            DGV_Drivers.Columns["DateOfBirth"].HeaderText =
                "Date of Birth";

            DGV_Drivers.Columns["DateHired"].HeaderText =
                "Date Hired";


            // LICENCE INFORMATION

            DGV_Drivers.Columns["LicenceNumber"].HeaderText =
                "Licence Number";

            DGV_Drivers.Columns["LicenceClass"].HeaderText =
                "Licence Class";

            DGV_Drivers.Columns["LicenceExpiryDate"].HeaderText =
                "Licence Expiry Date";


            // EMERGENCY CONTACT INFORMATION

            DGV_Drivers.Columns["EmergencyContact"].HeaderText =
                "Emergency Contact";

            DGV_Drivers.Columns["EmergencyPhone"].HeaderText =
                "Emergency Phone";

            DGV_Drivers.Columns["Status"].HeaderText =
                "Driver Status";


            // DATE FORMATTING

            DGV_Drivers.Columns["DateOfBirth"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            DGV_Drivers.Columns["DateHired"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            DGV_Drivers.Columns["LicenceExpiryDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";


            // NULL VALUE FORMATTING

            DGV_Drivers.Columns["Email"]
                .DefaultCellStyle.NullValue = "N/A";

            DGV_Drivers.Columns["EmergencyContact"]
                .DefaultCellStyle.NullValue = "N/A";

            DGV_Drivers.Columns["EmergencyPhone"]
                .DefaultCellStyle.NullValue = "N/A";


            // STATUS COLUMN FORMATTING

            DGV_Drivers.Columns["Status"]
                .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

            DGV_Drivers.Columns["Status"].MinimumWidth = 110;
        }



        private void SearchDrivers(string searchText)
        {
            try
            {
                searchText = searchText.Trim();

                var drivers = OneFiDiRoad.Drivers
                    .AsNoTracking()
                    .Where(d =>
                        string.IsNullOrEmpty(searchText) ||

                        d.FirstName.Contains(searchText) ||

                        d.LastName.Contains(searchText) ||

                        (d.FirstName + " " + d.LastName)
                            .Contains(searchText) ||

                        d.PhoneNumber.Contains(searchText) ||

                        (d.Email != null &&
                            d.Email.Contains(searchText)) ||

                        d.LicenceNumber.Contains(searchText) ||

                        d.LicenceClass.Contains(searchText) ||

                        d.Status.Contains(searchText))

                    .OrderByDescending(d => d.DriverID)

                    .Select(d => new
                    {
                        d.DriverID,
                        d.FirstName,
                        d.LastName,
                        d.PhoneNumber,
                        d.Email,
                        d.DateOfBirth,
                        d.DateHired,
                        d.LicenceNumber,
                        d.LicenceClass,
                        d.LicenceExpiryDate,
                        d.EmergencyContact,
                        d.EmergencyPhone,
                        d.Status
                    })
                    .ToList();

                // Display matching driver records
                DGV_Drivers.DataSource = drivers;

                // Hide primary key
                DGV_Drivers.Columns["DriverID"].Visible = false;

                // Apply grid formatting
                FormatDriverGrid();

                // Reset previous driver selection
                ClearDriverFields(false);

                // Update driver count
                LB_DriverCount.Text =
                    $"Showing {drivers.Count} Drivers";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching drivers:\n" +
                    ex.GetBaseException().Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        //================================================================
        // DATAGRID EVENTS
        //================================================================

        private void DGV_Drivers_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on column headers
            if (e.RowIndex < 0 || e.RowIndex >= DGV_Drivers.Rows.Count)
            {
                return;
            }

            DataGridViewRow row = DGV_Drivers.Rows[e.RowIndex];

            // Store the selected DriverID
            selectedDriverID = Convert.ToInt32(
                row.Cells["DriverID"].Value);

            // PERSONAL INFORMATION

            TB_FirstName.Text =
                Convert.ToString(row.Cells["FirstName"].Value);

            TB_LastName.Text =
                Convert.ToString(row.Cells["LastName"].Value);

            TB_PhoneNumber.Text =
                Convert.ToString(row.Cells["PhoneNumber"].Value);

            TB_Email.Text =
                Convert.ToString(row.Cells["Email"].Value);

            DTP_DateOfBirth.Value =
                Convert.ToDateTime(row.Cells["DateOfBirth"].Value);

            DTP_DateHired.Value =
                Convert.ToDateTime(row.Cells["DateHired"].Value);

            // DRIVER'S LICENCE INFORMATION

            TB_LicenceNumber.Text =
                Convert.ToString(row.Cells["LicenceNumber"].Value);

            CB_LicenceClass.Text =
                Convert.ToString(row.Cells["LicenceClass"].Value);

            DTP_LicenceExpiryDate.Value =
                Convert.ToDateTime(
                    row.Cells["LicenceExpiryDate"].Value);

            CB_Status.Text =
                Convert.ToString(row.Cells["Status"].Value);

            // EMERGENCY CONTACT INFORMATION

            TB_EmergencyContact.Text =
                Convert.ToString(
                    row.Cells["EmergencyContact"].Value);

            TB_EmergencyPhone.Text =
                Convert.ToString(
                    row.Cells["EmergencyPhone"].Value);

            // Update management buttons
            UpdateButtonStates();
        }

        private void DGV_Drivers_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Ignore invalid rows and columns
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            // Apply formatting only to the Status column
            if (DGV_Drivers.Columns[e.ColumnIndex].Name == "Status"
                && e.Value != null)
            {
                string status = e.Value.ToString();

                switch (status)
                {
                    case "Active":

                        e.CellStyle.BackColor = Color.Honeydew;
                        e.CellStyle.ForeColor = Color.DarkGreen;
                        break;

                    case "Inactive":

                        e.CellStyle.BackColor = Color.Gainsboro;
                        e.CellStyle.ForeColor = Color.DimGray;
                        break;

                    case "Suspended":

                        e.CellStyle.BackColor = Color.MistyRose;
                        e.CellStyle.ForeColor = Color.DarkRed;
                        break;

                    default:

                        return;
                }

                // Maintain colours when the row is selected
                e.CellStyle.SelectionBackColor =
                    e.CellStyle.BackColor;

                e.CellStyle.SelectionForeColor =
                    e.CellStyle.ForeColor;

                // Centre the status text
                e.CellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
        }


        private void InitializeDriverControls()
        {
            // PERSONAL INFORMATION

            TB_FirstName.Clear();
            TB_LastName.Clear();
            TB_PhoneNumber.Clear();
            TB_Email.Clear();

            // Date of Birth
            DTP_DateOfBirth.Format =
                DateTimePickerFormat.Custom;

            DTP_DateOfBirth.CustomFormat = "dd/MM/yyyy";
            DTP_DateOfBirth.MaxDate = DateTime.Today;
            DTP_DateOfBirth.Value = DateTime.Today.AddYears(-18);

            // Date Hired
            DTP_DateHired.Format =
                DateTimePickerFormat.Custom;

            DTP_DateHired.CustomFormat = "dd/MM/yyyy";
            DTP_DateHired.MaxDate = DateTime.Today;
            DTP_DateHired.Value = DateTime.Today;


            // DRIVER'S LICENCE INFORMATION

            TB_LicenceNumber.Clear();

            TB_LicenceNumber.CharacterCasing =
                CharacterCasing.Upper;

            // Licence Class ComboBox
            CB_LicenceClass.Items.Clear();

            CB_LicenceClass.Items.AddRange(new object[]
            {
        "Private",
        "General",
        "Motorcycle"
            });

            CB_LicenceClass.DropDownStyle =
                ComboBoxStyle.DropDownList;

            CB_LicenceClass.SelectedIndex = -1;

            // Licence Expiry Date
            DTP_LicenceExpiryDate.Format =
                DateTimePickerFormat.Custom;

            DTP_LicenceExpiryDate.CustomFormat =
                "dd/MM/yyyy";

            DTP_LicenceExpiryDate.Value = DateTime.Today;

            // Driver Status ComboBox
            CB_Status.Items.Clear();

            CB_Status.Items.AddRange(new object[]
            {
        "Active",
        "Inactive",
        "Suspended"
            });

            CB_Status.DropDownStyle =
                ComboBoxStyle.DropDownList;

            CB_Status.SelectedIndex = 0;


            // EMERGENCY CONTACT INFORMATION

            TB_EmergencyContact.Clear();
            TB_EmergencyPhone.Clear();


            // SEARCH

            TB_Search.Clear();


            // DATAGRIDVIEW CONFIGURATION

            DGV_Drivers.ReadOnly = true;
            DGV_Drivers.AllowUserToAddRows = false;
            DGV_Drivers.AllowUserToDeleteRows = false;
            DGV_Drivers.AllowUserToResizeRows = false;
            DGV_Drivers.MultiSelect = false;
            DGV_Drivers.AutoGenerateColumns = true;
            DGV_Drivers.RowHeadersVisible = false;

            DGV_Drivers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DGV_Drivers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;


            // DRIVER COUNT

            LB_DriverCount.Text = "Total Drivers: 0";


            // RESET SELECTED DRIVER

            selectedDriverID = 0;
        }


        private bool ValidateDriverFields()
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(TB_FirstName.Text) ||
                string.IsNullOrWhiteSpace(TB_LastName.Text) ||
                string.IsNullOrWhiteSpace(TB_PhoneNumber.Text) ||
                string.IsNullOrWhiteSpace(TB_LicenceNumber.Text) ||
                CB_LicenceClass.SelectedIndex == -1 ||
                CB_Status.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            // Validate date of birth
            if (DTP_DateOfBirth.Value.Date >
                DateTime.Today.AddYears(-18))
            {
                MessageBox.Show(
                    "The driver must be at least 18 years old.",
                    "Invalid Date of Birth",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            // Validate date hired
            if (DTP_DateHired.Value.Date <
                DTP_DateOfBirth.Value.Date.AddYears(18))
            {
                MessageBox.Show(
                    "Please enter a valid employment date.",
                    "Invalid Date Hired",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            // Validate licence expiry for active drivers
            if (CB_Status.Text == "Active" &&
                DTP_LicenceExpiryDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "An active driver cannot have an expired licence.",
                    "Expired Licence",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            // Validate email if provided
            if (!string.IsNullOrWhiteSpace(TB_Email.Text))
            {
                try
                {
                    var email = new System.Net.Mail.MailAddress(
                        TB_Email.Text.Trim());

                    if (email.Address != TB_Email.Text.Trim())
                    {
                        throw new FormatException();
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show(
                        "Please enter a valid email address.",
                        "Invalid Email",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }
            }

            return true;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }


        //================================================================
        // BUTTONS
        //================================================================

        private void BTN_AddDriver_Click(object sender, EventArgs e)
        {
            // Validate driver information
            if (!ValidateDriverFields())
            {
                return;
            }

            // Prevent adding while another driver is selected
            if (selectedDriverID != 0)
            {
                MessageBox.Show(
                    "Please clear the selected driver before adding a new one.",
                    "Driver Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Driver driver = null;

            try
            {
                string licenceNumber =
                    TB_LicenceNumber.Text.Trim().ToUpper();

                string email =
                    TB_Email.Text.Trim();

                // Check for duplicate licence number
                bool licenceExists = OneFiDiRoad.Drivers
                    .Any(d => d.LicenceNumber == licenceNumber);

                if (licenceExists)
                {
                    MessageBox.Show(
                        "This licence number already exists.",
                        "Duplicate Licence Number",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Check for duplicate email
                if (!string.IsNullOrWhiteSpace(email))
                {
                    bool emailExists = OneFiDiRoad.Drivers
                        .Any(d => d.Email == email);

                    if (emailExists)
                    {
                        MessageBox.Show(
                            "This email address already exists.",
                            "Duplicate Email",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                // Create new Driver entity
                driver = new Driver
                {
                    FirstName =
                        TB_FirstName.Text.Trim(),

                    LastName =
                        TB_LastName.Text.Trim(),

                    PhoneNumber =
                        TB_PhoneNumber.Text.Trim(),

                    Email =
                        string.IsNullOrWhiteSpace(TB_Email.Text)
                            ? null
                            : TB_Email.Text.Trim(),

                    DateOfBirth =
                        DTP_DateOfBirth.Value.Date,

                    DateHired =
                        DTP_DateHired.Value.Date,

                    LicenceNumber =
                        licenceNumber,

                    LicenceClass =
                        CB_LicenceClass.Text,

                    LicenceExpiryDate =
                        DTP_LicenceExpiryDate.Value.Date,

                    EmergencyContact =
                        string.IsNullOrWhiteSpace(
                            TB_EmergencyContact.Text)
                                ? null
                                : TB_EmergencyContact.Text.Trim(),

                    EmergencyPhone =
                        string.IsNullOrWhiteSpace(
                            TB_EmergencyPhone.Text)
                                ? null
                                : TB_EmergencyPhone.Text.Trim(),

                    Status =
                        CB_Status.Text
                };

                // Add driver to Entity Framework
                OneFiDiRoad.Drivers.Add(driver);

                // Save driver to SQL Server
                OneFiDiRoad.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                // Remove failed entity from the context
                if (driver != null)
                {
                    OneFiDiRoad.Entry(driver).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Unable to save driver:\n" +
                    ex.GetBaseException().Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            catch (Exception ex)
            {
                if (driver != null)
                {
                    OneFiDiRoad.Entry(driver).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Error adding driver:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Driver added successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Reload driver records
            PopulateDataGrid();

            // Reset input controls
            ClearDriverFields();
        }


        private void BTN_UpdateDriver_Click(object sender, EventArgs e)
        {
            // Check if a driver is selected
            if (selectedDriverID == 0)
            {
                MessageBox.Show(
                    "Please select a driver to update.",
                    "No Driver Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate driver information
            if (!ValidateDriverFields())
            {
                return;
            }

            // Confirm update
            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this driver?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            Driver driver = null;

            try
            {
                // Find the selected driver
                driver = OneFiDiRoad.Drivers
                    .FirstOrDefault(d =>
                        d.DriverID == selectedDriverID);

                if (driver == null)
                {
                    MessageBox.Show(
                        "The selected driver could not be found.",
                        "Driver Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string licenceNumber =
                    TB_LicenceNumber.Text.Trim().ToUpper();

                string email = TB_Email.Text.Trim();

                // Check for duplicate licence number
                bool licenceExists = OneFiDiRoad.Drivers
                    .Any(d =>
                        d.LicenceNumber == licenceNumber &&
                        d.DriverID != selectedDriverID);

                if (licenceExists)
                {
                    MessageBox.Show(
                        "This licence number belongs to another driver.",
                        "Duplicate Licence Number",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Check for duplicate email
                if (!string.IsNullOrWhiteSpace(email))
                {
                    bool emailExists = OneFiDiRoad.Drivers
                        .Any(d =>
                            d.Email == email &&
                            d.DriverID != selectedDriverID);

                    if (emailExists)
                    {
                        MessageBox.Show(
                            "This email belongs to another driver.",
                            "Duplicate Email",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                // Prevent unauthorized status changes
                if (driver.Status != CB_Status.Text)
                {
                    MessageBox.Show(
                        "Please use the appropriate driver status action.",
                        "Status Change Restricted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }


                // UPDATE PERSONAL INFORMATION

                driver.FirstName =
                    TB_FirstName.Text.Trim();

                driver.LastName =
                    TB_LastName.Text.Trim();

                driver.PhoneNumber =
                    TB_PhoneNumber.Text.Trim();

                driver.Email =
                    string.IsNullOrWhiteSpace(email)
                        ? null
                        : email;

                driver.DateOfBirth =
                    DTP_DateOfBirth.Value.Date;

                driver.DateHired =
                    DTP_DateHired.Value.Date;


                // UPDATE DRIVER'S LICENCE INFORMATION

                driver.LicenceNumber =
                    licenceNumber;

                driver.LicenceClass =
                    CB_LicenceClass.Text;

                driver.LicenceExpiryDate =
                    DTP_LicenceExpiryDate.Value.Date;


                // UPDATE EMERGENCY CONTACT INFORMATION

                driver.EmergencyContact =
                    string.IsNullOrWhiteSpace(
                        TB_EmergencyContact.Text)
                            ? null
                            : TB_EmergencyContact.Text.Trim();

                driver.EmergencyPhone =
                    string.IsNullOrWhiteSpace(
                        TB_EmergencyPhone.Text)
                            ? null
                            : TB_EmergencyPhone.Text.Trim();


                // SAVE CHANGES TO DATABASE

                OneFiDiRoad.SaveChanges();
            }
            catch (Exception ex)
            {
                // Remove failed changes from the context
                if (driver != null)
                {
                    OneFiDiRoad.Entry(driver).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Error updating driver:\n" +
                    ex.GetBaseException().Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Driver updated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Reload driver records
            PopulateDataGrid();

            // Reset input controls
            ClearDriverFields();
        }

        private void BTN_DeactivateDriver_Click(object sender, EventArgs e)
        {
            // Check if a driver is selected
            if (selectedDriverID == 0)
            {
                MessageBox.Show(
                    "Please select a driver to deactivate.",
                    "No Driver Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Driver driver = null;

            try
            {
                // Find the selected driver
                driver = OneFiDiRoad.Drivers
                    .FirstOrDefault(d =>
                        d.DriverID == selectedDriverID);

                if (driver == null)
                {
                    MessageBox.Show(
                        "The selected driver could not be found.",
                        "Driver Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Check current driver status
                if (driver.Status != "Active")
                {
                    MessageBox.Show(
                        "Only active drivers can be deactivated.",
                        "Invalid Driver Status",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Check for an open vehicle assignment
                bool hasOpenAssignment = OneFiDiRoad.Assignments
                    .Any(a =>
                        a.DriverID == selectedDriverID &&
                        a.EndDate == null);

                if (hasOpenAssignment)
                {
                    MessageBox.Show(
                        "This driver currently has an open vehicle assignment.\n\n" +
                        "Please end the assignment before deactivating the driver.",
                        "Deactivation Restricted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Confirm deactivation
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to deactivate this driver?\n\n" +
                    "Driver: " + driver.FirstName + " " +
                    driver.LastName + "\n" +
                    "Licence Number: " + driver.LicenceNumber,
                    "Confirm Deactivation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                {
                    return;
                }

                // Change driver status
                driver.Status = "Inactive";

                // Save changes to database
                OneFiDiRoad.SaveChanges();
            }
            catch (Exception ex)
            {
                // Remove failed changes from the context
                if (driver != null)
                {
                    OneFiDiRoad.Entry(driver).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Error deactivating driver:\n" +
                    ex.GetBaseException().Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Driver deactivated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Reload driver records
            PopulateDataGrid();

            // Reset input controls
            ClearDriverFields();
        }


        private void BTN_ReactivateDriver_Click(object sender, EventArgs e)
        {
            // Check if a driver is selected
            if (selectedDriverID == 0)
            {
                MessageBox.Show(
                    "Please select a driver to reactivate.",
                    "No Driver Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Driver driver = null;

            try
            {
                // Find the selected driver
                driver = OneFiDiRoad.Drivers
                    .FirstOrDefault(d =>
                        d.DriverID == selectedDriverID);

                if (driver == null)
                {
                    MessageBox.Show(
                        "The selected driver could not be found.",
                        "Driver Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Refresh the driver's information from the database
                OneFiDiRoad.Entry(driver).Reload();

                // Check current driver status
                if (driver.Status != "Inactive" &&
                    driver.Status != "Suspended")
                {
                    MessageBox.Show(
                        "Only inactive or suspended drivers can be reactivated.",
                        "Invalid Driver Status",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Check if the driver's licence is valid
                DateTime? licenceExpiryDate =
                    driver.LicenceExpiryDate;

                if (!licenceExpiryDate.HasValue ||
                    licenceExpiryDate.Value.Date < DateTime.Today)
                {
                    MessageBox.Show(
                        "This driver does not have a valid licence.\n\n" +
                        "Please update the licence expiry date " +
                        "before reactivating the driver.",
                        "Invalid Licence",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Confirm reactivation
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to reactivate this driver?\n\n" +
                    "Driver: " + driver.FirstName + " " +
                    driver.LastName + "\n" +
                    "Licence Number: " + driver.LicenceNumber + "\n" +
                    "Current Status: " + driver.Status,
                    "Confirm Reactivation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                {
                    return;
                }

                // Change driver status
                driver.Status = "Active";

                // Save changes to database
                OneFiDiRoad.SaveChanges();
            }
            catch (Exception ex)
            {
                // Remove failed changes from the context
                if (driver != null)
                {
                    OneFiDiRoad.Entry(driver).State =
                        EntityState.Detached;
                }

                MessageBox.Show(
                    "Error reactivating driver:\n" +
                    ex.GetBaseException().Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Driver reactivated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Reload driver records
            PopulateDataGrid();

            // Reset input controls
            ClearDriverFields();
        }
        private void BTN_Clear_Click(object sender, EventArgs e)
        {
            // Clear search textbox
            TB_Search.Clear();

            // Reset all driver input fields
            ClearDriverFields();
        }


        private void BTN_Refresh_Click(object sender, EventArgs e)
        {
            // Clear search or reload records
            if (!string.IsNullOrEmpty(TB_Search.Text))
            {
                TB_Search.Clear();
            }
            else
            {
                PopulateDataGrid();
            }

            // Reset all driver input fields
            ClearDriverFields();
        }



        //================================================================
        // TEXTBOX EVENTS
        //================================================================

        private void TB_Search_TextChanged(object sender, EventArgs e)
        {
            SearchDrivers(TB_Search.Text);
        }

    }
}
