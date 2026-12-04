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
            this.BT_ClearSchedule = new System.Windows.Forms.Button();
            this.BT_RecordService = new System.Windows.Forms.Button();
            this.BT_UpdateSchedule = new System.Windows.Forms.Button();
            this.BT_AddSchedule = new System.Windows.Forms.Button();
            this.PL_ServiceDetails = new System.Windows.Forms.Panel();
            this.LB_ServiceDetails = new System.Windows.Forms.Label();
            this.BT_RefreshSchedule = new System.Windows.Forms.Button();
            this.LB_Track = new System.Windows.Forms.Label();
            this.LB_ScheduleManagement = new System.Windows.Forms.Label();
            this.PL_TrackMaintenance = new System.Windows.Forms.Panel();
            this.PL_MaintenanceInfo = new System.Windows.Forms.Panel();
            this.LB_ServiceOdometer = new System.Windows.Forms.Label();
            this.DUD_Odometer = new System.Windows.Forms.DomainUpDown();
            this.LB_ServiceType = new System.Windows.Forms.Label();
            this.CB_ServiceType = new System.Windows.Forms.ComboBox();
            this.LB_Vehicle = new System.Windows.Forms.Label();
            this.CB_SelectVehicle = new System.Windows.Forms.ComboBox();
            this.LB_NextServiceDate = new System.Windows.Forms.Label();
            this.DTP_NextServiceDate = new System.Windows.Forms.DateTimePicker();
            this.LB_ScheduleInformation = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.PL_DueForService = new System.Windows.Forms.Panel();
            this.LB_DueForService = new System.Windows.Forms.Label();
            this.PL_ScheduledServices = new System.Windows.Forms.Panel();
            this.LB_ScheduledServices = new System.Windows.Forms.Label();
            this.PL_Overdue = new System.Windows.Forms.Panel();
            this.LB_Overdue = new System.Windows.Forms.Label();
            this.PL_UserBar.SuspendLayout();
            this.PL_ServiceDetails.SuspendLayout();
            this.PL_TrackMaintenance.SuspendLayout();
            this.PL_MaintenanceInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.PL_DueForService.SuspendLayout();
            this.PL_ScheduledServices.SuspendLayout();
            this.PL_Overdue.SuspendLayout();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
            this.PL_UserBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PL_UserBar.Location = new System.Drawing.Point(0, 0);
            this.PL_UserBar.Name = "PL_UserBar";
            this.PL_UserBar.Size = new System.Drawing.Size(1036, 140);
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
            // BT_ClearSchedule
            // 
            this.BT_ClearSchedule.Location = new System.Drawing.Point(734, 305);
            this.BT_ClearSchedule.Name = "BT_ClearSchedule";
            this.BT_ClearSchedule.Size = new System.Drawing.Size(273, 34);
            this.BT_ClearSchedule.TabIndex = 20;
            this.BT_ClearSchedule.Text = "Clear";
            this.BT_ClearSchedule.UseVisualStyleBackColor = true;
            // 
            // BT_RecordService
            // 
            this.BT_RecordService.Location = new System.Drawing.Point(311, 349);
            this.BT_RecordService.Name = "BT_RecordService";
            this.BT_RecordService.Size = new System.Drawing.Size(273, 34);
            this.BT_RecordService.TabIndex = 19;
            this.BT_RecordService.Text = "Record Service";
            this.BT_RecordService.UseVisualStyleBackColor = true;
            // 
            // BT_UpdateSchedule
            // 
            this.BT_UpdateSchedule.Location = new System.Drawing.Point(455, 305);
            this.BT_UpdateSchedule.Name = "BT_UpdateSchedule";
            this.BT_UpdateSchedule.Size = new System.Drawing.Size(273, 38);
            this.BT_UpdateSchedule.TabIndex = 18;
            this.BT_UpdateSchedule.Text = "Update Schedule";
            this.BT_UpdateSchedule.UseVisualStyleBackColor = true;
            // 
            // BT_AddSchedule
            // 
            this.BT_AddSchedule.Location = new System.Drawing.Point(176, 305);
            this.BT_AddSchedule.Name = "BT_AddSchedule";
            this.BT_AddSchedule.Size = new System.Drawing.Size(273, 38);
            this.BT_AddSchedule.TabIndex = 17;
            this.BT_AddSchedule.Text = "+ Add Schedule";
            this.BT_AddSchedule.UseVisualStyleBackColor = true;
            // 
            // PL_ServiceDetails
            // 
            this.PL_ServiceDetails.Controls.Add(this.dataGridView1);
            this.PL_ServiceDetails.Controls.Add(this.LB_ServiceDetails);
            this.PL_ServiceDetails.Location = new System.Drawing.Point(191, 613);
            this.PL_ServiceDetails.Name = "PL_ServiceDetails";
            this.PL_ServiceDetails.Size = new System.Drawing.Size(785, 261);
            this.PL_ServiceDetails.TabIndex = 16;
            // 
            // LB_ServiceDetails
            // 
            this.LB_ServiceDetails.AutoSize = true;
            this.LB_ServiceDetails.Location = new System.Drawing.Point(367, 14);
            this.LB_ServiceDetails.Name = "LB_ServiceDetails";
            this.LB_ServiceDetails.Size = new System.Drawing.Size(78, 13);
            this.LB_ServiceDetails.TabIndex = 7;
            this.LB_ServiceDetails.Text = "Service Details";
            // 
            // BT_RefreshSchedule
            // 
            this.BT_RefreshSchedule.Location = new System.Drawing.Point(590, 349);
            this.BT_RefreshSchedule.Name = "BT_RefreshSchedule";
            this.BT_RefreshSchedule.Size = new System.Drawing.Size(273, 34);
            this.BT_RefreshSchedule.TabIndex = 21;
            this.BT_RefreshSchedule.Text = "Refresh";
            this.BT_RefreshSchedule.UseVisualStyleBackColor = true;
            // 
            // LB_Track
            // 
            this.LB_Track.AutoSize = true;
            this.LB_Track.Location = new System.Drawing.Point(67, 172);
            this.LB_Track.Name = "LB_Track";
            this.LB_Track.Size = new System.Drawing.Size(346, 13);
            this.LB_Track.TabIndex = 24;
            this.LB_Track.Text = "Plan and manage upcoming servicing and prevent missed maintenance.";
            // 
            // LB_ScheduleManagement
            // 
            this.LB_ScheduleManagement.AutoSize = true;
            this.LB_ScheduleManagement.Location = new System.Drawing.Point(50, 143);
            this.LB_ScheduleManagement.Name = "LB_ScheduleManagement";
            this.LB_ScheduleManagement.Size = new System.Drawing.Size(159, 13);
            this.LB_ScheduleManagement.TabIndex = 23;
            this.LB_ScheduleManagement.Text = "Service Schedule Management ";
            // 
            // PL_TrackMaintenance
            // 
            this.PL_TrackMaintenance.Controls.Add(this.PL_ScheduledServices);
            this.PL_TrackMaintenance.Controls.Add(this.PL_Overdue);
            this.PL_TrackMaintenance.Controls.Add(this.PL_DueForService);
            this.PL_TrackMaintenance.Location = new System.Drawing.Point(191, 193);
            this.PL_TrackMaintenance.Name = "PL_TrackMaintenance";
            this.PL_TrackMaintenance.Size = new System.Drawing.Size(785, 89);
            this.PL_TrackMaintenance.TabIndex = 22;
            // 
            // PL_MaintenanceInfo
            // 
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceOdometer);
            this.PL_MaintenanceInfo.Controls.Add(this.DUD_Odometer);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceType);
            this.PL_MaintenanceInfo.Controls.Add(this.CB_ServiceType);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_Vehicle);
            this.PL_MaintenanceInfo.Controls.Add(this.CB_SelectVehicle);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_NextServiceDate);
            this.PL_MaintenanceInfo.Controls.Add(this.DTP_NextServiceDate);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ScheduleInformation);
            this.PL_MaintenanceInfo.Location = new System.Drawing.Point(191, 410);
            this.PL_MaintenanceInfo.Name = "PL_MaintenanceInfo";
            this.PL_MaintenanceInfo.Size = new System.Drawing.Size(785, 171);
            this.PL_MaintenanceInfo.TabIndex = 25;
            // 
            // LB_ServiceOdometer
            // 
            this.LB_ServiceOdometer.AutoSize = true;
            this.LB_ServiceOdometer.Location = new System.Drawing.Point(448, 117);
            this.LB_ServiceOdometer.Name = "LB_ServiceOdometer";
            this.LB_ServiceOdometer.Size = new System.Drawing.Size(140, 13);
            this.LB_ServiceOdometer.TabIndex = 8;
            this.LB_ServiceOdometer.Text = "Next Service Odometer (km)";
            // 
            // DUD_Odometer
            // 
            this.DUD_Odometer.Location = new System.Drawing.Point(451, 133);
            this.DUD_Odometer.Name = "DUD_Odometer";
            this.DUD_Odometer.Size = new System.Drawing.Size(252, 20);
            this.DUD_Odometer.TabIndex = 7;
            // 
            // LB_ServiceType
            // 
            this.LB_ServiceType.AutoSize = true;
            this.LB_ServiceType.Location = new System.Drawing.Point(76, 108);
            this.LB_ServiceType.Name = "LB_ServiceType";
            this.LB_ServiceType.Size = new System.Drawing.Size(70, 13);
            this.LB_ServiceType.TabIndex = 6;
            this.LB_ServiceType.Text = "Service Type";
            // 
            // CB_ServiceType
            // 
            this.CB_ServiceType.FormattingEnabled = true;
            this.CB_ServiceType.Location = new System.Drawing.Point(79, 128);
            this.CB_ServiceType.Name = "CB_ServiceType";
            this.CB_ServiceType.Size = new System.Drawing.Size(252, 21);
            this.CB_ServiceType.TabIndex = 5;
            this.CB_ServiceType.Text = "Select Type";
            // 
            // LB_Vehicle
            // 
            this.LB_Vehicle.AutoSize = true;
            this.LB_Vehicle.Location = new System.Drawing.Point(76, 43);
            this.LB_Vehicle.Name = "LB_Vehicle";
            this.LB_Vehicle.Size = new System.Drawing.Size(42, 13);
            this.LB_Vehicle.TabIndex = 4;
            this.LB_Vehicle.Text = "Vehicle";
            // 
            // CB_SelectVehicle
            // 
            this.CB_SelectVehicle.FormattingEnabled = true;
            this.CB_SelectVehicle.Location = new System.Drawing.Point(79, 63);
            this.CB_SelectVehicle.Name = "CB_SelectVehicle";
            this.CB_SelectVehicle.Size = new System.Drawing.Size(252, 21);
            this.CB_SelectVehicle.TabIndex = 3;
            this.CB_SelectVehicle.Text = "Select Vehicle";
            // 
            // LB_NextServiceDate
            // 
            this.LB_NextServiceDate.AutoSize = true;
            this.LB_NextServiceDate.Location = new System.Drawing.Point(448, 43);
            this.LB_NextServiceDate.Name = "LB_NextServiceDate";
            this.LB_NextServiceDate.Size = new System.Drawing.Size(91, 13);
            this.LB_NextServiceDate.TabIndex = 2;
            this.LB_NextServiceDate.Text = "NextService Date";
            // 
            // DTP_NextServiceDate
            // 
            this.DTP_NextServiceDate.Location = new System.Drawing.Point(450, 63);
            this.DTP_NextServiceDate.Name = "DTP_NextServiceDate";
            this.DTP_NextServiceDate.Size = new System.Drawing.Size(253, 20);
            this.DTP_NextServiceDate.TabIndex = 1;
            // 
            // LB_ScheduleInformation
            // 
            this.LB_ScheduleInformation.AutoSize = true;
            this.LB_ScheduleInformation.Location = new System.Drawing.Point(14, 12);
            this.LB_ScheduleInformation.Name = "LB_ScheduleInformation";
            this.LB_ScheduleInformation.Size = new System.Drawing.Size(146, 13);
            this.LB_ScheduleInformation.TabIndex = 0;
            this.LB_ScheduleInformation.Text = "Service Schedule Information";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(59, 30);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(665, 197);
            this.dataGridView1.TabIndex = 14;
            // 
            // PL_DueForService
            // 
            this.PL_DueForService.Controls.Add(this.LB_DueForService);
            this.PL_DueForService.Location = new System.Drawing.Point(281, 11);
            this.PL_DueForService.Name = "PL_DueForService";
            this.PL_DueForService.Size = new System.Drawing.Size(223, 66);
            this.PL_DueForService.TabIndex = 18;
            // 
            // LB_DueForService
            // 
            this.LB_DueForService.AutoSize = true;
            this.LB_DueForService.Location = new System.Drawing.Point(3, 0);
            this.LB_DueForService.Name = "LB_DueForService";
            this.LB_DueForService.Size = new System.Drawing.Size(84, 13);
            this.LB_DueForService.TabIndex = 0;
            this.LB_DueForService.Text = "Due For Service";
            // 
            // PL_ScheduledServices
            // 
            this.PL_ScheduledServices.Controls.Add(this.LB_ScheduledServices);
            this.PL_ScheduledServices.Location = new System.Drawing.Point(23, 11);
            this.PL_ScheduledServices.Name = "PL_ScheduledServices";
            this.PL_ScheduledServices.Size = new System.Drawing.Size(223, 66);
            this.PL_ScheduledServices.TabIndex = 18;
            // 
            // LB_ScheduledServices
            // 
            this.LB_ScheduledServices.AutoSize = true;
            this.LB_ScheduledServices.Location = new System.Drawing.Point(3, 0);
            this.LB_ScheduledServices.Name = "LB_ScheduledServices";
            this.LB_ScheduledServices.Size = new System.Drawing.Size(102, 13);
            this.LB_ScheduledServices.TabIndex = 0;
            this.LB_ScheduledServices.Text = "Scheduled Services";
            // 
            // PL_Overdue
            // 
            this.PL_Overdue.Controls.Add(this.LB_Overdue);
            this.PL_Overdue.Location = new System.Drawing.Point(536, 11);
            this.PL_Overdue.Name = "PL_Overdue";
            this.PL_Overdue.Size = new System.Drawing.Size(223, 66);
            this.PL_Overdue.TabIndex = 18;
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
            // UC_ServiceShedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PL_MaintenanceInfo);
            this.Controls.Add(this.LB_Track);
            this.Controls.Add(this.LB_ScheduleManagement);
            this.Controls.Add(this.PL_TrackMaintenance);
            this.Controls.Add(this.BT_RefreshSchedule);
            this.Controls.Add(this.BT_ClearSchedule);
            this.Controls.Add(this.BT_RecordService);
            this.Controls.Add(this.BT_UpdateSchedule);
            this.Controls.Add(this.BT_AddSchedule);
            this.Controls.Add(this.PL_ServiceDetails);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_ServiceShedule";
            this.Size = new System.Drawing.Size(1036, 951);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.PL_ServiceDetails.ResumeLayout(false);
            this.PL_ServiceDetails.PerformLayout();
            this.PL_TrackMaintenance.ResumeLayout(false);
            this.PL_MaintenanceInfo.ResumeLayout(false);
            this.PL_MaintenanceInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.PL_DueForService.ResumeLayout(false);
            this.PL_DueForService.PerformLayout();
            this.PL_ScheduledServices.ResumeLayout(false);
            this.PL_ScheduledServices.PerformLayout();
            this.PL_Overdue.ResumeLayout(false);
            this.PL_Overdue.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Button BT_ClearSchedule;
        private System.Windows.Forms.Button BT_RecordService;
        private System.Windows.Forms.Button BT_UpdateSchedule;
        private System.Windows.Forms.Button BT_AddSchedule;
        private System.Windows.Forms.Panel PL_ServiceDetails;
        private System.Windows.Forms.Label LB_ServiceDetails;
        private System.Windows.Forms.Button BT_RefreshSchedule;
        private System.Windows.Forms.Label LB_Track;
        private System.Windows.Forms.Label LB_ScheduleManagement;
        private System.Windows.Forms.Panel PL_TrackMaintenance;
        private System.Windows.Forms.Panel PL_MaintenanceInfo;
        private System.Windows.Forms.Label LB_ServiceOdometer;
        private System.Windows.Forms.DomainUpDown DUD_Odometer;
        private System.Windows.Forms.Label LB_ServiceType;
        private System.Windows.Forms.ComboBox CB_ServiceType;
        private System.Windows.Forms.Label LB_Vehicle;
        private System.Windows.Forms.ComboBox CB_SelectVehicle;
        private System.Windows.Forms.Label LB_NextServiceDate;
        private System.Windows.Forms.DateTimePicker DTP_NextServiceDate;
        private System.Windows.Forms.Label LB_ScheduleInformation;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel PL_ScheduledServices;
        private System.Windows.Forms.Label LB_ScheduledServices;
        private System.Windows.Forms.Panel PL_Overdue;
        private System.Windows.Forms.Label LB_Overdue;
        private System.Windows.Forms.Panel PL_DueForService;
        private System.Windows.Forms.Label LB_DueForService;
    }
}
