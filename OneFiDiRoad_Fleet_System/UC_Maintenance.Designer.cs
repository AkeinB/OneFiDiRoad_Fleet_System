namespace OneFiDiRoad_Fleet_System
{
    partial class UC_Maintenance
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
            this.PL_TrackMaintenance = new System.Windows.Forms.Panel();
            this.PL_TotalCost = new System.Windows.Forms.Panel();
            this.LB_TotalCost = new System.Windows.Forms.Label();
            this.PL_VehiclesServiced = new System.Windows.Forms.Panel();
            this.LB_VehiclesServiced = new System.Windows.Forms.Label();
            this.PL_ServiceRecords = new System.Windows.Forms.Panel();
            this.LB_ServiceRecords = new System.Windows.Forms.Label();
            this.PL_MaintenanceInfo = new System.Windows.Forms.Panel();
            this.TB_ServiceProvider = new System.Windows.Forms.TextBox();
            this.LB_Cost = new System.Windows.Forms.Label();
            this.LB_ServiceProvider = new System.Windows.Forms.Label();
            this.DUD_Cost = new System.Windows.Forms.DomainUpDown();
            this.LB_Odometer = new System.Windows.Forms.Label();
            this.DUD_Odometer = new System.Windows.Forms.DomainUpDown();
            this.LB_ServiceType = new System.Windows.Forms.Label();
            this.CB_ServiceType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.CB_SelectVehicle = new System.Windows.Forms.ComboBox();
            this.LB_ServiceDate = new System.Windows.Forms.Label();
            this.DTP_ServiceDate = new System.Windows.Forms.DateTimePicker();
            this.LB_MaintenanceInformation = new System.Windows.Forms.Label();
            this.PL_ServiceDetails = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.LB_ServiceDetails = new System.Windows.Forms.Label();
            this.BTN_AddMaintenance = new System.Windows.Forms.Button();
            this.BTN_UpdateRecord = new System.Windows.Forms.Button();
            this.BTN_ClearRecord = new System.Windows.Forms.Button();
            this.BTN_RefreshMaintenance = new System.Windows.Forms.Button();
            this.LB_MaintenanceManagement = new System.Windows.Forms.Label();
            this.LB_Track = new System.Windows.Forms.Label();
            this.PL_UserBar.SuspendLayout();
            this.PL_TrackMaintenance.SuspendLayout();
            this.PL_TotalCost.SuspendLayout();
            this.PL_VehiclesServiced.SuspendLayout();
            this.PL_ServiceRecords.SuspendLayout();
            this.PL_MaintenanceInfo.SuspendLayout();
            this.PL_ServiceDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
            this.PL_UserBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PL_UserBar.Location = new System.Drawing.Point(0, 0);
            this.PL_UserBar.Name = "PL_UserBar";
            this.PL_UserBar.Size = new System.Drawing.Size(850, 140);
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
            // PL_TrackMaintenance
            // 
            this.PL_TrackMaintenance.Controls.Add(this.PL_TotalCost);
            this.PL_TrackMaintenance.Controls.Add(this.PL_VehiclesServiced);
            this.PL_TrackMaintenance.Controls.Add(this.PL_ServiceRecords);
            this.PL_TrackMaintenance.Location = new System.Drawing.Point(34, 200);
            this.PL_TrackMaintenance.Name = "PL_TrackMaintenance";
            this.PL_TrackMaintenance.Size = new System.Drawing.Size(785, 120);
            this.PL_TrackMaintenance.TabIndex = 9;
            // 
            // PL_TotalCost
            // 
            this.PL_TotalCost.Controls.Add(this.LB_TotalCost);
            this.PL_TotalCost.Location = new System.Drawing.Point(549, 31);
            this.PL_TotalCost.Name = "PL_TotalCost";
            this.PL_TotalCost.Size = new System.Drawing.Size(223, 66);
            this.PL_TotalCost.TabIndex = 18;
            // 
            // LB_TotalCost
            // 
            this.LB_TotalCost.AutoSize = true;
            this.LB_TotalCost.Location = new System.Drawing.Point(2, 0);
            this.LB_TotalCost.Name = "LB_TotalCost";
            this.LB_TotalCost.Size = new System.Drawing.Size(55, 13);
            this.LB_TotalCost.TabIndex = 0;
            this.LB_TotalCost.Text = "Total Cost";
            // 
            // PL_VehiclesServiced
            // 
            this.PL_VehiclesServiced.Controls.Add(this.LB_VehiclesServiced);
            this.PL_VehiclesServiced.Location = new System.Drawing.Point(289, 31);
            this.PL_VehiclesServiced.Name = "PL_VehiclesServiced";
            this.PL_VehiclesServiced.Size = new System.Drawing.Size(223, 66);
            this.PL_VehiclesServiced.TabIndex = 19;
            // 
            // LB_VehiclesServiced
            // 
            this.LB_VehiclesServiced.AutoSize = true;
            this.LB_VehiclesServiced.Location = new System.Drawing.Point(3, 0);
            this.LB_VehiclesServiced.Name = "LB_VehiclesServiced";
            this.LB_VehiclesServiced.Size = new System.Drawing.Size(92, 13);
            this.LB_VehiclesServiced.TabIndex = 18;
            this.LB_VehiclesServiced.Text = "Vehicles Serviced";
            // 
            // PL_ServiceRecords
            // 
            this.PL_ServiceRecords.Controls.Add(this.LB_ServiceRecords);
            this.PL_ServiceRecords.Location = new System.Drawing.Point(32, 31);
            this.PL_ServiceRecords.Name = "PL_ServiceRecords";
            this.PL_ServiceRecords.Size = new System.Drawing.Size(223, 66);
            this.PL_ServiceRecords.TabIndex = 17;
            // 
            // LB_ServiceRecords
            // 
            this.LB_ServiceRecords.AutoSize = true;
            this.LB_ServiceRecords.Location = new System.Drawing.Point(3, 0);
            this.LB_ServiceRecords.Name = "LB_ServiceRecords";
            this.LB_ServiceRecords.Size = new System.Drawing.Size(86, 13);
            this.LB_ServiceRecords.TabIndex = 0;
            this.LB_ServiceRecords.Text = "Service Records";
            // 
            // PL_MaintenanceInfo
            // 
            this.PL_MaintenanceInfo.Controls.Add(this.TB_ServiceProvider);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_Cost);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceProvider);
            this.PL_MaintenanceInfo.Controls.Add(this.DUD_Cost);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_Odometer);
            this.PL_MaintenanceInfo.Controls.Add(this.DUD_Odometer);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceType);
            this.PL_MaintenanceInfo.Controls.Add(this.CB_ServiceType);
            this.PL_MaintenanceInfo.Controls.Add(this.label1);
            this.PL_MaintenanceInfo.Controls.Add(this.CB_SelectVehicle);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceDate);
            this.PL_MaintenanceInfo.Controls.Add(this.DTP_ServiceDate);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_MaintenanceInformation);
            this.PL_MaintenanceInfo.Location = new System.Drawing.Point(34, 349);
            this.PL_MaintenanceInfo.Name = "PL_MaintenanceInfo";
            this.PL_MaintenanceInfo.Size = new System.Drawing.Size(785, 206);
            this.PL_MaintenanceInfo.TabIndex = 10;
            // 
            // TB_ServiceProvider
            // 
            this.TB_ServiceProvider.Location = new System.Drawing.Point(495, 113);
            this.TB_ServiceProvider.Name = "TB_ServiceProvider";
            this.TB_ServiceProvider.Size = new System.Drawing.Size(252, 20);
            this.TB_ServiceProvider.TabIndex = 12;
            // 
            // LB_Cost
            // 
            this.LB_Cost.AutoSize = true;
            this.LB_Cost.Location = new System.Drawing.Point(492, 151);
            this.LB_Cost.Name = "LB_Cost";
            this.LB_Cost.Size = new System.Drawing.Size(59, 13);
            this.LB_Cost.TabIndex = 11;
            this.LB_Cost.Text = "Cost (JMD)";
            // 
            // LB_ServiceProvider
            // 
            this.LB_ServiceProvider.AutoSize = true;
            this.LB_ServiceProvider.Location = new System.Drawing.Point(492, 97);
            this.LB_ServiceProvider.Name = "LB_ServiceProvider";
            this.LB_ServiceProvider.Size = new System.Drawing.Size(85, 13);
            this.LB_ServiceProvider.TabIndex = 10;
            this.LB_ServiceProvider.Text = "Service Provider";
            // 
            // DUD_Cost
            // 
            this.DUD_Cost.Location = new System.Drawing.Point(495, 167);
            this.DUD_Cost.Name = "DUD_Cost";
            this.DUD_Cost.Size = new System.Drawing.Size(252, 20);
            this.DUD_Cost.TabIndex = 9;
            // 
            // LB_Odometer
            // 
            this.LB_Odometer.AutoSize = true;
            this.LB_Odometer.Location = new System.Drawing.Point(69, 151);
            this.LB_Odometer.Name = "LB_Odometer";
            this.LB_Odometer.Size = new System.Drawing.Size(76, 13);
            this.LB_Odometer.TabIndex = 8;
            this.LB_Odometer.Text = "Odometer (km)";
            // 
            // DUD_Odometer
            // 
            this.DUD_Odometer.Location = new System.Drawing.Point(72, 167);
            this.DUD_Odometer.Name = "DUD_Odometer";
            this.DUD_Odometer.Size = new System.Drawing.Size(252, 20);
            this.DUD_Odometer.TabIndex = 7;
            // 
            // LB_ServiceType
            // 
            this.LB_ServiceType.AutoSize = true;
            this.LB_ServiceType.Location = new System.Drawing.Point(69, 97);
            this.LB_ServiceType.Name = "LB_ServiceType";
            this.LB_ServiceType.Size = new System.Drawing.Size(70, 13);
            this.LB_ServiceType.TabIndex = 6;
            this.LB_ServiceType.Text = "Service Type";
            // 
            // CB_ServiceType
            // 
            this.CB_ServiceType.FormattingEnabled = true;
            this.CB_ServiceType.Location = new System.Drawing.Point(72, 117);
            this.CB_ServiceType.Name = "CB_ServiceType";
            this.CB_ServiceType.Size = new System.Drawing.Size(252, 21);
            this.CB_ServiceType.TabIndex = 5;
            this.CB_ServiceType.Text = "Select Type";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Service Date";
            // 
            // CB_SelectVehicle
            // 
            this.CB_SelectVehicle.FormattingEnabled = true;
            this.CB_SelectVehicle.Location = new System.Drawing.Point(72, 63);
            this.CB_SelectVehicle.Name = "CB_SelectVehicle";
            this.CB_SelectVehicle.Size = new System.Drawing.Size(252, 21);
            this.CB_SelectVehicle.TabIndex = 3;
            this.CB_SelectVehicle.Text = "Select Vehicle";
            // 
            // LB_ServiceDate
            // 
            this.LB_ServiceDate.AutoSize = true;
            this.LB_ServiceDate.Location = new System.Drawing.Point(492, 43);
            this.LB_ServiceDate.Name = "LB_ServiceDate";
            this.LB_ServiceDate.Size = new System.Drawing.Size(69, 13);
            this.LB_ServiceDate.TabIndex = 2;
            this.LB_ServiceDate.Text = "Service Date";
            // 
            // DTP_ServiceDate
            // 
            this.DTP_ServiceDate.Location = new System.Drawing.Point(494, 63);
            this.DTP_ServiceDate.Name = "DTP_ServiceDate";
            this.DTP_ServiceDate.Size = new System.Drawing.Size(253, 20);
            this.DTP_ServiceDate.TabIndex = 1;
            // 
            // LB_MaintenanceInformation
            // 
            this.LB_MaintenanceInformation.AutoSize = true;
            this.LB_MaintenanceInformation.Location = new System.Drawing.Point(14, 12);
            this.LB_MaintenanceInformation.Name = "LB_MaintenanceInformation";
            this.LB_MaintenanceInformation.Size = new System.Drawing.Size(124, 13);
            this.LB_MaintenanceInformation.TabIndex = 0;
            this.LB_MaintenanceInformation.Text = "Maintenance Information";
            // 
            // PL_ServiceDetails
            // 
            this.PL_ServiceDetails.Controls.Add(this.dataGridView1);
            this.PL_ServiceDetails.Controls.Add(this.LB_ServiceDetails);
            this.PL_ServiceDetails.Location = new System.Drawing.Point(34, 645);
            this.PL_ServiceDetails.Name = "PL_ServiceDetails";
            this.PL_ServiceDetails.Size = new System.Drawing.Size(785, 261);
            this.PL_ServiceDetails.TabIndex = 11;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(34, 54);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(713, 190);
            this.dataGridView1.TabIndex = 8;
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
            // BTN_AddMaintenance
            // 
            this.BTN_AddMaintenance.Location = new System.Drawing.Point(133, 561);
            this.BTN_AddMaintenance.Name = "BTN_AddMaintenance";
            this.BTN_AddMaintenance.Size = new System.Drawing.Size(273, 38);
            this.BTN_AddMaintenance.TabIndex = 12;
            this.BTN_AddMaintenance.Text = "+ Add Maintenance";
            this.BTN_AddMaintenance.UseVisualStyleBackColor = true;
            // 
            // BTN_UpdateRecord
            // 
            this.BTN_UpdateRecord.Location = new System.Drawing.Point(463, 561);
            this.BTN_UpdateRecord.Name = "BTN_UpdateRecord";
            this.BTN_UpdateRecord.Size = new System.Drawing.Size(273, 38);
            this.BTN_UpdateRecord.TabIndex = 13;
            this.BTN_UpdateRecord.Text = "Update Record";
            this.BTN_UpdateRecord.UseVisualStyleBackColor = true;
            // 
            // BTN_ClearRecord
            // 
            this.BTN_ClearRecord.Location = new System.Drawing.Point(133, 605);
            this.BTN_ClearRecord.Name = "BTN_ClearRecord";
            this.BTN_ClearRecord.Size = new System.Drawing.Size(273, 34);
            this.BTN_ClearRecord.TabIndex = 14;
            this.BTN_ClearRecord.Text = "Clear Record";
            this.BTN_ClearRecord.UseVisualStyleBackColor = true;
            // 
            // BTN_RefreshMaintenance
            // 
            this.BTN_RefreshMaintenance.Location = new System.Drawing.Point(463, 605);
            this.BTN_RefreshMaintenance.Name = "BTN_RefreshMaintenance";
            this.BTN_RefreshMaintenance.Size = new System.Drawing.Size(273, 34);
            this.BTN_RefreshMaintenance.TabIndex = 15;
            this.BTN_RefreshMaintenance.Text = "Refresh";
            this.BTN_RefreshMaintenance.UseVisualStyleBackColor = true;
            // 
            // LB_MaintenanceManagement
            // 
            this.LB_MaintenanceManagement.AutoSize = true;
            this.LB_MaintenanceManagement.Location = new System.Drawing.Point(48, 150);
            this.LB_MaintenanceManagement.Name = "LB_MaintenanceManagement";
            this.LB_MaintenanceManagement.Size = new System.Drawing.Size(137, 13);
            this.LB_MaintenanceManagement.TabIndex = 16;
            this.LB_MaintenanceManagement.Text = "Maintenance Management ";
            // 
            // LB_Track
            // 
            this.LB_Track.AutoSize = true;
            this.LB_Track.Location = new System.Drawing.Point(65, 179);
            this.LB_Track.Name = "LB_Track";
            this.LB_Track.Size = new System.Drawing.Size(270, 13);
            this.LB_Track.TabIndex = 17;
            this.LB_Track.Text = "Track vehicle repairs, servicing and maintenance costs.";
            // 
            // UC_Maintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.LB_Track);
            this.Controls.Add(this.LB_MaintenanceManagement);
            this.Controls.Add(this.BTN_RefreshMaintenance);
            this.Controls.Add(this.BTN_ClearRecord);
            this.Controls.Add(this.BTN_UpdateRecord);
            this.Controls.Add(this.BTN_AddMaintenance);
            this.Controls.Add(this.PL_ServiceDetails);
            this.Controls.Add(this.PL_MaintenanceInfo);
            this.Controls.Add(this.PL_TrackMaintenance);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_Maintenance";
            this.Size = new System.Drawing.Size(850, 951);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.PL_TrackMaintenance.ResumeLayout(false);
            this.PL_TotalCost.ResumeLayout(false);
            this.PL_TotalCost.PerformLayout();
            this.PL_VehiclesServiced.ResumeLayout(false);
            this.PL_VehiclesServiced.PerformLayout();
            this.PL_ServiceRecords.ResumeLayout(false);
            this.PL_ServiceRecords.PerformLayout();
            this.PL_MaintenanceInfo.ResumeLayout(false);
            this.PL_MaintenanceInfo.PerformLayout();
            this.PL_ServiceDetails.ResumeLayout(false);
            this.PL_ServiceDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Panel PL_TrackMaintenance;
        private System.Windows.Forms.Panel PL_MaintenanceInfo;
        private System.Windows.Forms.Panel PL_ServiceDetails;
        private System.Windows.Forms.Button BTN_AddMaintenance;
        private System.Windows.Forms.Button BTN_UpdateRecord;
        private System.Windows.Forms.Button BTN_ClearRecord;
        private System.Windows.Forms.Button BTN_RefreshMaintenance;
        private System.Windows.Forms.Label LB_MaintenanceInformation;
        private System.Windows.Forms.Label LB_MaintenanceManagement;
        private System.Windows.Forms.Label LB_Track;
        private System.Windows.Forms.Label LB_ServiceDate;
        private System.Windows.Forms.ComboBox CB_SelectVehicle;
        private System.Windows.Forms.DomainUpDown DUD_Odometer;
        private System.Windows.Forms.Label LB_ServiceType;
        private System.Windows.Forms.ComboBox CB_ServiceType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker DTP_ServiceDate;
        private System.Windows.Forms.Label LB_Cost;
        private System.Windows.Forms.Label LB_ServiceProvider;
        private System.Windows.Forms.DomainUpDown DUD_Cost;
        private System.Windows.Forms.Label LB_Odometer;
        private System.Windows.Forms.TextBox TB_ServiceProvider;
        private System.Windows.Forms.Label LB_ServiceDetails;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel PL_TotalCost;
        private System.Windows.Forms.Label LB_TotalCost;
        private System.Windows.Forms.Panel PL_VehiclesServiced;
        private System.Windows.Forms.Label LB_VehiclesServiced;
        private System.Windows.Forms.Panel PL_ServiceRecords;
        private System.Windows.Forms.Label LB_ServiceRecords;
    }
}
