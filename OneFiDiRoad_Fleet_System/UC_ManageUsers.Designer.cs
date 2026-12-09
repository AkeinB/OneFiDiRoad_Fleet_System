namespace OneFiDiRoad_Fleet_System
{
    partial class UC_ManageUsers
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
            this.LB_TotalUsers = new System.Windows.Forms.Label();
            this.LB_TotalUsersAmount = new System.Windows.Forms.Label();
            this.PL_TotalUsers = new System.Windows.Forms.Panel();
            this.LB_InactiveUsers = new System.Windows.Forms.Label();
            this.LB_InactiveUsersAmount = new System.Windows.Forms.Label();
            this.PL_InactiveUsers = new System.Windows.Forms.Panel();
            this.LB_ActiveUsers = new System.Windows.Forms.Label();
            this.LB_ActiveUsersAmount = new System.Windows.Forms.Label();
            this.PL_ActiveUsers = new System.Windows.Forms.Panel();
            this.TB_FirstName = new System.Windows.Forms.TextBox();
            this.TB_Username = new System.Windows.Forms.TextBox();
            this.TB_Email = new System.Windows.Forms.TextBox();
            this.TB_LastName = new System.Windows.Forms.TextBox();
            this.TB_Password = new System.Windows.Forms.TextBox();
            this.TB_ConfirmPassword = new System.Windows.Forms.TextBox();
            this.LB_FirstName = new System.Windows.Forms.Label();
            this.LB_ConfirmPassword = new System.Windows.Forms.Label();
            this.LB_Email = new System.Windows.Forms.Label();
            this.LB_LastName = new System.Windows.Forms.Label();
            this.LB_Password = new System.Windows.Forms.Label();
            this.LB_Username = new System.Windows.Forms.Label();
            this.LB_AccountInformation = new System.Windows.Forms.Label();
            this.PL_AccountInformation = new System.Windows.Forms.Panel();
            this.LB_AccessPermissions = new System.Windows.Forms.Label();
            this.LB_Role = new System.Windows.Forms.Label();
            this.LB_AccountActive = new System.Windows.Forms.Label();
            this.CB_Role = new System.Windows.Forms.ComboBox();
            this.CB_AccountStatus = new System.Windows.Forms.ComboBox();
            this.PL_AccessPermissons = new System.Windows.Forms.Panel();
            this.BTN_AddUser = new System.Windows.Forms.Button();
            this.BTN_ReactivateUser = new System.Windows.Forms.Button();
            this.BTN_UpdateUser = new System.Windows.Forms.Button();
            this.BTN_DeactivateUser = new System.Windows.Forms.Button();
            this.BTN_RefreshUser = new System.Windows.Forms.Button();
            this.BTN_ResetPassword = new System.Windows.Forms.Button();
            this.BTN_ClearUser = new System.Windows.Forms.Button();
            this.DVG_UserList = new System.Windows.Forms.DataGridView();
            this.LB_UserDetails = new System.Windows.Forms.Label();
            this.PL_UserDetails = new System.Windows.Forms.Panel();
            this.LB_UserManagment = new System.Windows.Forms.Label();
            this.LB_UserAccountsandPermissions = new System.Windows.Forms.Label();
            this.PL_ManageUserHead = new System.Windows.Forms.Panel();
            this.PL_UserBar.SuspendLayout();
            this.PL_TotalUsers.SuspendLayout();
            this.PL_InactiveUsers.SuspendLayout();
            this.PL_ActiveUsers.SuspendLayout();
            this.PL_AccountInformation.SuspendLayout();
            this.PL_AccessPermissons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DVG_UserList)).BeginInit();
            this.PL_UserDetails.SuspendLayout();
            this.PL_ManageUserHead.SuspendLayout();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
            this.PL_UserBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PL_UserBar.Location = new System.Drawing.Point(0, 0);
            this.PL_UserBar.Name = "PL_UserBar";
            this.PL_UserBar.Size = new System.Drawing.Size(1025, 140);
            this.PL_UserBar.TabIndex = 8;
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
            // LB_TotalUsers
            // 
            this.LB_TotalUsers.AutoSize = true;
            this.LB_TotalUsers.Location = new System.Drawing.Point(0, 0);
            this.LB_TotalUsers.Name = "LB_TotalUsers";
            this.LB_TotalUsers.Size = new System.Drawing.Size(61, 13);
            this.LB_TotalUsers.TabIndex = 1;
            this.LB_TotalUsers.Text = "Total Users";
            // 
            // LB_TotalUsersAmount
            // 
            this.LB_TotalUsersAmount.AutoSize = true;
            this.LB_TotalUsersAmount.Location = new System.Drawing.Point(20, 27);
            this.LB_TotalUsersAmount.Name = "LB_TotalUsersAmount";
            this.LB_TotalUsersAmount.Size = new System.Drawing.Size(13, 13);
            this.LB_TotalUsersAmount.TabIndex = 2;
            this.LB_TotalUsersAmount.Text = "0";
            // 
            // PL_TotalUsers
            // 
            this.PL_TotalUsers.Controls.Add(this.LB_TotalUsersAmount);
            this.PL_TotalUsers.Controls.Add(this.LB_TotalUsers);
            this.PL_TotalUsers.Location = new System.Drawing.Point(31, 244);
            this.PL_TotalUsers.Name = "PL_TotalUsers";
            this.PL_TotalUsers.Size = new System.Drawing.Size(305, 66);
            this.PL_TotalUsers.TabIndex = 14;
            // 
            // LB_InactiveUsers
            // 
            this.LB_InactiveUsers.AutoSize = true;
            this.LB_InactiveUsers.Location = new System.Drawing.Point(0, 0);
            this.LB_InactiveUsers.Name = "LB_InactiveUsers";
            this.LB_InactiveUsers.Size = new System.Drawing.Size(75, 13);
            this.LB_InactiveUsers.TabIndex = 0;
            this.LB_InactiveUsers.Text = "Inactive Users";
            // 
            // LB_InactiveUsersAmount
            // 
            this.LB_InactiveUsersAmount.AutoSize = true;
            this.LB_InactiveUsersAmount.Location = new System.Drawing.Point(20, 27);
            this.LB_InactiveUsersAmount.Name = "LB_InactiveUsersAmount";
            this.LB_InactiveUsersAmount.Size = new System.Drawing.Size(13, 13);
            this.LB_InactiveUsersAmount.TabIndex = 1;
            this.LB_InactiveUsersAmount.Text = "0";
            // 
            // PL_InactiveUsers
            // 
            this.PL_InactiveUsers.Controls.Add(this.LB_InactiveUsersAmount);
            this.PL_InactiveUsers.Controls.Add(this.LB_InactiveUsers);
            this.PL_InactiveUsers.Location = new System.Drawing.Point(666, 244);
            this.PL_InactiveUsers.Name = "PL_InactiveUsers";
            this.PL_InactiveUsers.Size = new System.Drawing.Size(305, 66);
            this.PL_InactiveUsers.TabIndex = 16;
            // 
            // LB_ActiveUsers
            // 
            this.LB_ActiveUsers.AutoSize = true;
            this.LB_ActiveUsers.Location = new System.Drawing.Point(0, 0);
            this.LB_ActiveUsers.Name = "LB_ActiveUsers";
            this.LB_ActiveUsers.Size = new System.Drawing.Size(67, 13);
            this.LB_ActiveUsers.TabIndex = 0;
            this.LB_ActiveUsers.Text = "Active Users";
            // 
            // LB_ActiveUsersAmount
            // 
            this.LB_ActiveUsersAmount.AutoSize = true;
            this.LB_ActiveUsersAmount.Location = new System.Drawing.Point(20, 27);
            this.LB_ActiveUsersAmount.Name = "LB_ActiveUsersAmount";
            this.LB_ActiveUsersAmount.Size = new System.Drawing.Size(13, 13);
            this.LB_ActiveUsersAmount.TabIndex = 1;
            this.LB_ActiveUsersAmount.Text = "0";
            // 
            // PL_ActiveUsers
            // 
            this.PL_ActiveUsers.Controls.Add(this.LB_ActiveUsersAmount);
            this.PL_ActiveUsers.Controls.Add(this.LB_ActiveUsers);
            this.PL_ActiveUsers.Location = new System.Drawing.Point(349, 244);
            this.PL_ActiveUsers.Name = "PL_ActiveUsers";
            this.PL_ActiveUsers.Size = new System.Drawing.Size(305, 66);
            this.PL_ActiveUsers.TabIndex = 15;
            // 
            // TB_FirstName
            // 
            this.TB_FirstName.Location = new System.Drawing.Point(99, 70);
            this.TB_FirstName.Name = "TB_FirstName";
            this.TB_FirstName.Size = new System.Drawing.Size(340, 20);
            this.TB_FirstName.TabIndex = 0;
            // 
            // TB_Username
            // 
            this.TB_Username.Location = new System.Drawing.Point(99, 155);
            this.TB_Username.Name = "TB_Username";
            this.TB_Username.Size = new System.Drawing.Size(340, 20);
            this.TB_Username.TabIndex = 1;
            // 
            // TB_Email
            // 
            this.TB_Email.Location = new System.Drawing.Point(524, 155);
            this.TB_Email.Name = "TB_Email";
            this.TB_Email.Size = new System.Drawing.Size(340, 20);
            this.TB_Email.TabIndex = 2;
            // 
            // TB_LastName
            // 
            this.TB_LastName.Location = new System.Drawing.Point(524, 70);
            this.TB_LastName.Name = "TB_LastName";
            this.TB_LastName.Size = new System.Drawing.Size(340, 20);
            this.TB_LastName.TabIndex = 3;
            // 
            // TB_Password
            // 
            this.TB_Password.Location = new System.Drawing.Point(99, 239);
            this.TB_Password.Name = "TB_Password";
            this.TB_Password.Size = new System.Drawing.Size(340, 20);
            this.TB_Password.TabIndex = 4;
            // 
            // TB_ConfirmPassword
            // 
            this.TB_ConfirmPassword.Location = new System.Drawing.Point(524, 239);
            this.TB_ConfirmPassword.Name = "TB_ConfirmPassword";
            this.TB_ConfirmPassword.Size = new System.Drawing.Size(340, 20);
            this.TB_ConfirmPassword.TabIndex = 5;
            // 
            // LB_FirstName
            // 
            this.LB_FirstName.AutoSize = true;
            this.LB_FirstName.Location = new System.Drawing.Point(99, 54);
            this.LB_FirstName.Name = "LB_FirstName";
            this.LB_FirstName.Size = new System.Drawing.Size(57, 13);
            this.LB_FirstName.TabIndex = 6;
            this.LB_FirstName.Text = "First Name";
            // 
            // LB_ConfirmPassword
            // 
            this.LB_ConfirmPassword.AutoSize = true;
            this.LB_ConfirmPassword.Location = new System.Drawing.Point(521, 223);
            this.LB_ConfirmPassword.Name = "LB_ConfirmPassword";
            this.LB_ConfirmPassword.Size = new System.Drawing.Size(91, 13);
            this.LB_ConfirmPassword.TabIndex = 7;
            this.LB_ConfirmPassword.Text = "Confirm Password";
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
            // LB_LastName
            // 
            this.LB_LastName.AutoSize = true;
            this.LB_LastName.Location = new System.Drawing.Point(521, 54);
            this.LB_LastName.Name = "LB_LastName";
            this.LB_LastName.Size = new System.Drawing.Size(58, 13);
            this.LB_LastName.TabIndex = 9;
            this.LB_LastName.Text = "Last Name";
            // 
            // LB_Password
            // 
            this.LB_Password.AutoSize = true;
            this.LB_Password.Location = new System.Drawing.Point(99, 223);
            this.LB_Password.Name = "LB_Password";
            this.LB_Password.Size = new System.Drawing.Size(53, 13);
            this.LB_Password.TabIndex = 10;
            this.LB_Password.Text = "Password";
            // 
            // LB_Username
            // 
            this.LB_Username.AutoSize = true;
            this.LB_Username.Location = new System.Drawing.Point(99, 139);
            this.LB_Username.Name = "LB_Username";
            this.LB_Username.Size = new System.Drawing.Size(55, 13);
            this.LB_Username.TabIndex = 11;
            this.LB_Username.Text = "Username";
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
            // PL_AccountInformation
            // 
            this.PL_AccountInformation.Controls.Add(this.LB_AccountInformation);
            this.PL_AccountInformation.Controls.Add(this.LB_Username);
            this.PL_AccountInformation.Controls.Add(this.LB_Password);
            this.PL_AccountInformation.Controls.Add(this.LB_LastName);
            this.PL_AccountInformation.Controls.Add(this.LB_Email);
            this.PL_AccountInformation.Controls.Add(this.LB_ConfirmPassword);
            this.PL_AccountInformation.Controls.Add(this.LB_FirstName);
            this.PL_AccountInformation.Controls.Add(this.TB_ConfirmPassword);
            this.PL_AccountInformation.Controls.Add(this.TB_Password);
            this.PL_AccountInformation.Controls.Add(this.TB_LastName);
            this.PL_AccountInformation.Controls.Add(this.TB_Email);
            this.PL_AccountInformation.Controls.Add(this.TB_Username);
            this.PL_AccountInformation.Controls.Add(this.TB_FirstName);
            this.PL_AccountInformation.Location = new System.Drawing.Point(31, 345);
            this.PL_AccountInformation.Name = "PL_AccountInformation";
            this.PL_AccountInformation.Size = new System.Drawing.Size(940, 303);
            this.PL_AccountInformation.TabIndex = 17;
            // 
            // LB_AccessPermissions
            // 
            this.LB_AccessPermissions.AutoSize = true;
            this.LB_AccessPermissions.Location = new System.Drawing.Point(27, 10);
            this.LB_AccessPermissions.Name = "LB_AccessPermissions";
            this.LB_AccessPermissions.Size = new System.Drawing.Size(100, 13);
            this.LB_AccessPermissions.TabIndex = 0;
            this.LB_AccessPermissions.Text = "Access Permissions";
            // 
            // LB_Role
            // 
            this.LB_Role.AutoSize = true;
            this.LB_Role.Location = new System.Drawing.Point(106, 62);
            this.LB_Role.Name = "LB_Role";
            this.LB_Role.Size = new System.Drawing.Size(29, 13);
            this.LB_Role.TabIndex = 1;
            this.LB_Role.Text = "Role";
            // 
            // LB_AccountActive
            // 
            this.LB_AccountActive.AutoSize = true;
            this.LB_AccountActive.Location = new System.Drawing.Point(544, 62);
            this.LB_AccountActive.Name = "LB_AccountActive";
            this.LB_AccountActive.Size = new System.Drawing.Size(80, 13);
            this.LB_AccountActive.TabIndex = 2;
            this.LB_AccountActive.Text = "Account Active";
            // 
            // CB_Role
            // 
            this.CB_Role.FormattingEnabled = true;
            this.CB_Role.Location = new System.Drawing.Point(109, 86);
            this.CB_Role.Name = "CB_Role";
            this.CB_Role.Size = new System.Drawing.Size(340, 21);
            this.CB_Role.TabIndex = 3;
            this.CB_Role.Text = "Select Role";
            // 
            // CB_AccountStatus
            // 
            this.CB_AccountStatus.FormattingEnabled = true;
            this.CB_AccountStatus.Location = new System.Drawing.Point(547, 86);
            this.CB_AccountStatus.Name = "CB_AccountStatus";
            this.CB_AccountStatus.Size = new System.Drawing.Size(340, 21);
            this.CB_AccountStatus.TabIndex = 4;
            // 
            // PL_AccessPermissons
            // 
            this.PL_AccessPermissons.Controls.Add(this.CB_AccountStatus);
            this.PL_AccessPermissons.Controls.Add(this.CB_Role);
            this.PL_AccessPermissons.Controls.Add(this.LB_AccountActive);
            this.PL_AccessPermissons.Controls.Add(this.LB_Role);
            this.PL_AccessPermissons.Controls.Add(this.LB_AccessPermissions);
            this.PL_AccessPermissons.Location = new System.Drawing.Point(31, 683);
            this.PL_AccessPermissons.Name = "PL_AccessPermissons";
            this.PL_AccessPermissons.Size = new System.Drawing.Size(940, 171);
            this.PL_AccessPermissons.TabIndex = 18;
            // 
            // BTN_AddUser
            // 
            this.BTN_AddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AddUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_AddUser.Location = new System.Drawing.Point(31, 877);
            this.BTN_AddUser.Name = "BTN_AddUser";
            this.BTN_AddUser.Size = new System.Drawing.Size(273, 38);
            this.BTN_AddUser.TabIndex = 19;
            this.BTN_AddUser.Text = "+ Add User";
            this.BTN_AddUser.UseVisualStyleBackColor = true;
            this.BTN_AddUser.Click += new System.EventHandler(this.BTN_AddUser_Click);
            // 
            // BTN_ReactivateUser
            // 
            this.BTN_ReactivateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ReactivateUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ReactivateUser.Location = new System.Drawing.Point(369, 937);
            this.BTN_ReactivateUser.Name = "BTN_ReactivateUser";
            this.BTN_ReactivateUser.Size = new System.Drawing.Size(273, 38);
            this.BTN_ReactivateUser.TabIndex = 20;
            this.BTN_ReactivateUser.Text = "Reactivate User";
            this.BTN_ReactivateUser.UseVisualStyleBackColor = true;
            this.BTN_ReactivateUser.Click += new System.EventHandler(this.BTN_ReactivateUser_Click);
            // 
            // BTN_UpdateUser
            // 
            this.BTN_UpdateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_UpdateUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_UpdateUser.Location = new System.Drawing.Point(369, 877);
            this.BTN_UpdateUser.Name = "BTN_UpdateUser";
            this.BTN_UpdateUser.Size = new System.Drawing.Size(273, 38);
            this.BTN_UpdateUser.TabIndex = 21;
            this.BTN_UpdateUser.Text = "Update User";
            this.BTN_UpdateUser.UseVisualStyleBackColor = true;
            this.BTN_UpdateUser.Click += new System.EventHandler(this.BTN_UpdateUser_Click);
            // 
            // BTN_DeactivateUser
            // 
            this.BTN_DeactivateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_DeactivateUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_DeactivateUser.Location = new System.Drawing.Point(31, 937);
            this.BTN_DeactivateUser.Name = "BTN_DeactivateUser";
            this.BTN_DeactivateUser.Size = new System.Drawing.Size(273, 38);
            this.BTN_DeactivateUser.TabIndex = 22;
            this.BTN_DeactivateUser.Text = "Deactivate User";
            this.BTN_DeactivateUser.UseVisualStyleBackColor = true;
            this.BTN_DeactivateUser.Click += new System.EventHandler(this.BTN_DeactivateUser_Click);
            // 
            // BTN_RefreshUser
            // 
            this.BTN_RefreshUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_RefreshUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_RefreshUser.Location = new System.Drawing.Point(369, 999);
            this.BTN_RefreshUser.Name = "BTN_RefreshUser";
            this.BTN_RefreshUser.Size = new System.Drawing.Size(273, 38);
            this.BTN_RefreshUser.TabIndex = 23;
            this.BTN_RefreshUser.Text = "Refresh";
            this.BTN_RefreshUser.UseVisualStyleBackColor = true;
            this.BTN_RefreshUser.Click += new System.EventHandler(this.BTN_RefreshUser_Click);
            // 
            // BTN_ResetPassword
            // 
            this.BTN_ResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ResetPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ResetPassword.Location = new System.Drawing.Point(698, 877);
            this.BTN_ResetPassword.Name = "BTN_ResetPassword";
            this.BTN_ResetPassword.Size = new System.Drawing.Size(273, 38);
            this.BTN_ResetPassword.TabIndex = 24;
            this.BTN_ResetPassword.Text = "Reset Password";
            this.BTN_ResetPassword.UseVisualStyleBackColor = true;
            this.BTN_ResetPassword.Click += new System.EventHandler(this.BTN_ResetPassword_Click);
            // 
            // BTN_ClearUser
            // 
            this.BTN_ClearUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ClearUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ClearUser.Location = new System.Drawing.Point(698, 937);
            this.BTN_ClearUser.Name = "BTN_ClearUser";
            this.BTN_ClearUser.Size = new System.Drawing.Size(273, 38);
            this.BTN_ClearUser.TabIndex = 25;
            this.BTN_ClearUser.Text = "Clear";
            this.BTN_ClearUser.UseVisualStyleBackColor = true;
            this.BTN_ClearUser.Click += new System.EventHandler(this.BTN_ClearUser_Click);
            // 
            // DVG_UserList
            // 
            this.DVG_UserList.Location = new System.Drawing.Point(30, 75);
            this.DVG_UserList.Name = "DVG_UserList";
            this.DVG_UserList.Size = new System.Drawing.Size(898, 374);
            this.DVG_UserList.TabIndex = 2;
            this.DVG_UserList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DVG_UserList_CellClick);
            // 
            // LB_UserDetails
            // 
            this.LB_UserDetails.AutoSize = true;
            this.LB_UserDetails.Location = new System.Drawing.Point(416, 30);
            this.LB_UserDetails.Name = "LB_UserDetails";
            this.LB_UserDetails.Size = new System.Drawing.Size(64, 13);
            this.LB_UserDetails.TabIndex = 1;
            this.LB_UserDetails.Text = "User Details";
            // 
            // PL_UserDetails
            // 
            this.PL_UserDetails.Controls.Add(this.LB_UserDetails);
            this.PL_UserDetails.Controls.Add(this.DVG_UserList);
            this.PL_UserDetails.Location = new System.Drawing.Point(31, 1064);
            this.PL_UserDetails.Name = "PL_UserDetails";
            this.PL_UserDetails.Size = new System.Drawing.Size(940, 478);
            this.PL_UserDetails.TabIndex = 26;
            // 
            // LB_UserManagment
            // 
            this.LB_UserManagment.AutoSize = true;
            this.LB_UserManagment.Location = new System.Drawing.Point(27, 10);
            this.LB_UserManagment.Name = "LB_UserManagment";
            this.LB_UserManagment.Size = new System.Drawing.Size(113, 17);
            this.LB_UserManagment.TabIndex = 29;
            this.LB_UserManagment.Text = "User Managment";
            // 
            // LB_UserAccountsandPermissions
            // 
            this.LB_UserAccountsandPermissions.AutoSize = true;
            this.LB_UserAccountsandPermissions.Location = new System.Drawing.Point(55, 40);
            this.LB_UserAccountsandPermissions.Name = "LB_UserAccountsandPermissions";
            this.LB_UserAccountsandPermissions.Size = new System.Drawing.Size(313, 17);
            this.LB_UserAccountsandPermissions.TabIndex = 30;
            this.LB_UserAccountsandPermissions.Text = "Manage system accounts and access permissions.";
            // 
            // PL_ManageUserHead
            // 
            this.PL_ManageUserHead.Controls.Add(this.LB_UserAccountsandPermissions);
            this.PL_ManageUserHead.Controls.Add(this.LB_UserManagment);
            this.PL_ManageUserHead.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PL_ManageUserHead.Location = new System.Drawing.Point(31, 146);
            this.PL_ManageUserHead.Name = "PL_ManageUserHead";
            this.PL_ManageUserHead.Size = new System.Drawing.Size(940, 70);
            this.PL_ManageUserHead.TabIndex = 27;
            // 
            // UC_ManageUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PL_ManageUserHead);
            this.Controls.Add(this.PL_UserDetails);
            this.Controls.Add(this.BTN_ClearUser);
            this.Controls.Add(this.BTN_ResetPassword);
            this.Controls.Add(this.BTN_RefreshUser);
            this.Controls.Add(this.BTN_DeactivateUser);
            this.Controls.Add(this.BTN_UpdateUser);
            this.Controls.Add(this.BTN_ReactivateUser);
            this.Controls.Add(this.BTN_AddUser);
            this.Controls.Add(this.PL_AccessPermissons);
            this.Controls.Add(this.PL_AccountInformation);
            this.Controls.Add(this.PL_ActiveUsers);
            this.Controls.Add(this.PL_InactiveUsers);
            this.Controls.Add(this.PL_TotalUsers);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_ManageUsers";
            this.Size = new System.Drawing.Size(1025, 1563);
            this.Load += new System.EventHandler(this.UC_ManageUsers_Load);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.PL_TotalUsers.ResumeLayout(false);
            this.PL_TotalUsers.PerformLayout();
            this.PL_InactiveUsers.ResumeLayout(false);
            this.PL_InactiveUsers.PerformLayout();
            this.PL_ActiveUsers.ResumeLayout(false);
            this.PL_ActiveUsers.PerformLayout();
            this.PL_AccountInformation.ResumeLayout(false);
            this.PL_AccountInformation.PerformLayout();
            this.PL_AccessPermissons.ResumeLayout(false);
            this.PL_AccessPermissons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DVG_UserList)).EndInit();
            this.PL_UserDetails.ResumeLayout(false);
            this.PL_UserDetails.PerformLayout();
            this.PL_ManageUserHead.ResumeLayout(false);
            this.PL_ManageUserHead.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Label LB_TotalUsers;
        private System.Windows.Forms.Label LB_TotalUsersAmount;
        private System.Windows.Forms.Panel PL_TotalUsers;
        private System.Windows.Forms.Label LB_InactiveUsers;
        private System.Windows.Forms.Label LB_InactiveUsersAmount;
        private System.Windows.Forms.Panel PL_InactiveUsers;
        private System.Windows.Forms.Label LB_ActiveUsers;
        private System.Windows.Forms.Label LB_ActiveUsersAmount;
        private System.Windows.Forms.Panel PL_ActiveUsers;
        private System.Windows.Forms.TextBox TB_FirstName;
        private System.Windows.Forms.TextBox TB_Username;
        private System.Windows.Forms.TextBox TB_Email;
        private System.Windows.Forms.TextBox TB_LastName;
        private System.Windows.Forms.TextBox TB_Password;
        private System.Windows.Forms.TextBox TB_ConfirmPassword;
        private System.Windows.Forms.Label LB_FirstName;
        private System.Windows.Forms.Label LB_ConfirmPassword;
        private System.Windows.Forms.Label LB_Email;
        private System.Windows.Forms.Label LB_LastName;
        private System.Windows.Forms.Label LB_Password;
        private System.Windows.Forms.Label LB_Username;
        private System.Windows.Forms.Label LB_AccountInformation;
        private System.Windows.Forms.Panel PL_AccountInformation;
        private System.Windows.Forms.Label LB_AccessPermissions;
        private System.Windows.Forms.Label LB_Role;
        private System.Windows.Forms.Label LB_AccountActive;
        private System.Windows.Forms.ComboBox CB_Role;
        private System.Windows.Forms.ComboBox CB_AccountStatus;
        private System.Windows.Forms.Panel PL_AccessPermissons;
        private System.Windows.Forms.Button BTN_AddUser;
        private System.Windows.Forms.Button BTN_ReactivateUser;
        private System.Windows.Forms.Button BTN_UpdateUser;
        private System.Windows.Forms.Button BTN_DeactivateUser;
        private System.Windows.Forms.Button BTN_RefreshUser;
        private System.Windows.Forms.Button BTN_ResetPassword;
        private System.Windows.Forms.Button BTN_ClearUser;
        private System.Windows.Forms.DataGridView DVG_UserList;
        private System.Windows.Forms.Label LB_UserDetails;
        private System.Windows.Forms.Panel PL_UserDetails;
        private System.Windows.Forms.Label LB_UserManagment;
        private System.Windows.Forms.Label LB_UserAccountsandPermissions;
        private System.Windows.Forms.Panel PL_ManageUserHead;
    }
}
