namespace form1
{
    partial class DisasterForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDisasterHeading = new System.Windows.Forms.Label();
            this.lblDisasterName = new System.Windows.Forms.Label();
            this.lblDisasterType = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.lblDisasterDate = new System.Windows.Forms.Label();
            this.lblSeverity = new System.Windows.Forms.Label();
            this.txtDisasterName = new System.Windows.Forms.TextBox();
            this.txtDisasterType = new System.Windows.Forms.TextBox();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.txtDisasterDate = new System.Windows.Forms.TextBox();
            this.txtSEverity = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnAddDisaster = new System.Windows.Forms.Button();
            this.btnUpdateDisaster = new System.Windows.Forms.Button();
            this.btnDeleteDisaster = new System.Windows.Forms.Button();
            this.btnClearDisaster = new System.Windows.Forms.Button();
            this.dgvDisasters = new System.Windows.Forms.DataGridView();
            this.lblSearchDisaster = new System.Windows.Forms.Label();
            this.txtSearchDisaster = new System.Windows.Forms.TextBox();
            this.btnSearchDisaster = new System.Windows.Forms.Button();
            this.lblDisasterRecords = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisasters)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDisasterHeading
            // 
            this.lblDisasterHeading.AutoSize = true;
            this.lblDisasterHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisasterHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDisasterHeading.Location = new System.Drawing.Point(12, 23);
            this.lblDisasterHeading.Name = "lblDisasterHeading";
            this.lblDisasterHeading.Size = new System.Drawing.Size(388, 48);
            this.lblDisasterHeading.TabIndex = 0;
            this.lblDisasterHeading.Text = "Disaster Management";
            // 
            // lblDisasterName
            // 
            this.lblDisasterName.AutoSize = true;
            this.lblDisasterName.Location = new System.Drawing.Point(12, 108);
            this.lblDisasterName.Name = "lblDisasterName";
            this.lblDisasterName.Size = new System.Drawing.Size(114, 20);
            this.lblDisasterName.TabIndex = 1;
            this.lblDisasterName.Text = "Disaster Name";
            this.lblDisasterName.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // lblDisasterType
            // 
            this.lblDisasterType.AutoSize = true;
            this.lblDisasterType.Location = new System.Drawing.Point(616, 108);
            this.lblDisasterType.Name = "lblDisasterType";
            this.lblDisasterType.Size = new System.Drawing.Size(106, 20);
            this.lblDisasterType.TabIndex = 2;
            this.lblDisasterType.Text = "Disaster Type";
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(16, 172);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(70, 20);
            this.lblLocation.TabIndex = 3;
            this.lblLocation.Text = "Location";
            // 
            // lblDisasterDate
            // 
            this.lblDisasterDate.AutoSize = true;
            this.lblDisasterDate.Location = new System.Drawing.Point(616, 163);
            this.lblDisasterDate.Name = "lblDisasterDate";
            this.lblDisasterDate.Size = new System.Drawing.Size(107, 20);
            this.lblDisasterDate.TabIndex = 4;
            this.lblDisasterDate.Text = "Disaster Date";
            // 
            // lblSeverity
            // 
            this.lblSeverity.AutoSize = true;
            this.lblSeverity.Location = new System.Drawing.Point(12, 233);
            this.lblSeverity.Name = "lblSeverity";
            this.lblSeverity.Size = new System.Drawing.Size(65, 20);
            this.lblSeverity.TabIndex = 5;
            this.lblSeverity.Text = "Severity";
            this.lblSeverity.Click += new System.EventHandler(this.lblSeverity_Click);
            // 
            // txtDisasterName
            // 
            this.txtDisasterName.Location = new System.Drawing.Point(196, 108);
            this.txtDisasterName.Name = "txtDisasterName";
            this.txtDisasterName.Size = new System.Drawing.Size(250, 26);
            this.txtDisasterName.TabIndex = 6;
            // 
            // txtDisasterType
            // 
            this.txtDisasterType.Location = new System.Drawing.Point(796, 108);
            this.txtDisasterType.Name = "txtDisasterType";
            this.txtDisasterType.Size = new System.Drawing.Size(250, 26);
            this.txtDisasterType.TabIndex = 7;
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(196, 172);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(250, 26);
            this.txtLocation.TabIndex = 8;
            this.txtLocation.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtDisasterDate
            // 
            this.txtDisasterDate.Location = new System.Drawing.Point(796, 157);
            this.txtDisasterDate.Name = "txtDisasterDate";
            this.txtDisasterDate.Size = new System.Drawing.Size(250, 26);
            this.txtDisasterDate.TabIndex = 9;
            // 
            // txtSEverity
            // 
            this.txtSEverity.Location = new System.Drawing.Point(196, 233);
            this.txtSEverity.Name = "txtSEverity";
            this.txtSEverity.Size = new System.Drawing.Size(250, 26);
            this.txtSEverity.TabIndex = 10;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(616, 220);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(89, 20);
            this.lblDescription.TabIndex = 11;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(796, 220);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(250, 80);
            this.txtDescription.TabIndex = 12;
            // 
            // btnAddDisaster
            // 
            this.btnAddDisaster.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnAddDisaster.Location = new System.Drawing.Point(187, 336);
            this.btnAddDisaster.Name = "btnAddDisaster";
            this.btnAddDisaster.Size = new System.Drawing.Size(100, 35);
            this.btnAddDisaster.TabIndex = 13;
            this.btnAddDisaster.Text = "Add";
            this.btnAddDisaster.UseVisualStyleBackColor = false;
            this.btnAddDisaster.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnUpdateDisaster
            // 
            this.btnUpdateDisaster.BackColor = System.Drawing.Color.Teal;
            this.btnUpdateDisaster.Location = new System.Drawing.Point(400, 336);
            this.btnUpdateDisaster.Name = "btnUpdateDisaster";
            this.btnUpdateDisaster.Size = new System.Drawing.Size(100, 35);
            this.btnUpdateDisaster.TabIndex = 14;
            this.btnUpdateDisaster.Text = "Update";
            this.btnUpdateDisaster.UseVisualStyleBackColor = false;
            this.btnUpdateDisaster.Click += new System.EventHandler(this.btnUpdateDisaster_Click);
            // 
            // btnDeleteDisaster
            // 
            this.btnDeleteDisaster.BackColor = System.Drawing.Color.OrangeRed;
            this.btnDeleteDisaster.Location = new System.Drawing.Point(605, 336);
            this.btnDeleteDisaster.Name = "btnDeleteDisaster";
            this.btnDeleteDisaster.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteDisaster.TabIndex = 15;
            this.btnDeleteDisaster.Text = "Delete";
            this.btnDeleteDisaster.UseVisualStyleBackColor = false;
            this.btnDeleteDisaster.Click += new System.EventHandler(this.btnDeleteDisaster_Click);
            // 
            // btnClearDisaster
            // 
            this.btnClearDisaster.BackColor = System.Drawing.Color.DimGray;
            this.btnClearDisaster.Location = new System.Drawing.Point(796, 336);
            this.btnClearDisaster.Name = "btnClearDisaster";
            this.btnClearDisaster.Size = new System.Drawing.Size(100, 35);
            this.btnClearDisaster.TabIndex = 16;
            this.btnClearDisaster.Text = "Clear";
            this.btnClearDisaster.UseVisualStyleBackColor = false;
            this.btnClearDisaster.Click += new System.EventHandler(this.btnClearDisaster_Click);
            // 
            // dgvDisasters
            // 
            this.dgvDisasters.AllowUserToAddRows = false;
            this.dgvDisasters.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDisasters.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvDisasters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDisasters.Location = new System.Drawing.Point(20, 471);
            this.dgvDisasters.MultiSelect = false;
            this.dgvDisasters.Name = "dgvDisasters";
            this.dgvDisasters.ReadOnly = true;
            this.dgvDisasters.RowHeadersWidth = 62;
            this.dgvDisasters.RowTemplate.Height = 28;
            this.dgvDisasters.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDisasters.Size = new System.Drawing.Size(1061, 211);
            this.dgvDisasters.TabIndex = 17;
            // 
            // lblSearchDisaster
            // 
            this.lblSearchDisaster.AutoSize = true;
            this.lblSearchDisaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchDisaster.Location = new System.Drawing.Point(26, 386);
            this.lblSearchDisaster.Name = "lblSearchDisaster";
            this.lblSearchDisaster.Size = new System.Drawing.Size(79, 22);
            this.lblSearchDisaster.TabIndex = 18;
            this.lblSearchDisaster.Text = "Search:";
            // 
            // txtSearchDisaster
            // 
            this.txtSearchDisaster.Location = new System.Drawing.Point(111, 386);
            this.txtSearchDisaster.Name = "txtSearchDisaster";
            this.txtSearchDisaster.Size = new System.Drawing.Size(624, 26);
            this.txtSearchDisaster.TabIndex = 19;
            // 
            // btnSearchDisaster
            // 
            this.btnSearchDisaster.BackColor = System.Drawing.Color.Azure;
            this.btnSearchDisaster.Location = new System.Drawing.Point(762, 381);
            this.btnSearchDisaster.Name = "btnSearchDisaster";
            this.btnSearchDisaster.Size = new System.Drawing.Size(100, 35);
            this.btnSearchDisaster.TabIndex = 20;
            this.btnSearchDisaster.Text = "Search";
            this.btnSearchDisaster.UseVisualStyleBackColor = false;
            // 
            // lblDisasterRecords
            // 
            this.lblDisasterRecords.AutoSize = true;
            this.lblDisasterRecords.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisasterRecords.Location = new System.Drawing.Point(26, 437);
            this.lblDisasterRecords.Name = "lblDisasterRecords";
            this.lblDisasterRecords.Size = new System.Drawing.Size(205, 28);
            this.lblDisasterRecords.TabIndex = 21;
            this.lblDisasterRecords.Text = "Registered Disasters";
            // 
            // DisasterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 694);
            this.Controls.Add(this.lblDisasterRecords);
            this.Controls.Add(this.btnSearchDisaster);
            this.Controls.Add(this.txtSearchDisaster);
            this.Controls.Add(this.lblSearchDisaster);
            this.Controls.Add(this.dgvDisasters);
            this.Controls.Add(this.btnClearDisaster);
            this.Controls.Add(this.btnDeleteDisaster);
            this.Controls.Add(this.btnUpdateDisaster);
            this.Controls.Add(this.btnAddDisaster);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtSEverity);
            this.Controls.Add(this.txtDisasterDate);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.txtDisasterType);
            this.Controls.Add(this.txtDisasterName);
            this.Controls.Add(this.lblSeverity);
            this.Controls.Add(this.lblDisasterDate);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.lblDisasterType);
            this.Controls.Add(this.lblDisasterName);
            this.Controls.Add(this.lblDisasterHeading);
            this.Name = "DisasterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DRMS Disasters";
            this.Load += new System.EventHandler(this.DisasterForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisasters)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDisasterHeading;
        private System.Windows.Forms.Label lblDisasterName;
        private System.Windows.Forms.Label lblDisasterType;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Label lblDisasterDate;
        private System.Windows.Forms.Label lblSeverity;
        private System.Windows.Forms.TextBox txtDisasterName;
        private System.Windows.Forms.TextBox txtDisasterType;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.TextBox txtDisasterDate;
        private System.Windows.Forms.TextBox txtSEverity;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnAddDisaster;
        private System.Windows.Forms.Button btnUpdateDisaster;
        private System.Windows.Forms.Button btnDeleteDisaster;
        private System.Windows.Forms.Button btnClearDisaster;
        private System.Windows.Forms.DataGridView dgvDisasters;
        private System.Windows.Forms.Label lblSearchDisaster;
        private System.Windows.Forms.TextBox txtSearchDisaster;
        private System.Windows.Forms.Button btnSearchDisaster;
        private System.Windows.Forms.Label lblDisasterRecords;
    }
}