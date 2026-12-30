namespace form1
{
    partial class ResourceForm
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
            this.lblResourceRecords = new System.Windows.Forms.Label();
            this.btnSearchResource = new System.Windows.Forms.Button();
            this.txtSearchResource = new System.Windows.Forms.TextBox();
            this.lblSearchResource = new System.Windows.Forms.Label();
            this.dgvResources = new System.Windows.Forms.DataGridView();
            this.btnClearResource = new System.Windows.Forms.Button();
            this.btnDeleteResource = new System.Windows.Forms.Button();
            this.btnUpdateResource = new System.Windows.Forms.Button();
            this.btnAddResource = new System.Windows.Forms.Button();
            this.txtResourceDescription = new System.Windows.Forms.TextBox();
            this.lblResourceDescription = new System.Windows.Forms.Label();
            this.txtResourceStatus = new System.Windows.Forms.TextBox();
            this.txtResourceLocation = new System.Windows.Forms.TextBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtResourceType = new System.Windows.Forms.TextBox();
            this.txtResourceName = new System.Windows.Forms.TextBox();
            this.lblResourceStatus = new System.Windows.Forms.Label();
            this.lblResourceLocation = new System.Windows.Forms.Label();
            this.lblQuantitiy = new System.Windows.Forms.Label();
            this.lblResourceType = new System.Windows.Forms.Label();
            this.lblResourceName = new System.Windows.Forms.Label();
            this.lblResourceHeading = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResources)).BeginInit();
            this.SuspendLayout();
            // 
            // lblResourceRecords
            // 
            this.lblResourceRecords.AutoSize = true;
            this.lblResourceRecords.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResourceRecords.Location = new System.Drawing.Point(69, 432);
            this.lblResourceRecords.Name = "lblResourceRecords";
            this.lblResourceRecords.Size = new System.Drawing.Size(214, 28);
            this.lblResourceRecords.TabIndex = 65;
            this.lblResourceRecords.Text = "Registered Resources";
            // 
            // btnSearchResource
            // 
            this.btnSearchResource.BackColor = System.Drawing.Color.Azure;
            this.btnSearchResource.Location = new System.Drawing.Point(805, 376);
            this.btnSearchResource.Name = "btnSearchResource";
            this.btnSearchResource.Size = new System.Drawing.Size(100, 35);
            this.btnSearchResource.TabIndex = 64;
            this.btnSearchResource.Text = "Search";
            this.btnSearchResource.UseVisualStyleBackColor = false;
            // 
            // txtSearchResource
            // 
            this.txtSearchResource.Location = new System.Drawing.Point(154, 381);
            this.txtSearchResource.Name = "txtSearchResource";
            this.txtSearchResource.Size = new System.Drawing.Size(624, 26);
            this.txtSearchResource.TabIndex = 63;
            // 
            // lblSearchResource
            // 
            this.lblSearchResource.AutoSize = true;
            this.lblSearchResource.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchResource.Location = new System.Drawing.Point(69, 381);
            this.lblSearchResource.Name = "lblSearchResource";
            this.lblSearchResource.Size = new System.Drawing.Size(79, 22);
            this.lblSearchResource.TabIndex = 62;
            this.lblSearchResource.Text = "Search:";
            // 
            // dgvResources
            // 
            this.dgvResources.AllowUserToAddRows = false;
            this.dgvResources.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResources.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvResources.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResources.Location = new System.Drawing.Point(63, 466);
            this.dgvResources.MultiSelect = false;
            this.dgvResources.Name = "dgvResources";
            this.dgvResources.ReadOnly = true;
            this.dgvResources.RowHeadersWidth = 62;
            this.dgvResources.RowTemplate.Height = 28;
            this.dgvResources.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResources.Size = new System.Drawing.Size(1061, 211);
            this.dgvResources.TabIndex = 61;
            // 
            // btnClearResource
            // 
            this.btnClearResource.BackColor = System.Drawing.Color.DimGray;
            this.btnClearResource.Location = new System.Drawing.Point(839, 331);
            this.btnClearResource.Name = "btnClearResource";
            this.btnClearResource.Size = new System.Drawing.Size(100, 35);
            this.btnClearResource.TabIndex = 60;
            this.btnClearResource.Text = "Clear";
            this.btnClearResource.UseVisualStyleBackColor = false;
            // 
            // btnDeleteResource
            // 
            this.btnDeleteResource.BackColor = System.Drawing.Color.OrangeRed;
            this.btnDeleteResource.Location = new System.Drawing.Point(648, 331);
            this.btnDeleteResource.Name = "btnDeleteResource";
            this.btnDeleteResource.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteResource.TabIndex = 59;
            this.btnDeleteResource.Text = "Delete";
            this.btnDeleteResource.UseVisualStyleBackColor = false;
            // 
            // btnUpdateResource
            // 
            this.btnUpdateResource.BackColor = System.Drawing.Color.Teal;
            this.btnUpdateResource.Location = new System.Drawing.Point(443, 331);
            this.btnUpdateResource.Name = "btnUpdateResource";
            this.btnUpdateResource.Size = new System.Drawing.Size(100, 35);
            this.btnUpdateResource.TabIndex = 58;
            this.btnUpdateResource.Text = "Update";
            this.btnUpdateResource.UseVisualStyleBackColor = false;
            // 
            // btnAddResource
            // 
            this.btnAddResource.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnAddResource.Location = new System.Drawing.Point(230, 331);
            this.btnAddResource.Name = "btnAddResource";
            this.btnAddResource.Size = new System.Drawing.Size(100, 35);
            this.btnAddResource.TabIndex = 57;
            this.btnAddResource.Text = "Add";
            this.btnAddResource.UseVisualStyleBackColor = false;
            // 
            // txtResourceDescription
            // 
            this.txtResourceDescription.Location = new System.Drawing.Point(839, 215);
            this.txtResourceDescription.Multiline = true;
            this.txtResourceDescription.Name = "txtResourceDescription";
            this.txtResourceDescription.Size = new System.Drawing.Size(250, 80);
            this.txtResourceDescription.TabIndex = 56;
            // 
            // lblResourceDescription
            // 
            this.lblResourceDescription.AutoSize = true;
            this.lblResourceDescription.Location = new System.Drawing.Point(659, 215);
            this.lblResourceDescription.Name = "lblResourceDescription";
            this.lblResourceDescription.Size = new System.Drawing.Size(89, 20);
            this.lblResourceDescription.TabIndex = 55;
            this.lblResourceDescription.Text = "Description";
            // 
            // txtResourceStatus
            // 
            this.txtResourceStatus.Location = new System.Drawing.Point(239, 228);
            this.txtResourceStatus.Name = "txtResourceStatus";
            this.txtResourceStatus.Size = new System.Drawing.Size(250, 26);
            this.txtResourceStatus.TabIndex = 54;
            // 
            // txtResourceLocation
            // 
            this.txtResourceLocation.Location = new System.Drawing.Point(839, 152);
            this.txtResourceLocation.Name = "txtResourceLocation";
            this.txtResourceLocation.Size = new System.Drawing.Size(250, 26);
            this.txtResourceLocation.TabIndex = 53;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(239, 167);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(250, 26);
            this.txtQuantity.TabIndex = 52;
            // 
            // txtResourceType
            // 
            this.txtResourceType.Location = new System.Drawing.Point(839, 103);
            this.txtResourceType.Name = "txtResourceType";
            this.txtResourceType.Size = new System.Drawing.Size(250, 26);
            this.txtResourceType.TabIndex = 51;
            // 
            // txtResourceName
            // 
            this.txtResourceName.Location = new System.Drawing.Point(239, 103);
            this.txtResourceName.Name = "txtResourceName";
            this.txtResourceName.Size = new System.Drawing.Size(250, 26);
            this.txtResourceName.TabIndex = 50;
            // 
            // lblResourceStatus
            // 
            this.lblResourceStatus.AutoSize = true;
            this.lblResourceStatus.Location = new System.Drawing.Point(55, 228);
            this.lblResourceStatus.Name = "lblResourceStatus";
            this.lblResourceStatus.Size = new System.Drawing.Size(129, 20);
            this.lblResourceStatus.TabIndex = 49;
            this.lblResourceStatus.Text = "Resource Status";
            // 
            // lblResourceLocation
            // 
            this.lblResourceLocation.AutoSize = true;
            this.lblResourceLocation.Location = new System.Drawing.Point(659, 158);
            this.lblResourceLocation.Name = "lblResourceLocation";
            this.lblResourceLocation.Size = new System.Drawing.Size(143, 20);
            this.lblResourceLocation.TabIndex = 48;
            this.lblResourceLocation.Text = "Resource Location";
            // 
            // lblQuantitiy
            // 
            this.lblQuantitiy.AutoSize = true;
            this.lblQuantitiy.Location = new System.Drawing.Point(55, 167);
            this.lblQuantitiy.Name = "lblQuantitiy";
            this.lblQuantitiy.Size = new System.Drawing.Size(68, 20);
            this.lblQuantitiy.TabIndex = 47;
            this.lblQuantitiy.Text = "Quantity";
            // 
            // lblResourceType
            // 
            this.lblResourceType.AutoSize = true;
            this.lblResourceType.Location = new System.Drawing.Point(659, 103);
            this.lblResourceType.Name = "lblResourceType";
            this.lblResourceType.Size = new System.Drawing.Size(116, 20);
            this.lblResourceType.TabIndex = 46;
            this.lblResourceType.Text = "Resource Type";
            // 
            // lblResourceName
            // 
            this.lblResourceName.AutoSize = true;
            this.lblResourceName.Location = new System.Drawing.Point(55, 103);
            this.lblResourceName.Name = "lblResourceName";
            this.lblResourceName.Size = new System.Drawing.Size(124, 20);
            this.lblResourceName.TabIndex = 45;
            this.lblResourceName.Text = "Resource Name";
            // 
            // lblResourceHeading
            // 
            this.lblResourceHeading.AutoSize = true;
            this.lblResourceHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResourceHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblResourceHeading.Location = new System.Drawing.Point(55, 18);
            this.lblResourceHeading.Name = "lblResourceHeading";
            this.lblResourceHeading.Size = new System.Drawing.Size(405, 48);
            this.lblResourceHeading.TabIndex = 44;
            this.lblResourceHeading.Text = "Resource Management";
            // 
            // ResourceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 694);
            this.Controls.Add(this.lblResourceRecords);
            this.Controls.Add(this.btnSearchResource);
            this.Controls.Add(this.txtSearchResource);
            this.Controls.Add(this.lblSearchResource);
            this.Controls.Add(this.dgvResources);
            this.Controls.Add(this.btnClearResource);
            this.Controls.Add(this.btnDeleteResource);
            this.Controls.Add(this.btnUpdateResource);
            this.Controls.Add(this.btnAddResource);
            this.Controls.Add(this.txtResourceDescription);
            this.Controls.Add(this.lblResourceDescription);
            this.Controls.Add(this.txtResourceStatus);
            this.Controls.Add(this.txtResourceLocation);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.txtResourceType);
            this.Controls.Add(this.txtResourceName);
            this.Controls.Add(this.lblResourceStatus);
            this.Controls.Add(this.lblResourceLocation);
            this.Controls.Add(this.lblQuantitiy);
            this.Controls.Add(this.lblResourceType);
            this.Controls.Add(this.lblResourceName);
            this.Controls.Add(this.lblResourceHeading);
            this.Name = "ResourceForm";
            this.Text = "ResourceForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvResources)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblResourceRecords;
        private System.Windows.Forms.Button btnSearchResource;
        private System.Windows.Forms.TextBox txtSearchResource;
        private System.Windows.Forms.Label lblSearchResource;
        private System.Windows.Forms.DataGridView dgvResources;
        private System.Windows.Forms.Button btnClearResource;
        private System.Windows.Forms.Button btnDeleteResource;
        private System.Windows.Forms.Button btnUpdateResource;
        private System.Windows.Forms.Button btnAddResource;
        private System.Windows.Forms.TextBox txtResourceDescription;
        private System.Windows.Forms.Label lblResourceDescription;
        private System.Windows.Forms.TextBox txtResourceStatus;
        private System.Windows.Forms.TextBox txtResourceLocation;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtResourceType;
        private System.Windows.Forms.TextBox txtResourceName;
        private System.Windows.Forms.Label lblResourceStatus;
        private System.Windows.Forms.Label lblResourceLocation;
        private System.Windows.Forms.Label lblQuantitiy;
        private System.Windows.Forms.Label lblResourceType;
        private System.Windows.Forms.Label lblResourceName;
        private System.Windows.Forms.Label lblResourceHeading;
    }
}