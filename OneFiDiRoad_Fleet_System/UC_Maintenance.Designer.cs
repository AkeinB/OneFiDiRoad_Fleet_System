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
            this.PL_MaintenanceInfo = new System.Windows.Forms.Panel();
            this.CB_ServiceType = new System.Windows.Forms.ComboBox();
            this.TB_RegistrationNumber = new System.Windows.Forms.TextBox();
            this.TB_Description = new System.Windows.Forms.TextBox();
            this.LB_Description = new System.Windows.Forms.Label();
            this.NUD_Cost = new System.Windows.Forms.NumericUpDown();
            this.NUD_Odometer = new System.Windows.Forms.NumericUpDown();
            this.TB_ServiceProvider = new System.Windows.Forms.TextBox();
            this.LB_Cost = new System.Windows.Forms.Label();
            this.LB_ServiceProvider = new System.Windows.Forms.Label();
            this.LB_Odometer = new System.Windows.Forms.Label();
            this.LB_ServiceType = new System.Windows.Forms.Label();
            this.LB_Vehicle = new System.Windows.Forms.Label();
            this.LB_ServiceDate = new System.Windows.Forms.Label();
            this.DTP_ServiceDate = new System.Windows.Forms.DateTimePicker();
            this.LB_MaintenanceInformation = new System.Windows.Forms.Label();
            this.PL_ServiceDetails = new System.Windows.Forms.Panel();
            this.DGV_Maintenance = new System.Windows.Forms.DataGridView();
            this.LB_ServiceDetails = new System.Windows.Forms.Label();
            this.BTN_AddMaintenance = new System.Windows.Forms.Button();
            this.BTN_UpdateRecord = new System.Windows.Forms.Button();
            this.BTN_ClearRecord = new System.Windows.Forms.Button();
            this.BTN_RefreshMaintenance = new System.Windows.Forms.Button();
            this.LB_MaintenanceManagement = new System.Windows.Forms.Label();
            this.LB_Track = new System.Windows.Forms.Label();
            this.PL_TotalCost = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.LB_TotalCostAmount = new System.Windows.Forms.Label();
            this.LB_TotalCost = new System.Windows.Forms.Label();
            this.PL_VehiclesServiced = new System.Windows.Forms.Panel();
            this.LB_ServicedAmount = new System.Windows.Forms.Label();
            this.LB_VehiclesServiced = new System.Windows.Forms.Label();
            this.PL_ServiceRecords = new System.Windows.Forms.Panel();
            this.LB_ServiceRecordsAmount = new System.Windows.Forms.Label();
            this.LB_ServiceRecords = new System.Windows.Forms.Label();
            this.PL_MaintenanceHead = new System.Windows.Forms.Panel();
            this.CB_SelectVehicle = new System.Windows.Forms.ComboBox();
            this.PL_UserBar.SuspendLayout();
            this.PL_MaintenanceInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Cost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Odometer)).BeginInit();
            this.PL_ServiceDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Maintenance)).BeginInit();
            this.PL_TotalCost.SuspendLayout();
            this.PL_VehiclesServiced.SuspendLayout();
            this.PL_ServiceRecords.SuspendLayout();
            this.PL_MaintenanceHead.SuspendLayout();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
            this.PL_UserBar.Controls.Add(this.TB_RegistrationNumber);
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
            // PL_MaintenanceInfo
            // 
            this.PL_MaintenanceInfo.Controls.Add(this.CB_SelectVehicle);
            this.PL_MaintenanceInfo.Controls.Add(this.CB_ServiceType);
            this.PL_MaintenanceInfo.Controls.Add(this.TB_Description);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_Description);
            this.PL_MaintenanceInfo.Controls.Add(this.NUD_Cost);
            this.PL_MaintenanceInfo.Controls.Add(this.NUD_Odometer);
            this.PL_MaintenanceInfo.Controls.Add(this.TB_ServiceProvider);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_Cost);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceProvider);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_Odometer);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceType);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_Vehicle);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_ServiceDate);
            this.PL_MaintenanceInfo.Controls.Add(this.DTP_ServiceDate);
            this.PL_MaintenanceInfo.Controls.Add(this.LB_MaintenanceInformation);
            this.PL_MaintenanceInfo.Location = new System.Drawing.Point(34, 337);
            this.PL_MaintenanceInfo.Name = "PL_MaintenanceInfo";
            this.PL_MaintenanceInfo.Size = new System.Drawing.Size(940, 280);
            this.PL_MaintenanceInfo.TabIndex = 10;
            // 
            // CB_ServiceType
            // 
            this.CB_ServiceType.FormattingEnabled = true;
            this.CB_ServiceType.Location = new System.Drawing.Point(71, 113);
            this.CB_ServiceType.Name = "CB_ServiceType";
            this.CB_ServiceType.Size = new System.Drawing.Size(340, 21);
            this.CB_ServiceType.TabIndex = 2;
            // 
            // TB_RegistrationNumber
            // 
            this.TB_RegistrationNumber.Location = new System.Drawing.Point(132, 34);
            this.TB_RegistrationNumber.Name = "TB_RegistrationNumber";
            this.TB_RegistrationNumber.Size = new System.Drawing.Size(340, 20);
            this.TB_RegistrationNumber.TabIndex = 27;
            // 
            // TB_Description
            // 
            this.TB_Description.Location = new System.Drawing.Point(71, 225);
            this.TB_Description.Name = "TB_Description";
            this.TB_Description.Size = new System.Drawing.Size(340, 20);
            this.TB_Description.TabIndex = 7;
            // 
            // LB_Description
            // 
            this.LB_Description.AutoSize = true;
            this.LB_Description.Location = new System.Drawing.Point(68, 208);
            this.LB_Description.Name = "LB_Description";
            this.LB_Description.Size = new System.Drawing.Size(60, 13);
            this.LB_Description.TabIndex = 25;
            this.LB_Description.Text = "Description";
            // 
            // NUD_Cost
            // 
            this.NUD_Cost.DecimalPlaces = 2;
            this.NUD_Cost.Location = new System.Drawing.Point(555, 167);
            this.NUD_Cost.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            131072});
            this.NUD_Cost.Name = "NUD_Cost";
            this.NUD_Cost.Size = new System.Drawing.Size(340, 20);
            this.NUD_Cost.TabIndex = 6;
            // 
            // NUD_Odometer
            // 
            this.NUD_Odometer.DecimalPlaces = 2;
            this.NUD_Odometer.Location = new System.Drawing.Point(72, 167);
            this.NUD_Odometer.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            131072});
            this.NUD_Odometer.Name = "NUD_Odometer";
            this.NUD_Odometer.Size = new System.Drawing.Size(340, 20);
            this.NUD_Odometer.TabIndex = 5;
            // 
            // TB_ServiceProvider
            // 
            this.TB_ServiceProvider.Location = new System.Drawing.Point(556, 113);
            this.TB_ServiceProvider.Name = "TB_ServiceProvider";
            this.TB_ServiceProvider.Size = new System.Drawing.Size(340, 20);
            this.TB_ServiceProvider.TabIndex = 4;
            // 
            // LB_Cost
            // 
            this.LB_Cost.AutoSize = true;
            this.LB_Cost.Location = new System.Drawing.Point(553, 151);
            this.LB_Cost.Name = "LB_Cost";
            this.LB_Cost.Size = new System.Drawing.Size(59, 13);
            this.LB_Cost.TabIndex = 11;
            this.LB_Cost.Text = "Cost (JMD)";
            // 
            // LB_ServiceProvider
            // 
            this.LB_ServiceProvider.AutoSize = true;
            this.LB_ServiceProvider.Location = new System.Drawing.Point(553, 97);
            this.LB_ServiceProvider.Name = "LB_ServiceProvider";
            this.LB_ServiceProvider.Size = new System.Drawing.Size(85, 13);
            this.LB_ServiceProvider.TabIndex = 10;
            this.LB_ServiceProvider.Text = "Service Provider";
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
            // LB_ServiceType
            // 
            this.LB_ServiceType.AutoSize = true;
            this.LB_ServiceType.Location = new System.Drawing.Point(69, 97);
            this.LB_ServiceType.Name = "LB_ServiceType";
            this.LB_ServiceType.Size = new System.Drawing.Size(70, 13);
            this.LB_ServiceType.TabIndex = 6;
            this.LB_ServiceType.Text = "Service Type";
            // 
            // LB_Vehicle
            // 
            this.LB_Vehicle.AutoSize = true;
            this.LB_Vehicle.Location = new System.Drawing.Point(69, 43);
            this.LB_Vehicle.Name = "LB_Vehicle";
            this.LB_Vehicle.Size = new System.Drawing.Size(42, 13);
            this.LB_Vehicle.TabIndex = 4;
            this.LB_Vehicle.Text = "Vehicle";
            // 
            // LB_ServiceDate
            // 
            this.LB_ServiceDate.AutoSize = true;
            this.LB_ServiceDate.Location = new System.Drawing.Point(553, 43);
            this.LB_ServiceDate.Name = "LB_ServiceDate";
            this.LB_ServiceDate.Size = new System.Drawing.Size(69, 13);
            this.LB_ServiceDate.TabIndex = 2;
            this.LB_ServiceDate.Text = "Service Date";
            // 
            // DTP_ServiceDate
            // 
            this.DTP_ServiceDate.Location = new System.Drawing.Point(555, 63);
            this.DTP_ServiceDate.Name = "DTP_ServiceDate";
            this.DTP_ServiceDate.Size = new System.Drawing.Size(340, 20);
            this.DTP_ServiceDate.TabIndex = 3;
            // 
            // LB_MaintenanceInformation
            // 
            this.LB_MaintenanceInformation.AutoSize = true;
            this.LB_MaintenanceInformation.Location = new System.Drawing.Point(27, 10);
            this.LB_MaintenanceInformation.Name = "LB_MaintenanceInformation";
            this.LB_MaintenanceInformation.Size = new System.Drawing.Size(124, 13);
            this.LB_MaintenanceInformation.TabIndex = 0;
            this.LB_MaintenanceInformation.Text = "Maintenance Information";
            // 
            // PL_ServiceDetails
            // 
            this.PL_ServiceDetails.Controls.Add(this.DGV_Maintenance);
            this.PL_ServiceDetails.Controls.Add(this.LB_ServiceDetails);
            this.PL_ServiceDetails.Location = new System.Drawing.Point(34, 787);
            this.PL_ServiceDetails.Name = "PL_ServiceDetails";
            this.PL_ServiceDetails.Size = new System.Drawing.Size(940, 386);
            this.PL_ServiceDetails.TabIndex = 15;
            // 
            // DGV_Maintenance
            // 
            this.DGV_Maintenance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Maintenance.Location = new System.Drawing.Point(34, 54);
            this.DGV_Maintenance.Name = "DGV_Maintenance";
            this.DGV_Maintenance.Size = new System.Drawing.Size(883, 284);
            this.DGV_Maintenance.TabIndex = 8;
            this.DGV_Maintenance.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Maintenance_CellClick);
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
            // BTN_AddMaintenance
            // 
            this.BTN_AddMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AddMaintenance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_AddMaintenance.Location = new System.Drawing.Point(173, 662);
            this.BTN_AddMaintenance.Name = "BTN_AddMaintenance";
            this.BTN_AddMaintenance.Size = new System.Drawing.Size(273, 38);
            this.BTN_AddMaintenance.TabIndex = 8;
            this.BTN_AddMaintenance.Text = "+ Add Maintenance";
            this.BTN_AddMaintenance.UseVisualStyleBackColor = true;
            this.BTN_AddMaintenance.Click += new System.EventHandler(this.BTN_AddMaintenance_Click);
            // 
            // BTN_UpdateRecord
            // 
            this.BTN_UpdateRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_UpdateRecord.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_UpdateRecord.Location = new System.Drawing.Point(590, 662);
            this.BTN_UpdateRecord.Name = "BTN_UpdateRecord";
            this.BTN_UpdateRecord.Size = new System.Drawing.Size(273, 38);
            this.BTN_UpdateRecord.TabIndex = 9;
            this.BTN_UpdateRecord.Text = "Update Record";
            this.BTN_UpdateRecord.UseVisualStyleBackColor = true;
            this.BTN_UpdateRecord.Click += new System.EventHandler(this.BTN_UpdateRecord_Click);
            // 
            // BTN_ClearRecord
            // 
            this.BTN_ClearRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ClearRecord.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ClearRecord.Location = new System.Drawing.Point(173, 727);
            this.BTN_ClearRecord.Name = "BTN_ClearRecord";
            this.BTN_ClearRecord.Size = new System.Drawing.Size(273, 34);
            this.BTN_ClearRecord.TabIndex = 10;
            this.BTN_ClearRecord.Text = "Clear";
            this.BTN_ClearRecord.UseVisualStyleBackColor = true;
            this.BTN_ClearRecord.Click += new System.EventHandler(this.BTN_ClearRecord_Click);
            // 
            // BTN_RefreshMaintenance
            // 
            this.BTN_RefreshMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_RefreshMaintenance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_RefreshMaintenance.Location = new System.Drawing.Point(590, 727);
            this.BTN_RefreshMaintenance.Name = "BTN_RefreshMaintenance";
            this.BTN_RefreshMaintenance.Size = new System.Drawing.Size(273, 34);
            this.BTN_RefreshMaintenance.TabIndex = 11;
            this.BTN_RefreshMaintenance.Text = "Refresh";
            this.BTN_RefreshMaintenance.UseVisualStyleBackColor = true;
            this.BTN_RefreshMaintenance.Click += new System.EventHandler(this.BTN_RefreshMaintenance_Click);
            // 
            // LB_MaintenanceManagement
            // 
            this.LB_MaintenanceManagement.AutoSize = true;
            this.LB_MaintenanceManagement.Location = new System.Drawing.Point(27, 10);
            this.LB_MaintenanceManagement.Name = "LB_MaintenanceManagement";
            this.LB_MaintenanceManagement.Size = new System.Drawing.Size(176, 17);
            this.LB_MaintenanceManagement.TabIndex = 16;
            this.LB_MaintenanceManagement.Text = "Maintenance Management ";
            // 
            // LB_Track
            // 
            this.LB_Track.AutoSize = true;
            this.LB_Track.Location = new System.Drawing.Point(55, 40);
            this.LB_Track.Name = "LB_Track";
            this.LB_Track.Size = new System.Drawing.Size(346, 17);
            this.LB_Track.TabIndex = 17;
            this.LB_Track.Text = "Track vehicle repairs, servicing and maintenance costs.";
            // 
            // PL_TotalCost
            // 
            this.PL_TotalCost.Controls.Add(this.label1);
            this.PL_TotalCost.Controls.Add(this.LB_TotalCostAmount);
            this.PL_TotalCost.Controls.Add(this.LB_TotalCost);
            this.PL_TotalCost.Location = new System.Drawing.Point(669, 248);
            this.PL_TotalCost.Name = "PL_TotalCost";
            this.PL_TotalCost.Size = new System.Drawing.Size(305, 66);
            this.PL_TotalCost.TabIndex = 21;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "$JMD:";
            // 
            // LB_TotalCostAmount
            // 
            this.LB_TotalCostAmount.AutoSize = true;
            this.LB_TotalCostAmount.Location = new System.Drawing.Point(55, 27);
            this.LB_TotalCostAmount.Name = "LB_TotalCostAmount";
            this.LB_TotalCostAmount.Size = new System.Drawing.Size(13, 13);
            this.LB_TotalCostAmount.TabIndex = 2;
            this.LB_TotalCostAmount.Text = "0";
            // 
            // LB_TotalCost
            // 
            this.LB_TotalCost.AutoSize = true;
            this.LB_TotalCost.Location = new System.Drawing.Point(0, 0);
            this.LB_TotalCost.Name = "LB_TotalCost";
            this.LB_TotalCost.Size = new System.Drawing.Size(55, 13);
            this.LB_TotalCost.TabIndex = 0;
            this.LB_TotalCost.Text = "Total Cost";
            // 
            // PL_VehiclesServiced
            // 
            this.PL_VehiclesServiced.Controls.Add(this.LB_ServicedAmount);
            this.PL_VehiclesServiced.Controls.Add(this.LB_VehiclesServiced);
            this.PL_VehiclesServiced.Location = new System.Drawing.Point(351, 248);
            this.PL_VehiclesServiced.Name = "PL_VehiclesServiced";
            this.PL_VehiclesServiced.Size = new System.Drawing.Size(305, 66);
            this.PL_VehiclesServiced.TabIndex = 22;
            // 
            // LB_ServicedAmount
            // 
            this.LB_ServicedAmount.AutoSize = true;
            this.LB_ServicedAmount.Location = new System.Drawing.Point(20, 27);
            this.LB_ServicedAmount.Name = "LB_ServicedAmount";
            this.LB_ServicedAmount.Size = new System.Drawing.Size(13, 13);
            this.LB_ServicedAmount.TabIndex = 19;
            this.LB_ServicedAmount.Text = "0";
            // 
            // LB_VehiclesServiced
            // 
            this.LB_VehiclesServiced.AutoSize = true;
            this.LB_VehiclesServiced.Location = new System.Drawing.Point(0, 0);
            this.LB_VehiclesServiced.Name = "LB_VehiclesServiced";
            this.LB_VehiclesServiced.Size = new System.Drawing.Size(92, 13);
            this.LB_VehiclesServiced.TabIndex = 18;
            this.LB_VehiclesServiced.Text = "Vehicles Serviced";
            // 
            // PL_ServiceRecords
            // 
            this.PL_ServiceRecords.Controls.Add(this.LB_ServiceRecordsAmount);
            this.PL_ServiceRecords.Controls.Add(this.LB_ServiceRecords);
            this.PL_ServiceRecords.Location = new System.Drawing.Point(34, 248);
            this.PL_ServiceRecords.Name = "PL_ServiceRecords";
            this.PL_ServiceRecords.Size = new System.Drawing.Size(305, 68);
            this.PL_ServiceRecords.TabIndex = 20;
            // 
            // LB_ServiceRecordsAmount
            // 
            this.LB_ServiceRecordsAmount.AutoSize = true;
            this.LB_ServiceRecordsAmount.Location = new System.Drawing.Point(20, 27);
            this.LB_ServiceRecordsAmount.Name = "LB_ServiceRecordsAmount";
            this.LB_ServiceRecordsAmount.Size = new System.Drawing.Size(13, 13);
            this.LB_ServiceRecordsAmount.TabIndex = 1;
            this.LB_ServiceRecordsAmount.Text = "0";
            // 
            // LB_ServiceRecords
            // 
            this.LB_ServiceRecords.AutoSize = true;
            this.LB_ServiceRecords.Location = new System.Drawing.Point(0, 0);
            this.LB_ServiceRecords.Name = "LB_ServiceRecords";
            this.LB_ServiceRecords.Size = new System.Drawing.Size(86, 13);
            this.LB_ServiceRecords.TabIndex = 0;
            this.LB_ServiceRecords.Text = "Service Records";
            // 
            // PL_MaintenanceHead
            // 
            this.PL_MaintenanceHead.Controls.Add(this.LB_MaintenanceManagement);
            this.PL_MaintenanceHead.Controls.Add(this.LB_Track);
            this.PL_MaintenanceHead.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PL_MaintenanceHead.Location = new System.Drawing.Point(34, 146);
            this.PL_MaintenanceHead.Name = "PL_MaintenanceHead";
            this.PL_MaintenanceHead.Size = new System.Drawing.Size(940, 70);
            this.PL_MaintenanceHead.TabIndex = 23;
            // 
            // CB_SelectVehicle
            // 
            this.CB_SelectVehicle.FormattingEnabled = true;
            this.CB_SelectVehicle.Location = new System.Drawing.Point(72, 63);
            this.CB_SelectVehicle.Name = "CB_SelectVehicle";
            this.CB_SelectVehicle.Size = new System.Drawing.Size(339, 21);
            this.CB_SelectVehicle.TabIndex = 1;
            // 
            // UC_Maintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PL_MaintenanceHead);
            this.Controls.Add(this.PL_TotalCost);
            this.Controls.Add(this.PL_VehiclesServiced);
            this.Controls.Add(this.PL_ServiceRecords);
            this.Controls.Add(this.BTN_RefreshMaintenance);
            this.Controls.Add(this.BTN_ClearRecord);
            this.Controls.Add(this.BTN_UpdateRecord);
            this.Controls.Add(this.BTN_AddMaintenance);
            this.Controls.Add(this.PL_ServiceDetails);
            this.Controls.Add(this.PL_MaintenanceInfo);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_Maintenance";
            this.Size = new System.Drawing.Size(1025, 1215);
            this.Load += new System.EventHandler(this.UC_Maintenance_Load);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.PL_MaintenanceInfo.ResumeLayout(false);
            this.PL_MaintenanceInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Cost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Odometer)).EndInit();
            this.PL_ServiceDetails.ResumeLayout(false);
            this.PL_ServiceDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Maintenance)).EndInit();
            this.PL_TotalCost.ResumeLayout(false);
            this.PL_TotalCost.PerformLayout();
            this.PL_VehiclesServiced.ResumeLayout(false);
            this.PL_VehiclesServiced.PerformLayout();
            this.PL_ServiceRecords.ResumeLayout(false);
            this.PL_ServiceRecords.PerformLayout();
            this.PL_MaintenanceHead.ResumeLayout(false);
            this.PL_MaintenanceHead.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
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
        private System.Windows.Forms.Label LB_ServiceType;
        private System.Windows.Forms.Label LB_Vehicle;
        private System.Windows.Forms.DateTimePicker DTP_ServiceDate;
        private System.Windows.Forms.Label LB_Cost;
        private System.Windows.Forms.Label LB_ServiceProvider;
        private System.Windows.Forms.Label LB_Odometer;
        private System.Windows.Forms.TextBox TB_ServiceProvider;
        private System.Windows.Forms.Label LB_ServiceDetails;
        private System.Windows.Forms.DataGridView DGV_Maintenance;
        private System.Windows.Forms.Panel PL_TotalCost;
        private System.Windows.Forms.Label LB_TotalCostAmount;
        private System.Windows.Forms.Label LB_TotalCost;
        private System.Windows.Forms.Panel PL_VehiclesServiced;
        private System.Windows.Forms.Label LB_ServicedAmount;
        private System.Windows.Forms.Label LB_VehiclesServiced;
        private System.Windows.Forms.Panel PL_ServiceRecords;
        private System.Windows.Forms.Label LB_ServiceRecordsAmount;
        private System.Windows.Forms.Label LB_ServiceRecords;
        private System.Windows.Forms.NumericUpDown NUD_Odometer;
        private System.Windows.Forms.NumericUpDown NUD_Cost;
        private System.Windows.Forms.TextBox TB_Description;
        private System.Windows.Forms.Label LB_Description;
        private System.Windows.Forms.TextBox TB_RegistrationNumber;
        private System.Windows.Forms.Panel PL_MaintenanceHead;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CB_ServiceType;
        private System.Windows.Forms.ComboBox CB_SelectVehicle;
    }
}
