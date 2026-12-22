using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;

        private int selectedVehicleID = 0;
        
        public UC_Vehicles()
        {
            InitializeComponent();
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            Theme.ApplyTheme(this);
            Theme.StyleDataGridView(DGV_Vehicles);
            PanelBorderStyle();
            this.BackColor = Theme.ColorTheme.SecondaryBackground2;

            InitializeVehicleControls();
            

            UpdateButtonStates();

            
        }
        //Form Loader
        private void UC_Vehicles_Load(object sender, EventArgs e)
        {
            PopulateDataGrid();
            FormatVehicleGrid();
            BTN_RetireVehicle.Visible = false;
        }

        //===============================================================================================================================================
        //BUTTONS
        private void BTN_AddVehicle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TB_VINNumber.Text) ||
                string.IsNullOrWhiteSpace(TB_InsurancePolicyNumber.Text) ||
                string.IsNullOrWhiteSpace(TB_RegistrationNumber.Text) ||
                string.IsNullOrWhiteSpace(TB_Make.Text) ||
                string.IsNullOrWhiteSpace(TB_Model.Text) ||
                CB_Status.SelectedIndex == -1 ||
                CB_FuelType.SelectedIndex == -1 ||
                CB_VehicleCategory.SelectedIndex == -1 ||
                NUD_OpeningOdometerKm.Value == 0)
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            try
            {
                Vehicle vehicle = new Vehicle
                {
                    VINNUMBER = TB_VINNumber.Text.Trim(),
                    RegistrationNumber = TB_RegistrationNumber.Text.Trim(),
                    Make = TB_Make.Text.Trim(),
                    Model = TB_Model.Text.Trim(),
                    Year = (int)NUD_Year.Value,
                    FuelType = CB_FuelType.Text,
                    InsurancePolicyNumber =
                        string.IsNullOrWhiteSpace(
                            TB_InsurancePolicyNumber.Text)
                            ? null
                            : TB_InsurancePolicyNumber.Text.Trim(),

                    InsuranceExpiryDate =
                            DTP_InsuranceExpiryDate.Checked
                            ? DTP_InsuranceExpiryDate.Value.Date
                            : (DateTime?)null,

                    OpeningOdometerKm = NUD_OpeningOdometerKm.Value,
                    VehicleCategory = CB_VehicleCategory.Text,
                    Status = CB_Status.Text
                };

                OneFiDiRoad.Vehicles.Add(vehicle);

                OneFiDiRoad.SaveChanges();

                MessageBox.Show("Vehicle added successfully!");

                PopulateDataGrid();

                ClearVehicleFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

            //if (CB_Status.Text == "Retired")
            //{
            //    MessageBox.Show(
            //        "Please use the Retire Vehicle button " +
            //        "to retire a vehicle.",
            //        "Retirement Restricted",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Warning);

            //    return;
            //}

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
                // Find the vehicle in the database
                Vehicle vehicle = OneFiDiRoad.Vehicles
                    .FirstOrDefault(v =>
                        v.VehicleID == selectedVehicleID);

                if (vehicle == null)
                {
                    MessageBox.Show(
                        "The selected vehicle could not be found.",
                        "Vehicle Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Update properties
                vehicle.VINNUMBER =
                    TB_VINNumber.Text.Trim().ToUpper();

                vehicle.RegistrationNumber =
                    TB_RegistrationNumber.Text.Trim().ToUpper();

                vehicle.Make =
                    TB_Make.Text.Trim();

                vehicle.Model =
                    TB_Model.Text.Trim();

                vehicle.Year =
                    (int)NUD_Year.Value;

                vehicle.FuelType =
                    CB_FuelType.Text;

                vehicle.InsurancePolicyNumber =
                    string.IsNullOrWhiteSpace(
                        TB_InsurancePolicyNumber.Text)
                            ? null
                            : TB_InsurancePolicyNumber.Text.Trim();

                vehicle.InsuranceExpiryDate =
                    DTP_InsuranceExpiryDate.Checked
                        ? DTP_InsuranceExpiryDate.Value.Date
                        : (DateTime?)null;

                vehicle.OpeningOdometerKm =
                    NUD_OpeningOdometerKm.Value;

                vehicle.VehicleCategory =
                    CB_VehicleCategory.Text;

                vehicle.Status =
                    CB_Status.Text;

                // Save changes to database
                OneFiDiRoad.SaveChanges();

                MessageBox.Show(
                    "Vehicle updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();

                ClearVehicleFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating vehicle:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BTN_Clear_Click(object sender, EventArgs e)
        {
            TB_Search.Clear();

            ClearVehicleFields();
        }

        private void BTN_ReactivateVehicle_Click(object sender, EventArgs e)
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
                Vehicle vehicle = OneFiDiRoad.Vehicles.FirstOrDefault(v => v.VehicleID == selectedVehicleID);

                if (vehicle == null)
                {
                    MessageBox.Show(
                        "The selected vehicle could not be found.",
                        "Vehicle Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                vehicle.Status = "Active";

                OneFiDiRoad.SaveChanges();

                MessageBox.Show(
                    "Vehicle reactivated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();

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


        private void BTN_Refresh_Click(object sender, EventArgs e)
        {
            TB_Search.Clear();

            PopulateDataGrid();

            ClearVehicleFields();
        }
        private void BTN_RetireVehicle_Click(object sender, EventArgs e)
        {
            
        }

       

        //===============================================================================================================================================
        //DATAGRID EVENTS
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
                Convert.ToString(row.Cells["VINNUMBER"].Value);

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

        //SEARCH EVENT
        private void TB_Search_TextChanged(object sender, EventArgs e)
        {
            SearchVehicles(TB_Search.Text);
        }

        //===============================================================================================================================================
        //HELPER METHODS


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

        //
        public void PopulateDataGrid()
        {
            try
            {
                var vehicles = OneFiDiRoad.Vehicles.Select(u => new
                {
                    u.VehicleID,
                    u.VINNUMBER,
                    u.RegistrationNumber,
                    u.Make,
                    u.Model,
                    u.Year,
                    u.InsurancePolicyNumber,
                    u.FuelType,
                    u.InsuranceExpiryDate,
                    u.OpeningOdometerKm,
                    u.VehicleCategory,
                    u.Status,
                }).ToList();

                DGV_Vehicles.DataSource = vehicles;
                DGV_Vehicles.Columns["VINNUMBER"].HeaderText = "VIN Number";
                DGV_Vehicles.Columns["RegistrationNumber"].HeaderText = "Registration Number";
                DGV_Vehicles.Columns["Make"].HeaderText = "Make";
                DGV_Vehicles.Columns["Year"].HeaderText = "Year";
                DGV_Vehicles.Columns["InsurancePolicyNumber"].HeaderText = "Insurance Policy Number";
                DGV_Vehicles.Columns["FuelType"].HeaderText = "Fuel Type";
                DGV_Vehicles.Columns["InsuranceExpiryDate"].HeaderText = "Insurance Expiry Date";
                DGV_Vehicles.Columns["OpeningOdometerKm"].HeaderText = "Opening Odometer Km";
                DGV_Vehicles.Columns["VehicleCategory"].HeaderText = "Vehicle Category";
                DGV_Vehicles.Columns["Status"].HeaderText = "Vehicle Status";
                DGV_Vehicles.Columns["VehicleID"].Visible = false;
            }
            catch (Exception ex )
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


        // Searches vehicles by VINNumber, registration number,
        // make, model, fuel type, category, or status.
        private void SearchVehicles(string searchText)
        {
            searchText = searchText.Trim();

            var vehicles = OneFiDiRoad.Vehicles
                .Where(v =>
                    string.IsNullOrEmpty(searchText)||
                    v.VINNUMBER.Contains(searchText)||
                    v.RegistrationNumber.Contains(searchText) ||
                    v.Make.Contains(searchText) ||
                    v.Model.Contains(searchText) ||
                    v.FuelType.Contains(searchText) ||
                    v.VehicleCategory.Contains(searchText) ||
                    v.Status.Contains(searchText))
                .Select(v => new
                {
                    v.VehicleID,
                    v.VINNUMBER,
                    v.RegistrationNumber,
                    v.Make,
                    v.Model,
                    v.Year,
                    v.InsurancePolicyNumber,
                    v.FuelType,
                    v.InsuranceExpiryDate,
                    v.OpeningOdometerKm,
                    v.VehicleCategory,
                    v.Status
                })
                .ToList();

            DGV_Vehicles.DataSource = vehicles;

            LB_VehicleCount.Text =
                $"Showing {vehicles.Count} Vehicles";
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
          

        private void UpdateButtonStates()
        {
            bool vehicleSelected = selectedVehicleID > 0;
            bool retired = false;

            if (vehicleSelected)
            {
                Vehicle vehicle = OneFiDiRoad.Vehicles
                    .FirstOrDefault(v =>
                        v.VehicleID == selectedVehicleID);

                retired = vehicle?.Status == "Retired";
            }

            BTN_AddVehicle.Enabled = !vehicleSelected;

            BTN_UpdateVehicle.Enabled =
                vehicleSelected && !retired;

            BTN_RetireVehicle.Enabled =
                vehicleSelected && !retired;

            BTN_ReactivateVehicle.Enabled =
                vehicleSelected && retired;

            BTN_Clear.Enabled = true;
            BTN_Refresh.Enabled = true;
        }

        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(PL_VehicleHead);
            Theme.StylePanelBorders(PL_VehicleDetails);
            Theme.StylePanelBorders(PL_UserBar);
            Theme.StylePanelBorders(panel3);
        }



        //private void DGV_Vehicles_CellFormatting(
        //    object sender, DataGridViewCellFormattingEventArgs e)
        //{
        //    if (e.RowIndex < 0 || e.ColumnIndex < 0)
        //    {
        //        return;
        //    }

        //    if (DGV_Vehicles.Columns[e.ColumnIndex].Name != "Status"
        //        || e.Value == null)
        //    {
        //        return;
        //    }

        //    string status = e.Value.ToString();

        //    switch (status)
        //    {
        //        case "Active":
        //            e.CellStyle.BackColor = Color.Honeydew;
        //            e.CellStyle.ForeColor = Color.DarkGreen;
        //            break;

        //        case "Inactive":
        //            e.CellStyle.BackColor = Color.Gainsboro;
        //            e.CellStyle.ForeColor = Color.DimGray;
        //            break;

        //        case "Maintenance":
        //            e.CellStyle.BackColor = Color.LightYellow;
        //            e.CellStyle.ForeColor = Color.DarkOrange;
        //            break;

        //        case "Retired":
        //            e.CellStyle.BackColor = Color.MistyRose;
        //            e.CellStyle.ForeColor = Color.DarkRed;
        //            break;
        //    }
        //}
      
    }
}
