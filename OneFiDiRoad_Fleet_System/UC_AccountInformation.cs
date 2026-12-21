using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneFiDiRoad_Fleet_System
{
    public partial class UC_AccountInformation : UserControl
    {
        private readonly ONE_FI_DI_ROAD_DBEntities OneFiDiRoad;
        private User _userinfo;
        public UC_AccountInformation( User userinfo)
        {
            InitializeComponent();
            OneFiDiRoad = new ONE_FI_DI_ROAD_DBEntities();
            _userinfo = userinfo;

            Theme.ApplyTheme(this);
            PanelBorderStyle();
            this.BackColor = Theme.ColorTheme.SecondaryBackground2;
        }


        // LOAD FORM
        private void UC_AccountInformation_Load(object sender, EventArgs e)
        {
            PopulateFields();
            hidePassword(TB_ConfirmNewPassword);
            hidePassword(TB_NewPassword);
            hidePassword(TB_OldPassword);
        }

        // ==================================================================================================================
        // BUTTONS
        private void BTN_UpdateUser_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Are you sure you want to save these changes?",
                     "Confirm User information Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                var userInfo = OneFiDiRoad.Users.FirstOrDefault(u => u.UserID == _userinfo.UserID);
                if (result != DialogResult.No)
                {
                    userInfo.UserName = TB_Username.Text.Trim();
                    userInfo.FirstName = TB_FirstName.Text.Trim();
                    userInfo.LastName = TB_LastName.Text.Trim();
                    userInfo.Email = TB_Email.Text.Trim();

                    OneFiDiRoad.SaveChanges();
                    MessageBox.Show("User Information updated successfully!");

                    PopulateFields();

                }
                else
                {
                    return;
                }
            }
            catch (Exception)
            {

                throw;
            }
           
        }

        private void BTN_ChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                var userInfo = OneFiDiRoad.Users.FirstOrDefault(u => u.UserID == _userinfo.UserID);

                if (userInfo != null)
                {
                    var oldPw = TB_OldPassword.Text.Trim();
                    var newPw = TB_NewPassword.Text.Trim();
                    var confirmPw = TB_ConfirmNewPassword.Text.Trim();


                    if (string.IsNullOrWhiteSpace(oldPw) ||
                    string.IsNullOrWhiteSpace(newPw) ||
                    string.IsNullOrWhiteSpace(confirmPw))
                    {
                        MessageBox.Show("Please fill in all required fields.",
                           "Required Fields");
                        return;
                    }

                    string oldPassword = Utils.HashPassword(oldPw);

                    // Check old password against this user
                    if (userInfo.PasswordHash != oldPassword)
                    {
                        MessageBox.Show("Invalid Password");
                        return;
                    }

                    string newPassword = Utils.HashPassword(newPw);

                    // Prevent reusing the same password
                    if (newPassword == userInfo.PasswordHash)
                    {
                        MessageBox.Show("New password cannot be the same as old");
                        return;
                    }

                    string confirmPassword = Utils.HashPassword(confirmPw);

                    // Confirm new password
                    if (newPassword != confirmPassword)
                    {
                        MessageBox.Show("Passwords do not match. Please try again.");
                        return;
                    }

                    DialogResult result = MessageBox.Show("Are you sure you want to save these changes?",
                   "Confirm Password Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                    {
                        return;
                    }

                    // Update password
                    userInfo.PasswordHash = newPassword;
                    OneFiDiRoad.SaveChanges();
                    ClearPasswordField();

                    MessageBox.Show("Password Updated");
                }
               
            }
            catch (Exception)
            {

                throw;
            }
            
        }

        //===================================================================================================================
        // HELPER METHODS

        private void PopulateFields()
        {
            var userInfo = OneFiDiRoad.Users.FirstOrDefault(u => u.UserID == _userinfo.UserID);
            TB_Username.Text = userInfo.UserName;
            TB_FirstName.Text = userInfo.FirstName;
            TB_LastName.Text = userInfo.LastName;
            TB_Email.Text = userInfo.Email;

        }

        private void ClearPasswordField()
        {
            TB_ConfirmNewPassword.Text = null;
            TB_NewPassword.Text = null;
            TB_OldPassword.Text = null;
        }

        private void hidePassword(TextBox tb)
        {
            tb.PasswordChar = '*';
        }

        private void PanelBorderStyle()
        {
            Theme.StylePanelBorders(PL_ManageUserHead);
            Theme.StylePanelBorders(PL_AccountInformation);
            Theme.StylePanelBorders(panel1);

        }

        private void TB_OldPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }

    
}
