namespace OneFiDiRoad_Fleet_System
{
    partial class UC_ServiceShedule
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
            this.PL_Overdue = new System.Windows.Forms.Panel();
            this.LB_Overdue = new System.Windows.Forms.Label();
            this.BTN_ClearSchedule = new System.Windows.Forms.Button();
            this.BTN_RecordService = new System.Windows.Forms.Button();
            this.BTN_UpdateSchedule = new System.Windows.Forms.Button();
            this.BTN_AddSchedule = new System.Windows.Forms.Button();
            this.PL_ServiceDetails = new System.Windows.Forms.Panel();
            this.DGV_ServiceSchedule = new System.Windows.Forms.DataGridView();
            this.LB_ServiceDetails = new System.Windows.Forms.Label();
            this.BTN_RefreshSchedule = new System.Windows.Forms.Button();
            this.LB_Track = new System.Windows.Forms.Label();
            this.LB_ScheduleManagement = new System.Windows.Forms.Label();
            this.PL_MaintenanceInfo = new System.Windows.Forms.Panel();
            this.NUD_Odometer = new System.Windows.Forms.NumericUpDown();
            this.LB_ServiceOdometer = new System.Windows.Forms.Label();
            this.LB_ServiceType = new System.Windows.Forms.Label();
            this.CB_ServiceType = new System.Windows.Forms.ComboBox();
            this.LB_Vehicle = new System.Windows.Forms.Label();
            this.CB_SelectVehicle = new System.Windows.Forms.ComboBox();
            this.LB_NextServiceDate = new System.Windows.Forms.Label();
            this.DTP_NextServiceDate = new System.Windows.Forms.DateTimePicker();
            this.LB_ScheduleInformation = new System.Windows.Forms.Label();
            this.PL_ScheduledServices = new System.Windows.Forms.Panel();
            this.LB_ScheduleServiceAmount = new System.Windows.Forms.Label();
            this.LB_ScheduledServices = new System.Windows.Forms.Label();
            this.PL_DueForService = new System.Windows.Forms.Panel();
            this.LB_DueForServiceAmount = new System.Windows.Forms.Label();
            this.LB_DueForService = new System.Windows.Forms.Label();
            this.PL_ScheduleHead = new System.Windows.Forms.Panel();
            this.PL_UserBar.SuspendLayout();
            this.PL_Overdue.SuspendLayout();
            this.PL_ServiceDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ServiceSchedule)).BeginInit();
            this.PL_MaintenanceInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Odometer)).BeginInit();
            this.PL_ScheduledServices.SuspendLayout();
            this.PL_DueForService.SuspendLayout();
            this.PL_ScheduleHead.SuspendLayout();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
            this.PL_UserBar.Controls.Add(this.PL_Overdue);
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
            // PL_Overdue
            // 
            this.PL_Overdue.Controls.Add(this.LB_Overdue);
            this.PL_Overdue.Location = new System.Drawing.Point(95, 16);
            this.PL_Overdue.Name = "PL_Overdue";
            this.PL_Overdue.Size = new System.Drawing.Size(305, 66);
            this.PL_Overdue.TabIndex = 27;
            // 
            // LB_Overdue
            // 
            this.LB_Overdue.AutoSize = true;
            this.LB_Overdue.Location = new System.Drawing.Point(3, 0);
            this.LB_Overdue.Name = "LB_Overdue";
            this.LB_Overdue.Size = new System.Drawing.Size(48, 13);
            this.LB_Overdue.TabIndex = 0;
            this.LB_Overdue.Text = "Overdue";
            // 
            // BTN_ClearSchedule
            // 
            this.BTN_ClearSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ClearSchedule.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ClearSchedule.Location = new System.Drawing.Point(699, 515);
            this.BTN_ClearSchedule.Name = "BTN_ClearSchedule";
            this.BTN_ClearSchedule.Size = new System.Drawing.Size(273, 38);
            this.BTN_ClearSchedule.TabIndex = 20;
            this.BTN_ClearSchedule.Text = "Clear";
            this.BTN_ClearSchedule.UseVisualStyleBackColor = true;
            this.BTN_ClearSchedule.Click += new System.EventHandler(this.BT_ClearSchedule_Click);
            // 
            // BTN_RecordService
            // 
            this.BTN_RecordService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_RecordService.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_RecordService.Location = new System.Drawing.Point(32, 574);
            this.BTN_RecordService.Name = "BTN_RecordService";
            this.BTN_RecordService.Size = new System.Drawing.Size(273, 38);
            this.BTN_RecordService.TabIndex = 19;
            this.BTN_RecordService.Text = "Record Service";
            this.BTN_RecordService.UseVisualStyleBackColor = true;
            this.BTN_RecordService.Click += new System.EventHandler(this.BT_RecordService_Click);
            // 
            // BTN_UpdateSchedule
            // 
            this.BTN_UpdateSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_UpdateSchedule.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_UpdateSchedule.Location = new System.Drawing.Point(367, 515);
            this.BTN_UpdateSchedule.Name = "BTN_UpdateSchedule";
            this.BTN_UpdateSchedule.Size = new System.Drawing.Size(273, 38);
            this.BTN_UpdateSchedule.TabIndex = 18;
            this.BTN_UpdateSchedule.Text = "Update Schedule";
            this.BTN_UpdateSchedule.UseVisualStyleBackColor = true;
            this.BTN_UpdateSchedule.Click += new System.EventHandler(this.BT_UpdateSchedule_Click);
            // 
            // BTN_AddSchedule
            // 
            this.BTN_AddSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AddSchedule.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_AddSchedule.Location = new System.Drawing.Point(32, 515);
            this.BTN_AddSchedule.Name = "BTN_AddSchedule";
            this.BTN_AddSchedule.Size = new System.Drawing.Size(273, 38);
            this.BTN_AddSchedule.TabIndex = 17;
            this.BTN_AddSchedule.Text = "+ Add Schedule";
            this.BTN_AddSchedule.UseVisualStyleBackColor = true;
            this.BTN_AddSchedule.Click += new System.EventHandler(this.BT_AddSchedule_Click);
            // 
            // PL_ServiceDetails
            // 
            this.PL_ServiceDetails.Controls.Add(this.DGV_ServiceSchedule);
            this.PL_ServiceDetails.Controls.Add(this.LB_ServiceDetails);
            this.PL_ServiceDetails.Location = new System.Drawing.Point(32, 640);
            this.PL_ServiceDetails.Name = "PL_ServiceDetails";
            this.PL_ServiceDetails.Size = new System.Drawing.Size(940, 344);
            this.PL_ServiceDetails.TabIndex = 16;
            // 
            // DGV_ServiceSchedule
            // 
            this.DGV_ServiceSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_ServiceSchedule.Location = new System.Drawing.Point(30, 48);
            this.DGV_ServiceSchedule.Name = "DGV_ServiceSchedule";
            this.DGV_ServiceSchedule.Size = new System.Drawing.Size(877, 273);
            this.DGV_ServiceSchedule.TabIndex = 14;
            this.DGV_ServiceSchedule.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_ServiceSchedule_CellClick);
            // 
            // LB_ServiceDetails
            // 
            this.LB_ServiceDetails.AutoSize = true;
            this.LB_ServiceDetails.Location = new System.Drawing.Point(445, 10);
            this.LB_ServiceDetails.Name = "LB_ServiceDetails";
            this.LB_ServiceDetails.Size = new System.Drawing.Size(78, 13);
            this.LB_ServiceDetails.TabIndex = 7;
            this.LB_ServiceDetails.Text = "Service Details";
            // 
            // BTN_RefreshSchedule
            // 
            this.BTN_RefreshSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_RefreshSchedule.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_RefreshSchedule.Location = new System.Drawing.Point(367, 574);
            this.BTN_RefreshSchedule.Name = "BTN_RefreshSchedule";
            this.BTN_RefreshSchedule.Size = new System.Drawing.Size(273, 38);
            this.BTN_RefreshSchedule.TabIndex = 21;
            this.BTN_RefreshSchedule.Text = "Refresh";
            this.BTN_RefreshSchedule.UseVisualStyleBackColor = true;
            this.BTN_RefreshSchedule.Click += new System.EventHandler(this.BT_RefreshSchedule_Click);
            // 
            // LB_Track
            // 
            this.LB_Track.AutoSize = true;
            this.LB_Track.Location = new System.Drawing.Point(55, 40);
            this.LB_Track.Name = "LB_Track";
            this.LB_Track.Size = new System.Drawing.Size(453, 17);
            this.LB_Track.TabIndex = 24;
            this.LB_Track.Text = "Plan and manage upcoming servicing and prevent missed maintenance.";
            // 
            // LB_ScheduleManagement
            // 
            this.LB_ScheduleManagement.AutoSize = true;
            this.LB_ScheduleManagement.Location = new System.Drawing.Point(27, 10);
            this.LB_ScheduleManagement.Name = "LB_ScheduleManagement";
            this.LB_ScheduleManagement.Size = new System.Drawing.Size(200, 17);
            this.LB_ScheduleManagement.TabIndex = 23;
            this.LB_ScheduleManagement.Text = "Service Schedule Management ";
            // 
            // PL_MaintenanceInfo
            // 
            this.PL_MaintenanceInfo.Controls.Add(this.NUD_Odometer);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceOdometer);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceType);
            this.PL_MaintenanceInfo.Controls.Add(this.CB_ServiceType);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_Vehicle);
            this.PL_MaintenanceInfo.Controls.Add(this.CB_SelectVehicle);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_NextServiceDate);
            this.PL_MaintenanceInfo.Controls.Add(this.DTP_NextServiceDate);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ScheduleInformation);
            this.PL_MaintenanceInfo.Location = new System.Drawing.Point(32, 320);
            this.PL_MaintenanceInfo.Name = "PL_MaintenanceInfo";
            this.PL_MaintenanceInfo.Size = new System.Drawing.Size(940, 171);
            this.PL_MaintenanceInfo.TabIndex = 25;
            // 
            // NUD_Odometer
            // 
            this.NUD_Odometer.Location = new System.Drawing.Point(493, 124);
            this.NUD_Odometer.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            131072});
            this.NUD_Odometer.Name = "NUD_Odometer";
            this.NUD_Odometer.Size = new System.Drawing.Size(340, 20);
            this.NUD_Odometer.TabIndex = 9;
            // 
            // LB_ServiceOdometer
            // 
            this.LB_ServiceOdometer.AutoSize = true;
            this.LB_ServiceOdometer.Location = new System.Drawing.Point(491, 108);
            this.LB_ServiceOdometer.Name = "LB_ServiceOdometer";
            this.LB_ServiceOdometer.Size = new System.Drawing.Size(140, 13);
            this.LB_ServiceOdometer.TabIndex = 8;
            this.LB_ServiceOdometer.Text = "Next Service Odometer (km)";
            // 
            // LB_ServiceType
            // 
            this.LB_ServiceType.AutoSize = true;
            this.LB_ServiceType.Location = new System.Drawing.Point(76, 104);
            this.LB_ServiceType.Name = "LB_ServiceType";
            this.LB_ServiceType.Size = new System.Drawing.Size(70, 13);
            this.LB_ServiceType.TabIndex = 6;
            this.LB_ServiceType.Text = "Service Type";
            // 
            // CB_ServiceType
            // 
            this.CB_ServiceType.FormattingEnabled = true;
            this.CB_ServiceType.Location = new System.Drawing.Point(79, 124);
            this.CB_ServiceType.Name = "CB_ServiceType";
            this.CB_ServiceType.Size = new System.Drawing.Size(340, 21);
            this.CB_ServiceType.TabIndex = 5;
            this.CB_ServiceType.Text = "Select Type";
            // 
            // LB_Vehicle
            // 
            this.LB_Vehicle.AutoSize = true;
            this.LB_Vehicle.Location = new System.Drawing.Point(76, 39);
            this.LB_Vehicle.Name = "LB_Vehicle";
            this.LB_Vehicle.Size = new System.Drawing.Size(42, 13);
            this.LB_Vehicle.TabIndex = 4;
            this.LB_Vehicle.Text = "Vehicle";
            // 
            // CB_SelectVehicle
            // 
            this.CB_SelectVehicle.FormattingEnabled = true;
            this.CB_SelectVehicle.Location = new System.Drawing.Point(79, 59);
            this.CB_SelectVehicle.Name = "CB_SelectVehicle";
            this.CB_SelectVehicle.Size = new System.Drawing.Size(340, 21);
            this.CB_SelectVehicle.TabIndex = 3;
            this.CB_SelectVehicle.Text = "Select Vehicle";
            // 
            // LB_NextServiceDate
            // 
            this.LB_NextServiceDate.AutoSize = true;
            this.LB_NextServiceDate.Location = new System.Drawing.Point(492, 39);
            this.LB_NextServiceDate.Name = "LB_NextServiceDate";
            this.LB_NextServiceDate.Size = new System.Drawing.Size(91, 13);
            this.LB_NextServiceDate.TabIndex = 2;
            this.LB_NextServiceDate.Text = "NextService Date";
            // 
            // DTP_NextServiceDate
            // 
            this.DTP_NextServiceDate.Location = new System.Drawing.Point(494, 59);
            this.DTP_NextServiceDate.Name = "DTP_NextServiceDate";
            this.DTP_NextServiceDate.Size = new System.Drawing.Size(340, 20);
            this.DTP_NextServiceDate.TabIndex = 1;
            // 
            // LB_ScheduleInformation
            // 
            this.LB_ScheduleInformation.AutoSize = true;
            this.LB_ScheduleInformation.Location = new System.Drawing.Point(27, 10);
            this.LB_ScheduleInformation.Name = "LB_ScheduleInformation";
            this.LB_ScheduleInformation.Size = new System.Drawing.Size(146, 13);
            this.LB_ScheduleInformation.TabIndex = 0;
            this.LB_ScheduleInformation.Text = "Service Schedule Information";
            // 
            // PL_ScheduledServices
            // 
            this.PL_ScheduledServices.Controls.Add(this.LB_ScheduleServiceAmount);
            this.PL_ScheduledServices.Controls.Add(this.LB_ScheduledServices);
            this.PL_ScheduledServices.Location = new System.Drawing.Point(176, 234);
            this.PL_ScheduledServices.Name = "PL_ScheduledServices";
            this.PL_ScheduledServices.Size = new System.Drawing.Size(305, 66);
            this.PL_ScheduledServices.TabIndex = 26;
            // 
            // LB_ScheduleServiceAmount
            // 
            this.LB_ScheduleServiceAmount.AutoSize = true;
            this.LB_ScheduleServiceAmount.Location = new System.Drawing.Point(20, 27);
            this.LB_ScheduleServiceAmount.Name = "LB_ScheduleServiceAmount";
            this.LB_ScheduleServiceAmount.Size = new System.Drawing.Size(13, 13);
            this.LB_ScheduleServiceAmount.TabIndex = 1;
            this.LB_ScheduleServiceAmount.Text = "0";
            // 
            // LB_ScheduledServices
            // 
            this.LB_ScheduledServices.AutoSize = true;
            this.LB_ScheduledServices.Location = new System.Drawing.Point(0, 0);
            this.LB_ScheduledServices.Name = "LB_ScheduledServices";
            this.LB_ScheduledServices.Size = new System.Drawing.Size(102, 13);
            this.LB_ScheduledServices.TabIndex = 0;
            this.LB_ScheduledServices.Text = "Scheduled Services";
            // 
            // PL_DueForService
            // 
            this.PL_DueForService.Controls.Add(this.LB_DueForServiceAmount);
            this.PL_DueForService.Controls.Add(this.LB_DueForService);
            this.PL_DueForService.Location = new System.Drawing.Point(522, 234);
            this.PL_DueForService.Name = "PL_DueForService";
            this.PL_DueForService.Size = new System.Drawing.Size(305, 66);
            this.PL_DueForService.TabIndex = 28;
            // 
            // LB_DueForServiceAmount
            // 
            this.LB_DueForServiceAmount.AutoSize = true;
            this.LB_DueForServiceAmount.Location = new System.Drawing.Point(20, 27);
            this.LB_DueForServiceAmount.Name = "LB_DueForServiceAmount";
            this.LB_DueForServiceAmount.Size = new System.Drawing.Size(13, 13);
            this.LB_DueForServiceAmount.TabIndex = 2;
            this.LB_DueForServiceAmount.Text = "0";
            // 
            // LB_DueForService
            // 
            this.LB_DueForService.AutoSize = true;
            this.LB_DueForService.Location = new System.Drawing.Point(0, 0);
            this.LB_DueForService.Name = "LB_DueForService";
            this.LB_DueForService.Size = new System.Drawing.Size(84, 13);
            this.LB_DueForService.TabIndex = 0;
            this.LB_DueForService.Text = "Due For Service";
            // 
            // PL_ScheduleHead
            // 
            this.PL_ScheduleHead.Controls.Add(this.LB_ScheduleManagement);
            this.PL_ScheduleHead.Controls.Add(this.LB_Track);
            this.PL_ScheduleHead.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PL_ScheduleHead.Location = new System.Drawing.Point(32, 146);
            this.PL_ScheduleHead.Name = "PL_ScheduleHead";
            this.PL_ScheduleHead.Size = new System.Drawing.Size(940, 70);
            this.PL_ScheduleHead.TabIndex = 29;
            // 
            // UC_ServiceShedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PL_ScheduleHead);
            this.Controls.Add(this.PL_ScheduledServices);
            this.Controls.Add(this.PL_DueForService);
            this.Controls.Add(this.PL_MaintenanceInfo);
            this.Controls.Add(this.BTN_RefreshSchedule);
            this.Controls.Add(this.BTN_ClearSchedule);
            this.Controls.Add(this.BTN_RecordService);
            this.Controls.Add(this.BTN_UpdateSchedule);
            this.Controls.Add(this.BTN_AddSchedule);
            this.Controls.Add(this.PL_ServiceDetails);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_ServiceShedule";
            this.Size = new System.Drawing.Size(1025, 1029);
            this.Load += new System.EventHandler(this.UC_ServiceShedule_Load);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.PL_Overdue.ResumeLayout(false);
            this.PL_Overdue.PerformLayout();
            this.PL_ServiceDetails.ResumeLayout(false);
            this.PL_ServiceDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ServiceSchedule)).EndInit();
            this.PL_MaintenanceInfo.ResumeLayout(false);
            this.PL_MaintenanceInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Odometer)).EndInit();
            this.PL_ScheduledServices.ResumeLayout(false);
            this.PL_ScheduledServices.PerformLayout();
            this.PL_DueForService.ResumeLayout(false);
            this.PL_DueForService.PerformLayout();
            this.PL_ScheduleHead.ResumeLayout(false);
            this.PL_ScheduleHead.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Button BTN_ClearSchedule;
        private System.Windows.Forms.Button BTN_RecordService;
        private System.Windows.Forms.Button BTN_UpdateSchedule;
        private System.Windows.Forms.Button BTN_AddSchedule;
        private System.Windows.Forms.Panel PL_ServiceDetails;
        private System.Windows.Forms.Label LB_ServiceDetails;
        private System.Windows.Forms.Button BTN_RefreshSchedule;
        private System.Windows.Forms.Label LB_Track;
        private System.Windows.Forms.Label LB_ScheduleManagement;
        private System.Windows.Forms.Panel PL_MaintenanceInfo;
        private System.Windows.Forms.Label LB_ServiceOdometer;
        private System.Windows.Forms.Label LB_ServiceType;
        private System.Windows.Forms.ComboBox CB_ServiceType;
        private System.Windows.Forms.Label LB_Vehicle;
        private System.Windows.Forms.ComboBox CB_SelectVehicle;
        private System.Windows.Forms.Label LB_NextServiceDate;
        private System.Windows.Forms.DateTimePicker DTP_NextServiceDate;
        private System.Windows.Forms.Label LB_ScheduleInformation;
        private System.Windows.Forms.DataGridView DGV_ServiceSchedule;
        private System.Windows.Forms.Panel PL_ScheduledServices;
        private System.Windows.Forms.Label LB_ScheduledServices;
        private System.Windows.Forms.Panel PL_Overdue;
        private System.Windows.Forms.Label LB_Overdue;
        private System.Windows.Forms.Panel PL_DueForService;
        private System.Windows.Forms.Label LB_DueForService;
        private System.Windows.Forms.NumericUpDown NUD_Odometer;
        private System.Windows.Forms.Label LB_ScheduleServiceAmount;
        private System.Windows.Forms.Label LB_DueForServiceAmount;
        private System.Windows.Forms.Panel PL_ScheduleHead;
    }
}
