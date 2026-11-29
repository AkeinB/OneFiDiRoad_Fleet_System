using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_Vehicles : UserControl
    {
        // Database connection string
        private readonly string connectionString =
            @"Server=.\SQLEXPRESS;
              Database=ONE_FI_DI_ROAD_DB;
              Integrated Security=True;
              TrustServerCertificate=True;";

        private int selectedVehicleID = 0;
        private DataTable vehicleTable = new DataTable();
        public UC_Vehicles()
        {
            InitializeComponent();
            this.BackColor = Theme.ColorTheme.SecondaryBackground2;

            InitializeVehicleControls();

            UpdateButtonStates();

            this.Load += UC_Vehicles_Load;
        }

        // Initialize vehicle input controls
        private void InitializeVehicleControls()
        {
            // Fuel types
            CB_FuelType.Items.Clear();

            CB_FuelType.Items.AddRange(new object[]
            {
                "Gasoline",
                "Diesel",
                "Hybrid",
                "Electric",
                "Other"
            });

            // Vehicle categories
            CB_VehicleCategory.Items.Clear();

            CB_VehicleCategory.Items.AddRange(new object[]
            {
                "Car",
                "SUV",
                "Van",
                "Pickup",
                "Truck",
                "Bus",
                "Motorcycle",
                "Other"
            });

            // Vehicle status
            CB_Status.Items.Clear();

            CB_Status.Items.AddRange(new object[]
            {
                "Active",
                "Inactive",
                "Maintenance",
                "Retired"
            });

            // Default selections
            CB_Status.SelectedIndex = 0;
            CB_FuelType.SelectedIndex = -1;
            CB_VehicleCategory.SelectedIndex = -1;

            // Default year and odometer
            NUD_Year.Value = DateTime.Now.Year;
            NUD_OpeningOdometerKm.Value = 0;

            // Optional insurance expiry date
            DTP_InsuranceExpiryDate.Checked = false;
        }

        private void LoadVehicles()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT
                    VehicleID,
                    VINNumber,
                    RegistrationNumber,
                    Make,
                    Model,
                    [Year],
                    FuelType,
                    InsurancePolicyNumber,
                    InsuranceExpiryDate,
                    OpeningOdometerKm,
                    VehicleCategory,
                    Status
                FROM dbo.Vehicles
                ORDER BY VehicleID DESC";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();

                        conn.Open();
                        adapter.Fill(dt);

                        vehicleTable = dt;
                        vehicleTable.CaseSensitive = false;

                        DGV_Vehicles.DataSource =
                            vehicleTable.DefaultView;

                        FormatVehicleGrid();

                        SearchVehicles();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading vehicles: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FormatVehicleGrid()
        {
            DGV_Vehicles.ReadOnly = true;
            DGV_Vehicles.AllowUserToAddRows = false;
            DGV_Vehicles.AllowUserToDeleteRows = false;
            DGV_Vehicles.AllowUserToResizeRows = false;

            DGV_Vehicles.MultiSelect = false;

            DGV_Vehicles.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DGV_Vehicles.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;

            DGV_Vehicles.RowHeadersVisible = false;

            // Hide internal database ID
            DGV_Vehicles.Columns["VehicleID"].Visible = false;

            // Improve column headings
            DGV_Vehicles.Columns["VINNumber"].HeaderText =
                "VIN Number";

            DGV_Vehicles.Columns["RegistrationNumber"].HeaderText =
                "Registration Number";

            DGV_Vehicles.Columns["FuelType"].HeaderText =
                "Fuel Type";

            DGV_Vehicles.Columns["InsurancePolicyNumber"].HeaderText =
                "Insurance Policy";

            DGV_Vehicles.Columns["InsuranceExpiryDate"].HeaderText =
                "Insurance Expiry";

            DGV_Vehicles.Columns["OpeningOdometerKm"].HeaderText =
                "Opening Odometer (km)";

            DGV_Vehicles.Columns["VehicleCategory"].HeaderText =
                "Vehicle Category";

            // Format date
            DGV_Vehicles.Columns["InsuranceExpiryDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            // Format odometer
            DGV_Vehicles.Columns["OpeningOdometerKm"]
                .DefaultCellStyle.Format = "N2";

            // Display empty insurance information
            DGV_Vehicles.Columns["InsuranceExpiryDate"]
                .DefaultCellStyle.NullValue = "N/A";

            DGV_Vehicles.Columns["InsurancePolicyNumber"]
                .DefaultCellStyle.NullValue = "N/A";
        }


        private void UC_Vehicles_Load(object sender, EventArgs e)
        {
            LoadVehicles();
        }


        private string EscapeSearchValue(string value)
        {
            StringBuilder escaped = new StringBuilder();

            foreach (char character in value)
            {
                switch (character)
                {
                    case '\'':
                        escaped.Append("''");
                        break;

                    case '[':
                        escaped.Append("[[]");
                        break;

                    case ']':
                        escaped.Append("[]]");
                        break;

                    case '%':
                        escaped.Append("[%]");
                        break;

                    case '*':
                        escaped.Append("[*]");
                        break;

                    default:
                        escaped.Append(character);
                        break;
                }
            }

            return escaped.ToString();
        }

        private void SearchVehicles()
        {
            if (vehicleTable.Columns.Count == 0)
            {
                return;
            }

            string search =
                EscapeSearchValue(TB_Search.Text.Trim());

            if (string.IsNullOrWhiteSpace(search))
            {
                vehicleTable.DefaultView.RowFilter = "";
            }
            else
            {
                vehicleTable.DefaultView.RowFilter =
                    $"VINNumber LIKE '%{search}%' OR " +
                    $"RegistrationNumber LIKE '%{search}%' OR " +
                    $"Make LIKE '%{search}%' OR " +
                    $"Model LIKE '%{search}%' OR " +
                    $"Convert([Year], 'System.String') LIKE '%{search}%' OR " +
                    $"FuelType LIKE '%{search}%' OR " +
                    $"VehicleCategory LIKE '%{search}%' OR " +
                    $"Status LIKE '%{search}%'";
            }

            ClearVehicleFields();

            LB_VehicleCount.Text =
                "Showing " + vehicleTable.DefaultView.Count +
                " of " + vehicleTable.Rows.Count + " Vehicles";
        }

        private void ClearVehicleFields()
        {
            selectedVehicleID = 0;

            TB_VINNumber.Clear();
            TB_RegistrationNumber.Clear();
            TB_Make.Clear();
            TB_Model.Clear();
            TB_InsurancePolicyNumber.Clear();

            NUD_Year.Value = DateTime.Now.Year;
            NUD_OpeningOdometerKm.Value = 0;

            CB_FuelType.SelectedIndex = -1;
            CB_VehicleCategory.SelectedIndex = -1;
            CB_Status.SelectedIndex = 0;

            DTP_InsuranceExpiryDate.Value = DateTime.Today;
            DTP_InsuranceExpiryDate.Checked = false;

            DGV_Vehicles.ClearSelection();

            TB_VINNumber.Focus();

            UpdateButtonStates();
        }
        private void BTN_AddVehicle(object sender, EventArgs e)
        {
            if (CB_Status.Text == "Retired")
            {
                MessageBox.Show(
                    "A new vehicle cannot be registered as retired.",
                    "Invalid Vehicle Status",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(TB_VINNumber.Text) ||
                string.IsNullOrWhiteSpace(TB_RegistrationNumber.Text) ||
                string.IsNullOrWhiteSpace(TB_Make.Text) ||
                string.IsNullOrWhiteSpace(TB_Model.Text) ||
                CB_FuelType.SelectedIndex == -1 ||
                CB_VehicleCategory.SelectedIndex == -1 ||
                CB_Status.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                INSERT INTO dbo.Vehicles
                (
                    VINNumber,
                    RegistrationNumber,
                    Make,
                    Model,
                    [Year],
                    FuelType,
                    InsurancePolicyNumber,
                    InsuranceExpiryDate,
                    OpeningOdometerKm,
                    VehicleCategory,
                    Status
                )
                VALUES
                (
                    @VINNumber,
                    @RegistrationNumber,
                    @Make,
                    @Model,
                    @Year,
                    @FuelType,
                    @InsurancePolicyNumber,
                    @InsuranceExpiryDate,
                    @OpeningOdometerKm,
                    @VehicleCategory,
                    @Status
                )";

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@VINNumber", SqlDbType.VarChar, 50)
                            .Value = TB_VINNumber.Text.Trim().ToUpper();

                        cmd.Parameters.Add(
                            "@RegistrationNumber", SqlDbType.VarChar, 20)
                            .Value = TB_RegistrationNumber.Text.Trim().ToUpper();

                        cmd.Parameters.Add(
                            "@Make", SqlDbType.VarChar, 50)
                            .Value = TB_Make.Text.Trim();

                        cmd.Parameters.Add(
                            "@Model", SqlDbType.VarChar, 50)
                            .Value = TB_Model.Text.Trim();

                        cmd.Parameters.Add(
                            "@Year", SqlDbType.Int)
                            .Value = (int)NUD_Year.Value;

                        cmd.Parameters.Add(
                            "@FuelType", SqlDbType.VarChar, 30)
                            .Value = CB_FuelType.Text;

                        cmd.Parameters.Add(
                            "@InsurancePolicyNumber", SqlDbType.VarChar, 50)
                            .Value = string.IsNullOrWhiteSpace(
                                LB_InsurancePolicyNumber.Text)
                                ? (object)DBNull.Value
                                : LB_InsurancePolicyNumber.Text.Trim();

                        cmd.Parameters.Add(
                            "@InsuranceExpiryDate", SqlDbType.Date)
                            .Value = DTP_InsuranceExpiryDate.Checked
                                ? (object)DTP_InsuranceExpiryDate.Value.Date
                                : DBNull.Value;

                        SqlParameter odometer = cmd.Parameters.Add(
                            "@OpeningOdometerKm", SqlDbType.Decimal);

                        odometer.Precision = 12;
                        odometer.Scale = 2;
                        odometer.Value = NUD_OpeningOdometerKm.Value;

                        cmd.Parameters.Add(
                            "@VehicleCategory", SqlDbType.VarChar, 50)
                            .Value = CB_VehicleCategory.Text;

                        cmd.Parameters.Add(
                            "@Status", SqlDbType.VarChar, 20)
                            .Value = CB_Status.Text;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Vehicle added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadVehicles();
                ClearVehicleFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "The VIN or registration number already exists.",
                        "Duplicate Vehicle",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Database error: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding vehicle: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateButtonStates()
        {
            bool vehicleSelected = selectedVehicleID > 0;

            DataRow selectedRow = vehicleTable.Rows
                .Cast<DataRow>()
                .FirstOrDefault(row =>
                    Convert.ToInt32(row["VehicleID"]) ==
                    selectedVehicleID);

            bool retired = selectedRow != null &&
                Convert.ToString(selectedRow["Status"]) == "Retired";

            BTN_AddVehicle_Click.Enabled = !vehicleSelected;

            BTN_UpdateVehicle.Enabled =
                vehicleSelected && !retired;

            BTN_RetireVehicle.Enabled =
                vehicleSelected && !retired;

            BTN_ReactivateVehicle.Enabled =
                vehicleSelected && retired;

            BTN_Clear.Enabled = true;
            BTN_Refresh.Enabled = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void CB_FuelType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void NUD_Year_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void DGV_Vehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on column headers
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = DGV_Vehicles.Rows[e.RowIndex];

            // Store the selected VehicleID
            selectedVehicleID = Convert.ToInt32(
                row.Cells["VehicleID"].Value);

            // Populate text fields
            TB_VINNumber.Text =
                Convert.ToString(row.Cells["VINNumber"].Value);

            TB_RegistrationNumber.Text =
                Convert.ToString(row.Cells["RegistrationNumber"].Value);

            TB_Make.Text =
                Convert.ToString(row.Cells["Make"].Value);

            TB_Model.Text =
                Convert.ToString(row.Cells["Model"].Value);

            // Populate year
            NUD_Year.Value =
                Convert.ToDecimal(row.Cells["Year"].Value);

            // Populate fuel type
            CB_FuelType.Text =
                Convert.ToString(row.Cells["FuelType"].Value);

            // Populate insurance policy number
            TB_InsurancePolicyNumber.Text =
                Convert.ToString(
                    row.Cells["InsurancePolicyNumber"].Value);

            // Handle optional insurance expiry date
            if (row.Cells["InsuranceExpiryDate"].Value != DBNull.Value &&
                row.Cells["InsuranceExpiryDate"].Value != null)
            {
                DTP_InsuranceExpiryDate.Value =
                    Convert.ToDateTime(
                        row.Cells["InsuranceExpiryDate"].Value);

                DTP_InsuranceExpiryDate.Checked = true;
            }
            else
            {
                DTP_InsuranceExpiryDate.Value = DateTime.Today;
                DTP_InsuranceExpiryDate.Checked = false;
            }

            // Populate opening odometer
            NUD_OpeningOdometerKm.Value =
                Convert.ToDecimal(
                    row.Cells["OpeningOdometerKm"].Value);

            // Populate vehicle category
            CB_VehicleCategory.Text =
                Convert.ToString(
                    row.Cells["VehicleCategory"].Value);

            // Populate vehicle status
            CB_Status.Text =
                Convert.ToString(row.Cells["Status"].Value);
            UpdateButtonStates();
        }

        private void BTN_UpdateVehicle_Click(object sender, EventArgs e)
        {
            // Check if a vehicle is selected
            if (selectedVehicleID == 0)
            {
                MessageBox.Show(
                    "Please select a vehicle to update.",
                    "No Vehicle Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (CB_Status.Text == "Retired")
            {
                MessageBox.Show(
                    "Please use the Retire Vehicle button " +
                    "to retire a vehicle.",
                    "Retirement Restricted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(TB_VINNumber.Text) ||
                string.IsNullOrWhiteSpace(TB_RegistrationNumber.Text) ||
                string.IsNullOrWhiteSpace(TB_Make.Text) ||
                string.IsNullOrWhiteSpace(TB_Model.Text) ||
                CB_FuelType.SelectedIndex == -1 ||
                CB_VehicleCategory.SelectedIndex == -1 ||
                CB_Status.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Confirm update
            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this vehicle?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                UPDATE dbo.Vehicles
                SET
                    VINNumber = @VINNumber,
                    RegistrationNumber = @RegistrationNumber,
                    Make = @Make,
                    Model = @Model,
                    [Year] = @Year,
                    FuelType = @FuelType,
                    InsurancePolicyNumber = @InsurancePolicyNumber,
                    InsuranceExpiryDate = @InsuranceExpiryDate,
                    OpeningOdometerKm = @OpeningOdometerKm,
                    VehicleCategory = @VehicleCategory,
                    Status = @Status
                WHERE VehicleID = @VehicleID AND Status <> 'Retired'";
                   

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@VehicleID", SqlDbType.Int)
                            .Value = selectedVehicleID;

                        cmd.Parameters.Add(
                            "@VINNumber", SqlDbType.VarChar, 50)
                            .Value = TB_VINNumber.Text.Trim().ToUpper();

                        cmd.Parameters.Add(
                            "@RegistrationNumber", SqlDbType.VarChar, 20)
                            .Value = TB_RegistrationNumber.Text.Trim().ToUpper();

                        cmd.Parameters.Add(
                            "@Make", SqlDbType.VarChar, 50)
                            .Value = TB_Make.Text.Trim();

                        cmd.Parameters.Add(
                            "@Model", SqlDbType.VarChar, 50)
                            .Value = TB_Model.Text.Trim();

                        cmd.Parameters.Add(
                            "@Year", SqlDbType.Int)
                            .Value = (int)NUD_Year.Value;

                        cmd.Parameters.Add(
                            "@FuelType", SqlDbType.VarChar, 30)
                            .Value = CB_FuelType.Text;

                        cmd.Parameters.Add(
                            "@InsurancePolicyNumber", SqlDbType.VarChar, 50)
                            .Value = string.IsNullOrWhiteSpace(
                                TB_InsurancePolicyNumber.Text)
                                ? (object)DBNull.Value
                                : TB_InsurancePolicyNumber.Text.Trim();

                        cmd.Parameters.Add(
                            "@InsuranceExpiryDate", SqlDbType.Date)
                            .Value = DTP_InsuranceExpiryDate.Checked
                                ? (object)DTP_InsuranceExpiryDate.Value.Date
                                : DBNull.Value;

                        SqlParameter odometer = cmd.Parameters.Add(
                            "@OpeningOdometerKm", SqlDbType.Decimal);

                        odometer.Precision = 12;
                        odometer.Scale = 2;
                        odometer.Value = NUD_OpeningOdometerKm.Value;

                        cmd.Parameters.Add(
                            "@VehicleCategory", SqlDbType.VarChar, 50)
                            .Value = CB_VehicleCategory.Text;

                        cmd.Parameters.Add(
                            "@Status", SqlDbType.VarChar, 20)
                            .Value = CB_Status.Text;

                        conn.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show(
                                "The vehicle could not be updated. " +
                                "It may already be retired or no longer exist.",
                                "Update Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Vehicle updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadVehicles();
                ClearVehicleFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "The VIN or registration number already belongs to another vehicle.",
                        "Duplicate Vehicle",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Database error: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating vehicle: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BTN_RetireVehicle_Click(object sender, EventArgs e)
        {
            // Check if a vehicle is selected
            if (selectedVehicleID == 0)
            {
                MessageBox.Show(
                    "Please select a vehicle to retire.",
                    "No Vehicle Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Confirm vehicle retirement
            DialogResult result = MessageBox.Show(
                "Are you sure you want to retire this vehicle?\n\n" +
                "Registration: " + TB_RegistrationNumber.Text + "\n" +
                "Vehicle: " + TB_Make.Text + " " + TB_Model.Text + "\n\n" +
                "All historical records will be preserved.",
                "Confirm Vehicle Retirement",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                UPDATE dbo.Vehicles
                SET Status = 'Retired'
                WHERE VehicleID = @VehicleID
                AND Status <> 'Retired'
                AND NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Assignments
                    WHERE VehicleID = @VehicleID
                    AND EndDate IS NULL
                )";

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@VehicleID", SqlDbType.Int)
                            .Value = selectedVehicleID;

                        conn.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show(
                                "Vehicle could not be retired.\n\n" +
                                "It may already be retired, have an " +
                                "open driver assignment, or no longer exist.",
                                "Retirement Unsuccessful",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Vehicle retired successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadVehicles();
                ClearVehicleFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error retiring vehicle: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TB_Search_TextChanged(object sender, EventArgs e)
        {
            SearchVehicles();
        }
        private void BTN_Clear_Click(object sender, EventArgs e)
        {
            TB_Search.Clear();

            ClearVehicleFields();
        }

        private void BTN_Refresh_Click(object sender, EventArgs e)
        {
            TB_Search.Clear();

            LoadVehicles();

            ClearVehicleFields();
        }

        private void DGV_Vehicles_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (DGV_Vehicles.Columns[e.ColumnIndex].Name != "Status"
                || e.Value == null)
            {
                return;
            }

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

                case "Maintenance":
                    e.CellStyle.BackColor = Color.LightYellow;
                    e.CellStyle.ForeColor = Color.DarkOrange;
                    break;

                case "Retired":
                    e.CellStyle.BackColor = Color.MistyRose;
                    e.CellStyle.ForeColor = Color.DarkRed;
                    break;
            }
        }

        private void BTN_ReactivateVehicle_Click(
            object sender, EventArgs e)
        {
            // Check if a vehicle is selected
            if (selectedVehicleID == 0)
            {
                MessageBox.Show(
                    "Please select a retired vehicle.",
                    "No Vehicle Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Confirm reactivation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to reactivate this vehicle?\n\n" +
                "Registration: " + TB_RegistrationNumber.Text + "\n" +
                "Vehicle: " + TB_Make.Text + " " + TB_Model.Text,
                "Confirm Reactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                UPDATE dbo.Vehicles
                SET Status = 'Active'
                WHERE VehicleID = @VehicleID
                AND Status = 'Retired'";

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@VehicleID", SqlDbType.Int)
                            .Value = selectedVehicleID;

                        conn.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show(
                                "The selected vehicle is not retired " +
                                "or no longer exists.",
                                "Reactivation Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Vehicle reactivated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadVehicles();
                ClearVehicleFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error reactivating vehicle: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}
