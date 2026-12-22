namespace OneFiDiRoad_Fleet_System
{
    partial class HomeScreenStaff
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
            this.TLP_UserDetails = new System.Windows.Forms.TableLayoutPanel();
            this.LB_FullName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.LB_AssignedVehicle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.PL_UserBar.SuspendLayout();
            this.panel1.SuspendLayout();
            this.TLP_UserDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // PL_UserBar
            // 
            this.PL_UserBar.Controls.Add(this.LB_DisplayUserName);
            this.PL_UserBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PL_UserBar.Location = new System.Drawing.Point(0, 0);
            this.PL_UserBar.Name = "PL_UserBar";
            this.PL_UserBar.Size = new System.Drawing.Size(1036, 112);
            this.PL_UserBar.TabIndex = 7;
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
            this.panel1.Controls.Add(this.TLP_UserDetails);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(21, 237);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(992, 419);
            this.panel1.TabIndex = 8;
            // 
            // TLP_UserDetails
            // 
            this.TLP_UserDetails.ColumnCount = 2;
            this.TLP_UserDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.70339F));
            this.TLP_UserDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.29661F));
            this.TLP_UserDetails.Controls.Add(this.LB_FullName, 0, 0);
            this.TLP_UserDetails.Controls.Add(this.label4, 0, 1);
            this.TLP_UserDetails.Controls.Add(this.LB_AssignedVehicle, 1, 1);
            this.TLP_UserDetails.Location = new System.Drawing.Point(486, 147);
            this.TLP_UserDetails.Name = "TLP_UserDetails";
            this.TLP_UserDetails.RowCount = 2;
            this.TLP_UserDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLP_UserDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TLP_UserDetails.Size = new System.Drawing.Size(472, 97);
            this.TLP_UserDetails.TabIndex = 13;
            // 
            // LB_FullName
            // 
            this.LB_FullName.AutoSize = true;
            this.LB_FullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LB_FullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_FullName.Location = new System.Drawing.Point(3, 0);
            this.LB_FullName.Name = "LB_FullName";
            this.LB_FullName.Size = new System.Drawing.Size(205, 48);
            this.LB_FullName.TabIndex = 0;
            this.LB_FullName.Text = "Full Name";
            this.LB_FullName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(205, 49);
            this.label4.TabIndex = 2;
            this.label4.Text = "Assigned Vehicle:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LB_AssignedVehicle
            // 
            this.LB_AssignedVehicle.AutoSize = true;
            this.LB_AssignedVehicle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LB_AssignedVehicle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_AssignedVehicle.Location = new System.Drawing.Point(214, 48);
            this.LB_AssignedVehicle.Name = "LB_AssignedVehicle";
            this.LB_AssignedVehicle.Size = new System.Drawing.Size(255, 49);
            this.LB_AssignedVehicle.TabIndex = 3;
            this.LB_AssignedVehicle.Text = "Vehicle";
            this.LB_AssignedVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::OneFiDiRoad_Fleet_System.Properties.Resources.Icon_truck0001;
            this.pictureBox1.Location = new System.Drawing.Point(103, 54);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(346, 305);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(21, 118);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(992, 92);
            this.panel2.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(79, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(787, 46);
            this.label1.TabIndex = 13;
            this.label1.Text = "Welcome to One fi Di Road Fleet System";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // HomeScreenStaff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.PL_UserBar);
            this.Name = "HomeScreenStaff";
            this.Size = new System.Drawing.Size(1036, 681);
            this.Load += new System.EventHandler(this.HomeScreen_Load);
            this.PL_UserBar.ResumeLayout(false);
            this.PL_UserBar.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.TLP_UserDetails.ResumeLayout(false);
            this.TLP_UserDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel PL_UserBar;
        private System.Windows.Forms.Label LB_DisplayUserName;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel TLP_UserDetails;
        private System.Windows.Forms.Label LB_FullName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label LB_AssignedVehicle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
    }
}
