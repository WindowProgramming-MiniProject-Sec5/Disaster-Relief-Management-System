namespace form1
{
    partial class VictimForm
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
            this.lblVictimsRecords = new System.Windows.Forms.Label();
            this.btnSearchVictim = new System.Windows.Forms.Button();
            this.txtSearchVictim = new System.Windows.Forms.TextBox();
            this.lblSearchVictim = new System.Windows.Forms.Label();
            this.dgvVictims = new System.Windows.Forms.DataGridView();
            this.btnClearVictim = new System.Windows.Forms.Button();
            this.btnDeleteVictim = new System.Windows.Forms.Button();
            this.btnUpdateVictim = new System.Windows.Forms.Button();
            this.btnAddVictim = new System.Windows.Forms.Button();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtSEverity = new System.Windows.Forms.TextBox();
            this.txtAffectedDisaster = new System.Windows.Forms.TextBox();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.txtVictimName = new System.Windows.Forms.TextBox();
            this.lblVictimStatus = new System.Windows.Forms.Label();
            this.lblAffectedDisaster = new System.Windows.Forms.Label();
            this.lblVictimLocation = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.lblVictimName = new System.Windows.Forms.Label();
            this.lblVictimHeading = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVictims)).BeginInit();
            this.SuspendLayout();
            // 
            // lblVictimsRecords
            // 
            this.lblVictimsRecords.AutoSize = true;
            this.lblVictimsRecords.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVictimsRecords.Location = new System.Drawing.Point(69, 432);
            this.lblVictimsRecords.Name = "lblVictimsRecords";
            this.lblVictimsRecords.Size = new System.Drawing.Size(189, 28);
            this.lblVictimsRecords.TabIndex = 43;
            this.lblVictimsRecords.Text = "Registered Victims";
            // 
            // btnSearchVictim
            // 
            this.btnSearchVictim.BackColor = System.Drawing.Color.Azure;
            this.btnSearchVictim.Location = new System.Drawing.Point(805, 376);
            this.btnSearchVictim.Name = "btnSearchVictim";
            this.btnSearchVictim.Size = new System.Drawing.Size(100, 35);
            this.btnSearchVictim.TabIndex = 42;
            this.btnSearchVictim.Text = "Search";
            this.btnSearchVictim.UseVisualStyleBackColor = false;
            // 
            // txtSearchVictim
            // 
            this.txtSearchVictim.Location = new System.Drawing.Point(154, 381);
            this.txtSearchVictim.Name = "txtSearchVictim";
            this.txtSearchVictim.Size = new System.Drawing.Size(624, 26);
            this.txtSearchVictim.TabIndex = 41;
            // 
            // lblSearchVictim
            // 
            this.lblSearchVictim.AutoSize = true;
            this.lblSearchVictim.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchVictim.Location = new System.Drawing.Point(69, 381);
            this.lblSearchVictim.Name = "lblSearchVictim";
            this.lblSearchVictim.Size = new System.Drawing.Size(79, 22);
            this.lblSearchVictim.TabIndex = 40;
            this.lblSearchVictim.Text = "Search:";
            // 
            // dgvVictims
            // 
            this.dgvVictims.AllowUserToAddRows = false;
            this.dgvVictims.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVictims.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvVictims.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVictims.Location = new System.Drawing.Point(63, 466);
            this.dgvVictims.MultiSelect = false;
            this.dgvVictims.Name = "dgvVictims";
            this.dgvVictims.ReadOnly = true;
            this.dgvVictims.RowHeadersWidth = 62;
            this.dgvVictims.RowTemplate.Height = 28;
            this.dgvVictims.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVictims.Size = new System.Drawing.Size(1061, 211);
            this.dgvVictims.TabIndex = 39;
            // 
            // btnClearVictim
            // 
            this.btnClearVictim.BackColor = System.Drawing.Color.DimGray;
            this.btnClearVictim.Location = new System.Drawing.Point(839, 331);
            this.btnClearVictim.Name = "btnClearVictim";
            this.btnClearVictim.Size = new System.Drawing.Size(100, 35);
            this.btnClearVictim.TabIndex = 38;
            this.btnClearVictim.Text = "Clear";
            this.btnClearVictim.UseVisualStyleBackColor = false;
            this.btnClearVictim.Click += new System.EventHandler(this.btnClearVictim_Click);
            // 
            // btnDeleteVictim
            // 
            this.btnDeleteVictim.BackColor = System.Drawing.Color.OrangeRed;
            this.btnDeleteVictim.Location = new System.Drawing.Point(648, 331);
            this.btnDeleteVictim.Name = "btnDeleteVictim";
            this.btnDeleteVictim.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteVictim.TabIndex = 37;
            this.btnDeleteVictim.Text = "Delete";
            this.btnDeleteVictim.UseVisualStyleBackColor = false;
            this.btnDeleteVictim.Click += new System.EventHandler(this.btnDeleteVictim_Click);
            // 
            // btnUpdateVictim
            // 
            this.btnUpdateVictim.BackColor = System.Drawing.Color.Teal;
            this.btnUpdateVictim.Location = new System.Drawing.Point(443, 331);
            this.btnUpdateVictim.Name = "btnUpdateVictim";
            this.btnUpdateVictim.Size = new System.Drawing.Size(100, 35);
            this.btnUpdateVictim.TabIndex = 36;
            this.btnUpdateVictim.Text = "Update";
            this.btnUpdateVictim.UseVisualStyleBackColor = false;
            // 
            // btnAddVictim
            // 
            this.btnAddVictim.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnAddVictim.Location = new System.Drawing.Point(230, 331);
            this.btnAddVictim.Name = "btnAddVictim";
            this.btnAddVictim.Size = new System.Drawing.Size(100, 35);
            this.btnAddVictim.TabIndex = 35;
            this.btnAddVictim.Text = "Add";
            this.btnAddVictim.UseVisualStyleBackColor = false;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(839, 215);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(250, 80);
            this.txtDescription.TabIndex = 34;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(659, 215);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(147, 20);
            this.lblDescription.TabIndex = 33;
            this.lblDescription.Text = "Assistance Needed";
            // 
            // txtSEverity
            // 
            this.txtSEverity.Location = new System.Drawing.Point(239, 228);
            this.txtSEverity.Name = "txtSEverity";
            this.txtSEverity.Size = new System.Drawing.Size(250, 26);
            this.txtSEverity.TabIndex = 32;
            // 
            // txtAffectedDisaster
            // 
            this.txtAffectedDisaster.Location = new System.Drawing.Point(839, 152);
            this.txtAffectedDisaster.Name = "txtAffectedDisaster";
            this.txtAffectedDisaster.Size = new System.Drawing.Size(250, 26);
            this.txtAffectedDisaster.TabIndex = 31;
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(239, 167);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(250, 26);
            this.txtLocation.TabIndex = 30;
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(839, 103);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(250, 26);
            this.txtContact.TabIndex = 29;
            // 
            // txtVictimName
            // 
            this.txtVictimName.Location = new System.Drawing.Point(239, 103);
            this.txtVictimName.Name = "txtVictimName";
            this.txtVictimName.Size = new System.Drawing.Size(250, 26);
            this.txtVictimName.TabIndex = 28;
            // 
            // lblVictimStatus
            // 
            this.lblVictimStatus.AutoSize = true;
            this.lblVictimStatus.Location = new System.Drawing.Point(55, 228);
            this.lblVictimStatus.Name = "lblVictimStatus";
            this.lblVictimStatus.Size = new System.Drawing.Size(56, 20);
            this.lblVictimStatus.TabIndex = 27;
            this.lblVictimStatus.Text = "Status";
            // 
            // lblAffectedDisaster
            // 
            this.lblAffectedDisaster.AutoSize = true;
            this.lblAffectedDisaster.Location = new System.Drawing.Point(659, 158);
            this.lblAffectedDisaster.Name = "lblAffectedDisaster";
            this.lblAffectedDisaster.Size = new System.Drawing.Size(92, 20);
            this.lblAffectedDisaster.TabIndex = 26;
            this.lblAffectedDisaster.Text = "Affected By";
            // 
            // lblVictimLocation
            // 
            this.lblVictimLocation.AutoSize = true;
            this.lblVictimLocation.Location = new System.Drawing.Point(55, 167);
            this.lblVictimLocation.Name = "lblVictimLocation";
            this.lblVictimLocation.Size = new System.Drawing.Size(70, 20);
            this.lblVictimLocation.TabIndex = 25;
            this.lblVictimLocation.Text = "Location";
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new System.Drawing.Point(659, 103);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(65, 20);
            this.lblContact.TabIndex = 24;
            this.lblContact.Text = "Contact";
            // 
            // lblVictimName
            // 
            this.lblVictimName.AutoSize = true;
            this.lblVictimName.Location = new System.Drawing.Point(55, 103);
            this.lblVictimName.Name = "lblVictimName";
            this.lblVictimName.Size = new System.Drawing.Size(98, 20);
            this.lblVictimName.TabIndex = 23;
            this.lblVictimName.Text = "Victim Name";
            // 
            // lblVictimHeading
            // 
            this.lblVictimHeading.AutoSize = true;
            this.lblVictimHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVictimHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblVictimHeading.Location = new System.Drawing.Point(55, 18);
            this.lblVictimHeading.Name = "lblVictimHeading";
            this.lblVictimHeading.Size = new System.Drawing.Size(361, 48);
            this.lblVictimHeading.TabIndex = 22;
            this.lblVictimHeading.Text = "Victim Management";
            // 
            // VictimForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 694);
            this.Controls.Add(this.lblVictimsRecords);
            this.Controls.Add(this.btnSearchVictim);
            this.Controls.Add(this.txtSearchVictim);
            this.Controls.Add(this.lblSearchVictim);
            this.Controls.Add(this.dgvVictims);
            this.Controls.Add(this.btnClearVictim);
            this.Controls.Add(this.btnDeleteVictim);
            this.Controls.Add(this.btnUpdateVictim);
            this.Controls.Add(this.btnAddVictim);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtSEverity);
            this.Controls.Add(this.txtAffectedDisaster);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.txtContact);
            this.Controls.Add(this.txtVictimName);
            this.Controls.Add(this.lblVictimStatus);
            this.Controls.Add(this.lblAffectedDisaster);
            this.Controls.Add(this.lblVictimLocation);
            this.Controls.Add(this.lblContact);
            this.Controls.Add(this.lblVictimName);
            this.Controls.Add(this.lblVictimHeading);
            this.Name = "VictimForm";
            this.Text = "VictimForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvVictims)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblVictimsRecords;
        private System.Windows.Forms.Button btnSearchVictim;
        private System.Windows.Forms.TextBox txtSearchVictim;
        private System.Windows.Forms.Label lblSearchVictim;
        private System.Windows.Forms.DataGridView dgvVictims;
        private System.Windows.Forms.Button btnClearVictim;
        private System.Windows.Forms.Button btnDeleteVictim;
        private System.Windows.Forms.Button btnUpdateVictim;
        private System.Windows.Forms.Button btnAddVictim;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtSEverity;
        private System.Windows.Forms.TextBox txtAffectedDisaster;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.TextBox txtVictimName;
        private System.Windows.Forms.Label lblVictimStatus;
        private System.Windows.Forms.Label lblAffectedDisaster;
        private System.Windows.Forms.Label lblVictimLocation;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.Label lblVictimName;
        private System.Windows.Forms.Label lblVictimHeading;
    }
}