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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.LB_AssignmentsManagement = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.LB_TotalAssignments = new System.Windows.Forms.Label();
            this.LB_EndAssignments = new System.Windows.Forms.Label();
            this.LB_OpenAssignments = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.LB_AssignmentInformation = new System.Windows.Forms.Label();
            this.LB_Vehicle = new System.Windows.Forms.Label();
            this.CB_Vehicle = new System.Windows.Forms.ComboBox();
            this.LB_StartDate = new System.Windows.Forms.Label();
            this.DTP_StartDate = new System.Windows.Forms.DateTimePicker();
            this.LB_Driver = new System.Windows.Forms.Label();
            this.CB_Driver = new System.Windows.Forms.ComboBox();
            this.LB_EndDate = new System.Windows.Forms.Label();
            this.DTP_EndDate = new System.Windows.Forms.DateTimePicker();
            this.LB_AssignedBy = new System.Windows.Forms.Label();
            this.TB_TB_AssignedBy = new System.Windows.Forms.TextBox();
            this.panel6 = new System.Windows.Forms.Panel();
            this.LB_Showing2samplerecords = new System.Windows.Forms.Label();
            this.LB_Search = new System.Windows.Forms.Label();
            this.DGV_Drivers = new System.Windows.Forms.DataGridView();
            this.TB_Search = new System.Windows.Forms.TextBox();
            this.BTN_UpdateAssignment = new System.Windows.Forms.Button();
            this.BTN_EndAssignment = new System.Windows.Forms.Button();
            this.BTN_Clear = new System.Windows.Forms.Button();
            this.BTN_Refresh = new System.Windows.Forms.Button();
            this.BTN_AssignDriver = new System.Windows.Forms.Button();
            this.LB_Records = new System.Windows.Forms.Label();
            this.PL_UserBar.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Drivers)).BeginInit();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
            this.PL_UserBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PL_UserBar.Location = new System.Drawing.Point(0, 0);
            this.PL_UserBar.Name = "PL_UserBar";
            this.PL_UserBar.Size = new System.Drawing.Size(1299, 140);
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
            // panel1
            // 
            this.panel1.Controls.Add(this.panel6);
            this.panel1.Controls.Add(this.BTN_UpdateAssignment);
            this.panel1.Controls.Add(this.BTN_EndAssignment);
            this.panel1.Controls.Add(this.BTN_Clear);
            this.panel1.Controls.Add(this.BTN_Refresh);
            this.panel1.Controls.Add(this.BTN_AssignDriver);
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.LB_AssignmentsManagement);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(0, 139);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1299, 812);
            this.panel1.TabIndex = 9;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.LB_TotalAssignments);
            this.panel2.Location = new System.Drawing.Point(186, 66);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(232, 109);
            this.panel2.TabIndex = 0;
            // 
            // LB_AssignmentsManagement
            // 
            this.LB_AssignmentsManagement.AutoSize = true;
            this.LB_AssignmentsManagement.Location = new System.Drawing.Point(187, 24);
            this.LB_AssignmentsManagement.Name = "LB_AssignmentsManagement";
            this.LB_AssignmentsManagement.Size = new System.Drawing.Size(131, 13);
            this.LB_AssignmentsManagement.TabIndex = 1;
            this.LB_AssignmentsManagement.Text = "Assignments Management";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(187, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Manage vehicle and driver assignments.";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.LB_OpenAssignments);
            this.panel3.Location = new System.Drawing.Point(487, 66);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(232, 109);
            this.panel3.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.LB_EndAssignments);
            this.panel4.Location = new System.Drawing.Point(821, 66);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(232, 109);
            this.panel4.TabIndex = 1;
            // 
            // LB_TotalAssignments
            // 
            this.LB_TotalAssignments.AutoSize = true;
            this.LB_TotalAssignments.Location = new System.Drawing.Point(3, 10);
            this.LB_TotalAssignments.Name = "LB_TotalAssignments";
            this.LB_TotalAssignments.Size = new System.Drawing.Size(93, 13);
            this.LB_TotalAssignments.TabIndex = 3;
            this.LB_TotalAssignments.Text = "Total Assignments";
            // 
            // LB_EndAssignments
            // 
            this.LB_EndAssignments.AutoSize = true;
            this.LB_EndAssignments.Location = new System.Drawing.Point(3, 10);
            this.LB_EndAssignments.Name = "LB_EndAssignments";
            this.LB_EndAssignments.Size = new System.Drawing.Size(88, 13);
            this.LB_EndAssignments.TabIndex = 4;
            this.LB_EndAssignments.Text = "End Assignments";
            this.LB_EndAssignments.Click += new System.EventHandler(this.label3_Click);
            // 
            // LB_OpenAssignments
            // 
            this.LB_OpenAssignments.AutoSize = true;
            this.LB_OpenAssignments.Location = new System.Drawing.Point(3, 10);
            this.LB_OpenAssignments.Name = "LB_OpenAssignments";
            this.LB_OpenAssignments.Size = new System.Drawing.Size(95, 13);
            this.LB_OpenAssignments.TabIndex = 5;
            this.LB_OpenAssignments.Text = "Open Assignments";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.TB_TB_AssignedBy);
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
            this.panel5.Location = new System.Drawing.Point(189, 198);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(863, 247);
            this.panel5.TabIndex = 3;
            // 
            // LB_AssignmentInformation
            // 
            this.LB_AssignmentInformation.AutoSize = true;
            this.LB_AssignmentInformation.Location = new System.Drawing.Point(3, 14);
            this.LB_AssignmentInformation.Name = "LB_AssignmentInformation";
            this.LB_AssignmentInformation.Size = new System.Drawing.Size(116, 13);
            this.LB_AssignmentInformation.TabIndex = 4;
            this.LB_AssignmentInformation.Text = "Assignment Information";
            // 
            // LB_Vehicle
            // 
            this.LB_Vehicle.AutoSize = true;
            this.LB_Vehicle.Location = new System.Drawing.Point(18, 61);
            this.LB_Vehicle.Name = "LB_Vehicle";
            this.LB_Vehicle.Size = new System.Drawing.Size(42, 13);
            this.LB_Vehicle.TabIndex = 5;
            this.LB_Vehicle.Text = "Vehicle";
            // 
            // CB_Vehicle
            // 
            this.CB_Vehicle.FormattingEnabled = true;
            this.CB_Vehicle.Location = new System.Drawing.Point(21, 77);
            this.CB_Vehicle.Name = "CB_Vehicle";
            this.CB_Vehicle.Size = new System.Drawing.Size(362, 21);
            this.CB_Vehicle.TabIndex = 6;
            // 
            // LB_StartDate
            // 
            this.LB_StartDate.AutoSize = true;
            this.LB_StartDate.Location = new System.Drawing.Point(18, 119);
            this.LB_StartDate.Name = "LB_StartDate";
            this.LB_StartDate.Size = new System.Drawing.Size(55, 13);
            this.LB_StartDate.TabIndex = 7;
            this.LB_StartDate.Text = "Start Date";
            // 
            // DTP_StartDate
            // 
            this.DTP_StartDate.Location = new System.Drawing.Point(21, 135);
            this.DTP_StartDate.Name = "DTP_StartDate";
            this.DTP_StartDate.Size = new System.Drawing.Size(362, 20);
            this.DTP_StartDate.TabIndex = 8;
            // 
            // LB_Driver
            // 
            this.LB_Driver.AutoSize = true;
            this.LB_Driver.Location = new System.Drawing.Point(469, 61);
            this.LB_Driver.Name = "LB_Driver";
            this.LB_Driver.Size = new System.Drawing.Size(35, 13);
            this.LB_Driver.TabIndex = 9;
            this.LB_Driver.Text = "Driver";
            // 
            // CB_Driver
            // 
            this.CB_Driver.FormattingEnabled = true;
            this.CB_Driver.Location = new System.Drawing.Point(472, 77);
            this.CB_Driver.Name = "CB_Driver";
            this.CB_Driver.Size = new System.Drawing.Size(372, 21);
            this.CB_Driver.TabIndex = 10;
            // 
            // LB_EndDate
            // 
            this.LB_EndDate.AutoSize = true;
            this.LB_EndDate.Location = new System.Drawing.Point(469, 119);
            this.LB_EndDate.Name = "LB_EndDate";
            this.LB_EndDate.Size = new System.Drawing.Size(100, 13);
            this.LB_EndDate.TabIndex = 11;
            this.LB_EndDate.Text = "End Date (Optional)";
            // 
            // DTP_EndDate
            // 
            this.DTP_EndDate.Location = new System.Drawing.Point(472, 135);
            this.DTP_EndDate.Name = "DTP_EndDate";
            this.DTP_EndDate.Size = new System.Drawing.Size(372, 20);
            this.DTP_EndDate.TabIndex = 12;
            // 
            // LB_AssignedBy
            // 
            this.LB_AssignedBy.AutoSize = true;
            this.LB_AssignedBy.Location = new System.Drawing.Point(18, 183);
            this.LB_AssignedBy.Name = "LB_AssignedBy";
            this.LB_AssignedBy.Size = new System.Drawing.Size(65, 13);
            this.LB_AssignedBy.TabIndex = 13;
            this.LB_AssignedBy.Text = "Assigned By";
            // 
            // TB_TB_AssignedBy
            // 
            this.TB_TB_AssignedBy.Location = new System.Drawing.Point(21, 199);
            this.TB_TB_AssignedBy.Name = "TB_TB_AssignedBy";
            this.TB_TB_AssignedBy.Size = new System.Drawing.Size(362, 20);
            this.TB_TB_AssignedBy.TabIndex = 14;
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.LB_Records);
            this.panel6.Controls.Add(this.LB_Showing2samplerecords);
            this.panel6.Controls.Add(this.LB_Search);
            this.panel6.Controls.Add(this.DGV_Drivers);
            this.panel6.Controls.Add(this.TB_Search);
            this.panel6.Location = new System.Drawing.Point(189, 589);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(866, 153);
            this.panel6.TabIndex = 27;
            // 
            // LB_Showing2samplerecords
            // 
            this.LB_Showing2samplerecords.AutoSize = true;
            this.LB_Showing2samplerecords.Location = new System.Drawing.Point(3, 136);
            this.LB_Showing2samplerecords.Name = "LB_Showing2samplerecords";
            this.LB_Showing2samplerecords.Size = new System.Drawing.Size(131, 13);
            this.LB_Showing2samplerecords.TabIndex = 3;
            this.LB_Showing2samplerecords.Text = "Showing 2 sample records";
            // 
            // LB_Search
            // 
            this.LB_Search.AutoSize = true;
            this.LB_Search.Location = new System.Drawing.Point(812, 9);
            this.LB_Search.Name = "LB_Search";
            this.LB_Search.Size = new System.Drawing.Size(41, 13);
            this.LB_Search.TabIndex = 2;
            this.LB_Search.Text = "Search";
            // 
            // DGV_Drivers
            // 
            this.DGV_Drivers.AllowUserToAddRows = false;
            this.DGV_Drivers.AllowUserToDeleteRows = false;
            this.DGV_Drivers.AllowUserToResizeRows = false;
            this.DGV_Drivers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.DGV_Drivers.BackgroundColor = System.Drawing.Color.White;
            this.DGV_Drivers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DGV_Drivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Drivers.Location = new System.Drawing.Point(18, 32);
            this.DGV_Drivers.MultiSelect = false;
            this.DGV_Drivers.Name = "DGV_Drivers";
            this.DGV_Drivers.ReadOnly = true;
            this.DGV_Drivers.RowHeadersVisible = false;
            this.DGV_Drivers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Drivers.Size = new System.Drawing.Size(835, 101);
            this.DGV_Drivers.TabIndex = 1;
            // 
            // TB_Search
            // 
            this.TB_Search.Location = new System.Drawing.Point(796, 6);
            this.TB_Search.Name = "TB_Search";
            this.TB_Search.Size = new System.Drawing.Size(59, 20);
            this.TB_Search.TabIndex = 0;
            // 
            // BTN_UpdateAssignment
            // 
            this.BTN_UpdateAssignment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BTN_UpdateAssignment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_UpdateAssignment.FlatAppearance.BorderSize = 0;
            this.BTN_UpdateAssignment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_UpdateAssignment.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_UpdateAssignment.ForeColor = System.Drawing.Color.White;
            this.BTN_UpdateAssignment.Location = new System.Drawing.Point(661, 467);
            this.BTN_UpdateAssignment.Name = "BTN_UpdateAssignment";
            this.BTN_UpdateAssignment.Size = new System.Drawing.Size(372, 23);
            this.BTN_UpdateAssignment.TabIndex = 26;
            this.BTN_UpdateAssignment.Text = "Update Assignment";
            this.BTN_UpdateAssignment.UseVisualStyleBackColor = false;
            // 
            // BTN_EndAssignment
            // 
            this.BTN_EndAssignment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.BTN_EndAssignment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_EndAssignment.FlatAppearance.BorderSize = 0;
            this.BTN_EndAssignment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_EndAssignment.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_EndAssignment.ForeColor = System.Drawing.Color.White;
            this.BTN_EndAssignment.Location = new System.Drawing.Point(210, 507);
            this.BTN_EndAssignment.Name = "BTN_EndAssignment";
            this.BTN_EndAssignment.Size = new System.Drawing.Size(362, 23);
            this.BTN_EndAssignment.TabIndex = 25;
            this.BTN_EndAssignment.Text = "End Assignment";
            this.BTN_EndAssignment.UseVisualStyleBackColor = false;
            // 
            // BTN_Clear
            // 
            this.BTN_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BTN_Clear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Clear.FlatAppearance.BorderSize = 0;
            this.BTN_Clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Clear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Clear.ForeColor = System.Drawing.Color.White;
            this.BTN_Clear.Location = new System.Drawing.Point(661, 507);
            this.BTN_Clear.Name = "BTN_Clear";
            this.BTN_Clear.Size = new System.Drawing.Size(372, 23);
            this.BTN_Clear.TabIndex = 24;
            this.BTN_Clear.Text = "Clear";
            this.BTN_Clear.UseVisualStyleBackColor = false;
            // 
            // BTN_Refresh
            // 
            this.BTN_Refresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BTN_Refresh.FlatAppearance.BorderSize = 0;
            this.BTN_Refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Refresh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Refresh.ForeColor = System.Drawing.Color.White;
            this.BTN_Refresh.Location = new System.Drawing.Point(210, 547);
            this.BTN_Refresh.Name = "BTN_Refresh";
            this.BTN_Refresh.Size = new System.Drawing.Size(362, 23);
            this.BTN_Refresh.TabIndex = 22;
            this.BTN_Refresh.Text = "Refresh";
            this.BTN_Refresh.UseVisualStyleBackColor = false;
            // 
            // BTN_AssignDriver
            // 
            this.BTN_AssignDriver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.BTN_AssignDriver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_AssignDriver.FlatAppearance.BorderSize = 0;
            this.BTN_AssignDriver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AssignDriver.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_AssignDriver.ForeColor = System.Drawing.Color.White;
            this.BTN_AssignDriver.Location = new System.Drawing.Point(210, 467);
            this.BTN_AssignDriver.Name = "BTN_AssignDriver";
            this.BTN_AssignDriver.Size = new System.Drawing.Size(362, 23);
            this.BTN_AssignDriver.TabIndex = 21;
            this.BTN_AssignDriver.Text = "+  Assign Driver";
            this.BTN_AssignDriver.UseVisualStyleBackColor = false;
            // 
            // LB_Records
            // 
            this.LB_Records.AutoSize = true;
            this.LB_Records.Location = new System.Drawing.Point(3, 13);
            this.LB_Records.Name = "LB_Records";
            this.LB_Records.Size = new System.Drawing.Size(47, 13);
            this.LB_Records.TabIndex = 4;
            this.LB_Records.Text = "Records";
            // 
            // UC_Assignments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_Assignments";
            this.Size = new System.Drawing.Size(1299, 951);
            this.Load += new System.EventHandler(this.UC_Assignments_Load);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Drivers)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LB_AssignmentsManagement;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label LB_OpenAssignments;
        private System.Windows.Forms.Label LB_EndAssignments;
        private System.Windows.Forms.Label LB_TotalAssignments;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label LB_Vehicle;
        private System.Windows.Forms.Label LB_AssignmentInformation;
        private System.Windows.Forms.ComboBox CB_Vehicle;
        private System.Windows.Forms.Label LB_Driver;
        private System.Windows.Forms.DateTimePicker DTP_StartDate;
        private System.Windows.Forms.Label LB_StartDate;
        private System.Windows.Forms.TextBox TB_TB_AssignedBy;
        private System.Windows.Forms.Label LB_AssignedBy;
        private System.Windows.Forms.DateTimePicker DTP_EndDate;
        private System.Windows.Forms.Label LB_EndDate;
        private System.Windows.Forms.ComboBox CB_Driver;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label LB_Showing2samplerecords;
        private System.Windows.Forms.Label LB_Search;
        private System.Windows.Forms.DataGridView DGV_Drivers;
        private System.Windows.Forms.TextBox TB_Search;
        private System.Windows.Forms.Button BTN_UpdateAssignment;
        private System.Windows.Forms.Button BTN_EndAssignment;
        private System.Windows.Forms.Button BTN_Clear;
        private System.Windows.Forms.Button BTN_Refresh;
        private System.Windows.Forms.Button BTN_AssignDriver;
        private System.Windows.Forms.Label LB_Records;
    }
}
