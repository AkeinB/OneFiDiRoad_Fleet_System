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
using static OneFiDiRoad_Fleet_System.Theme;

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_ManageUsers : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
        private int selectedUserId = 0; // Variable to store the selected user ID
        public UC_ManageUsers()
        {
            InitializeComponent();
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            Theme.ApplyTheme(this);
            Theme.StyleDataGridView(DGV_UserList);
            this.BackColor = ColorTheme.SecondaryBackground2;
           
        }

        //LOAD FORM
        private void UC_ManageUsers_Load(object sender, EventArgs e)
        {

            PopulateDataGrid();
            FormatUserGrid();
            InitializeUserControls();
            UpdateButtonStates();
            UpdateStatisticsCard();



        }
        // ==================================================================================================
        // BUTTONS



        // ==================================================================================================
        //DATAGRID EVENTS
        private void DGV_UserList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on column headers
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = DGV_UserList.Rows[e.RowIndex];

            // Store the selected UserID
            selectedUserId = Convert.ToInt32(
                row.Cells["UserID"].Value);

            // Populate text fields
            TB_FirstName.Text =
                Convert.ToString(row.Cells["FirstName"].Value);

            TB_LastName.Text =
                Convert.ToString(row.Cells["LastName"].Value);

            TB_Username.Text =
                Convert.ToString(row.Cells["UserName"].Value);

           TB_Email.Text =
                Convert.ToString(row.Cells["Email"].Value);
            

            // Populate fuel type
            CB_Role.Text =
                Convert.ToString(row.Cells["Role"].Value);

            // Populate user status
            //CB_AccountStatus.Text =
            //    Convert.ToString(row.Cells["IsActive"].Value);


            UpdateButtonStates();
        }

        //====================================================================================================
        // METHODS
        public void PopulateDataGrid()
        {
            try
            {
                var user = OneFiDiRoad.Users.Select(u => new
                {
                    u.UserID,
                    u.UserName,
                    u.FirstName,
                    u.LastName,
                    u.Email,
                    u.Role,
                    u.IsActive,
                    u.CreatedAt
                }).ToList();

                DGV_UserList.DataSource = user;
                DGV_UserList.Columns["UserName"].HeaderText = "User Name";
                DGV_UserList.Columns["FirstName"].HeaderText = "First Name";
                DGV_UserList.Columns["LastName"].HeaderText = "Last Name";
                DGV_UserList.Columns["Email"].HeaderText = "Email";
                DGV_UserList.Columns["Role"].HeaderText = "Role";
                DGV_UserList.Columns["IsActive"].HeaderText = "User Status";
                DGV_UserList.Columns["CreatedAt"].HeaderText = "Date Created";
                DGV_UserList.Columns["UserId"].Visible = false;
            }
            catch (Exception)
            {

                throw;
            }
           
        }

        private void FormatUserGrid()
        {
            // Format date
            DGV_UserList.Columns["CreatedAt"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

          

        }

        // Initialize vehicle input controls
        private void InitializeUserControls()
        {
            // Service types
            CB_Role.Items.Clear();

            CB_Role.Items.AddRange(new object[]
            {
                "Administrator",
                "Manager",
                "Staff"
            });

            //CB_AccountStatus.Clear();

            //CB_AccountStatus.AddRange(new object[]
            //{
            //    "True",
            //    "False"
            //});


            // Default cost and odometer
            CB_Role.SelectedIndex = -1;
            

        }

        private void UpdateButtonStates()
        {
            bool UserSelected = selectedUserId > 0;
            bool isActive = false;

            if (UserSelected)
            {
                User users = OneFiDiRoad.Users
                    .FirstOrDefault(u =>
                        u.UserID == selectedUserId);

                 isActive = users?.IsActive == true;
            }

            BTN_AddUser.Enabled = !UserSelected;

            BTN_UpdateUser.Enabled =
                UserSelected && !isActive;

            BTN_DeactivateUser.Enabled =
                UserSelected && isActive;

            BTN_ReactivateUser.Enabled =
                UserSelected && !isActive;

            BTN_ResetPassword.Enabled = true;


            BTN_ClearUser.Enabled = true;
            BTN_RefreshUser.Enabled = true;
        }

        private void ClearUsersFields()
        {
            selectedUserId = 0;

            CB_Role.SelectedItem = -1;
            TB_FirstName.Clear();
            TB_LastName.Clear();
            TB_Username.Clear();
            TB_Email.Clear();


            DGV_UserList.ClearSelection();


            UpdateButtonStates();
        }

        private void UpdateStatisticsCard()
        {
            // Update the statistics cards with the latest user counts

            //LB_TotalUsersAmount.Text = OneFiDiRoad.Users.Count().ToString();

            //LB_ActiveUsersAmount.Text = OneFiDiRoad.Users.Count(u => u.IsActive).ToString();

            //LB_InactiveUsersAmount.Text = OneFiDiRoad.Users.Count(u => !u.IsActive).ToString();
        }

    }
}
