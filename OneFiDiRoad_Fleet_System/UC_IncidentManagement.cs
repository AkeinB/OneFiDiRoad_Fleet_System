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
                // Validate required fields
                if (string.IsNullOrWhiteSpace(TB_IncidentDescription.Text) ||
                    string.IsNullOrWhiteSpace(TB_Location.Text) ||
                    CB_Driver.SelectedIndex == -1 ||
                    CB_IncidentVehicle.SelectedIndex == -1 ||
                    CB_IncidentStatus.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Please complete all required fields.",
                        "Validation Error");

                    return;
                }
                // Check if the vehicle exists in the database
                var vehicleID = OneFiDiRoad.Vehicles
                    .Where(v => v.Model == CB_IncidentVehicle.Text.Trim())
                    .Select(v => v.VehicleID)
                    .FirstOrDefault();

                var driverID = OneFiDiRoad.Drivers
                    .Where(d => d.FirstName + " " + d.LastName == CB_Driver.Text.Trim())
                    .Select(d => d.DriverID)
                    .FirstOrDefault();

                // Validate required fields
                Incident incident = new Incident
                {
                    VehicleID = vehicleID,
                    DriverID = driverID,
                    Status = CB_IncidentStatus.Text.Trim(),
                    Description = TB_IncidentDescription.Text.Trim(),
                    Location = TB_Location.Text.Trim(),
                    DamageCost = NUD_DamageCost.Value,
                    IncidentDate = DTP_IncidentDate.Value.Date,
                    PoliceReportNumber = TB_PoliceReportNumber.Text.Trim()
                };
                OneFiDiRoad.Incidents.Add(incident);
                OneFiDiRoad.SaveChanges();

                PopulateDataGrid();
                ClearIncidentFields();
                UpdatestatisticsCard();
            }
            catch (Exception ex)
            {

                MessageBox.Show("An error occurred while adding " + ex.Message +
                    "the maintenance record.", "Error",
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
                var driverID = OneFiDiRoad.Drivers
                    .Where(d => d.FirstName + " " + d.LastName == CB_Driver.Text.Trim())
                    .Select(d => d.DriverID)
                    .FirstOrDefault();

                incident.DriverID = 
                    driverID;

                var vehicleID = OneFiDiRoad.Vehicles
                    .Where(v => v.Model == CB_IncidentVehicle.Text.Trim())
                    .Select(v => v.VehicleID)
                    .FirstOrDefault();

                incident.VehicleID =
                    vehicleID;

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

                incident.Status = "Closed";

                OneFiDiRoad.SaveChanges();
                PopulateDataGrid();
                UpdateButtonStates();
                ClearIncidentFields();

            }
            catch (Exception)
            {

                throw;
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
                CB_IncidentVehicle.Text =
                    incident.Vehicle.Model;
            }

            if (incident != null)
            {
                CB_Driver.Text =
                    incident.Driver.FirstName + " " + incident.Driver.LastName;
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
            // vehicles
            CB_IncidentVehicle.Items.Clear();
            CB_IncidentVehicle.DataSource = OneFiDiRoad.Vehicles.Select(v => v.RegistrationNumber +" "+ v.Model).ToList();

            // Drivers
            CB_Driver.Items.Clear();
            CB_Driver.DataSource = OneFiDiRoad.Drivers.Select(d => d.FirstName + " " + d.LastName).ToList();


            // status
            CB_IncidentStatus.Items.Clear();
            
            CB_IncidentStatus.Items.AddRange( new object[]
            {
                "Closed",
                "Resolved",
                "Under Investigation",
                "Reported"
            });


            // Default selections
            TB_Location.Text = null;
            TB_IncidentDescription.Text = null;
            TB_PoliceReportNumber.Text = null;


            // Default 
            CB_Driver.SelectedIndex = -1;
            CB_IncidentVehicle.SelectedIndex = -1;
            CB_IncidentStatus.SelectedIndex = -1;
            NUD_DamageCost.Value = 0;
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

            TB_PoliceReportNumber.Text = null;
            TB_IncidentDescription.Text = null;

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
