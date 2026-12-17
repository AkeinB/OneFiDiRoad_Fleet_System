namespace OneFiDiRoad_Fleet_System
{
    partial class UC_Reports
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
            this.PL_DataGridViewer = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.LB_RecordsFoundAmount = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.DGV_Reports = new System.Windows.Forms.DataGridView();
            this.PL_ReportsHeader = new System.Windows.Forms.Panel();
            this.LB_Reports = new System.Windows.Forms.Label();
            this.LB_Track = new System.Windows.Forms.Label();
            this.PL_ReportDetails = new System.Windows.Forms.Panel();
            this.LB_ScheduleInformation = new System.Windows.Forms.Label();
            this.LB_Driver = new System.Windows.Forms.Label();
            this.LB_Vehicle = new System.Windows.Forms.Label();
            this.LB_DateTo = new System.Windows.Forms.Label();
            this.LB_DateFrom = new System.Windows.Forms.Label();
            this.LB_ReportType = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.CB_Driver = new System.Windows.Forms.ComboBox();
            this.CB_Vehicle = new System.Windows.Forms.ComboBox();
            this.DTP_DateTo = new System.Windows.Forms.DateTimePicker();
            this.DTP_DateFrom = new System.Windows.Forms.DateTimePicker();
            this.CB_ReportType = new System.Windows.Forms.ComboBox();
            this.BTN_ClearSchedule = new System.Windows.Forms.Button();
            this.BTN_Search = new System.Windows.Forms.Button();
            this.BTN_Export = new System.Windows.Forms.Button();
            this.PL_UserBar.SuspendLayout();
            this.PL_DataGridViewer.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Reports)).BeginInit();
            this.PL_ReportsHeader.SuspendLayout();
            this.PL_ReportDetails.SuspendLayout();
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
            // PL_DataGridViewer
            // 
            this.PL_DataGridViewer.Controls.Add(this.tableLayoutPanel1);
            this.PL_DataGridViewer.Controls.Add(this.button2);
            this.PL_DataGridViewer.Controls.Add(this.DGV_Reports);
            this.PL_DataGridViewer.Location = new System.Drawing.Point(36, 683);
            this.PL_DataGridViewer.Name = "PL_DataGridViewer";
            this.PL_DataGridViewer.Size = new System.Drawing.Size(956, 513);
            this.PL_DataGridViewer.TabIndex = 11;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.LB_RecordsFoundAmount, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(19, 31);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(200, 43);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Records Found";
            // 
            // LB_RecordsFoundAmount
            // 
            this.LB_RecordsFoundAmount.AutoSize = true;
            this.LB_RecordsFoundAmount.Location = new System.Drawing.Point(103, 0);
            this.LB_RecordsFoundAmount.Name = "LB_RecordsFoundAmount";
            this.LB_RecordsFoundAmount.Size = new System.Drawing.Size(13, 13);
            this.LB_RecordsFoundAmount.TabIndex = 1;
            this.LB_RecordsFoundAmount.Text = "0";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(1021, 417);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 6;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // DGV_Reports
            // 
            this.DGV_Reports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Reports.Location = new System.Drawing.Point(19, 121);
            this.DGV_Reports.Name = "DGV_Reports";
            this.DGV_Reports.Size = new System.Drawing.Size(921, 367);
            this.DGV_Reports.TabIndex = 0;
            // 
            // PL_ReportsHeader
            // 
            this.PL_ReportsHeader.Controls.Add(this.LB_Reports);
            this.PL_ReportsHeader.Controls.Add(this.LB_Track);
            this.PL_ReportsHeader.Location = new System.Drawing.Point(36, 146);
            this.PL_ReportsHeader.Name = "PL_ReportsHeader";
            this.PL_ReportsHeader.Size = new System.Drawing.Size(940, 70);
            this.PL_ReportsHeader.TabIndex = 10;
            // 
            // LB_Reports
            // 
            this.LB_Reports.AutoSize = true;
            this.LB_Reports.Location = new System.Drawing.Point(16, 10);
            this.LB_Reports.Name = "LB_Reports";
            this.LB_Reports.Size = new System.Drawing.Size(44, 13);
            this.LB_Reports.TabIndex = 25;
            this.LB_Reports.Text = "Reports";
            // 
            // LB_Track
            // 
            this.LB_Track.AutoSize = true;
            this.LB_Track.Location = new System.Drawing.Point(44, 38);
            this.LB_Track.Name = "LB_Track";
            this.LB_Track.Size = new System.Drawing.Size(155, 13);
            this.LB_Track.TabIndex = 26;
            this.LB_Track.Text = "Search View and export reports";
            // 
            // PL_ReportDetails
            // 
            this.PL_ReportDetails.Controls.Add(this.LB_ScheduleInformation);
            this.PL_ReportDetails.Controls.Add(this.LB_Driver);
            this.PL_ReportDetails.Controls.Add(this.LB_Vehicle);
            this.PL_ReportDetails.Controls.Add(this.LB_DateTo);
            this.PL_ReportDetails.Controls.Add(this.LB_DateFrom);
            this.PL_ReportDetails.Controls.Add(this.LB_ReportType);
            this.PL_ReportDetails.Controls.Add(this.button1);
            this.PL_ReportDetails.Controls.Add(this.CB_Driver);
            this.PL_ReportDetails.Controls.Add(this.CB_Vehicle);
            this.PL_ReportDetails.Controls.Add(this.DTP_DateTo);
            this.PL_ReportDetails.Controls.Add(this.DTP_DateFrom);
            this.PL_ReportDetails.Controls.Add(this.CB_ReportType);
            this.PL_ReportDetails.Location = new System.Drawing.Point(36, 236);
            this.PL_ReportDetails.Name = "PL_ReportDetails";
            this.PL_ReportDetails.Size = new System.Drawing.Size(942, 286);
            this.PL_ReportDetails.TabIndex = 9;
            // 
            // LB_ScheduleInformation
            // 
            this.LB_ScheduleInformation.AutoSize = true;
            this.LB_ScheduleInformation.Location = new System.Drawing.Point(16, 14);
            this.LB_ScheduleInformation.Name = "LB_ScheduleInformation";
            this.LB_ScheduleInformation.Size = new System.Drawing.Size(74, 13);
            this.LB_ScheduleInformation.TabIndex = 11;
            this.LB_ScheduleInformation.Text = "Report Details";
            // 
            // LB_Driver
            // 
            this.LB_Driver.AutoSize = true;
            this.LB_Driver.Location = new System.Drawing.Point(81, 143);
            this.LB_Driver.Name = "LB_Driver";
            this.LB_Driver.Size = new System.Drawing.Size(35, 13);
            this.LB_Driver.TabIndex = 10;
            this.LB_Driver.Text = "Driver";
            // 
            // LB_Vehicle
            // 
            this.LB_Vehicle.AutoSize = true;
            this.LB_Vehicle.Location = new System.Drawing.Point(81, 220);
            this.LB_Vehicle.Name = "LB_Vehicle";
            this.LB_Vehicle.Size = new System.Drawing.Size(42, 13);
            this.LB_Vehicle.TabIndex = 9;
            this.LB_Vehicle.Text = "Vehicle";
            // 
            // LB_DateTo
            // 
            this.LB_DateTo.AutoSize = true;
            this.LB_DateTo.Location = new System.Drawing.Point(544, 146);
            this.LB_DateTo.Name = "LB_DateTo";
            this.LB_DateTo.Size = new System.Drawing.Size(46, 13);
            this.LB_DateTo.TabIndex = 8;
            this.LB_DateTo.Text = "Date To";
            // 
            // LB_DateFrom
            // 
            this.LB_DateFrom.AutoSize = true;
            this.LB_DateFrom.Location = new System.Drawing.Point(544, 70);
            this.LB_DateFrom.Name = "LB_DateFrom";
            this.LB_DateFrom.Size = new System.Drawing.Size(59, 13);
            this.LB_DateFrom.TabIndex = 7;
            this.LB_DateFrom.Text = "Date From:";
            // 
            // LB_ReportType
            // 
            this.LB_ReportType.AutoSize = true;
            this.LB_ReportType.Location = new System.Drawing.Point(83, 68);
            this.LB_ReportType.Name = "LB_ReportType";
            this.LB_ReportType.Size = new System.Drawing.Size(66, 13);
            this.LB_ReportType.TabIndex = 6;
            this.LB_ReportType.Text = "Report Type";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1018, 176);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // CB_Driver
            // 
            this.CB_Driver.FormattingEnabled = true;
            this.CB_Driver.Location = new System.Drawing.Point(81, 166);
            this.CB_Driver.Name = "CB_Driver";
            this.CB_Driver.Size = new System.Drawing.Size(340, 21);
            this.CB_Driver.TabIndex = 4;
            this.CB_Driver.Text = "Select Driver";
            // 
            // CB_Vehicle
            // 
            this.CB_Vehicle.FormattingEnabled = true;
            this.CB_Vehicle.Location = new System.Drawing.Point(81, 242);
            this.CB_Vehicle.Name = "CB_Vehicle";
            this.CB_Vehicle.Size = new System.Drawing.Size(340, 21);
            this.CB_Vehicle.TabIndex = 3;
            // 
            // DTP_DateTo
            // 
            this.DTP_DateTo.Location = new System.Drawing.Point(544, 168);
            this.DTP_DateTo.Name = "DTP_DateTo";
            this.DTP_DateTo.Size = new System.Drawing.Size(340, 20);
            this.DTP_DateTo.TabIndex = 2;
            // 
            // DTP_DateFrom
            // 
            this.DTP_DateFrom.Location = new System.Drawing.Point(544, 92);
            this.DTP_DateFrom.Name = "DTP_DateFrom";
            this.DTP_DateFrom.Size = new System.Drawing.Size(340, 20);
            this.DTP_DateFrom.TabIndex = 1;
            // 
            // CB_ReportType
            // 
            this.CB_ReportType.FormattingEnabled = true;
            this.CB_ReportType.Location = new System.Drawing.Point(81, 91);
            this.CB_ReportType.Name = "CB_ReportType";
            this.CB_ReportType.Size = new System.Drawing.Size(340, 21);
            this.CB_ReportType.TabIndex = 0;
            // 
            // BTN_ClearSchedule
            // 
            this.BTN_ClearSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ClearSchedule.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ClearSchedule.Location = new System.Drawing.Point(580, 574);
            this.BTN_ClearSchedule.Name = "BTN_ClearSchedule";
            this.BTN_ClearSchedule.Size = new System.Drawing.Size(273, 38);
            this.BTN_ClearSchedule.TabIndex = 21;
            this.BTN_ClearSchedule.Text = "Clear";
            this.BTN_ClearSchedule.UseVisualStyleBackColor = true;
            this.BTN_ClearSchedule.Click += new System.EventHandler(this.BTN_ClearSchedule_Click);
            // 
            // BTN_Search
            // 
            this.BTN_Search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Search.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Search.Location = new System.Drawing.Point(153, 574);
            this.BTN_Search.Name = "BTN_Search";
            this.BTN_Search.Size = new System.Drawing.Size(273, 38);
            this.BTN_Search.TabIndex = 22;
            this.BTN_Search.Text = "Search";
            this.BTN_Search.UseVisualStyleBackColor = true;
            this.BTN_Search.Click += new System.EventHandler(this.BTN_Search_Click);
            // 
            // BTN_Export
            // 
            this.BTN_Export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Export.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Export.Location = new System.Drawing.Point(600, 1232);
            this.BTN_Export.Name = "BTN_Export";
            this.BTN_Export.Size = new System.Drawing.Size(273, 38);
            this.BTN_Export.TabIndex = 23;
            this.BTN_Export.Text = "Export";
            this.BTN_Export.UseVisualStyleBackColor = true;
            this.BTN_Export.Click += new System.EventHandler(this.BTN_Export_Click);
            // 
            // UC_Reports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.BTN_Export);
            this.Controls.Add(this.BTN_Search);
            this.Controls.Add(this.BTN_ClearSchedule);
            this.Controls.Add(this.PL_DataGridViewer);
            this.Controls.Add(this.PL_ReportsHeader);
            this.Controls.Add(this.PL_ReportDetails);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "UC_Reports";
            this.Size = new System.Drawing.Size(1025, 1355);
            this.Load += new System.EventHandler(this.UC_Reports_Load);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.PL_DataGridViewer.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Reports)).EndInit();
            this.PL_ReportsHeader.ResumeLayout(false);
            this.PL_ReportsHeader.PerformLayout();
            this.PL_ReportDetails.ResumeLayout(false);
            this.PL_ReportDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Panel PL_DataGridViewer;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView DGV_Reports;
        private System.Windows.Forms.Panel PL_ReportsHeader;
        private System.Windows.Forms.Panel PL_ReportDetails;
        private System.Windows.Forms.Label LB_Driver;
        private System.Windows.Forms.Label LB_Vehicle;
        private System.Windows.Forms.Label LB_DateTo;
        private System.Windows.Forms.Label LB_DateFrom;
        private System.Windows.Forms.Label LB_ReportType;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox CB_Driver;
        private System.Windows.Forms.ComboBox CB_Vehicle;
        private System.Windows.Forms.DateTimePicker DTP_DateTo;
        private System.Windows.Forms.DateTimePicker DTP_DateFrom;
        private System.Windows.Forms.ComboBox CB_ReportType;
        private System.Windows.Forms.Label LB_Reports;
        private System.Windows.Forms.Label LB_Track;
        private System.Windows.Forms.Label LB_ScheduleInformation;
        private System.Windows.Forms.Button BTN_ClearSchedule;
        private System.Windows.Forms.Button BTN_Search;
        private System.Windows.Forms.Button BTN_Export;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LB_RecordsFoundAmount;
    }
}
