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
    public partial class UC_ManageUsers : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDidRoad;
        public UC_ManageUsers()
        {
            InitializeComponent();
            OneFiDidRoad = new ONE_FI_DI_ROAD_DBEntities();

            Theme.ApplyTheme(this);
            this.BackColor = Theme.ColorTheme.SecondaryBackground2;
        }

        private void UC_ManageUsers_Load(object sender, EventArgs e)
        {
            try
            {
                GV_UserList.BorderStyle = BorderStyle.None;
                GV_UserList.BackgroundColor = Theme.ColorTheme.SecondaryBackground2;
                PopulateGrid();
                Theme.StyleDataGridView(GV_UserList);
            }
            catch (Exception)
            {

                throw;
            }
          


            
        }

        public void PopulateGrid()
        {
            var user = OneFiDidRoad.Users.Select(u => new
            {
                u.UserID,
                u.UserName,
                u.FirstName,
                u.LastName,
                u.Role,
                u.IsActive,
                u.CreatedAt
            }).ToList();

            GV_UserList.DataSource = user;
            GV_UserList.Columns["UserName"].HeaderText = "User Name";
            GV_UserList.Columns["FirstName"].HeaderText = "First Name";
            GV_UserList.Columns["LastName"].HeaderText = "Last Name";
            GV_UserList.Columns["Role"].HeaderText = "Role";
            GV_UserList.Columns["IsActive"].HeaderText = "User Status";
            GV_UserList.Columns["CreatedAt"].HeaderText = "Date Created";
            GV_UserList.Columns["UserId"].Visible = false;
        }

    }
}
