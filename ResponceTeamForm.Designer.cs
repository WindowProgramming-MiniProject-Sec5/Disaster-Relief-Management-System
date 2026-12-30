namespace form1
{
    partial class ResponceTeamForm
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
            this.lblResponseRecords = new System.Windows.Forms.Label();
            this.btnSearchResponse = new System.Windows.Forms.Button();
            this.txtSearchResponse = new System.Windows.Forms.TextBox();
            this.lblSearchResponse = new System.Windows.Forms.Label();
            this.dgvResponse = new System.Windows.Forms.DataGridView();
            this.btnClearResponse = new System.Windows.Forms.Button();
            this.btnDeleteResponse = new System.Windows.Forms.Button();
            this.btnUpdateResponse = new System.Windows.Forms.Button();
            this.btnAddResponse = new System.Windows.Forms.Button();
            this.lblAvailabilityStatus = new System.Windows.Forms.Label();
            this.txtTeamLocation = new System.Windows.Forms.TextBox();
            this.txtResourceLocation = new System.Windows.Forms.TextBox();
            this.txtSpecialization = new System.Windows.Forms.TextBox();
            this.txtTeamLeader = new System.Windows.Forms.TextBox();
            this.txtTeamName = new System.Windows.Forms.TextBox();
            this.lblTeamLocation = new System.Windows.Forms.Label();
            this.lblContactNumber = new System.Windows.Forms.Label();
            this.lblSpecialization = new System.Windows.Forms.Label();
            this.lblTeamLeader = new System.Windows.Forms.Label();
            this.lblTeamName = new System.Windows.Forms.Label();
            this.lblResponseHeading = new System.Windows.Forms.Label();
            this.cmbTeamStatus = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResponse)).BeginInit();
            this.SuspendLayout();
            // 
            // lblResponseRecords
            // 
            this.lblResponseRecords.AutoSize = true;
            this.lblResponseRecords.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResponseRecords.Location = new System.Drawing.Point(69, 432);
            this.lblResponseRecords.Name = "lblResponseRecords";
            this.lblResponseRecords.Size = new System.Drawing.Size(273, 28);
            this.lblResponseRecords.TabIndex = 87;
            this.lblResponseRecords.Text = "Registered Response Teams";
            // 
            // btnSearchResponse
            // 
            this.btnSearchResponse.BackColor = System.Drawing.Color.Azure;
            this.btnSearchResponse.Location = new System.Drawing.Point(805, 376);
            this.btnSearchResponse.Name = "btnSearchResponse";
            this.btnSearchResponse.Size = new System.Drawing.Size(100, 35);
            this.btnSearchResponse.TabIndex = 86;
            this.btnSearchResponse.Text = "Search";
            this.btnSearchResponse.UseVisualStyleBackColor = false;
            // 
            // txtSearchResponse
            // 
            this.txtSearchResponse.Location = new System.Drawing.Point(154, 381);
            this.txtSearchResponse.Name = "txtSearchResponse";
            this.txtSearchResponse.Size = new System.Drawing.Size(624, 26);
            this.txtSearchResponse.TabIndex = 85;
            // 
            // lblSearchResponse
            // 
            this.lblSearchResponse.AutoSize = true;
            this.lblSearchResponse.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchResponse.Location = new System.Drawing.Point(69, 381);
            this.lblSearchResponse.Name = "lblSearchResponse";
            this.lblSearchResponse.Size = new System.Drawing.Size(79, 22);
            this.lblSearchResponse.TabIndex = 84;
            this.lblSearchResponse.Text = "Search:";
            // 
            // dgvResponse
            // 
            this.dgvResponse.AllowUserToAddRows = false;
            this.dgvResponse.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResponse.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvResponse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResponse.Location = new System.Drawing.Point(63, 466);
            this.dgvResponse.MultiSelect = false;
            this.dgvResponse.Name = "dgvResponse";
            this.dgvResponse.ReadOnly = true;
            this.dgvResponse.RowHeadersWidth = 62;
            this.dgvResponse.RowTemplate.Height = 28;
            this.dgvResponse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResponse.Size = new System.Drawing.Size(1061, 211);
            this.dgvResponse.TabIndex = 83;
            // 
            // btnClearResponse
            // 
            this.btnClearResponse.BackColor = System.Drawing.Color.DimGray;
            this.btnClearResponse.Location = new System.Drawing.Point(839, 331);
            this.btnClearResponse.Name = "btnClearResponse";
            this.btnClearResponse.Size = new System.Drawing.Size(100, 35);
            this.btnClearResponse.TabIndex = 82;
            this.btnClearResponse.Text = "Clear";
            this.btnClearResponse.UseVisualStyleBackColor = false;
            this.btnClearResponse.Click += new System.EventHandler(this.btnClearResponse_Click);
            // 
            // btnDeleteResponse
            // 
            this.btnDeleteResponse.BackColor = System.Drawing.Color.OrangeRed;
            this.btnDeleteResponse.Location = new System.Drawing.Point(648, 331);
            this.btnDeleteResponse.Name = "btnDeleteResponse";
            this.btnDeleteResponse.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteResponse.TabIndex = 81;
            this.btnDeleteResponse.Text = "Delete";
            this.btnDeleteResponse.UseVisualStyleBackColor = false;
            this.btnDeleteResponse.Click += new System.EventHandler(this.btnDeleteResponse_Click_1);
            // 
            // btnUpdateResponse
            // 
            this.btnUpdateResponse.BackColor = System.Drawing.Color.Teal;
            this.btnUpdateResponse.Location = new System.Drawing.Point(443, 331);
            this.btnUpdateResponse.Name = "btnUpdateResponse";
            this.btnUpdateResponse.Size = new System.Drawing.Size(100, 35);
            this.btnUpdateResponse.TabIndex = 80;
            this.btnUpdateResponse.Text = "Update";
            this.btnUpdateResponse.UseVisualStyleBackColor = false;
            // 
            // btnAddResponse
            // 
            this.btnAddResponse.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnAddResponse.Location = new System.Drawing.Point(230, 331);
            this.btnAddResponse.Name = "btnAddResponse";
            this.btnAddResponse.Size = new System.Drawing.Size(100, 35);
            this.btnAddResponse.TabIndex = 79;
            this.btnAddResponse.Text = "Add";
            this.btnAddResponse.UseVisualStyleBackColor = false;
            // 
            // lblAvailabilityStatus
            // 
            this.lblAvailabilityStatus.AutoSize = true;
            this.lblAvailabilityStatus.Location = new System.Drawing.Point(659, 215);
            this.lblAvailabilityStatus.Name = "lblAvailabilityStatus";
            this.lblAvailabilityStatus.Size = new System.Drawing.Size(132, 20);
            this.lblAvailabilityStatus.TabIndex = 77;
            this.lblAvailabilityStatus.Text = "Availability Status";
            // 
            // txtTeamLocation
            // 
            this.txtTeamLocation.Location = new System.Drawing.Point(239, 228);
            this.txtTeamLocation.Name = "txtTeamLocation";
            this.txtTeamLocation.Size = new System.Drawing.Size(250, 26);
            this.txtTeamLocation.TabIndex = 76;
            // 
            // txtResourceLocation
            // 
            this.txtResourceLocation.Location = new System.Drawing.Point(839, 152);
            this.txtResourceLocation.Name = "txtResourceLocation";
            this.txtResourceLocation.Size = new System.Drawing.Size(250, 26);
            this.txtResourceLocation.TabIndex = 75;
            // 
            // txtSpecialization
            // 
            this.txtSpecialization.Location = new System.Drawing.Point(239, 167);
            this.txtSpecialization.Name = "txtSpecialization";
            this.txtSpecialization.Size = new System.Drawing.Size(250, 26);
            this.txtSpecialization.TabIndex = 74;
            // 
            // txtTeamLeader
            // 
            this.txtTeamLeader.Location = new System.Drawing.Point(839, 103);
            this.txtTeamLeader.Name = "txtTeamLeader";
            this.txtTeamLeader.Size = new System.Drawing.Size(250, 26);
            this.txtTeamLeader.TabIndex = 73;
            // 
            // txtTeamName
            // 
            this.txtTeamName.Location = new System.Drawing.Point(239, 103);
            this.txtTeamName.Name = "txtTeamName";
            this.txtTeamName.Size = new System.Drawing.Size(250, 26);
            this.txtTeamName.TabIndex = 72;
            // 
            // lblTeamLocation
            // 
            this.lblTeamLocation.AutoSize = true;
            this.lblTeamLocation.Location = new System.Drawing.Point(55, 228);
            this.lblTeamLocation.Name = "lblTeamLocation";
            this.lblTeamLocation.Size = new System.Drawing.Size(114, 20);
            this.lblTeamLocation.TabIndex = 71;
            this.lblTeamLocation.Text = "Team Location";
            // 
            // lblContactNumber
            // 
            this.lblContactNumber.AutoSize = true;
            this.lblContactNumber.Location = new System.Drawing.Point(659, 158);
            this.lblContactNumber.Name = "lblContactNumber";
            this.lblContactNumber.Size = new System.Drawing.Size(125, 20);
            this.lblContactNumber.TabIndex = 70;
            this.lblContactNumber.Text = "Contact Number";
            // 
            // lblSpecialization
            // 
            this.lblSpecialization.AutoSize = true;
            this.lblSpecialization.Location = new System.Drawing.Point(55, 167);
            this.lblSpecialization.Name = "lblSpecialization";
            this.lblSpecialization.Size = new System.Drawing.Size(107, 20);
            this.lblSpecialization.TabIndex = 69;
            this.lblSpecialization.Text = "Specialization";
            // 
            // lblTeamLeader
            // 
            this.lblTeamLeader.AutoSize = true;
            this.lblTeamLeader.Location = new System.Drawing.Point(659, 103);
            this.lblTeamLeader.Name = "lblTeamLeader";
            this.lblTeamLeader.Size = new System.Drawing.Size(103, 20);
            this.lblTeamLeader.TabIndex = 68;
            this.lblTeamLeader.Text = "Team Leader";
            // 
            // lblTeamName
            // 
            this.lblTeamName.AutoSize = true;
            this.lblTeamName.Location = new System.Drawing.Point(55, 103);
            this.lblTeamName.Name = "lblTeamName";
            this.lblTeamName.Size = new System.Drawing.Size(95, 20);
            this.lblTeamName.TabIndex = 67;
            this.lblTeamName.Text = "Team Name";
            // 
            // lblResponseHeading
            // 
            this.lblResponseHeading.AutoSize = true;
            this.lblResponseHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResponseHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblResponseHeading.Location = new System.Drawing.Point(55, 18);
            this.lblResponseHeading.Name = "lblResponseHeading";
            this.lblResponseHeading.Size = new System.Drawing.Size(511, 48);
            this.lblResponseHeading.TabIndex = 66;
            this.lblResponseHeading.Text = "Response Team Management";
            this.lblResponseHeading.Click += new System.EventHandler(this.lblResponseHeading_Click);
            // 
            // cmbTeamStatus
            // 
            this.cmbTeamStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTeamStatus.FormattingEnabled = true;
            this.cmbTeamStatus.Location = new System.Drawing.Point(839, 212);
            this.cmbTeamStatus.Name = "cmbTeamStatus";
            this.cmbTeamStatus.Size = new System.Drawing.Size(250, 28);
            this.cmbTeamStatus.TabIndex = 88;
            // 
            // ResponceTeamForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 694);
            this.Controls.Add(this.cmbTeamStatus);
            this.Controls.Add(this.lblResponseRecords);
            this.Controls.Add(this.btnSearchResponse);
            this.Controls.Add(this.txtSearchResponse);
            this.Controls.Add(this.lblSearchResponse);
            this.Controls.Add(this.dgvResponse);
            this.Controls.Add(this.btnClearResponse);
            this.Controls.Add(this.btnDeleteResponse);
            this.Controls.Add(this.btnUpdateResponse);
            this.Controls.Add(this.btnAddResponse);
            this.Controls.Add(this.lblAvailabilityStatus);
            this.Controls.Add(this.txtTeamLocation);
            this.Controls.Add(this.txtResourceLocation);
            this.Controls.Add(this.txtSpecialization);
            this.Controls.Add(this.txtTeamLeader);
            this.Controls.Add(this.txtTeamName);
            this.Controls.Add(this.lblTeamLocation);
            this.Controls.Add(this.lblContactNumber);
            this.Controls.Add(this.lblSpecialization);
            this.Controls.Add(this.lblTeamLeader);
            this.Controls.Add(this.lblTeamName);
            this.Controls.Add(this.lblResponseHeading);
            this.Name = "ResponceTeamForm";
            this.Text = "ResponceTeamForm";
            this.Load += new System.EventHandler(this.ResponceTeamForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResponse)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblResponseRecords;
        private System.Windows.Forms.Button btnSearchResponse;
        private System.Windows.Forms.TextBox txtSearchResponse;
        private System.Windows.Forms.Label lblSearchResponse;
        private System.Windows.Forms.DataGridView dgvResponse;
        private System.Windows.Forms.Button btnClearResponse;
        private System.Windows.Forms.Button btnDeleteResponse;
        private System.Windows.Forms.Button btnUpdateResponse;
        private System.Windows.Forms.Button btnAddResponse;
        private System.Windows.Forms.Label lblAvailabilityStatus;
        private System.Windows.Forms.TextBox txtTeamLocation;
        private System.Windows.Forms.TextBox txtResourceLocation;
        private System.Windows.Forms.TextBox txtSpecialization;
        private System.Windows.Forms.TextBox txtTeamLeader;
        private System.Windows.Forms.TextBox txtTeamName;
        private System.Windows.Forms.Label lblTeamLocation;
        private System.Windows.Forms.Label lblContactNumber;
        private System.Windows.Forms.Label lblSpecialization;
        private System.Windows.Forms.Label lblTeamLeader;
        private System.Windows.Forms.Label lblTeamName;
        private System.Windows.Forms.Label lblResponseHeading;
        private System.Windows.Forms.ComboBox cmbTeamStatus;
    }
}