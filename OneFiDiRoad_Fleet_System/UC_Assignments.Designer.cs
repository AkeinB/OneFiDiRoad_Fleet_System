namespace OneFiDiRoad_Fleet_System
{
    partial class UC_Assignments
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
            this.panel6 = new System.Windows.Forms.Panel();
            this.LB_Records = new System.Windows.Forms.Label();
            this.LB_AssignmentCount = new System.Windows.Forms.Label();
            this.LB_Search = new System.Windows.Forms.Label();
            this.DGV_Assignments = new System.Windows.Forms.DataGridView();
            this.TB_Search = new System.Windows.Forms.TextBox();
            this.BTN_UpdateAssignment = new System.Windows.Forms.Button();
            this.BTN_EndAssignment = new System.Windows.Forms.Button();
            this.BTN_Clear = new System.Windows.Forms.Button();
            this.BTN_Refresh = new System.Windows.Forms.Button();
            this.BTN_AssignDriver = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.TB_AssignedBy = new System.Windows.Forms.TextBox();
            this.LB_AssignedBy = new System.Windows.Forms.Label();
            this.DTP_EndDate = new System.Windows.Forms.DateTimePicker();
            this.LB_EndDate = new System.Windows.Forms.Label();
            this.CB_Driver = new System.Windows.Forms.ComboBox();
            this.LB_Driver = new System.Windows.Forms.Label();
            this.DTP_StartDate = new System.Windows.Forms.DateTimePicker();
            this.LB_StartDate = new System.Windows.Forms.Label();
            this.CB_Vehicle = new System.Windows.Forms.ComboBox();
            this.LB_Vehicle = new System.Windows.Forms.Label();
            this.LB_AssignmentInformation = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.LB_EndedAssignmentsAmount = new System.Windows.Forms.Label();
            this.LB_EndedAssignments = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.LB_OpenAssignmentsAmount = new System.Windows.Forms.Label();
            this.LB_OpenAssignments = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.LB_TotalAssignmentsAmount = new System.Windows.Forms.Label();
            this.LB_TotalAssignments = new System.Windows.Forms.Label();
            this.PL_AssignmentHead = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.LB_AssignmentsManagement = new System.Windows.Forms.Label();
            this.PL_UserBar.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Assignments)).BeginInit();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.PL_AssignmentHead.SuspendLayout();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
            this.PL_UserBar.Controls.Add(this.panel2);
            this.PL_UserBar.Controls.Add(this.panel3);
            this.PL_UserBar.Controls.Add(this.panel4);
            this.PL_UserBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PL_UserBar.Location = new System.Drawing.Point(0, 0);
            this.PL_UserBar.Name = "PL_UserBar";
            this.PL_UserBar.Size = new System.Drawing.Size(1025, 118);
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
            // panel6
            // 
            this.panel6.Controls.Add(this.LB_Records);
            this.panel6.Controls.Add(this.LB_AssignmentCount);
            this.panel6.Controls.Add(this.LB_Search);
            this.panel6.Controls.Add(this.DGV_Assignments);
            this.panel6.Controls.Add(this.TB_Search);
            this.panel6.Location = new System.Drawing.Point(35, 635);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(940, 294);
            this.panel6.TabIndex = 39;
            // 
            // LB_Records
            // 
            this.LB_Records.AutoSize = true;
            this.LB_Records.Location = new System.Drawing.Point(27, 10);
            this.LB_Records.Name = "LB_Records";
            this.LB_Records.Size = new System.Drawing.Size(47, 13);
            this.LB_Records.TabIndex = 4;
            this.LB_Records.Text = "Records";
            // 
            // LB_AssignmentCount
            // 
            this.LB_AssignmentCount.AutoSize = true;
            this.LB_AssignmentCount.Location = new System.Drawing.Point(27, 259);
            this.LB_AssignmentCount.Name = "LB_AssignmentCount";
            this.LB_AssignmentCount.Size = new System.Drawing.Size(105, 13);
            this.LB_AssignmentCount.TabIndex = 3;
            this.LB_AssignmentCount.Text = "Total Assignments: 0";
            // 
            // LB_Search
            // 
            this.LB_Search.AutoSize = true;
            this.LB_Search.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_Search.Location = new System.Drawing.Point(717, 10);
            this.LB_Search.Name = "LB_Search";
            this.LB_Search.Size = new System.Drawing.Size(132, 17);
            this.LB_Search.TabIndex = 2;
            this.LB_Search.Text = "Search assignments...";
            // 
            // DGV_Assignments
            // 
            this.DGV_Assignments.AllowUserToAddRows = false;
            this.DGV_Assignments.AllowUserToDeleteRows = false;
            this.DGV_Assignments.AllowUserToResizeRows = false;
            this.DGV_Assignments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.DGV_Assignments.BackgroundColor = System.Drawing.Color.White;
            this.DGV_Assignments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DGV_Assignments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Assignments.Location = new System.Drawing.Point(18, 37);
            this.DGV_Assignments.MultiSelect = false;
            this.DGV_Assignments.Name = "DGV_Assignments";
            this.DGV_Assignments.ReadOnly = true;
            this.DGV_Assignments.RowHeadersVisible = false;
            this.DGV_Assignments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Assignments.Size = new System.Drawing.Size(904, 219);
            this.DGV_Assignments.TabIndex = 1;
            this.DGV_Assignments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Assignments_CellClick);
            this.DGV_Assignments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DGV_Assignments_CellFormatting);
            // 
            // TB_Search
            // 
            this.TB_Search.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Search.Location = new System.Drawing.Point(667, 6);
            this.TB_Search.MaxLength = 100;
            this.TB_Search.Name = "TB_Search";
            this.TB_Search.Size = new System.Drawing.Size(186, 25);
            this.TB_Search.TabIndex = 0;
            this.TB_Search.TextChanged += new System.EventHandler(this.TB_Search_TextChanged);
            // 
            // BTN_UpdateAssignment
            // 
            this.BTN_UpdateAssignment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BTN_UpdateAssignment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_UpdateAssignment.FlatAppearance.BorderSize = 0;
            this.BTN_UpdateAssignment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_UpdateAssignment.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_UpdateAssignment.ForeColor = System.Drawing.Color.White;
            this.BTN_UpdateAssignment.Location = new System.Drawing.Point(368, 497);
            this.BTN_UpdateAssignment.Name = "BTN_UpdateAssignment";
            this.BTN_UpdateAssignment.Size = new System.Drawing.Size(273, 38);
            this.BTN_UpdateAssignment.TabIndex = 38;
            this.BTN_UpdateAssignment.Text = "Update Assignment";
            this.BTN_UpdateAssignment.UseVisualStyleBackColor = false;
            this.BTN_UpdateAssignment.Click += new System.EventHandler(this.BTN_UpdateAssignment_Click);
            // 
            // BTN_EndAssignment
            // 
            this.BTN_EndAssignment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.BTN_EndAssignment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_EndAssignment.FlatAppearance.BorderSize = 0;
            this.BTN_EndAssignment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_EndAssignment.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_EndAssignment.ForeColor = System.Drawing.Color.White;
            this.BTN_EndAssignment.Location = new System.Drawing.Point(702, 497);
            this.BTN_EndAssignment.Name = "BTN_EndAssignment";
            this.BTN_EndAssignment.Size = new System.Drawing.Size(273, 38);
            this.BTN_EndAssignment.TabIndex = 37;
            this.BTN_EndAssignment.Text = "End Assignment";
            this.BTN_EndAssignment.UseVisualStyleBackColor = false;
            this.BTN_EndAssignment.Click += new System.EventHandler(this.BTN_EndAssignment_Click);
            // 
            // BTN_Clear
            // 
            this.BTN_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BTN_Clear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Clear.FlatAppearance.BorderSize = 0;
            this.BTN_Clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Clear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Clear.ForeColor = System.Drawing.Color.White;
            this.BTN_Clear.Location = new System.Drawing.Point(368, 561);
            this.BTN_Clear.Name = "BTN_Clear";
            this.BTN_Clear.Size = new System.Drawing.Size(273, 38);
            this.BTN_Clear.TabIndex = 36;
            this.BTN_Clear.Text = "Clear";
            this.BTN_Clear.UseVisualStyleBackColor = false;
            this.BTN_Clear.Click += new System.EventHandler(this.BTN_Clear_Click);
            // 
            // BTN_Refresh
            // 
            this.BTN_Refresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BTN_Refresh.FlatAppearance.BorderSize = 0;
            this.BTN_Refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Refresh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Refresh.ForeColor = System.Drawing.Color.White;
            this.BTN_Refresh.Location = new System.Drawing.Point(35, 561);
            this.BTN_Refresh.Name = "BTN_Refresh";
            this.BTN_Refresh.Size = new System.Drawing.Size(273, 38);
            this.BTN_Refresh.TabIndex = 35;
            this.BTN_Refresh.Text = "Refresh";
            this.BTN_Refresh.UseVisualStyleBackColor = false;
            this.BTN_Refresh.Click += new System.EventHandler(this.BTN_Refresh_Click);
            // 
            // BTN_AssignDriver
            // 
            this.BTN_AssignDriver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.BTN_AssignDriver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_AssignDriver.FlatAppearance.BorderSize = 0;
            this.BTN_AssignDriver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AssignDriver.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_AssignDriver.ForeColor = System.Drawing.Color.White;
            this.BTN_AssignDriver.Location = new System.Drawing.Point(35, 497);
            this.BTN_AssignDriver.Name = "BTN_AssignDriver";
            this.BTN_AssignDriver.Size = new System.Drawing.Size(273, 38);
            this.BTN_AssignDriver.TabIndex = 34;
            this.BTN_AssignDriver.Text = "+  Assign Driver";
            this.BTN_AssignDriver.UseVisualStyleBackColor = false;
            this.BTN_AssignDriver.Click += new System.EventHandler(this.BTN_AssignDriver_Click);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.TB_AssignedBy);
            this.panel5.Controls.Add(this.LB_AssignedBy);
            this.panel5.Controls.Add(this.DTP_EndDate);
            this.panel5.Controls.Add(this.LB_EndDate);
            this.panel5.Controls.Add(this.CB_Driver);
            this.panel5.Controls.Add(this.LB_Driver);
            this.panel5.Controls.Add(this.DTP_StartDate);
            this.panel5.Controls.Add(this.LB_StartDate);
            this.panel5.Controls.Add(this.CB_Vehicle);
            this.panel5.Controls.Add(this.LB_Vehicle);
            this.panel5.Controls.Add(this.LB_AssignmentInformation);
            this.panel5.Location = new System.Drawing.Point(35, 222);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(940, 247);
            this.panel5.TabIndex = 33;
            // 
            // TB_AssignedBy
            // 
            this.TB_AssignedBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.TB_AssignedBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TB_AssignedBy.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_AssignedBy.Location = new System.Drawing.Point(80, 186);
            this.TB_AssignedBy.Name = "TB_AssignedBy";
            this.TB_AssignedBy.ReadOnly = true;
            this.TB_AssignedBy.Size = new System.Drawing.Size(340, 25);
            this.TB_AssignedBy.TabIndex = 14;
            this.TB_AssignedBy.TabStop = false;
            // 
            // LB_AssignedBy
            // 
            this.LB_AssignedBy.AutoSize = true;
            this.LB_AssignedBy.Location = new System.Drawing.Point(77, 170);
            this.LB_AssignedBy.Name = "LB_AssignedBy";
            this.LB_AssignedBy.Size = new System.Drawing.Size(65, 13);
            this.LB_AssignedBy.TabIndex = 13;
            this.LB_AssignedBy.Text = "Assigned By";
            // 
            // DTP_EndDate
            // 
            this.DTP_EndDate.Checked = false;
            this.DTP_EndDate.CustomFormat = "dd/MM/yyyy";
            this.DTP_EndDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DTP_EndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DTP_EndDate.Location = new System.Drawing.Point(531, 122);
            this.DTP_EndDate.Name = "DTP_EndDate";
            this.DTP_EndDate.ShowCheckBox = true;
            this.DTP_EndDate.Size = new System.Drawing.Size(340, 25);
            this.DTP_EndDate.TabIndex = 12;
            // 
            // LB_EndDate
            // 
            this.LB_EndDate.AutoSize = true;
            this.LB_EndDate.Location = new System.Drawing.Point(528, 106);
            this.LB_EndDate.Name = "LB_EndDate";
            this.LB_EndDate.Size = new System.Drawing.Size(100, 13);
            this.LB_EndDate.TabIndex = 11;
            this.LB_EndDate.Text = "End Date (Optional)";
            // 
            // CB_Driver
            // 
            this.CB_Driver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Driver.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Driver.FormattingEnabled = true;
            this.CB_Driver.Location = new System.Drawing.Point(531, 64);
            this.CB_Driver.MaxDropDownItems = 10;
            this.CB_Driver.Name = "CB_Driver";
            this.CB_Driver.Size = new System.Drawing.Size(340, 25);
            this.CB_Driver.TabIndex = 10;
            // 
            // LB_Driver
            // 
            this.LB_Driver.AutoSize = true;
            this.LB_Driver.Location = new System.Drawing.Point(528, 48);
            this.LB_Driver.Name = "LB_Driver";
            this.LB_Driver.Size = new System.Drawing.Size(35, 13);
            this.LB_Driver.TabIndex = 9;
            this.LB_Driver.Text = "Driver";
            // 
            // DTP_StartDate
            // 
            this.DTP_StartDate.CustomFormat = "dd/MM/yyyy";
            this.DTP_StartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DTP_StartDate.Location = new System.Drawing.Point(80, 122);
            this.DTP_StartDate.Name = "DTP_StartDate";
            this.DTP_StartDate.Size = new System.Drawing.Size(340, 20);
            this.DTP_StartDate.TabIndex = 8;
            // 
            // LB_StartDate
            // 
            this.LB_StartDate.AutoSize = true;
            this.LB_StartDate.Location = new System.Drawing.Point(77, 106);
            this.LB_StartDate.Name = "LB_StartDate";
            this.LB_StartDate.Size = new System.Drawing.Size(55, 13);
            this.LB_StartDate.TabIndex = 7;
            this.LB_StartDate.Text = "Start Date";
            // 
            // CB_Vehicle
            // 
            this.CB_Vehicle.Cursor = System.Windows.Forms.Cursors.Default;
            this.CB_Vehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Vehicle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Vehicle.FormattingEnabled = true;
            this.CB_Vehicle.Location = new System.Drawing.Point(80, 64);
            this.CB_Vehicle.MaxDropDownItems = 10;
            this.CB_Vehicle.Name = "CB_Vehicle";
            this.CB_Vehicle.Size = new System.Drawing.Size(340, 25);
            this.CB_Vehicle.TabIndex = 6;
            // 
            // LB_Vehicle
            // 
            this.LB_Vehicle.AutoSize = true;
            this.LB_Vehicle.Location = new System.Drawing.Point(77, 48);
            this.LB_Vehicle.Name = "LB_Vehicle";
            this.LB_Vehicle.Size = new System.Drawing.Size(42, 13);
            this.LB_Vehicle.TabIndex = 5;
            this.LB_Vehicle.Text = "Vehicle";
            // 
            // LB_AssignmentInformation
            // 
            this.LB_AssignmentInformation.AutoSize = true;
            this.LB_AssignmentInformation.Location = new System.Drawing.Point(27, 10);
            this.LB_AssignmentInformation.Name = "LB_AssignmentInformation";
            this.LB_AssignmentInformation.Size = new System.Drawing.Size(116, 13);
            this.LB_AssignmentInformation.TabIndex = 4;
            this.LB_AssignmentInformation.Text = "Assignment Information";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.LB_EndedAssignmentsAmount);
            this.panel4.Controls.Add(this.LB_EndedAssignments);
            this.panel4.Location = new System.Drawing.Point(709, 16);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(305, 66);
            this.panel4.TabIndex = 29;
            // 
            // LB_EndedAssignmentsAmount
            // 
            this.LB_EndedAssignmentsAmount.AutoSize = true;
            this.LB_EndedAssignmentsAmount.Location = new System.Drawing.Point(3, 0);
            this.LB_EndedAssignmentsAmount.Name = "LB_EndedAssignmentsAmount";
            this.LB_EndedAssignmentsAmount.Size = new System.Drawing.Size(100, 13);
            this.LB_EndedAssignmentsAmount.TabIndex = 5;
            this.LB_EndedAssignmentsAmount.Text = "Ended Assignments";
            // 
            // LB_EndedAssignments
            // 
            this.LB_EndedAssignments.AutoSize = true;
            this.LB_EndedAssignments.Location = new System.Drawing.Point(13, 27);
            this.LB_EndedAssignments.Name = "LB_EndedAssignments";
            this.LB_EndedAssignments.Size = new System.Drawing.Size(100, 13);
            this.LB_EndedAssignments.TabIndex = 4;
            this.LB_EndedAssignments.Text = "Ended Assignments";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.LB_OpenAssignmentsAmount);
            this.panel3.Controls.Add(this.LB_OpenAssignments);
            this.panel3.Location = new System.Drawing.Point(392, 16);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(305, 66);
            this.panel3.TabIndex = 30;
            // 
            // LB_OpenAssignmentsAmount
            // 
            this.LB_OpenAssignmentsAmount.AutoSize = true;
            this.LB_OpenAssignmentsAmount.Location = new System.Drawing.Point(3, 0);
            this.LB_OpenAssignmentsAmount.Name = "LB_OpenAssignmentsAmount";
            this.LB_OpenAssignmentsAmount.Size = new System.Drawing.Size(95, 13);
            this.LB_OpenAssignmentsAmount.TabIndex = 6;
            this.LB_OpenAssignmentsAmount.Text = "Open Assignments";
            // 
            // LB_OpenAssignments
            // 
            this.LB_OpenAssignments.AutoSize = true;
            this.LB_OpenAssignments.Location = new System.Drawing.Point(3, 27);
            this.LB_OpenAssignments.Name = "LB_OpenAssignments";
            this.LB_OpenAssignments.Size = new System.Drawing.Size(95, 13);
            this.LB_OpenAssignments.TabIndex = 5;
            this.LB_OpenAssignments.Text = "Open Assignments";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.LB_TotalAssignmentsAmount);
            this.panel2.Controls.Add(this.LB_TotalAssignments);
            this.panel2.Location = new System.Drawing.Point(74, 16);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(305, 66);
            this.panel2.TabIndex = 28;
            // 
            // LB_TotalAssignmentsAmount
            // 
            this.LB_TotalAssignmentsAmount.AutoSize = true;
            this.LB_TotalAssignmentsAmount.Location = new System.Drawing.Point(3, 0);
            this.LB_TotalAssignmentsAmount.Name = "LB_TotalAssignmentsAmount";
            this.LB_TotalAssignmentsAmount.Size = new System.Drawing.Size(93, 13);
            this.LB_TotalAssignmentsAmount.TabIndex = 4;
            this.LB_TotalAssignmentsAmount.Text = "Total Assignments";
            // 
            // LB_TotalAssignments
            // 
            this.LB_TotalAssignments.AutoSize = true;
            this.LB_TotalAssignments.Location = new System.Drawing.Point(15, 27);
            this.LB_TotalAssignments.Name = "LB_TotalAssignments";
            this.LB_TotalAssignments.Size = new System.Drawing.Size(93, 13);
            this.LB_TotalAssignments.TabIndex = 3;
            this.LB_TotalAssignments.Text = "Total Assignments";
            // 
            // PL_AssignmentHead
            // 
            this.PL_AssignmentHead.Controls.Add(this.label1);
            this.PL_AssignmentHead.Controls.Add(this.LB_AssignmentsManagement);
            this.PL_AssignmentHead.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PL_AssignmentHead.Location = new System.Drawing.Point(35, 134);
            this.PL_AssignmentHead.Name = "PL_AssignmentHead";
            this.PL_AssignmentHead.Size = new System.Drawing.Size(940, 70);
            this.PL_AssignmentHead.TabIndex = 40;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(256, 17);
            this.label1.TabIndex = 34;
            this.label1.Text = "Manage vehicle and driver assignments.";
            // 
            // LB_AssignmentsManagement
            // 
            this.LB_AssignmentsManagement.AutoSize = true;
            this.LB_AssignmentsManagement.Location = new System.Drawing.Point(27, 10);
            this.LB_AssignmentsManagement.Name = "LB_AssignmentsManagement";
            this.LB_AssignmentsManagement.Size = new System.Drawing.Size(172, 17);
            this.LB_AssignmentsManagement.TabIndex = 33;
            this.LB_AssignmentsManagement.Text = "Assignments Management";
            // 
            // UC_Assignments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PL_AssignmentHead);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.BTN_UpdateAssignment);
            this.Controls.Add(this.BTN_EndAssignment);
            this.Controls.Add(this.BTN_Clear);
            this.Controls.Add(this.BTN_Refresh);
            this.Controls.Add(this.BTN_AssignDriver);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_Assignments";
            this.Size = new System.Drawing.Size(1025, 955);
            this.Load += new System.EventHandler(this.UC_Assignments_Load);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Assignments)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.PL_AssignmentHead.ResumeLayout(false);
            this.PL_AssignmentHead.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label LB_Records;
        private System.Windows.Forms.Label LB_AssignmentCount;
        private System.Windows.Forms.Label LB_Search;
        private System.Windows.Forms.DataGridView DGV_Assignments;
        private System.Windows.Forms.TextBox TB_Search;
        private System.Windows.Forms.Button BTN_UpdateAssignment;
        private System.Windows.Forms.Button BTN_EndAssignment;
        private System.Windows.Forms.Button BTN_Clear;
        private System.Windows.Forms.Button BTN_Refresh;
        private System.Windows.Forms.Button BTN_AssignDriver;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.TextBox TB_AssignedBy;
        private System.Windows.Forms.Label LB_AssignedBy;
        private System.Windows.Forms.DateTimePicker DTP_EndDate;
        private System.Windows.Forms.Label LB_EndDate;
        private System.Windows.Forms.ComboBox CB_Driver;
        private System.Windows.Forms.Label LB_Driver;
        private System.Windows.Forms.DateTimePicker DTP_StartDate;
        private System.Windows.Forms.Label LB_StartDate;
        private System.Windows.Forms.ComboBox CB_Vehicle;
        private System.Windows.Forms.Label LB_Vehicle;
        private System.Windows.Forms.Label LB_AssignmentInformation;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label LB_EndedAssignments;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label LB_OpenAssignments;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label LB_TotalAssignments;
        private System.Windows.Forms.Panel PL_AssignmentHead;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LB_AssignmentsManagement;
        private System.Windows.Forms.Label LB_TotalAssignmentsAmount;
        private System.Windows.Forms.Label LB_EndedAssignmentsAmount;
        private System.Windows.Forms.Label LB_OpenAssignmentsAmount;
    }
}
