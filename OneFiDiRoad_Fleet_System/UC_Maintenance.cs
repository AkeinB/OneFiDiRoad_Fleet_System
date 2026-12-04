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
    public partial class UC_Maintenance : UserControl
    {
        public UC_Maintenance()
        {
            InitializeComponent();
        }

        private void BT_VehiclesServiced_Click(object sender, EventArgs e)
        {
            MainWindow main = (MainWindow)this.FindForm();

            main.Controls.Clear();

            UC_Vehicles vehicles = new UC_Vehicles();
            vehicles.Dock = DockStyle.Fill;

         }
    }
}
