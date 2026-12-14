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
    public partial class UC_ServiceShedule : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
        private int selectedServiceId = 0;
        public UC_ServiceShedule()
        {
            InitializeComponent();
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            Theme.ApplyTheme(this);
            Theme.StyleDataGridView(DGV_ServiceSchedule);
            PanelBorderStyle();

            this.BackColor = Theme.ColorTheme.SecondaryBackground2;
        }

        // Form loader
        private void UC_ServiceShedule_Load(object sender, EventArgs e)
        {
            PopulateDataGrid();
            FormatServiceScheduleGrid();
            InitializeServiceSheduleControls();
            UpdateButtonStates();


            updatestatisticsCard();
        }

        // ======================================================================================================
        //BUTTONS
        private void BT_AddSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                if (NUD_Odometer.Value == 0 ||
                CB_ServiceType.SelectedIndex == -1 ||
                CB_SelectVehicle.SelectedIndex == -1)
                {
                    MessageBox.Show("Please fill in all required fields.",
                        "Required Fields");

                    return;
                }
                // Check if the vehicle exists in the database
                var vehicleID = OneFiDiRoad.Vehicles
                    .Where(v => v.Model == CB_SelectVehicle.SelectedItem.ToString())
                    .Select(v => v.VehicleID)
                    .FirstOrDefault();

                // Validate required fields
                ServiceSchedule service = new ServiceSchedule
                {
                    VehicleID = vehicleID,
                    ServiceType = CB_ServiceType.SelectedItem.ToString(),
                    NextServiceDate = DTP_NextServiceDate.Value,
                    NextServiceOdometerKm = NUD_Odometer.Value
                };
                OneFiDiRoad.ServiceSchedules.Add(service);
                OneFiDiRoad.SaveChanges();

                MessageBox.Show("Maintenance record added successfully");


                PopulateDataGrid();
                ClearServiceScheduleFields();
            }
            catch (Exception)
            {

                MessageBox.Show("An error occurred while adding " +
                    "the maintenance record.", "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            updatestatisticsCard();
        }

        private void BT_UpdateSchedule_Click(object sender, EventArgs e)
        {
            // Check if a service record is selected
            if (selectedServiceId == 0)
            {
                MessageBox.Show(
                    "Please select a service record to update.",
                    "No Record Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate required fields
            if (CB_SelectVehicle.SelectedIndex == -1 ||
                CB_ServiceType.SelectedIndex == -1 ||
                NUD_Odometer.Value == 0)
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
                "Are you sure you want to update this service record?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Find the service record in the database
                ServiceSchedule service = OneFiDiRoad.ServiceSchedules
                    .FirstOrDefault(s =>
                        s.ScheduleID == selectedServiceId);

                if (service == null)
                {
                    MessageBox.Show(
                        "The selected service record could not be found.",
                        "Maintenance Record Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Update properties

                service.ServiceType =
                    CB_ServiceType.SelectedItem.ToString();

                var vehicleID = OneFiDiRoad.Vehicles
                    .Where(v => v.Model == CB_SelectVehicle.SelectedItem.ToString())
                    .Select(v => v.VehicleID)
                    .FirstOrDefault();

                service.VehicleID = vehicleID;


                service.NextServiceOdometerKm =
                    NUD_Odometer.Value;

                service.NextServiceDate =
                    DTP_NextServiceDate.Value.Date;

                // Save changes to database
                OneFiDiRoad.SaveChanges();

                MessageBox.Show(
                    "Maintenance record updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();
                ClearServiceScheduleFields();
                updatestatisticsCard();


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

        private void BT_ClearSchedule_Click(object sender, EventArgs e)
        {
            ClearServiceScheduleFields();
        }

        private void BT_RecordService_Click(object sender, EventArgs e)
        {

        }

        private void BT_RefreshSchedule_Click(object sender, EventArgs e)
        {
            ClearServiceScheduleFields();
            PopulateDataGrid();
            updatestatisticsCard();
        }


        // ======================================================================================================
        //EVENT HANDLERS
        private void DGV_ServiceSchedule_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on column headers
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = DGV_ServiceSchedule.Rows[e.RowIndex];

            // Store the selected ServiceID
            selectedServiceId = Convert.ToInt32(
                row.Cells["ScheduleID"].Value);

            // Populate text fields
            NUD_Odometer.Value =
                Convert.ToDecimal(row.Cells["NextServiceOdometerKm"].Value);

            // Populate date time field
            object nextServiceDateValue = row.Cells["NextServiceDate"].Value;
            if (nextServiceDateValue != null &&
                nextServiceDateValue != DBNull.Value &&
                DateTime.TryParse(Convert.ToString(nextServiceDateValue), out DateTime nextServiceDate))
            {
                DTP_NextServiceDate.Value = nextServiceDate;
            }
            else
            {
                DTP_NextServiceDate.Value = DateTime.Today;
            }

            // Populate select vehicle
            CB_SelectVehicle.Text =
                Convert.ToString(row.Cells["Model"].Value);

            CB_ServiceType.Text =
                 Convert.ToString(row.Cells["ServiceType"].Value);

            UpdateButtonStates();

        }

        // ======================================================================================================
        //HELPER METHODS

        private void PopulateDataGrid()
        {
            var serviceSchedule = OneFiDiRoad.ServiceSchedules.OrderByDescending(s => s.NextServiceDate).Select(s => new
            {
                s.ScheduleID,
                Model = s.Vehicle.Model,
                s.ServiceType,
                s.NextServiceDate,
                s.NextServiceOdometerKm
            }).ToList();

            DGV_ServiceSchedule.DataSource = serviceSchedule;
            DGV_ServiceSchedule.Columns["Model"].HeaderText = "Vehicle Model";
            DGV_ServiceSchedule.Columns["ServiceType"].HeaderText = "Service Type";
            DGV_ServiceSchedule.Columns["NextServiceDate"].HeaderText = "Next Service Date";
            DGV_ServiceSchedule.Columns["NextServiceOdometerKm"].HeaderText = "Next Service Odometer (km)";
            DGV_ServiceSchedule.Columns["ScheduleID"].Visible = false;
        }

        private void FormatServiceScheduleGrid()
        {
            // Format date
            DGV_ServiceSchedule.Columns["NextServiceDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            // Format odometer
            DGV_ServiceSchedule.Columns["NextServiceOdometerKm"]
                .DefaultCellStyle.Format = "N2";
        }
        private void InitializeServiceSheduleControls()
        {
            // Vehicles types
            CB_SelectVehicle.Items.Clear();

            List<string>vehicleModel = OneFiDiRoad.Vehicles.Select(v => v.Model).Distinct().ToList();
            CB_SelectVehicle.DataSource = vehicleModel;


            // Service types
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


            //default selections
            CB_ServiceType.SelectedIndex = -1;
            CB_SelectVehicle.SelectedIndex = -1;



            // Default odometer
            NUD_Odometer.Value = 0;

        }
        private void UpdateButtonStates()
        {
            bool serviceSelected = selectedServiceId > 0;


            BTN_AddSchedule.Enabled = !serviceSelected;

            BTN_UpdateSchedule.Enabled =
                serviceSelected;


            BTN_ClearSchedule.Enabled = true;
            BTN_RefreshSchedule.Enabled = true;
        }

        private void ClearServiceScheduleFields()
        {
            selectedServiceId = 0;



            DTP_NextServiceDate.Value = DateTime.Today;
            NUD_Odometer.Value = 0;

            CB_ServiceType.SelectedIndex = -1;
            CB_SelectVehicle.SelectedIndex = -1;



            DGV_ServiceSchedule.ClearSelection();


            UpdateButtonStates();
        }

        private void updatestatisticsCard()
        {
            LB_ScheduleServiceAmount.Text = OneFiDiRoad.ServiceSchedules.Count().ToString();

            DateTime today = DateTime.Today;
            DateTime serviceDateCheck = today.AddDays(13);
            LB_DueForServiceAmount.Text = OneFiDiRoad.ServiceSchedules
                .Count(s => s.NextServiceDate >= today && s.NextServiceDate < serviceDateCheck)
                .ToString();

        }


        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(PL_ScheduleHead);
            Theme.StylePanelBorders(PL_DueForService);
            Theme.StylePanelBorders(PL_ScheduledServices);
            Theme.StylePanelBorders(PL_ServiceDetails);
            Theme.StylePanelBorders(PL_MaintenanceInfo);

        }
    }
}
