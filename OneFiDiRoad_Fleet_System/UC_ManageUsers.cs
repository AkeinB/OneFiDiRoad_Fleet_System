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

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_ManageUsers : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
        private int SelectedUserID = 0;
        public UC_ManageUsers()
        {
            InitializeComponent();
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();

            
            Theme.ApplyTheme(this);
            Theme.StyleDataGridView(DVG_UserList);
            PanelBorderStyle();
            this.BackColor = ColorTheme.SecondaryBackground2;
          
        }

        //LOAD FORM
        private void UC_ManageUsers_Load(object sender, EventArgs e)
        {

            PopulateDataGrid();
            UpdateButtonStates();
            InitializeUserControls();
            UpdatestatisticsCard();
            FormatUserGrid();
        }
        // =========================================================================================================
        // BUTTONS
        private void BTN_AddUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TB_FirstName.Text.Trim()) ||
                    string.IsNullOrWhiteSpace(TB_LastName.Text.Trim()) ||
                    string.IsNullOrWhiteSpace(TB_Username.Text.Trim()) ||
                    string.IsNullOrWhiteSpace(LB_Email.Text.Trim()) ||
                    CB_Role.SelectedIndex == -1)  
                {
                    MessageBox.Show("Please fill in all required fields.",
                        "Required Fields");

                    return;
                }
                // Check if the user name exists in the database
                bool userExists = OneFiDiRoad.Users.Any(u => u.UserName == TB_Username.Text.Trim());
                bool userEmailExist = OneFiDiRoad.Users.Any(u => u.Email == TB_Email.Text.Trim());

                if (userExists)
                {
                    MessageBox.Show("A user with the same username already exists.",
                        "Duplicate User");

                    return;
                }

                if (userEmailExist)
                {
                    MessageBox.Show("A user with the same Email already exists.",
                        "Duplicate Email");

                    return;
                }

                // Validate required fields
                User user = new User
                {
                    FirstName = TB_FirstName.Text.Trim(),
                    LastName = TB_LastName.Text.Trim(),
                    UserName = TB_Username.Text.Trim(),
                    Email = TB_Email.Text.Trim(),
                    Role = CB_Role.SelectedItem.ToString(),
                    PasswordHash = Utils.DefaultHashPassword(),
                    CreatedAt = DateTime.Now,
                };
                OneFiDiRoad.Users.Add(user);
                OneFiDiRoad.SaveChanges();

                MessageBox.Show("User Added Succesfully");
                MessageBox.Show("New User Accounts are set to Inactive by default.\n " +
                    "Activate the account for it to be accessable ");

                PopulateDataGrid();
                ClearUserFields();
                UpdatestatisticsCard();


                string addNewUser = "ManageUser";
                Task sendEmail = EmailSender.SendEmail(user.UserName.ToString(), user.Email.ToString(), addNewUser);
            }
            catch (Exception)
            {

                MessageBox.Show("An error occurred while adding " +
                    "the user record.", "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            
            
        }

        private void BTN_UpdateUser_Click(object sender, EventArgs e)
        {

            // Check if a vehicle is selected
            if (SelectedUserID == 0)
            {
                MessageBox.Show(
                    "Please select a user to update.",
                    "No User Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(TB_FirstName.Text.Trim()) ||
                   string.IsNullOrWhiteSpace(TB_LastName.Text.Trim()) ||
                   string.IsNullOrWhiteSpace(TB_Username.Text.Trim()) ||
                   string.IsNullOrWhiteSpace(LB_Email.Text.Trim()) ||
                   CB_Role.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all required fields.",
                    "Required Fields");

                return;
            }

            // Confirm update
            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this user record?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Find the user record in the database
                User user = OneFiDiRoad.Users
                    .FirstOrDefault(u =>
                        u.UserID == SelectedUserID);

                if (user == null)
                {
                    MessageBox.Show(
                        "The selected user record could not be found.",
                        "User Record Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Update properties
                user.FirstName =
                    TB_FirstName.Text.Trim();

                user.LastName =
                    TB_LastName.Text.Trim();

                user.UserName =
                    TB_Username.Text.Trim();

                user.Email =
                    TB_Email.Text.Trim();

                user.Role =
                    CB_Role.SelectedItem.ToString();

                // Save changes to database
                OneFiDiRoad.SaveChanges();

                MessageBox.Show(
                    "User record updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();
                ClearUserFields();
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

        private void BTN_DeactivateUser_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate this user?",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            // Implementation for deactivating user
            var user = OneFiDiRoad.Users.FirstOrDefault(u => u.UserID == SelectedUserID);
            if (user != null)
            {
                user.IsActive = false;
                OneFiDiRoad.SaveChanges();
                MessageBox.Show(
                    "User deactivated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();
                UpdatestatisticsCard();
                UpdateButtonStates();
            }
        }

        private void BTN_ReactivateUser_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Are you sure you want to activate this user?",
               "Confirm Deactivation",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            // Implementation for deactivating user
            var user = OneFiDiRoad.Users.FirstOrDefault(u => u.UserID == SelectedUserID);
            if (user != null)
            {
                user.IsActive = true;
                OneFiDiRoad.SaveChanges();
                MessageBox.Show(
                    "User activated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PopulateDataGrid();
                UpdatestatisticsCard();
                UpdateButtonStates();
            }
        }

        private void BTN_ResetPassword_Click(object sender, EventArgs e)
        {
            var user = OneFiDiRoad.Users.FirstOrDefault(u => u.UserID == SelectedUserID);
            if (user != null)
            {
                user.PasswordHash = Utils.DefaultHashPassword();
                OneFiDiRoad.SaveChanges();
                MessageBox.Show(
                    "Password reset successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                string resetPW = "ManagerUserResetPassword";
                Task sendEmail = EmailSender.SendEmail(user.UserName.ToString(), user.Email.ToString(), resetPW);
            }
        }

        private void BTN_ClearUser_Click(object sender, EventArgs e)
        {
            ClearUserFields();
        }

        private void BTN_RefreshUser_Click(object sender, EventArgs e)
        {
            PopulateDataGrid();
            UpdateButtonStates();
            UpdatestatisticsCard();
        }

        // =========================================================================================================
        // DATA GRID VIEW EVENTS
        private void DVG_UserList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on column headers
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = DVG_UserList.Rows[e.RowIndex];

            // Store the selected UserID
            SelectedUserID = Convert.ToInt32(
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

            CB_Role.Text =
                Convert.ToString(row.Cells["Role"].Value);

            CB_AccountStatus.Text =
                Convert.ToBoolean(row.Cells["IsActive"].Value) ? "Active" : "Inactive";


            UpdateButtonStates();
        }


        // =========================================================================================================
        //HELPER METHODS
        public void PopulateDataGrid()
        {
            var user = OneFiDiRoad.Users.OrderByDescending(u => u.CreatedAt).Select(u => new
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

            DVG_UserList.DataSource = user;
            DVG_UserList.Columns["UserName"].HeaderText = "User Name";
            DVG_UserList.Columns["FirstName"].HeaderText = "First Name";
            DVG_UserList.Columns["LastName"].HeaderText = "Last Name";
            DVG_UserList.Columns["Email"].HeaderText = "Email";
            DVG_UserList.Columns["Role"].HeaderText = "Role";
            DVG_UserList.Columns["IsActive"].HeaderText = "User Status";
            DVG_UserList.Columns["CreatedAt"].HeaderText = "Date Created";
            DVG_UserList.Columns["UserId"].Visible = false;
        }

        private void FormatUserGrid()
        {
            // Format date
            DVG_UserList.Columns["CreatedAt"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";


        }

        // Initialize vehicle input controls
        private void InitializeUserControls()
        {
            // Role types
            CB_Role.Items.Clear();

            CB_Role.Items.AddRange(new object[]
            {
                "Administrator",
                "Manager",
                "Staff"
            });

            // active status
            CB_AccountStatus.Items.Clear();

            CB_AccountStatus.Items.AddRange(new object[]
            {
                "Active",
                "Inactive"
            });


            CB_AccountStatus.Enabled = false;
            CB_Role.SelectedIndex = -1;
            CB_AccountStatus.SelectedIndex = -1;
           
        }

        private void UpdateButtonStates()
        {
            bool userSelected = SelectedUserID > 0;
            bool isActive = false;

            if (userSelected)
            {
                User user = OneFiDiRoad.Users
                    .FirstOrDefault(u =>
                        u.UserID == SelectedUserID);

                isActive = user?.IsActive == true;
            }


            BTN_AddUser.Enabled = !userSelected;

            BTN_UpdateUser.Enabled =
                userSelected;

           BTN_DeactivateUser.Enabled =
                userSelected && isActive;

            BTN_ActivateUser.Enabled =
                userSelected && !isActive;


            BTN_ClearUser.Enabled = true;
            BTN_RefreshUser.Enabled = true;
        }

        private void ClearUserFields()
        {
            SelectedUserID = 0;

            CB_Role.SelectedIndex = -1;
            CB_AccountStatus.SelectedIndex = -1;


            TB_FirstName.Text = null;
            TB_LastName.Text = null;
            TB_Email.Text = null;
            TB_Username.Text = null;

           

           DVG_UserList.ClearSelection();


            UpdateButtonStates();
        }

        private void UpdatestatisticsCard()
        {
            // Calculate and display the total cost of maintenance
           
            LB_InactiveUsersAmount.Text = OneFiDiRoad.Users.Count(u => u.IsActive == false).ToString();

            LB_TotalUsersAmount.Text = OneFiDiRoad.Users.Count().ToString();

            LB_ActiveUsersAmount.Text = OneFiDiRoad.Users.Count(u => u.IsActive == true).ToString();
        }

        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(PL_ManageUserHead);
            Theme.StylePanelBorders(PL_ActiveUsers);
            Theme.StylePanelBorders(PL_InactiveUsers);
            Theme.StylePanelBorders(PL_TotalUsers);
            Theme.StylePanelBorders(PL_AccessPermissons);
            Theme.StylePanelBorders(PL_AccountInformation);
            Theme.StylePanelBorders(PL_UserDetails);

        }
    }
}
