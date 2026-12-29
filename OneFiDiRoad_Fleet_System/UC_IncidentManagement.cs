using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneFiDiRoad_Fleet_System
{
    public partial class DUD_DamageCost : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
       
        private int SelectedIncidentsID = 0;
        public DUD_DamageCost()
        {
            InitializeComponent();
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            Theme.ApplyTheme(this);
            Theme.StyleDataGridView(DGV_Incidents);
            PanelBorderStyle();
            this.BackColor = Theme.ColorTheme.SecondaryBackground2;
        }

       
        // LOAD FORM
        private void DUD_DamageCost_Load(object sender, EventArgs e)
        {
            PopulateDataGrid();
            FormatIncidentGrid();
            InitializeIncidentsControls();
            UpdateButtonStates();
            UpdatestatisticsCard();


        }

        // =================================================================================================================================
        // BUTTONS
        private void BTN_AddIncidentReport_Click(object sender, EventArgs e)
        {
            try
            {
                // VALIDATION
                if (string.IsNullOrWhiteSpace(TB_IncidentDescription.Text) ||
                    string.IsNullOrWhiteSpace(TB_Location.Text) ||
                    CB_Driver.SelectedValue == null ||
                    CB_IncidentVehicle.SelectedValue == null ||
                    CB_IncidentStatus.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Please complete all required fields.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // RETRIEVE SELECTED IDs
                int vehicleID = Convert.ToInt32(
                    CB_IncidentVehicle.SelectedValue);

                int driverID = Convert.ToInt32(
                    CB_Driver.SelectedValue);

                // VERIFY DATABASE RECORDS
                bool vehicleExists = OneFiDiRoad.Vehicles
                    .Any(v => v.VehicleID == vehicleID);

                bool driverExists = OneFiDiRoad.Drivers
                    .Any(d => d.DriverID == driverID);

                if (!vehicleExists || !driverExists)
                {
                    MessageBox.Show(
                        "The selected vehicle or driver could not be found.",
                        "Record Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // CREATE INCIDENT
                Incident incident = new Incident
                {
                    VehicleID = vehicleID,
                    DriverID = driverID,

                    Status = CB_IncidentStatus.Text.Trim(),

                    Description = TB_IncidentDescription.Text.Trim(),

                    Location = TB_Location.Text.Trim(),

                    DamageCost = NUD_DamageCost.Value,

                    IncidentDate = DTP_IncidentDate.Value.Date,

                    PoliceReportNumber =
                        TB_PoliceReportNumber.Text.Trim()
                };

                // SAVE TO DATABASE
                OneFiDiRoad.Incidents.Add(incident);

                OneFiDiRoad.SaveChanges();

                MessageBox.Show(
                    "Incident record added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();

                ClearIncidentFields();

                UpdatestatisticsCard();

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while adding the incident record:\n\n" +
                    ex.GetBaseException().Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BTN_UpdateIncident_Click(object sender, EventArgs e)
        {
            // Check if a vehicle is selected
            if (SelectedIncidentsID == 0)
            {
                MessageBox.Show(
                    "Please select an incident to update.",
                    "No Record Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(TB_IncidentDescription.Text) ||
                string.IsNullOrWhiteSpace(TB_Location.Text) ||
                CB_Driver.SelectedIndex == -1 ||
                CB_IncidentVehicle.SelectedIndex == -1||
                CB_IncidentStatus.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Validation Error");

                return;
            }

            // Confirm update
            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this maintenance record?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Find the incident in the database
                Incident incident = OneFiDiRoad.Incidents
                    .FirstOrDefault(i =>
                        i.IncidentID == SelectedIncidentsID);

                if (incident == null)
                {
                    MessageBox.Show(
                        "The selected incident could not be found.",
                        "Incident Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Update properties
                incident.Description =
                    TB_IncidentDescription.Text.Trim();

                incident.Location =
                    TB_Location.Text.Trim();

               

                incident.Status =
                    CB_IncidentStatus.SelectedItem.ToString();

                int driverID = Convert.ToInt32(CB_Driver.SelectedValue);

                int vehicleID = Convert.ToInt32(CB_IncidentVehicle.SelectedValue);

                incident.DriverID = driverID;

                incident.VehicleID = vehicleID;

                incident.IncidentDate =
                    DTP_IncidentDate.Value.Date;

                incident.DamageCost =
                    NUD_DamageCost.Value;

                incident.PoliceReportNumber = 
                    TB_PoliceReportNumber.Text.Trim();

                // Save changes to database
                OneFiDiRoad.SaveChanges();

                MessageBox.Show(
                    "Incident record updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();
                ClearIncidentFields();
                UpdatestatisticsCard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating incident record:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BTN_ClearIncident_Click(object sender, EventArgs e)
        {
            ClearIncidentFields();
        }

        private void BTN_CloseIncident_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedIncidentsID == 0)
                {
                    MessageBox.Show(
                        "Please select an incident to close.",
                        "No Record Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                Incident incident = OneFiDiRoad.Incidents
                    .FirstOrDefault(i =>
                        i.IncidentID == SelectedIncidentsID);

                if (incident == null)
                {
                    MessageBox.Show(
                        "The selected incident could not be found.",
                        "Incident Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to close this incident?",
                    "Confirm Closure",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                incident.Status = "Closed";

                OneFiDiRoad.SaveChanges();

                MessageBox.Show(
                    "Incident closed successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();

                ClearIncidentFields();

                UpdatestatisticsCard();

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error closing incident:\n\n" +
                    ex.GetBaseException().Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BTN_RefreshIncident_Click(object sender, EventArgs e)
        {
            ClearIncidentFields();
            PopulateDataGrid();
            UpdatestatisticsCard();
        }


        // =================================================================================================================================
        // DATA GRID EVENTS
        private void DGV_Incidents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on column headers
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = DGV_Incidents.Rows[e.RowIndex];

            // Store the selected IncidentID
            SelectedIncidentsID = Convert.ToInt32(
                row.Cells["IncidentID"].Value);

            // Populate text fields
            Incident incident =
                            OneFiDiRoad.Incidents
                            .FirstOrDefault(i =>
                                i.IncidentID == SelectedIncidentsID);

            if (incident != null)
            {
                CB_IncidentVehicle.SelectedValue = incident.VehicleID;

                CB_Driver.SelectedValue = incident.DriverID;
            }

            CB_IncidentStatus.Text =
               Convert.ToString(row.Cells["Status"].Value);


            TB_IncidentDescription.Text =
                Convert.ToString(row.Cells["Description"].Value);

            TB_Location.Text =
                Convert.ToString(row.Cells["Location"].Value);

            TB_PoliceReportNumber.Text =
                Convert.ToString(row.Cells["PoliceReportNumber"].Value);

            // Populate odemeter and cost numeric up-down controls
            NUD_DamageCost.Value =
                Convert.ToDecimal(row.Cells["DamageCost"].Value);

            DTP_IncidentDate.Value =
                Convert.ToDateTime(row.Cells["IncidentDate"].Value);


            UpdateButtonStates();
        }

        // =================================================================================================================================
        // HELPER METHODS

        private void PopulateDataGrid()
        {
            try
            {
                var incidents = OneFiDiRoad.Incidents.Select(u => new
                {
                    u.IncidentID,
                    Make = u.Vehicle.Model,
                    driver = u.Driver.FirstName + " " + u.Driver.LastName,
                    u.IncidentDate,
                    u.Location,
                    u.Description,
                    u.DamageCost,
                    u.PoliceReportNumber,
                    u.Status,
                }).ToList();

                DGV_Incidents.DataSource = incidents;
                DGV_Incidents.Columns["IncidentID"].HeaderText = "Incident ID";
                DGV_Incidents.Columns["Make"].HeaderText = "Vehicle";
                DGV_Incidents.Columns["driver"].HeaderText = "Driver";
                DGV_Incidents.Columns["IncidentDate"].HeaderText = "Incident Date";
                DGV_Incidents.Columns["Location"].HeaderText = "Location";
                DGV_Incidents.Columns["Description"].HeaderText = "Description";
                DGV_Incidents.Columns["DamageCost"].HeaderText = "Damage Cost";
                DGV_Incidents.Columns["PoliceReportNumber"].HeaderText = "Police Report Number";
                DGV_Incidents.Columns["Status"].HeaderText = "Status";
                DGV_Incidents.Columns["IncidentID"].Visible = false; // Hide the IncidentID column

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void FormatIncidentGrid()
        {
            // Format date
            DGV_Incidents.Columns["IncidentDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            DGV_Incidents.Columns["DamageCost"]
                .DefaultCellStyle.Format = "N2"; // Currency format with 2 decimal places
            //DGV_Incidents.Columns["PoliceReportNumber"]
            //    .DefaultCellStyle.NullValue = "N/A";

        }

        // Initialize vehicle input controls
        private void InitializeIncidentsControls()
        {
            // VEHICLE COMBOBOX
            var vehicles = OneFiDiRoad.Vehicles
                .Select(v => new
                {
                    v.VehicleID,
                    DisplayText = v.RegistrationNumber + " - " + v.Model
                })
                .ToList();

            CB_IncidentVehicle.DataSource = vehicles;
            CB_IncidentVehicle.DisplayMember = "DisplayText";
            CB_IncidentVehicle.ValueMember = "VehicleID";
            CB_IncidentVehicle.SelectedIndex = -1;


            // DRIVER COMBOBOX
            var drivers = OneFiDiRoad.Drivers
                .Select(d => new
                {
                    d.DriverID,
                    DisplayText = d.FirstName + " " + d.LastName
                })
                .ToList();

            CB_Driver.DataSource = drivers;
            CB_Driver.DisplayMember = "DisplayText";
            CB_Driver.ValueMember = "DriverID";
            CB_Driver.SelectedIndex = -1;


            // INCIDENT STATUS
            CB_IncidentStatus.Items.Clear();

            CB_IncidentStatus.Items.AddRange(new object[]
            {
                "Closed",
                "Resolved",
                "Under Investigation",
                "Reported"
            });

            CB_IncidentStatus.SelectedIndex = -1;


            // DEFAULT VALUES
            TB_Location.Clear();
            TB_IncidentDescription.Clear();
            TB_PoliceReportNumber.Clear();

            NUD_DamageCost.Value = 0;
            DTP_IncidentDate.Value = DateTime.Today;
        }

        private void UpdateButtonStates()
        {
            bool IncidentSelected = SelectedIncidentsID > 0;
            bool Closed = false;

            if (IncidentSelected)
            {
                Incident incident = OneFiDiRoad.Incidents
                    .FirstOrDefault(i =>
                        i.IncidentID == SelectedIncidentsID);

                Closed = incident?.Status == "Closed";
            }

            BTN_AddIncidentReport.Enabled = !IncidentSelected;

            BTN_UpdateIncident.Enabled =
                IncidentSelected;

            BTN_CloseIncident.Enabled =
                IncidentSelected && !Closed;


            BTN_ClearIncident.Enabled = true;
            BTN_ClearIncident.Enabled = true;
        }

        private void ClearIncidentFields()
        {
            SelectedIncidentsID = 0;

            CB_Driver.SelectedIndex = -1;

            CB_IncidentVehicle.SelectedIndex = -1;

            CB_IncidentStatus.SelectedIndex = -1;

            NUD_DamageCost.Value = 0;

            TB_PoliceReportNumber.Clear();

            TB_IncidentDescription.Clear();

            TB_Location.Clear();

            DTP_IncidentDate.Value = DateTime.Today;

            DGV_Incidents.ClearSelection();

            UpdateButtonStates();
        }

        private void UpdatestatisticsCard()
        {
            
            LB_TotalIncidentsAmount.Text = OneFiDiRoad.Incidents.Count().ToString();

            LB_ResolvedAmount.Text = OneFiDiRoad.Incidents.Count(i => i.Status == "Resolved").ToString();

            LB_ReportedIncidentsAmounts.Text = OneFiDiRoad.Incidents.Count(i => i.Status == "Reported").ToString();
         
        }

        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(PL_IncidentHead);
            Theme.StylePanelBorders(panel2);
            Theme.StylePanelBorders(PL_IncidentInfo);
            Theme.StylePanelBorders(PL_IncidentDetails);
            Theme.StylePanelBorders(PL_ReportedIncidents);
            Theme.StylePanelBorders(PL_TotalIncidents);
            Theme.StylePanelBorders(PL_Resolved);

        }
    }
}
