using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static OneFiDiRoad_Fleet_System.Theme;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace OneFiDiRoad_Fleet_System
{
    public partial class HomeScreenStaff : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
        private readonly User _userInfo;
        private int? currentUserID = null;
        private string currentUserName = string.Empty;
        private string currentUserFullName = string.Empty;
       
        public HomeScreenStaff(User user)
        {
            InitializeComponent();
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();
            _userInfo = user;

            Theme.ApplyTheme(this);
            this.BackColor =
               Theme.ColorTheme.SecondaryBackground2;
            //TLP_UserDetails.BackColor = ColorTheme.SecondaryBackground2;
        }

        private void HomeScreen_Load(object sender, EventArgs e)
        {
          
            LB_FullName.Text = _userInfo.FirstName + " " + _userInfo.LastName;
            PanelBorderStyle();

            // GET DRIVER ID

            int driverID = OneFiDiRoad.Drivers
                .Where(d => d.FirstName == _userInfo.FirstName
                         && d.LastName == _userInfo.LastName)
                .Select(d => d.DriverID)
                .FirstOrDefault();

            if (driverID == 0)
            {
                LB_AssignedVehicle.Text = "Driver record not found.";
                return;
            }


            // GET CURRENT ASSIGNED VEHICLE

            var assignedVehicle = OneFiDiRoad.Assignments
                .Where(a => a.DriverID == driverID
                         && a.EndDate == null)
                .Select(a => new
                {
                    a.Vehicle.RegistrationNumber,
                    a.Vehicle.Make,
                    a.Vehicle.Model
                })
                .FirstOrDefault();


            // DISPLAY VEHICLE DETAILS

            if (assignedVehicle != null)
            {
                LB_AssignedVehicle.Text =
                    assignedVehicle.RegistrationNumber + "-" + 
                    assignedVehicle.Make + " " + assignedVehicle.Model;
            }
            else
            {
                LB_AssignedVehicle.Text = "No vehicle currently assigned.";
            }
        }
        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(panel1);
            Theme.StylePanelBorders(panel2);
            

        }

    }
}
