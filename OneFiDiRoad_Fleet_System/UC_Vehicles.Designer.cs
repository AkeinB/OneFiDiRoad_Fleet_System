namespace OneFiDiRoad_Fleet_System
{
    partial class UC_Vehicles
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
            this.panel3 = new System.Windows.Forms.Panel();
            this.LB_VehicleCount = new System.Windows.Forms.Label();
            this.BTN_Refresh = new System.Windows.Forms.Button();
            this.TB_Search = new System.Windows.Forms.TextBox();
            this.DGV_Vehicles = new System.Windows.Forms.DataGridView();
            this.PL_VehicleDetails = new System.Windows.Forms.Panel();
            this.LB_VehicleDetails = new System.Windows.Forms.Label();
            this.CB_VehicleCategory = new System.Windows.Forms.ComboBox();
            this.DTP_InsuranceExpiryDate = new System.Windows.Forms.DateTimePicker();
            this.BTN_ReactivateVehicle = new System.Windows.Forms.Button();
            this.TB_Model = new System.Windows.Forms.TextBox();
            this.BTN_RetireVehicle = new System.Windows.Forms.Button();
            this.BTN_Clear = new System.Windows.Forms.Button();
            this.BTN_UpdateVehicle = new System.Windows.Forms.Button();
            this.BTN_AddVehicle = new System.Windows.Forms.Button();
            this.CB_Status = new System.Windows.Forms.ComboBox();
            this.NUD_OpeningOdometerKm = new System.Windows.Forms.NumericUpDown();
            this.CB_FuelType = new System.Windows.Forms.ComboBox();
            this.NUD_Year = new System.Windows.Forms.NumericUpDown();
            this.TB_InsurancePolicyNumber = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.LB_InsurancePolicyNumber = new System.Windows.Forms.Label();
            this.TB_InsuranceExpiryDate = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TB_Make = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TB_RegistrationNumber = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TB_VINNumber = new System.Windows.Forms.TextBox();
            this.PL_VehicleHead = new System.Windows.Forms.Panel();
            this.label_VehicleManagement = new System.Windows.Forms.Label();
            this.PL_UserBar.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Vehicles)).BeginInit();
            this.PL_VehicleDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_OpeningOdometerKm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Year)).BeginInit();
            this.PL_VehicleHead.SuspendLayout();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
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
            // panel3
            // 
            this.panel3.Controls.Add(this.LB_VehicleCount);
            this.panel3.Controls.Add(this.BTN_Refresh);
            this.panel3.Controls.Add(this.TB_Search);
            this.panel3.Controls.Add(this.DGV_Vehicles);
            this.panel3.Location = new System.Drawing.Point(31, 837);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(940, 389);
            this.panel3.TabIndex = 11;
            // 
            // LB_VehicleCount
            // 
            this.LB_VehicleCount.AutoSize = true;
            this.LB_VehicleCount.Location = new System.Drawing.Point(26, 12);
            this.LB_VehicleCount.Name = "LB_VehicleCount";
            this.LB_VehicleCount.Size = new System.Drawing.Size(73, 13);
            this.LB_VehicleCount.TabIndex = 3;
            this.LB_VehicleCount.Text = "Vehicle Count";
            // 
            // BTN_Refresh
            // 
            this.BTN_Refresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BTN_Refresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Refresh.FlatAppearance.BorderSize = 0;
            this.BTN_Refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Refresh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Refresh.ForeColor = System.Drawing.Color.White;
            this.BTN_Refresh.Location = new System.Drawing.Point(835, 28);
            this.BTN_Refresh.Name = "BTN_Refresh";
            this.BTN_Refresh.Size = new System.Drawing.Size(75, 23);
            this.BTN_Refresh.TabIndex = 2;
            this.BTN_Refresh.Text = "Refresh";
            this.BTN_Refresh.UseVisualStyleBackColor = false;
            this.BTN_Refresh.Click += new System.EventHandler(this.BTN_Refresh_Click);
            // 
            // TB_Search
            // 
            this.TB_Search.Location = new System.Drawing.Point(23, 28);
            this.TB_Search.Name = "TB_Search";
            this.TB_Search.ShortcutsEnabled = false;
            this.TB_Search.Size = new System.Drawing.Size(753, 20);
            this.TB_Search.TabIndex = 1;
            this.TB_Search.TextChanged += new System.EventHandler(this.TB_Search_TextChanged);
            // 
            // DGV_Vehicles
            // 
            this.DGV_Vehicles.AllowUserToAddRows = false;
            this.DGV_Vehicles.AllowUserToDeleteRows = false;
            this.DGV_Vehicles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_Vehicles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Vehicles.Location = new System.Drawing.Point(23, 67);
            this.DGV_Vehicles.MultiSelect = false;
            this.DGV_Vehicles.Name = "DGV_Vehicles";
            this.DGV_Vehicles.ReadOnly = true;
            this.DGV_Vehicles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Vehicles.Size = new System.Drawing.Size(887, 284);
            this.DGV_Vehicles.TabIndex = 0;
            this.DGV_Vehicles.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Vehicles_CellClick);
            // 
            // PL_VehicleDetails
            // 
            this.PL_VehicleDetails.Controls.Add(this.LB_VehicleDetails);
            this.PL_VehicleDetails.Controls.Add(this.CB_VehicleCategory);
            this.PL_VehicleDetails.Controls.Add(this.DTP_InsuranceExpiryDate);
            this.PL_VehicleDetails.Controls.Add(this.BTN_ReactivateVehicle);
            this.PL_VehicleDetails.Controls.Add(this.TB_Model);
            this.PL_VehicleDetails.Controls.Add(this.BTN_RetireVehicle);
            this.PL_VehicleDetails.Controls.Add(this.BTN_Clear);
            this.PL_VehicleDetails.Controls.Add(this.BTN_UpdateVehicle);
            this.PL_VehicleDetails.Controls.Add(this.BTN_AddVehicle);
            this.PL_VehicleDetails.Controls.Add(this.CB_Status);
            this.PL_VehicleDetails.Controls.Add(this.NUD_OpeningOdometerKm);
            this.PL_VehicleDetails.Controls.Add(this.CB_FuelType);
            this.PL_VehicleDetails.Controls.Add(this.NUD_Year);
            this.PL_VehicleDetails.Controls.Add(this.TB_InsurancePolicyNumber);
            this.PL_VehicleDetails.Controls.Add(this.label15);
            this.PL_VehicleDetails.Controls.Add(this.LB_InsurancePolicyNumber);
            this.PL_VehicleDetails.Controls.Add(this.TB_InsuranceExpiryDate);
            this.PL_VehicleDetails.Controls.Add(this.label12);
            this.PL_VehicleDetails.Controls.Add(this.label7);
            this.PL_VehicleDetails.Controls.Add(this.label6);
            this.PL_VehicleDetails.Controls.Add(this.label5);
            this.PL_VehicleDetails.Controls.Add(this.label4);
            this.PL_VehicleDetails.Controls.Add(this.TB_Make);
            this.PL_VehicleDetails.Controls.Add(this.label3);
            this.PL_VehicleDetails.Controls.Add(this.TB_RegistrationNumber);
            this.PL_VehicleDetails.Controls.Add(this.label2);
            this.PL_VehicleDetails.Controls.Add(this.label1);
            this.PL_VehicleDetails.Controls.Add(this.TB_VINNumber);
            this.PL_VehicleDetails.Location = new System.Drawing.Point(31, 216);
            this.PL_VehicleDetails.Name = "PL_VehicleDetails";
            this.PL_VehicleDetails.Size = new System.Drawing.Size(940, 587);
            this.PL_VehicleDetails.TabIndex = 10;
            // 
            // LB_VehicleDetails
            // 
            this.LB_VehicleDetails.AutoSize = true;
            this.LB_VehicleDetails.Location = new System.Drawing.Point(27, 10);
            this.LB_VehicleDetails.Name = "LB_VehicleDetails";
            this.LB_VehicleDetails.Size = new System.Drawing.Size(77, 13);
            this.LB_VehicleDetails.TabIndex = 44;
            this.LB_VehicleDetails.Text = "Vehicle Details";
            // 
            // CB_VehicleCategory
            // 
            this.CB_VehicleCategory.FormattingEnabled = true;
            this.CB_VehicleCategory.Location = new System.Drawing.Point(531, 284);
            this.CB_VehicleCategory.Name = "CB_VehicleCategory";
            this.CB_VehicleCategory.Size = new System.Drawing.Size(340, 21);
            this.CB_VehicleCategory.TabIndex = 43;
            // 
            // DTP_InsuranceExpiryDate
            // 
            this.DTP_InsuranceExpiryDate.CalendarMonthBackground = System.Drawing.SystemColors.Control;
            this.DTP_InsuranceExpiryDate.Location = new System.Drawing.Point(531, 221);
            this.DTP_InsuranceExpiryDate.Name = "DTP_InsuranceExpiryDate";
            this.DTP_InsuranceExpiryDate.ShowCheckBox = true;
            this.DTP_InsuranceExpiryDate.Size = new System.Drawing.Size(340, 20);
            this.DTP_InsuranceExpiryDate.TabIndex = 42;
            // 
            // BTN_ReactivateVehicle
            // 
            this.BTN_ReactivateVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.BTN_ReactivateVehicle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_ReactivateVehicle.Enabled = false;
            this.BTN_ReactivateVehicle.FlatAppearance.BorderSize = 0;
            this.BTN_ReactivateVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ReactivateVehicle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ReactivateVehicle.ForeColor = System.Drawing.Color.White;
            this.BTN_ReactivateVehicle.Location = new System.Drawing.Point(531, 437);
            this.BTN_ReactivateVehicle.Name = "BTN_ReactivateVehicle";
            this.BTN_ReactivateVehicle.Size = new System.Drawing.Size(273, 38);
            this.BTN_ReactivateVehicle.TabIndex = 41;
            this.BTN_ReactivateVehicle.Text = "Reactivate Vehicle";
            this.BTN_ReactivateVehicle.UseVisualStyleBackColor = false;
            this.BTN_ReactivateVehicle.Click += new System.EventHandler(this.BTN_ReactivateVehicle_Click);
            // 
            // TB_Model
            // 
            this.TB_Model.Location = new System.Drawing.Point(531, 105);
            this.TB_Model.MaxLength = 50;
            this.TB_Model.Name = "TB_Model";
            this.TB_Model.Size = new System.Drawing.Size(340, 20);
            this.TB_Model.TabIndex = 39;
            // 
            // BTN_RetireVehicle
            // 
            this.BTN_RetireVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.BTN_RetireVehicle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_RetireVehicle.FlatAppearance.BorderSize = 0;
            this.BTN_RetireVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_RetireVehicle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_RetireVehicle.ForeColor = System.Drawing.Color.White;
            this.BTN_RetireVehicle.Location = new System.Drawing.Point(1056, 411);
            this.BTN_RetireVehicle.Name = "BTN_RetireVehicle";
            this.BTN_RetireVehicle.Size = new System.Drawing.Size(173, 23);
            this.BTN_RetireVehicle.TabIndex = 38;
            this.BTN_RetireVehicle.Text = "Retire";
            this.BTN_RetireVehicle.UseVisualStyleBackColor = false;
            this.BTN_RetireVehicle.Click += new System.EventHandler(this.BTN_RetireVehicle_Click);
            // 
            // BTN_Clear
            // 
            this.BTN_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BTN_Clear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Clear.FlatAppearance.BorderSize = 0;
            this.BTN_Clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Clear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Clear.ForeColor = System.Drawing.Color.White;
            this.BTN_Clear.Location = new System.Drawing.Point(531, 505);
            this.BTN_Clear.Name = "BTN_Clear";
            this.BTN_Clear.Size = new System.Drawing.Size(273, 38);
            this.BTN_Clear.TabIndex = 37;
            this.BTN_Clear.Text = "Clear";
            this.BTN_Clear.UseVisualStyleBackColor = false;
            this.BTN_Clear.Click += new System.EventHandler(this.BTN_Clear_Click);
            // 
            // BTN_UpdateVehicle
            // 
            this.BTN_UpdateVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BTN_UpdateVehicle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_UpdateVehicle.FlatAppearance.BorderSize = 0;
            this.BTN_UpdateVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_UpdateVehicle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_UpdateVehicle.ForeColor = System.Drawing.Color.White;
            this.BTN_UpdateVehicle.Location = new System.Drawing.Point(169, 505);
            this.BTN_UpdateVehicle.Name = "BTN_UpdateVehicle";
            this.BTN_UpdateVehicle.Size = new System.Drawing.Size(273, 38);
            this.BTN_UpdateVehicle.TabIndex = 36;
            this.BTN_UpdateVehicle.Text = "Update";
            this.BTN_UpdateVehicle.UseVisualStyleBackColor = false;
            this.BTN_UpdateVehicle.Click += new System.EventHandler(this.BTN_UpdateVehicle_Click);
            // 
            // BTN_AddVehicle
            // 
            this.BTN_AddVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.BTN_AddVehicle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_AddVehicle.FlatAppearance.BorderSize = 0;
            this.BTN_AddVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AddVehicle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_AddVehicle.ForeColor = System.Drawing.Color.White;
            this.BTN_AddVehicle.Location = new System.Drawing.Point(169, 437);
            this.BTN_AddVehicle.Name = "BTN_AddVehicle";
            this.BTN_AddVehicle.Size = new System.Drawing.Size(273, 38);
            this.BTN_AddVehicle.TabIndex = 35;
            this.BTN_AddVehicle.Text = "Add";
            this.BTN_AddVehicle.UseVisualStyleBackColor = false;
            this.BTN_AddVehicle.Click += new System.EventHandler(this.BTN_AddVehicle_Click);
            // 
            // CB_Status
            // 
            this.CB_Status.BackColor = System.Drawing.SystemColors.Control;
            this.CB_Status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Status.FormattingEnabled = true;
            this.CB_Status.Location = new System.Drawing.Point(76, 351);
            this.CB_Status.Name = "CB_Status";
            this.CB_Status.Size = new System.Drawing.Size(340, 21);
            this.CB_Status.TabIndex = 34;
            // 
            // NUD_OpeningOdometerKm
            // 
            this.NUD_OpeningOdometerKm.BackColor = System.Drawing.SystemColors.Control;
            this.NUD_OpeningOdometerKm.DecimalPlaces = 2;
            this.NUD_OpeningOdometerKm.Location = new System.Drawing.Point(76, 284);
            this.NUD_OpeningOdometerKm.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            131072});
            this.NUD_OpeningOdometerKm.Name = "NUD_OpeningOdometerKm";
            this.NUD_OpeningOdometerKm.Size = new System.Drawing.Size(340, 20);
            this.NUD_OpeningOdometerKm.TabIndex = 32;
            // 
            // CB_FuelType
            // 
            this.CB_FuelType.BackColor = System.Drawing.SystemColors.Control;
            this.CB_FuelType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_FuelType.FormattingEnabled = true;
            this.CB_FuelType.Location = new System.Drawing.Point(531, 161);
            this.CB_FuelType.Name = "CB_FuelType";
            this.CB_FuelType.Size = new System.Drawing.Size(340, 21);
            this.CB_FuelType.TabIndex = 31;
            // 
            // NUD_Year
            // 
            this.NUD_Year.BackColor = System.Drawing.SystemColors.Control;
            this.NUD_Year.Location = new System.Drawing.Point(74, 162);
            this.NUD_Year.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.NUD_Year.Minimum = new decimal(new int[] {
            1886,
            0,
            0,
            0});
            this.NUD_Year.Name = "NUD_Year";
            this.NUD_Year.Size = new System.Drawing.Size(340, 20);
            this.NUD_Year.TabIndex = 30;
            this.NUD_Year.Value = new decimal(new int[] {
            1886,
            0,
            0,
            0});
            // 
            // TB_InsurancePolicyNumber
            // 
            this.TB_InsurancePolicyNumber.Location = new System.Drawing.Point(76, 225);
            this.TB_InsurancePolicyNumber.MaxLength = 50;
            this.TB_InsurancePolicyNumber.Name = "TB_InsurancePolicyNumber";
            this.TB_InsurancePolicyNumber.Size = new System.Drawing.Size(340, 20);
            this.TB_InsurancePolicyNumber.TabIndex = 27;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(528, 145);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(54, 13);
            this.label15.TabIndex = 18;
            this.label15.Text = "Fuel Type";
            // 
            // LB_InsurancePolicyNumber
            // 
            this.LB_InsurancePolicyNumber.AutoSize = true;
            this.LB_InsurancePolicyNumber.Location = new System.Drawing.Point(73, 205);
            this.LB_InsurancePolicyNumber.Name = "LB_InsurancePolicyNumber";
            this.LB_InsurancePolicyNumber.Size = new System.Drawing.Size(125, 13);
            this.LB_InsurancePolicyNumber.TabIndex = 17;
            this.LB_InsurancePolicyNumber.Text = "Insurance Policy Number";
            // 
            // TB_InsuranceExpiryDate
            // 
            this.TB_InsuranceExpiryDate.AutoSize = true;
            this.TB_InsuranceExpiryDate.Location = new System.Drawing.Point(528, 205);
            this.TB_InsuranceExpiryDate.Name = "TB_InsuranceExpiryDate";
            this.TB_InsuranceExpiryDate.Size = new System.Drawing.Size(111, 13);
            this.TB_InsuranceExpiryDate.TabIndex = 16;
            this.TB_InsuranceExpiryDate.Text = "Insurance Expiry Date";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(71, 89);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(34, 13);
            this.label12.TabIndex = 15;
            this.label12.Text = "Make";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(73, 334);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Status";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(528, 266);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = " Vehicle Category";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(73, 268);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Opening Odometer";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(71, 145);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Year";
            // 
            // TB_Make
            // 
            this.TB_Make.Location = new System.Drawing.Point(74, 105);
            this.TB_Make.MaxLength = 50;
            this.TB_Make.Name = "TB_Make";
            this.TB_Make.Size = new System.Drawing.Size(340, 20);
            this.TB_Make.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(528, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Model";
            // 
            // TB_RegistrationNumber
            // 
            this.TB_RegistrationNumber.Location = new System.Drawing.Point(531, 46);
            this.TB_RegistrationNumber.MaxLength = 20;
            this.TB_RegistrationNumber.Name = "TB_RegistrationNumber";
            this.TB_RegistrationNumber.Size = new System.Drawing.Size(340, 20);
            this.TB_RegistrationNumber.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(528, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Regristration Number";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(71, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "VIN Number";
            // 
            // TB_VINNumber
            // 
            this.TB_VINNumber.Location = new System.Drawing.Point(74, 46);
            this.TB_VINNumber.MaxLength = 50;
            this.TB_VINNumber.Name = "TB_VINNumber";
            this.TB_VINNumber.Size = new System.Drawing.Size(340, 20);
            this.TB_VINNumber.TabIndex = 1;
            // 
            // PL_VehicleHead
            // 
            this.PL_VehicleHead.Controls.Add(this.label_VehicleManagement);
            this.PL_VehicleHead.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PL_VehicleHead.Location = new System.Drawing.Point(31, 124);
            this.PL_VehicleHead.Name = "PL_VehicleHead";
            this.PL_VehicleHead.Size = new System.Drawing.Size(940, 70);
            this.PL_VehicleHead.TabIndex = 9;
            // 
            // label_VehicleManagement
            // 
            this.label_VehicleManagement.AutoEllipsis = true;
            this.label_VehicleManagement.AutoSize = true;
            this.label_VehicleManagement.Location = new System.Drawing.Point(27, 10);
            this.label_VehicleManagement.Name = "label_VehicleManagement";
            this.label_VehicleManagement.Size = new System.Drawing.Size(137, 17);
            this.label_VehicleManagement.TabIndex = 0;
            this.label_VehicleManagement.Text = "Vehicle Management";
            // 
            // UC_Vehicles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.PL_VehicleDetails);
            this.Controls.Add(this.PL_VehicleHead);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_Vehicles";
            this.Size = new System.Drawing.Size(1025, 1250);
            this.Load += new System.EventHandler(this.UC_Vehicles_Load);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Vehicles)).EndInit();
            this.PL_VehicleDetails.ResumeLayout(false);
            this.PL_VehicleDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_OpeningOdometerKm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Year)).EndInit();
            this.PL_VehicleHead.ResumeLayout(false);
            this.PL_VehicleHead.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label LB_VehicleCount;
        private System.Windows.Forms.Button BTN_Refresh;
        private System.Windows.Forms.TextBox TB_Search;
        private System.Windows.Forms.DataGridView DGV_Vehicles;
        private System.Windows.Forms.Panel PL_VehicleDetails;
        private System.Windows.Forms.Button BTN_ReactivateVehicle;
        private System.Windows.Forms.TextBox TB_Model;
        private System.Windows.Forms.Button BTN_RetireVehicle;
        private System.Windows.Forms.Button BTN_Clear;
        private System.Windows.Forms.Button BTN_UpdateVehicle;
        private System.Windows.Forms.Button BTN_AddVehicle;
        private System.Windows.Forms.ComboBox CB_Status;
        private System.Windows.Forms.NumericUpDown NUD_OpeningOdometerKm;
        private System.Windows.Forms.ComboBox CB_FuelType;
        private System.Windows.Forms.NumericUpDown NUD_Year;
        private System.Windows.Forms.TextBox TB_InsurancePolicyNumber;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label LB_InsurancePolicyNumber;
        private System.Windows.Forms.Label TB_InsuranceExpiryDate;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TB_Make;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TB_RegistrationNumber;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TB_VINNumber;
        private System.Windows.Forms.Panel PL_VehicleHead;
        private System.Windows.Forms.Label label_VehicleManagement;
        private System.Windows.Forms.ComboBox CB_VehicleCategory;
        private System.Windows.Forms.DateTimePicker DTP_InsuranceExpiryDate;
        private System.Windows.Forms.Label LB_VehicleDetails;
    }
}
