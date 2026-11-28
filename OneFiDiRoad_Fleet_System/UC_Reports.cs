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
        }

        private void UC_Reports_Load(object sender, EventArgs e)
        {
            LoadComboBoxInforomation();
        }

        private void LoadComboBoxInforomation()
        {
            try
            {
                CB_ReportType.Text = "Vehicles";
                CB_ReportType.Items.Add("Vehicles");
                CB_ReportType.Items.Add("Drivers");
                CB_ReportType.Items.Add("Fuel");
                CB_ReportType.Items.Add("Trips");
                CB_ReportType.Items.Add("Maintenance");

                
                CB_Driver.DataSource = OneFiDiRoad.Drivers.Select(d => d.FirstName + " " + d.LastName).ToList();

                CB_Vehicle.DataSource = OneFiDiRoad.Vehicles.Select(v => v.Model).ToList();
                
            }
            catch (Exception)
            {

                throw;
            }
           
        }
    }
}
