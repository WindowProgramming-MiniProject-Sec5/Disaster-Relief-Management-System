namespace form1
{
    partial class AgencyForm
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
            this.lblResourceAgencies = new System.Windows.Forms.Label();
            this.btnSearchAgency = new System.Windows.Forms.Button();
            this.txtSearchAgency = new System.Windows.Forms.TextBox();
            this.lblSearchAgency = new System.Windows.Forms.Label();
            this.dgvAgencies = new System.Windows.Forms.DataGridView();
            this.btnClearAgency = new System.Windows.Forms.Button();
            this.btnDeleteAgency = new System.Windows.Forms.Button();
            this.btnUpdateAgency = new System.Windows.Forms.Button();
            this.btnAddAgency = new System.Windows.Forms.Button();
            this.txtAreaOperation = new System.Windows.Forms.TextBox();
            this.lblAreaOperation = new System.Windows.Forms.Label();
            this.txtEmailAddress = new System.Windows.Forms.TextBox();
            this.txtPhoneNUmber = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtRepresentativePerson = new System.Windows.Forms.TextBox();
            this.txtAgencyName = new System.Windows.Forms.TextBox();
            this.lblEmailAddress = new System.Windows.Forms.Label();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblRepresentativePerson = new System.Windows.Forms.Label();
            this.lblAgencyName = new System.Windows.Forms.Label();
            this.lblAgencyHeading = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgencies)).BeginInit();
            this.SuspendLayout();
            // 
            // lblResourceAgencies
            // 
            this.lblResourceAgencies.AutoSize = true;
            this.lblResourceAgencies.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResourceAgencies.Location = new System.Drawing.Point(69, 432);
            this.lblResourceAgencies.Name = "lblResourceAgencies";
            this.lblResourceAgencies.Size = new System.Drawing.Size(204, 28);
            this.lblResourceAgencies.TabIndex = 87;
            this.lblResourceAgencies.Text = "Registered Agencies";
            // 
            // btnSearchAgency
            // 
            this.btnSearchAgency.BackColor = System.Drawing.Color.Azure;
            this.btnSearchAgency.Location = new System.Drawing.Point(805, 376);
            this.btnSearchAgency.Name = "btnSearchAgency";
            this.btnSearchAgency.Size = new System.Drawing.Size(100, 35);
            this.btnSearchAgency.TabIndex = 86;
            this.btnSearchAgency.Text = "Search";
            this.btnSearchAgency.UseVisualStyleBackColor = false;
            // 
            // txtSearchAgency
            // 
            this.txtSearchAgency.Location = new System.Drawing.Point(154, 381);
            this.txtSearchAgency.Name = "txtSearchAgency";
            this.txtSearchAgency.Size = new System.Drawing.Size(624, 26);
            this.txtSearchAgency.TabIndex = 85;
            // 
            // lblSearchAgency
            // 
            this.lblSearchAgency.AutoSize = true;
            this.lblSearchAgency.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchAgency.Location = new System.Drawing.Point(69, 381);
            this.lblSearchAgency.Name = "lblSearchAgency";
            this.lblSearchAgency.Size = new System.Drawing.Size(79, 22);
            this.lblSearchAgency.TabIndex = 84;
            this.lblSearchAgency.Text = "Search:";
            // 
            // dgvAgencies
            // 
            this.dgvAgencies.AllowUserToAddRows = false;
            this.dgvAgencies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAgencies.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvAgencies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAgencies.Location = new System.Drawing.Point(63, 466);
            this.dgvAgencies.MultiSelect = false;
            this.dgvAgencies.Name = "dgvAgencies";
            this.dgvAgencies.ReadOnly = true;
            this.dgvAgencies.RowHeadersWidth = 62;
            this.dgvAgencies.RowTemplate.Height = 28;
            this.dgvAgencies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAgencies.Size = new System.Drawing.Size(1061, 211);
            this.dgvAgencies.TabIndex = 83;
            // 
            // btnClearAgency
            // 
            this.btnClearAgency.BackColor = System.Drawing.Color.DimGray;
            this.btnClearAgency.Location = new System.Drawing.Point(839, 331);
            this.btnClearAgency.Name = "btnClearAgency";
            this.btnClearAgency.Size = new System.Drawing.Size(100, 35);
            this.btnClearAgency.TabIndex = 82;
            this.btnClearAgency.Text = "Clear";
            this.btnClearAgency.UseVisualStyleBackColor = false;
            this.btnClearAgency.Click += new System.EventHandler(this.btnClearAgency_Click);
            // 
            // btnDeleteAgency
            // 
            this.btnDeleteAgency.BackColor = System.Drawing.Color.OrangeRed;
            this.btnDeleteAgency.Location = new System.Drawing.Point(648, 331);
            this.btnDeleteAgency.Name = "btnDeleteAgency";
            this.btnDeleteAgency.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteAgency.TabIndex = 81;
            this.btnDeleteAgency.Text = "Delete";
            this.btnDeleteAgency.UseVisualStyleBackColor = false;
            this.btnDeleteAgency.Click += new System.EventHandler(this.btnDeleteAgency_Click);
            // 
            // btnUpdateAgency
            // 
            this.btnUpdateAgency.BackColor = System.Drawing.Color.Teal;
            this.btnUpdateAgency.Location = new System.Drawing.Point(443, 331);
            this.btnUpdateAgency.Name = "btnUpdateAgency";
            this.btnUpdateAgency.Size = new System.Drawing.Size(100, 35);
            this.btnUpdateAgency.TabIndex = 80;
            this.btnUpdateAgency.Text = "Update";
            this.btnUpdateAgency.UseVisualStyleBackColor = false;
            // 
            // btnAddAgency
            // 
            this.btnAddAgency.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnAddAgency.Location = new System.Drawing.Point(230, 331);
            this.btnAddAgency.Name = "btnAddAgency";
            this.btnAddAgency.Size = new System.Drawing.Size(100, 35);
            this.btnAddAgency.TabIndex = 79;
            this.btnAddAgency.Text = "Add";
            this.btnAddAgency.UseVisualStyleBackColor = false;
            // 
            // txtAreaOperation
            // 
            this.txtAreaOperation.Location = new System.Drawing.Point(839, 215);
            this.txtAreaOperation.Multiline = true;
            this.txtAreaOperation.Name = "txtAreaOperation";
            this.txtAreaOperation.Size = new System.Drawing.Size(250, 80);
            this.txtAreaOperation.TabIndex = 78;
            // 
            // lblAreaOperation
            // 
            this.lblAreaOperation.AutoSize = true;
            this.lblAreaOperation.Location = new System.Drawing.Point(659, 215);
            this.lblAreaOperation.Name = "lblAreaOperation";
            this.lblAreaOperation.Size = new System.Drawing.Size(135, 20);
            this.lblAreaOperation.TabIndex = 77;
            this.lblAreaOperation.Text = "Area of Operation";
            // 
            // txtEmailAddress
            // 
            this.txtEmailAddress.Location = new System.Drawing.Point(239, 228);
            this.txtEmailAddress.Name = "txtEmailAddress";
            this.txtEmailAddress.Size = new System.Drawing.Size(250, 26);
            this.txtEmailAddress.TabIndex = 76;
            // 
            // txtPhoneNUmber
            // 
            this.txtPhoneNUmber.Location = new System.Drawing.Point(839, 152);
            this.txtPhoneNUmber.Name = "txtPhoneNUmber";
            this.txtPhoneNUmber.Size = new System.Drawing.Size(250, 26);
            this.txtPhoneNUmber.TabIndex = 75;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(239, 167);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(250, 26);
            this.txtAddress.TabIndex = 74;
            // 
            // txtRepresentativePerson
            // 
            this.txtRepresentativePerson.Location = new System.Drawing.Point(839, 103);
            this.txtRepresentativePerson.Name = "txtRepresentativePerson";
            this.txtRepresentativePerson.Size = new System.Drawing.Size(250, 26);
            this.txtRepresentativePerson.TabIndex = 73;
            // 
            // txtAgencyName
            // 
            this.txtAgencyName.Location = new System.Drawing.Point(239, 103);
            this.txtAgencyName.Name = "txtAgencyName";
            this.txtAgencyName.Size = new System.Drawing.Size(250, 26);
            this.txtAgencyName.TabIndex = 72;
            // 
            // lblEmailAddress
            // 
            this.lblEmailAddress.AutoSize = true;
            this.lblEmailAddress.Location = new System.Drawing.Point(55, 228);
            this.lblEmailAddress.Name = "lblEmailAddress";
            this.lblEmailAddress.Size = new System.Drawing.Size(111, 20);
            this.lblEmailAddress.TabIndex = 71;
            this.lblEmailAddress.Text = "Email Address";
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Location = new System.Drawing.Point(659, 158);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(115, 20);
            this.lblPhoneNumber.TabIndex = 70;
            this.lblPhoneNumber.Text = "Phone Number";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(55, 167);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(68, 20);
            this.lblAddress.TabIndex = 69;
            this.lblAddress.Text = "Address";
            // 
            // lblRepresentativePerson
            // 
            this.lblRepresentativePerson.AutoSize = true;
            this.lblRepresentativePerson.Location = new System.Drawing.Point(659, 103);
            this.lblRepresentativePerson.Name = "lblRepresentativePerson";
            this.lblRepresentativePerson.Size = new System.Drawing.Size(166, 20);
            this.lblRepresentativePerson.TabIndex = 68;
            this.lblRepresentativePerson.Text = "Represenative Person";
            // 
            // lblAgencyName
            // 
            this.lblAgencyName.AutoSize = true;
            this.lblAgencyName.Location = new System.Drawing.Point(55, 103);
            this.lblAgencyName.Name = "lblAgencyName";
            this.lblAgencyName.Size = new System.Drawing.Size(108, 20);
            this.lblAgencyName.TabIndex = 67;
            this.lblAgencyName.Text = "Agency Name";
            // 
            // lblAgencyHeading
            // 
            this.lblAgencyHeading.AutoSize = true;
            this.lblAgencyHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAgencyHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblAgencyHeading.Location = new System.Drawing.Point(55, 18);
            this.lblAgencyHeading.Name = "lblAgencyHeading";
            this.lblAgencyHeading.Size = new System.Drawing.Size(377, 48);
            this.lblAgencyHeading.TabIndex = 66;
            this.lblAgencyHeading.Text = "Agency Management";
            // 
            // AgencyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 694);
            this.Controls.Add(this.lblResourceAgencies);
            this.Controls.Add(this.btnSearchAgency);
            this.Controls.Add(this.txtSearchAgency);
            this.Controls.Add(this.lblSearchAgency);
            this.Controls.Add(this.dgvAgencies);
            this.Controls.Add(this.btnClearAgency);
            this.Controls.Add(this.btnDeleteAgency);
            this.Controls.Add(this.btnUpdateAgency);
            this.Controls.Add(this.btnAddAgency);
            this.Controls.Add(this.txtAreaOperation);
            this.Controls.Add(this.lblAreaOperation);
            this.Controls.Add(this.txtEmailAddress);
            this.Controls.Add(this.txtPhoneNUmber);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtRepresentativePerson);
            this.Controls.Add(this.txtAgencyName);
            this.Controls.Add(this.lblEmailAddress);
            this.Controls.Add(this.lblPhoneNumber);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.lblRepresentativePerson);
            this.Controls.Add(this.lblAgencyName);
            this.Controls.Add(this.lblAgencyHeading);
            this.Name = "AgencyForm";
            this.Text = "AgencyForm";
            this.Load += new System.EventHandler(this.AgencyForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgencies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblResourceAgencies;
        private System.Windows.Forms.Button btnSearchAgency;
        private System.Windows.Forms.TextBox txtSearchAgency;
        private System.Windows.Forms.Label lblSearchAgency;
        private System.Windows.Forms.DataGridView dgvAgencies;
        private System.Windows.Forms.Button btnClearAgency;
        private System.Windows.Forms.Button btnDeleteAgency;
        private System.Windows.Forms.Button btnUpdateAgency;
        private System.Windows.Forms.Button btnAddAgency;
        private System.Windows.Forms.TextBox txtAreaOperation;
        private System.Windows.Forms.Label lblAreaOperation;
        private System.Windows.Forms.TextBox txtEmailAddress;
        private System.Windows.Forms.TextBox txtPhoneNUmber;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtRepresentativePerson;
        private System.Windows.Forms.TextBox txtAgencyName;
        private System.Windows.Forms.Label lblEmailAddress;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblRepresentativePerson;
        private System.Windows.Forms.Label lblAgencyName;
        private System.Windows.Forms.Label lblAgencyHeading;
    }
}