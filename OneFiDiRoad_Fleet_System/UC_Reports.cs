using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_Reports : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
        public UC_Reports()
        {
            InitializeComponent();
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();
            Theme.ApplyTheme(this);
            Theme.StyleDataGridView(DGV_Reports);
            PanelBorderStyle();

            this.BackColor = Theme.ColorTheme.SecondaryBackground2;
        }

        // FORM LOADER
        private void UC_Reports_Load(object sender, EventArgs e)
        {
            LoadComboBoxInforomation();
        }
        // ====================================================================
        //BUTTONS

        private void BTN_Search_Click(object sender, EventArgs e)
        {
            try
            {

                switch (CB_ReportType.Text)
                {
                    case "Vehicles":
                        GenerateVehicleReport();
                        break;

                    case "Drivers":
                        GenerateDriverReport();
                        break;

                    case "Fuel":
                        GenerateFuelReport();
                        break;

                    case "Trips":
                        GenerateTripsReport();
                        break;

                    case "Maintenance":
                        GenerateMaintenanceReport();
                        break;

                    default:
                        MessageBox.Show(
                        "No Service type selected!",
                        "Error!",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                        break;
                }

            }
            catch (Exception)
            {

                throw;
            }
           
        }

        private void BTN_ClearSchedule_Click(object sender, EventArgs e)
        {
            ClearServiceScheduleFields();
        }

        private void BTN_Export_Click(object sender, EventArgs e)
        {

        }

        // ====================================================================
        // HELPER METHODS

        private void GenerateVehicleReport()
        {
            try
            {
                var query = OneFiDiRoad.Vehicles.AsQueryable();
                // FILTER BY DATE
                if (DTP_DateFrom.Checked && DTP_DateTo.Checked)
                {
                    DateTime dateFrom = DTP_DateFrom.Value.Date;
                    DateTime dateTo = DTP_DateTo.Value.Date;

                    if (dateFrom > dateTo)
                    {
                        MessageBox.Show(
                            "Start date cannot be after end date.");
                        return;
                    }



                    query = query.Where(u =>
                        u.Year >= dateFrom.Year &&
                        u.Year < dateTo.Year);
                }

                else if (DTP_DateFrom.Checked || DTP_DateTo.Checked)
                {
                    MessageBox.Show(
                        "Please enable both dates to filter by date range.");
                    return;
                }


                if (CB_Vehicle.SelectedIndex >= 0)
                {
                    query = query.Where(u => u.Model.Contains(CB_Vehicle.Text));
                }
                
                var vehicles = query
                    .OrderByDescending(d => d.VehicleID)
                    .Select(u => new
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

                LB_RecordsFoundAmount.Text = vehicles.Count.ToString();
                DGV_Reports.DataSource = vehicles;
                DGV_Reports.Columns["VINNUMBER"].HeaderText = "VIN Number";
                DGV_Reports.Columns["RegistrationNumber"].HeaderText = "Registration Number";
                DGV_Reports.Columns["Make"].HeaderText = "Make";
                DGV_Reports.Columns["Year"].HeaderText = "Year";
                DGV_Reports.Columns["InsurancePolicyNumber"].HeaderText = "Insurance Policy Number";
                DGV_Reports.Columns["FuelType"].HeaderText = "Fuel Type";
                DGV_Reports.Columns["InsuranceExpiryDate"].HeaderText = "Insurance Expiry Date";
                DGV_Reports.Columns["OpeningOdometerKm"].HeaderText = "Opening Odometer Km";
                DGV_Reports.Columns["VehicleCategory"].HeaderText = "Vehicle Category";
                DGV_Reports.Columns["Status"].HeaderText = "Vehicle Status";
                DGV_Reports.Columns["VehicleID"].Visible = false;
                
   
            }
            catch (Exception)
            {

                throw;
            }
        }


        private void GenerateDriverReport()
        {
            try
            {
                var query = OneFiDiRoad.Drivers.AsQueryable();
                // FILTER BY DATE
                if (DTP_DateFrom.Checked && DTP_DateTo.Checked)
                {
                    DateTime dateFrom = DTP_DateFrom.Value.Date;
                    DateTime dateTo = DTP_DateTo.Value.Date;

                    if (dateFrom > dateTo)
                    {
                        MessageBox.Show(
                            "Start date cannot be after end date.");
                        return;
                    }


                    DateTime endExclusive = dateTo.AddDays(1);
                    query = query.Where(u =>
                        u.DateHired >= dateFrom &&
                        u.DateHired < endExclusive);
                }

                else if (DTP_DateFrom.Checked || DTP_DateTo.Checked)
                {
                    MessageBox.Show(
                        "Please enable both dates to filter by date range.");
                    return;
                }


                var drivers = query 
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

                LB_RecordsFoundAmount.Text = drivers.Count.ToString();
                DGV_Reports.DataSource = drivers;

                // Hide primary key
                DGV_Reports.Columns["DriverID"].Visible = false;

                // PERSONAL INFORMATION

                DGV_Reports.Columns["FirstName"].HeaderText =
                    "First Name";

                DGV_Reports.Columns["LastName"].HeaderText =
                    "Last Name";

                DGV_Reports.Columns["PhoneNumber"].HeaderText =
                    "Phone Number";

                DGV_Reports.Columns["Email"].HeaderText =
                    "Email Address";

                DGV_Reports.Columns["DateOfBirth"].HeaderText =
                    "Date of Birth";

                DGV_Reports.Columns["DateHired"].HeaderText =
                    "Date Hired";


                // LICENCE INFORMATION

                DGV_Reports.Columns["LicenceNumber"].HeaderText =
                    "Licence Number";

                DGV_Reports.Columns["LicenceClass"].HeaderText =
                    "Licence Class";

                DGV_Reports.Columns["LicenceExpiryDate"].HeaderText =
                    "Licence Expiry Date";


                // EMERGENCY CONTACT INFORMATION

                DGV_Reports.Columns["EmergencyContact"].HeaderText =
                    "Emergency Contact";

                DGV_Reports.Columns["EmergencyPhone"].HeaderText =
                    "Emergency Phone";

                DGV_Reports.Columns["Status"].HeaderText =
                    "Driver Status";


                // DATE FORMATTING

                DGV_Reports.Columns["DateOfBirth"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";

                DGV_Reports.Columns["DateHired"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";

                DGV_Reports.Columns["LicenceExpiryDate"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";


                // NULL VALUE FORMATTING

                DGV_Reports.Columns["Email"]
                    .DefaultCellStyle.NullValue = "N/A";

                DGV_Reports.Columns["EmergencyContact"]
                    .DefaultCellStyle.NullValue = "N/A";

                DGV_Reports.Columns["EmergencyPhone"]
                    .DefaultCellStyle.NullValue = "N/A";

                
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void GenerateFuelReport()
        {
            try
            {
                var query = OneFiDiRoad.Fuels.AsQueryable();

                // FILTER BY DATE
                if (DTP_DateFrom.Checked && DTP_DateTo.Checked)
                {
                    DateTime dateFrom = DTP_DateFrom.Value.Date;
                    DateTime dateTo = DTP_DateTo.Value.Date;

                    if (dateFrom > dateTo)
                    {
                        MessageBox.Show(
                            "Start date cannot be after end date.");
                        return;
                    }

                    DateTime endExclusive = dateTo.AddDays(1);

                    query = query.Where(f =>
                        f.FuelDate >= dateFrom &&
                        f.FuelDate < endExclusive);
                }
                else if (DTP_DateFrom.Checked || DTP_DateTo.Checked)
                {
                    MessageBox.Show(
                        "Please enable both dates to filter by date range.");
                    return;
                }

                // FILTER BY DRIVER
                if (CB_Driver.SelectedIndex >= 0)
                    {
                        string selectedName = CB_Driver.Text.Trim();

                        int driverID = OneFiDiRoad.Drivers
                            .Where(d => (d.FirstName + " " + d.LastName) == selectedName)
                            .Select(d => d.DriverID)
                            .FirstOrDefault();

                        query = query.Where(f => f.DriverID == driverID);
                    }

                    // FILTER BY VEHICLE
                    if (CB_Vehicle.SelectedIndex >= 0)
                    {
                        string selectedModel = CB_Vehicle.Text.Trim();

                        int vehicleID = OneFiDiRoad.Vehicles
                            .Where(v => v.Model == selectedModel)
                            .Select(v => v.VehicleID)
                            .FirstOrDefault();

                        query = query.Where(f => f.VehicleID == vehicleID);
                    }

                    // GET FILTERED RESULTS
                    var fuel = query
                        .OrderByDescending(f => f.FuelRecordID)
                        .Select(f => new
                        {
                            f.FuelRecordID,
                            RegistrationNumber = f.Vehicle.RegistrationNumber,
                            Make = f.Vehicle.Make,
                            Model = f.Vehicle.Model,
                            DriverName = f.Driver.FirstName + " " + f.Driver.LastName,
                            f.FuelDate,
                            f.FuelStation,
                            f.Litres,
                            f.TotalCostJMD,
                            f.CostPerLitreJMD,
                            f.OdometerKm,
                            f.FullTank,
                            f.ReceiptNumber,
                            f.PaymentMethod,
                            EnteredByName = f.User.UserName
                        })
                        .ToList();

                    DGV_Reports.DataSource = fuel;

                    LB_RecordsFoundAmount.Text = fuel.Count.ToString();

                    // FRIENDLY COLUMN HEADINGS

                    DGV_Reports.Columns["RegistrationNumber"]
                         .HeaderText = "Registration";

                    DGV_Reports.Columns["make"]
                         .HeaderText = "Make";

                    DGV_Reports.Columns["model"]
                         .HeaderText = "Model";

                    DGV_Reports.Columns["DriverName"]
                         .HeaderText = "Driver";

                    DGV_Reports.Columns["FuelDate"]
                         .HeaderText = "Fuel Date";

                    DGV_Reports.Columns["FuelStation"]
                         .HeaderText = "Fuel Station";

                    DGV_Reports.Columns["Litres"]
                         .HeaderText = "Litres";

                    DGV_Reports.Columns["TotalCostJMD"]
                         .HeaderText = "Total Cost (JMD)";

                    DGV_Reports.Columns["CostPerLitreJMD"]
                         .HeaderText = "Cost/Litre (JMD)";

                    DGV_Reports.Columns["OdometerKm"]
                         .HeaderText = "Odometer (km)";

                    DGV_Reports.Columns["FullTank"]
                         .HeaderText = "Full Tank";

                    DGV_Reports.Columns["ReceiptNumber"]
                         .HeaderText = "Receipt No.";

                    DGV_Reports.Columns["PaymentMethod"]
                         .HeaderText = "Payment Method";

                    DGV_Reports.Columns["EnteredByName"]
                         .HeaderText = "Entered By";


                    // DATE FORMATTING

                    DGV_Reports.Columns["FuelDate"]
                         .DefaultCellStyle.Format = "dd/MM/yyyy";


                    // NUMERIC FORMATTING

                    DGV_Reports.Columns["Litres"]
                         .DefaultCellStyle.Format = "N2";

                    DGV_Reports.Columns["OdometerKm"]
                         .DefaultCellStyle.Format = "N2";


                    // CURRENCY FORMATTING

                    DGV_Reports.Columns["TotalCostJMD"]
                         .DefaultCellStyle.Format = "'J$'#,##0.00";

                    DGV_Reports.Columns["CostPerLitreJMD"]
                         .DefaultCellStyle.Format = "'J$'#,##0.00";


                    // ALIGN NUMERIC VALUES

                    DGV_Reports.Columns["Litres"]
                         .DefaultCellStyle.Alignment =
                         DataGridViewContentAlignment.MiddleRight;

                    DGV_Reports.Columns["TotalCostJMD"]
                         .DefaultCellStyle.Alignment =
                         DataGridViewContentAlignment.MiddleRight;

                    DGV_Reports.Columns["CostPerLitreJMD"]
                         .DefaultCellStyle.Alignment =
                         DataGridViewContentAlignment.MiddleRight;

                    DGV_Reports.Columns["OdometerKm"]
                         .DefaultCellStyle.Alignment =
                         DataGridViewContentAlignment.MiddleRight;


                    // ALIGN FULL TANK COLUMN

                    DGV_Reports.Columns["FullTank"]
                         .DefaultCellStyle.Alignment =
                         DataGridViewContentAlignment.MiddleCenter;


                    // HANDLE NULL VALUES

                    DGV_Reports.Columns["ReceiptNumber"]
                         .DefaultCellStyle.NullValue = "N/A";

                    DGV_Reports.Columns["CostPerLitreJMD"]
                         .DefaultCellStyle.NullValue = "N/A";
                
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void GenerateTripsReport()
        {
            try
            {
                
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void GenerateMaintenanceReport()
        {
            try
            {

            }
            catch (Exception)
            {

                throw;
            }
        }
        private void LoadComboBoxInforomation()
        {
            try
            {
                CB_ReportType.SelectedIndex = -1;
                CB_ReportType.Items.Add("Vehicles");
                CB_ReportType.Items.Add("Drivers");
                CB_ReportType.Items.Add("Fuel");
                CB_ReportType.Items.Add("Trips");
                CB_ReportType.Items.Add("Maintenance");

                
                CB_Driver.DataSource = OneFiDiRoad.Drivers.Select(d => d.FirstName + " " + d.LastName).ToList();
                
                
                List<string> vehicle = OneFiDiRoad.Vehicles.Select(v => v.Model).Distinct().ToList();
                CB_Vehicle.DataSource = vehicle;
                

                DTP_DateFrom.ShowCheckBox = true;
                DTP_DateTo.ShowCheckBox = true;

                DTP_DateFrom.Checked = false;
                DTP_DateTo.Checked = false;

                CB_Driver.SelectedIndex = -1;
                CB_Vehicle.SelectedIndex = -1;
            }

            catch (Exception)
            {

                throw;
            }
        }

        private void ClearServiceScheduleFields()
        {
            CB_ReportType.SelectedIndex = -1;
            CB_Driver.SelectedIndex = -1;
            CB_Vehicle.SelectedIndex = -1;

            DTP_DateFrom.Checked = false;
            DTP_DateTo.Checked = false;

            DGV_Reports.DataSource = null;

            LB_RecordsFoundAmount.Text = "0";

        }

        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(PL_DataGridViewer);
            Theme.StylePanelBorders(PL_ReportDetails);
            Theme.StylePanelBorders(PL_ReportsHeader);
        }

       
    }
    
}
