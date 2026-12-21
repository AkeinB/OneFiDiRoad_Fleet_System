namespace OneFiDiRoad_Fleet_System
{
    partial class UC_AccountInformation
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.PL_UserBar = new System.Windows.Forms.Panel();
            this.LB_DisplayUserName = new System.Windows.Forms.Label();
            this.PL_ManageUserHead = new System.Windows.Forms.Panel();
            this.LB_UserAccountsandPermissions = new System.Windows.Forms.Label();
            this.LB_UserManagment = new System.Windows.Forms.Label();
            this.BTN_UpdateUser = new System.Windows.Forms.Button();
            this.PL_AccountInformation = new System.Windows.Forms.Panel();
            this.LB_AccountInformation = new System.Windows.Forms.Label();
            this.LB_Username = new System.Windows.Forms.Label();
            this.LB_LastName = new System.Windows.Forms.Label();
            this.LB_Email = new System.Windows.Forms.Label();
            this.LB_FirstName = new System.Windows.Forms.Label();
            this.TB_LastName = new System.Windows.Forms.TextBox();
            this.TB_Email = new System.Windows.Forms.TextBox();
            this.TB_Username = new System.Windows.Forms.TextBox();
            this.TB_FirstName = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.TB_NewPassword = new System.Windows.Forms.TextBox();
            this.LB_OldPassword = new System.Windows.Forms.Label();
            this.LB_ConfirmPassword = new System.Windows.Forms.Label();
            this.TB_ConfirmNewPassword = new System.Windows.Forms.TextBox();
            this.TB_OldPassword = new System.Windows.Forms.TextBox();
            this.BTN_ChangePassword = new System.Windows.Forms.Button();
            this.PL_UserBar.SuspendLayout();
            this.PL_ManageUserHead.SuspendLayout();
            this.PL_AccountInformation.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
            this.PL_UserBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PL_UserBar.Location = new System.Drawing.Point(0, 0);
            this.PL_UserBar.Name = "PL_UserBar";
            this.PL_UserBar.Size = new System.Drawing.Size(1025, 140);
            this.PL_UserBar.TabIndex = 9;
            this.PL_UserBar.Visible = false;
            // 
            // LB_DisplayUserName
            // 
            this.LB_DisplayUserName.AutoSize = true;
            this.LB_DisplayUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_DisplayUserName.Location = new System.Drawing.Point(445, 57);
            this.LB_DisplayUserName.Name = "LB_DisplayUserName";
            this.LB_DisplayUserName.Size = new System.Drawing.Size(350, 25);
            this.LB_DisplayUserName.TabIndex = 4;
            this.LB_DisplayUserName.Text = "DONT PUT ANYTHNG IN THIS AREA";
            // 
            // PL_ManageUserHead
            // 
            this.PL_ManageUserHead.Controls.Add(this.LB_UserAccountsandPermissions);
            this.PL_ManageUserHead.Controls.Add(this.LB_UserManagment);
            this.PL_ManageUserHead.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PL_ManageUserHead.Location = new System.Drawing.Point(38, 162);
            this.PL_ManageUserHead.Name = "PL_ManageUserHead";
            this.PL_ManageUserHead.Size = new System.Drawing.Size(940, 70);
            this.PL_ManageUserHead.TabIndex = 41;
            // 
            // LB_UserAccountsandPermissions
            // 
            this.LB_UserAccountsandPermissions.AutoSize = true;
            this.LB_UserAccountsandPermissions.Location = new System.Drawing.Point(55, 40);
            this.LB_UserAccountsandPermissions.Name = "LB_UserAccountsandPermissions";
            this.LB_UserAccountsandPermissions.Size = new System.Drawing.Size(337, 17);
            this.LB_UserAccountsandPermissions.TabIndex = 30;
            this.LB_UserAccountsandPermissions.Text = "Manage User accounts and and edit User information";
            // 
            // LB_UserManagment
            // 
            this.LB_UserManagment.AutoSize = true;
            this.LB_UserManagment.Location = new System.Drawing.Point(27, 10);
            this.LB_UserManagment.Name = "LB_UserManagment";
            this.LB_UserManagment.Size = new System.Drawing.Size(136, 17);
            this.LB_UserManagment.TabIndex = 29;
            this.LB_UserManagment.Text = "Account Information";
            // 
            // BTN_UpdateUser
            // 
            this.BTN_UpdateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_UpdateUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_UpdateUser.Location = new System.Drawing.Point(215, 675);
            this.BTN_UpdateUser.Name = "BTN_UpdateUser";
            this.BTN_UpdateUser.Size = new System.Drawing.Size(273, 38);
            this.BTN_UpdateUser.TabIndex = 35;
            this.BTN_UpdateUser.Text = "Update User Information";
            this.BTN_UpdateUser.UseVisualStyleBackColor = true;
            this.BTN_UpdateUser.Click += new System.EventHandler(this.BTN_UpdateUser_Click);
            // 
            // PL_AccountInformation
            // 
            this.PL_AccountInformation.Controls.Add(this.LB_AccountInformation);
            this.PL_AccountInformation.Controls.Add(this.LB_Username);
            this.PL_AccountInformation.Controls.Add(this.LB_LastName);
            this.PL_AccountInformation.Controls.Add(this.LB_Email);
            this.PL_AccountInformation.Controls.Add(this.LB_FirstName);
            this.PL_AccountInformation.Controls.Add(this.TB_LastName);
            this.PL_AccountInformation.Controls.Add(this.TB_Email);
            this.PL_AccountInformation.Controls.Add(this.TB_Username);
            this.PL_AccountInformation.Controls.Add(this.TB_FirstName);
            this.PL_AccountInformation.Location = new System.Drawing.Point(38, 249);
            this.PL_AccountInformation.Name = "PL_AccountInformation";
            this.PL_AccountInformation.Size = new System.Drawing.Size(940, 217);
            this.PL_AccountInformation.TabIndex = 31;
            // 
            // LB_AccountInformation
            // 
            this.LB_AccountInformation.AutoSize = true;
            this.LB_AccountInformation.Location = new System.Drawing.Point(27, 10);
            this.LB_AccountInformation.Name = "LB_AccountInformation";
            this.LB_AccountInformation.Size = new System.Drawing.Size(102, 13);
            this.LB_AccountInformation.TabIndex = 12;
            this.LB_AccountInformation.Text = "Account Information";
            // 
            // LB_Username
            // 
            this.LB_Username.AutoSize = true;
            this.LB_Username.Location = new System.Drawing.Point(58, 139);
            this.LB_Username.Name = "LB_Username";
            this.LB_Username.Size = new System.Drawing.Size(55, 13);
            this.LB_Username.TabIndex = 11;
            this.LB_Username.Text = "Username";
            // 
            // LB_LastName
            // 
            this.LB_LastName.AutoSize = true;
            this.LB_LastName.Location = new System.Drawing.Point(521, 54);
            this.LB_LastName.Name = "LB_LastName";
            this.LB_LastName.Size = new System.Drawing.Size(58, 13);
            this.LB_LastName.TabIndex = 9;
            this.LB_LastName.Text = "Last Name";
            // 
            // LB_Email
            // 
            this.LB_Email.AutoSize = true;
            this.LB_Email.Location = new System.Drawing.Point(521, 139);
            this.LB_Email.Name = "LB_Email";
            this.LB_Email.Size = new System.Drawing.Size(32, 13);
            this.LB_Email.TabIndex = 8;
            this.LB_Email.Text = "Email";
            // 
            // LB_FirstName
            // 
            this.LB_FirstName.AutoSize = true;
            this.LB_FirstName.Location = new System.Drawing.Point(58, 54);
            this.LB_FirstName.Name = "LB_FirstName";
            this.LB_FirstName.Size = new System.Drawing.Size(57, 13);
            this.LB_FirstName.TabIndex = 6;
            this.LB_FirstName.Text = "First Name";
            // 
            // TB_LastName
            // 
            this.TB_LastName.Location = new System.Drawing.Point(524, 70);
            this.TB_LastName.Name = "TB_LastName";
            this.TB_LastName.Size = new System.Drawing.Size(340, 20);
            this.TB_LastName.TabIndex = 3;
            // 
            // TB_Email
            // 
            this.TB_Email.Location = new System.Drawing.Point(524, 155);
            this.TB_Email.Name = "TB_Email";
            this.TB_Email.Size = new System.Drawing.Size(340, 20);
            this.TB_Email.TabIndex = 2;
            // 
            // TB_Username
            // 
            this.TB_Username.Location = new System.Drawing.Point(58, 155);
            this.TB_Username.Name = "TB_Username";
            this.TB_Username.Size = new System.Drawing.Size(340, 20);
            this.TB_Username.TabIndex = 1;
            // 
            // TB_FirstName
            // 
            this.TB_FirstName.Location = new System.Drawing.Point(58, 70);
            this.TB_FirstName.Name = "TB_FirstName";
            this.TB_FirstName.Size = new System.Drawing.Size(340, 20);
            this.TB_FirstName.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.TB_NewPassword);
            this.panel1.Controls.Add(this.LB_OldPassword);
            this.panel1.Controls.Add(this.LB_ConfirmPassword);
            this.panel1.Controls.Add(this.TB_ConfirmNewPassword);
            this.panel1.Controls.Add(this.TB_OldPassword);
            this.panel1.Location = new System.Drawing.Point(38, 488);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(940, 146);
            this.panel1.TabIndex = 42;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(521, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "New Password";
            // 
            // TB_NewPassword
            // 
            this.TB_NewPassword.Location = new System.Drawing.Point(524, 30);
            this.TB_NewPassword.Name = "TB_NewPassword";
            this.TB_NewPassword.Size = new System.Drawing.Size(340, 20);
            this.TB_NewPassword.TabIndex = 15;
            // 
            // LB_OldPassword
            // 
            this.LB_OldPassword.AutoSize = true;
            this.LB_OldPassword.Location = new System.Drawing.Point(55, 14);
            this.LB_OldPassword.Name = "LB_OldPassword";
            this.LB_OldPassword.Size = new System.Drawing.Size(72, 13);
            this.LB_OldPassword.TabIndex = 14;
            this.LB_OldPassword.Text = "Old Password";
            // 
            // LB_ConfirmPassword
            // 
            this.LB_ConfirmPassword.AutoSize = true;
            this.LB_ConfirmPassword.Location = new System.Drawing.Point(521, 83);
            this.LB_ConfirmPassword.Name = "LB_ConfirmPassword";
            this.LB_ConfirmPassword.Size = new System.Drawing.Size(116, 13);
            this.LB_ConfirmPassword.TabIndex = 13;
            this.LB_ConfirmPassword.Text = "Confirm New Password";
            // 
            // TB_ConfirmNewPassword
            // 
            this.TB_ConfirmNewPassword.Location = new System.Drawing.Point(524, 99);
            this.TB_ConfirmNewPassword.Name = "TB_ConfirmNewPassword";
            this.TB_ConfirmNewPassword.Size = new System.Drawing.Size(340, 20);
            this.TB_ConfirmNewPassword.TabIndex = 12;
            // 
            // TB_OldPassword
            // 
            this.TB_OldPassword.Location = new System.Drawing.Point(61, 30);
            this.TB_OldPassword.Name = "TB_OldPassword";
            this.TB_OldPassword.Size = new System.Drawing.Size(337, 20);
            this.TB_OldPassword.TabIndex = 11;
            this.TB_OldPassword.TextChanged += new System.EventHandler(this.TB_OldPassword_TextChanged);
            // 
            // BTN_ChangePassword
            // 
            this.BTN_ChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ChangePassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ChangePassword.Location = new System.Drawing.Point(522, 675);
            this.BTN_ChangePassword.Name = "BTN_ChangePassword";
            this.BTN_ChangePassword.Size = new System.Drawing.Size(273, 38);
            this.BTN_ChangePassword.TabIndex = 43;
            this.BTN_ChangePassword.Text = "Change Password";
            this.BTN_ChangePassword.UseVisualStyleBackColor = true;
            this.BTN_ChangePassword.Click += new System.EventHandler(this.BTN_ChangePassword_Click);
            // 
            // UC_AccountInformation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.BTN_ChangePassword);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.PL_ManageUserHead);
            this.Controls.Add(this.BTN_UpdateUser);
            this.Controls.Add(this.PL_AccountInformation);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_AccountInformation";
            this.Size = new System.Drawing.Size(1025, 773);
            this.Load += new System.EventHandler(this.UC_AccountInformation_Load);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.PL_ManageUserHead.ResumeLayout(false);
            this.PL_ManageUserHead.PerformLayout();
            this.PL_AccountInformation.ResumeLayout(false);
            this.PL_AccountInformation.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Panel PL_ManageUserHead;
        private System.Windows.Forms.Label LB_UserAccountsandPermissions;
        private System.Windows.Forms.Label LB_UserManagment;
        private System.Windows.Forms.Button BTN_UpdateUser;
        private System.Windows.Forms.Panel PL_AccountInformation;
        private System.Windows.Forms.Label LB_AccountInformation;
        private System.Windows.Forms.Label LB_Username;
        private System.Windows.Forms.Label LB_LastName;
        private System.Windows.Forms.Label LB_Email;
        private System.Windows.Forms.Label LB_FirstName;
        private System.Windows.Forms.TextBox TB_LastName;
        private System.Windows.Forms.TextBox TB_Email;
        private System.Windows.Forms.TextBox TB_Username;
        private System.Windows.Forms.TextBox TB_FirstName;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label LB_OldPassword;
        private System.Windows.Forms.Label LB_ConfirmPassword;
        private System.Windows.Forms.TextBox TB_ConfirmNewPassword;
        private System.Windows.Forms.TextBox TB_OldPassword;
        private System.Windows.Forms.Button BTN_ChangePassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TB_NewPassword;
    }
}
