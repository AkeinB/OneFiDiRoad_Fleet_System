using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_Maintenance : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
        private int SelectedMaintenanceID = 0;
       
        public UC_Maintenance()
        {
            InitializeComponent();
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            Theme.ApplyTheme(this);
            Theme.StyleDataGridView(DGV_Maintenance);
            PanelBorderStyle();
            this.BackColor = Theme.ColorTheme.SecondaryBackground2;
        }
        // form loader 
        private void UC_Maintenance_Load(object sender, EventArgs e)
        {
            PopulateDataGrid();
            FormatMaintenanceGrid();
            InitializeMaintenanceControls();
            UpdateButtonStates();

            // Calculate and display the total cost of maintenance
            UpdatestatisticsCard();
        }

        // =================================================================================================================================
        //BUTTONS
        private void BTN_AddMaintenance_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TB_RegistrationNumber.Text.Trim()) ||
                    string.IsNullOrWhiteSpace(TB_ServiceProvider.Text.Trim()) ||
                    string.IsNullOrWhiteSpace(TB_Description.Text.Trim()) ||
                     CB_ServiceType.SelectedIndex == -1 ||
                    NUD_Cost.Value == 0 ||
                    NUD_Odometer.Value == 0)
                {
                    MessageBox.Show("Please fill in all required fields.", 
                        "Required Fields");

                    return;
                }

                // Check if the vehicle exists in the database
                if (CB_SelectVehicle.SelectedIndex == -1 ||
                    CB_SelectVehicle.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Please select a vehicle.",
                        "Vehicle Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                int vehicleID = Convert.ToInt32(CB_SelectVehicle.SelectedValue);

                // Validate required fields
                Maintenance maintenance = new Maintenance
                {
                    VehicleID = vehicleID,
                    ServiceType = CB_ServiceType.SelectedItem.ToString(),
                    ServiceProvider = TB_ServiceProvider.Text.Trim(),
                    Description = TB_Description.Text.Trim(),
                    CostJMD = NUD_Cost.Value,
                    OdometerKm = NUD_Odometer.Value,
                    ServiceDate = DTP_ServiceDate.Value.Date
                };
                OneFiDiRoad.Maintenances.Add(maintenance);
                OneFiDiRoad.SaveChanges();

                PopulateDataGrid();
                ClearMaintenanceFields();
                UpdatestatisticsCard();
            }
            catch (Exception)
            {

                MessageBox.Show("An error occurred while adding " +
                    "the maintenance record.", "Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
            }
            
        }

        private void BTN_ClearRecord_Click(object sender, EventArgs e)
        {
            ClearMaintenanceFields();
        }

        private void BTN_UpdateRecord_Click(object sender, EventArgs e)
        {
            if (SelectedMaintenanceID == 0)
            {
                MessageBox.Show(
                    "Please select a maintenance record to update.",
                    "No Record Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(TB_ServiceProvider.Text) ||
                string.IsNullOrWhiteSpace(TB_Description.Text) ||
                CB_SelectVehicle.SelectedIndex == -1 ||
                CB_ServiceType.SelectedIndex == -1 ||
                NUD_Cost.Value <= 0 ||
                NUD_Odometer.Value <= 0)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (CB_SelectVehicle.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a valid vehicle.",
                    "Invalid Vehicle",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this maintenance record?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                // Retrieve the selected VehicleID directly from the ComboBox
                int vehicleID = Convert.ToInt32(CB_SelectVehicle.SelectedValue);

                // Find the maintenance record
                Maintenance maintenance = OneFiDiRoad.Maintenances
                    .FirstOrDefault(m =>
                        m.MaintenanceID == SelectedMaintenanceID);

                if (maintenance == null)
                {
                    MessageBox.Show(
                        "The selected maintenance record could not be found.",
                        "Record Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Confirm that the vehicle still exists
                bool vehicleExists = OneFiDiRoad.Vehicles
                    .Any(v => v.VehicleID == vehicleID);

                if (!vehicleExists)
                {
                    MessageBox.Show(
                        "The selected vehicle could not be found.",
                        "Vehicle Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Update maintenance information
                maintenance.VehicleID = vehicleID;

                maintenance.ServiceType =
                    CB_ServiceType.SelectedItem.ToString();

                maintenance.ServiceProvider =
                    TB_ServiceProvider.Text.Trim();

                maintenance.Description =
                    TB_Description.Text.Trim();

                maintenance.CostJMD =
                    NUD_Cost.Value;

                maintenance.OdometerKm =
                    NUD_Odometer.Value;

                maintenance.ServiceDate =
                    DTP_ServiceDate.Value.Date;

                OneFiDiRoad.SaveChanges();

                MessageBox.Show(
                    "Maintenance record updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();
                ClearMaintenanceFields();
                UpdatestatisticsCard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating maintenance record:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BTN_RefreshMaintenance_Click(object sender, EventArgs e)
        {
            ClearMaintenanceFields();
            PopulateDataGrid();
            UpdatestatisticsCard();
        }

        // =================================================================================================================================
        //EVENT HANDLERS
        private void DGV_Maintenance_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = DGV_Maintenance.Rows[e.RowIndex];

            SelectedMaintenanceID =
                Convert.ToInt32(row.Cells["MaintenanceID"].Value);

            // Retrieve the actual VehicleID from the grid
            int vehicleID =
                Convert.ToInt32(row.Cells["VehicleID"].Value);

            // Select the matching vehicle in the ComboBox
            CB_SelectVehicle.SelectedValue = vehicleID;

            TB_Description.Text =
                Convert.ToString(row.Cells["Description"].Value);

            TB_ServiceProvider.Text =
                Convert.ToString(row.Cells["ServiceProvider"].Value);

            CB_ServiceType.SelectedItem =
                Convert.ToString(row.Cells["ServiceType"].Value);

            object serviceDateValue = row.Cells["ServiceDate"].Value;

            if (serviceDateValue != null &&
                serviceDateValue != DBNull.Value &&
                DateTime.TryParse(
                    Convert.ToString(serviceDateValue),
                    out DateTime serviceDate))
            {
                DTP_ServiceDate.Value = serviceDate;
            }
            else
            {
                DTP_ServiceDate.Value = DateTime.Today;
            }

            NUD_Odometer.Value =
                Convert.ToDecimal(row.Cells["OdometerKm"].Value);

            NUD_Cost.Value =
                Convert.ToDecimal(row.Cells["CostJMD"].Value);

            UpdateButtonStates();
        }

        // =================================================================================================================================
        //HELPER METHODS

        private void PopulateDataGrid()
        {
            try
            {
                var maintenance = OneFiDiRoad.Maintenances.Select(u => new
                {
                    u.MaintenanceID,
                    u.VehicleID,
                    Vehicle = u.Vehicle.RegistrationNumber,
                    u.ServiceDate,
                    u.ServiceType,
                    u.Description,
                    u.OdometerKm,
                    u.CostJMD,
                    u.ServiceProvider
                }).ToList();

                DGV_Maintenance.DataSource = maintenance;
                DGV_Maintenance.Columns["MaintenanceID"].HeaderText = "Maintenance ID";
                DGV_Maintenance.Columns["vehicle"].HeaderText = "Vehicle";
                DGV_Maintenance.Columns["ServiceDate"].HeaderText = "Service Date";
                DGV_Maintenance.Columns["ServiceType"].HeaderText = "Service Type";
                DGV_Maintenance.Columns["Description"].HeaderText = "Description";
                DGV_Maintenance.Columns["OdometerKm"].HeaderText = "Odometer (km)";
                DGV_Maintenance.Columns["CostJMD"].HeaderText = "Cost (JMD)";
                DGV_Maintenance.Columns["ServiceProvider"].HeaderText = "Service Provider";
                DGV_Maintenance.Columns["MaintenanceID"].Visible = false; // Hide the MaintenanceID column
                DGV_Maintenance.Columns["VehicleID"].Visible = false;

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void FormatMaintenanceGrid()
        {
            // Format date
            DGV_Maintenance.Columns["ServiceDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            // Format odometer
            DGV_Maintenance.Columns["OdometerKm"]
                .DefaultCellStyle.Format = "N2";

        }

        // Initialize vehicle input controls
        private void InitializeMaintenanceControls()
        {
            CB_ServiceType.Items.Clear();

            CB_ServiceType.Items.AddRange(new object[]
            {
                "Oil Change",
                "Tire Rotation",
                "Brake Inspection",
                "Battery Check",
                "Fluid Check",
                "Filter Replacement",
                "Belt and Hose Inspection",
                "Suspension Check",
                "Transmission Service",
                "Wheel Alignment"
            });

            var vehicles = OneFiDiRoad.Vehicles
                .Select(v => new
                {
                    v.VehicleID,
                    DisplayText = v.RegistrationNumber + " - " +
                                  v.Make + " " + v.Model
                })
                .ToList();

            CB_SelectVehicle.DataSource = null;
            CB_SelectVehicle.DisplayMember = "DisplayText";
            CB_SelectVehicle.ValueMember = "VehicleID";
            CB_SelectVehicle.DataSource = vehicles;

            CB_SelectVehicle.SelectedIndex = -1;
            CB_ServiceType.SelectedIndex = -1;

            //LB_Vehicle.Text = "Enter Vehicle Registration Number";

            NUD_Odometer.Value = 0;
            NUD_Cost.Value = 0;
        }

        private void UpdateButtonStates()
        {
            bool MaintenanceSelected = SelectedMaintenanceID > 0;
 

            BTN_AddMaintenance.Enabled = !MaintenanceSelected;

            BTN_UpdateRecord.Enabled =
                MaintenanceSelected;

           
            BTN_ClearRecord.Enabled = true;
            BTN_RefreshMaintenance.Enabled = true;
        }

        private void ClearMaintenanceFields()
        {
            SelectedMaintenanceID = 0;

            CB_ServiceType.SelectedIndex = -1;
            CB_SelectVehicle.SelectedIndex = -1;

            TB_ServiceProvider.Clear();
            TB_Description.Clear();

            NUD_Odometer.Value = 0;
            NUD_Cost.Value = 0;

            DTP_ServiceDate.Value = DateTime.Today;
            DTP_ServiceDate.Checked = false;

            DGV_Maintenance.ClearSelection();

            UpdateButtonStates();
        }

        private void UpdatestatisticsCard()
        {
            // Calculate and display the total cost of maintenance
            Decimal total = OneFiDiRoad.Maintenances.Select(m => (Decimal?)m.CostJMD).Sum() ?? 0m;
            LB_TotalCostAmount.Text = total.ToString("N2");

            LB_ServicedAmount.Text = OneFiDiRoad.Maintenances.Count().ToString();

            LB_ServiceRecordsAmount.Text = OneFiDiRoad.Maintenances.Count().ToString();
        }

        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(PL_MaintenanceHead);
            Theme.StylePanelBorders(PL_MaintenanceInfo);
            Theme.StylePanelBorders(PL_ServiceDetails);
            Theme.StylePanelBorders(PL_ServiceRecords);
            Theme.StylePanelBorders(PL_TotalCost);
            Theme.StylePanelBorders(PL_VehiclesServiced);

        }
    }
}
