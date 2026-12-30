namespace form1
{
    partial class ReliefRequestForm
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
            this.lblRequestRecords = new System.Windows.Forms.Label();
            this.btnSearchRequest = new System.Windows.Forms.Button();
            this.txtSearchRequest = new System.Windows.Forms.TextBox();
            this.lblSearchRequest = new System.Windows.Forms.Label();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.btnClearRequest = new System.Windows.Forms.Button();
            this.btnDeleteRequest = new System.Windows.Forms.Button();
            this.btnUpdateRequest = new System.Windows.Forms.Button();
            this.btnAddRequest = new System.Windows.Forms.Button();
            this.txtRequestDeatils = new System.Windows.Forms.TextBox();
            this.lblRequestDeatils = new System.Windows.Forms.Label();
            this.txtRequestStatus = new System.Windows.Forms.TextBox();
            this.txtRequestLocation = new System.Windows.Forms.TextBox();
            this.txtRequestDate = new System.Windows.Forms.TextBox();
            this.txtRequestType = new System.Windows.Forms.TextBox();
            this.txtVictimName = new System.Windows.Forms.TextBox();
            this.lblRequestStatus = new System.Windows.Forms.Label();
            this.lblRequestLocation = new System.Windows.Forms.Label();
            this.lblRequestDate = new System.Windows.Forms.Label();
            this.lblRequestType = new System.Windows.Forms.Label();
            this.lblVictimName = new System.Windows.Forms.Label();
            this.lblRequestHeading = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRequestRecords
            // 
            this.lblRequestRecords.AutoSize = true;
            this.lblRequestRecords.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestRecords.Location = new System.Drawing.Point(69, 432);
            this.lblRequestRecords.Name = "lblRequestRecords";
            this.lblRequestRecords.Size = new System.Drawing.Size(204, 28);
            this.lblRequestRecords.TabIndex = 65;
            this.lblRequestRecords.Text = "Registered Requests";
            // 
            // btnSearchRequest
            // 
            this.btnSearchRequest.BackColor = System.Drawing.Color.Azure;
            this.btnSearchRequest.Location = new System.Drawing.Point(805, 376);
            this.btnSearchRequest.Name = "btnSearchRequest";
            this.btnSearchRequest.Size = new System.Drawing.Size(100, 35);
            this.btnSearchRequest.TabIndex = 64;
            this.btnSearchRequest.Text = "Search";
            this.btnSearchRequest.UseVisualStyleBackColor = false;
            // 
            // txtSearchRequest
            // 
            this.txtSearchRequest.Location = new System.Drawing.Point(154, 381);
            this.txtSearchRequest.Name = "txtSearchRequest";
            this.txtSearchRequest.Size = new System.Drawing.Size(624, 26);
            this.txtSearchRequest.TabIndex = 63;
            // 
            // lblSearchRequest
            // 
            this.lblSearchRequest.AutoSize = true;
            this.lblSearchRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchRequest.Location = new System.Drawing.Point(69, 381);
            this.lblSearchRequest.Name = "lblSearchRequest";
            this.lblSearchRequest.Size = new System.Drawing.Size(79, 22);
            this.lblSearchRequest.TabIndex = 62;
            this.lblSearchRequest.Text = "Search:";
            // 
            // dgvRequests
            // 
            this.dgvRequests.AllowUserToAddRows = false;
            this.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequests.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequests.Location = new System.Drawing.Point(63, 466);
            this.dgvRequests.MultiSelect = false;
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.ReadOnly = true;
            this.dgvRequests.RowHeadersWidth = 62;
            this.dgvRequests.RowTemplate.Height = 28;
            this.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.Size = new System.Drawing.Size(1061, 211);
            this.dgvRequests.TabIndex = 61;
            // 
            // btnClearRequest
            // 
            this.btnClearRequest.BackColor = System.Drawing.Color.DimGray;
            this.btnClearRequest.Location = new System.Drawing.Point(839, 331);
            this.btnClearRequest.Name = "btnClearRequest";
            this.btnClearRequest.Size = new System.Drawing.Size(100, 35);
            this.btnClearRequest.TabIndex = 60;
            this.btnClearRequest.Text = "Clear";
            this.btnClearRequest.UseVisualStyleBackColor = false;
            this.btnClearRequest.Click += new System.EventHandler(this.btnClearRequest_Click);
            // 
            // btnDeleteRequest
            // 
            this.btnDeleteRequest.BackColor = System.Drawing.Color.OrangeRed;
            this.btnDeleteRequest.Location = new System.Drawing.Point(648, 331);
            this.btnDeleteRequest.Name = "btnDeleteRequest";
            this.btnDeleteRequest.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteRequest.TabIndex = 59;
            this.btnDeleteRequest.Text = "Delete";
            this.btnDeleteRequest.UseVisualStyleBackColor = false;
            this.btnDeleteRequest.Click += new System.EventHandler(this.btnDeleteRequest_Click);
            // 
            // btnUpdateRequest
            // 
            this.btnUpdateRequest.BackColor = System.Drawing.Color.Teal;
            this.btnUpdateRequest.Location = new System.Drawing.Point(443, 331);
            this.btnUpdateRequest.Name = "btnUpdateRequest";
            this.btnUpdateRequest.Size = new System.Drawing.Size(100, 35);
            this.btnUpdateRequest.TabIndex = 58;
            this.btnUpdateRequest.Text = "Update";
            this.btnUpdateRequest.UseVisualStyleBackColor = false;
            // 
            // btnAddRequest
            // 
            this.btnAddRequest.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnAddRequest.Location = new System.Drawing.Point(230, 331);
            this.btnAddRequest.Name = "btnAddRequest";
            this.btnAddRequest.Size = new System.Drawing.Size(100, 35);
            this.btnAddRequest.TabIndex = 57;
            this.btnAddRequest.Text = "Add";
            this.btnAddRequest.UseVisualStyleBackColor = false;
            // 
            // txtRequestDeatils
            // 
            this.txtRequestDeatils.Location = new System.Drawing.Point(839, 215);
            this.txtRequestDeatils.Multiline = true;
            this.txtRequestDeatils.Name = "txtRequestDeatils";
            this.txtRequestDeatils.Size = new System.Drawing.Size(250, 80);
            this.txtRequestDeatils.TabIndex = 56;
            // 
            // lblRequestDeatils
            // 
            this.lblRequestDeatils.AutoSize = true;
            this.lblRequestDeatils.Location = new System.Drawing.Point(659, 215);
            this.lblRequestDeatils.Name = "lblRequestDeatils";
            this.lblRequestDeatils.Size = new System.Drawing.Size(123, 20);
            this.lblRequestDeatils.TabIndex = 55;
            this.lblRequestDeatils.Text = "Request Details";
            // 
            // txtRequestStatus
            // 
            this.txtRequestStatus.Location = new System.Drawing.Point(239, 228);
            this.txtRequestStatus.Name = "txtRequestStatus";
            this.txtRequestStatus.Size = new System.Drawing.Size(250, 26);
            this.txtRequestStatus.TabIndex = 54;
            // 
            // txtRequestLocation
            // 
            this.txtRequestLocation.Location = new System.Drawing.Point(839, 152);
            this.txtRequestLocation.Name = "txtRequestLocation";
            this.txtRequestLocation.Size = new System.Drawing.Size(250, 26);
            this.txtRequestLocation.TabIndex = 53;
            // 
            // txtRequestDate
            // 
            this.txtRequestDate.Location = new System.Drawing.Point(239, 167);
            this.txtRequestDate.Name = "txtRequestDate";
            this.txtRequestDate.Size = new System.Drawing.Size(250, 26);
            this.txtRequestDate.TabIndex = 52;
            // 
            // txtRequestType
            // 
            this.txtRequestType.Location = new System.Drawing.Point(839, 103);
            this.txtRequestType.Name = "txtRequestType";
            this.txtRequestType.Size = new System.Drawing.Size(250, 26);
            this.txtRequestType.TabIndex = 51;
            // 
            // txtVictimName
            // 
            this.txtVictimName.Location = new System.Drawing.Point(239, 103);
            this.txtVictimName.Name = "txtVictimName";
            this.txtVictimName.Size = new System.Drawing.Size(250, 26);
            this.txtVictimName.TabIndex = 50;
            // 
            // lblRequestStatus
            // 
            this.lblRequestStatus.AutoSize = true;
            this.lblRequestStatus.Location = new System.Drawing.Point(55, 228);
            this.lblRequestStatus.Name = "lblRequestStatus";
            this.lblRequestStatus.Size = new System.Drawing.Size(121, 20);
            this.lblRequestStatus.TabIndex = 49;
            this.lblRequestStatus.Text = "Request Status";
            // 
            // lblRequestLocation
            // 
            this.lblRequestLocation.AutoSize = true;
            this.lblRequestLocation.Location = new System.Drawing.Point(659, 158);
            this.lblRequestLocation.Name = "lblRequestLocation";
            this.lblRequestLocation.Size = new System.Drawing.Size(135, 20);
            this.lblRequestLocation.TabIndex = 48;
            this.lblRequestLocation.Text = "Request Location";
            // 
            // lblRequestDate
            // 
            this.lblRequestDate.AutoSize = true;
            this.lblRequestDate.Location = new System.Drawing.Point(55, 167);
            this.lblRequestDate.Name = "lblRequestDate";
            this.lblRequestDate.Size = new System.Drawing.Size(109, 20);
            this.lblRequestDate.TabIndex = 47;
            this.lblRequestDate.Text = "Request Date";
            // 
            // lblRequestType
            // 
            this.lblRequestType.AutoSize = true;
            this.lblRequestType.Location = new System.Drawing.Point(659, 103);
            this.lblRequestType.Name = "lblRequestType";
            this.lblRequestType.Size = new System.Drawing.Size(108, 20);
            this.lblRequestType.TabIndex = 46;
            this.lblRequestType.Text = "Request Type";
            // 
            // lblVictimName
            // 
            this.lblVictimName.AutoSize = true;
            this.lblVictimName.Location = new System.Drawing.Point(55, 103);
            this.lblVictimName.Name = "lblVictimName";
            this.lblVictimName.Size = new System.Drawing.Size(98, 20);
            this.lblVictimName.TabIndex = 45;
            this.lblVictimName.Text = "Victim Name";
            // 
            // lblRequestHeading
            // 
            this.lblRequestHeading.AutoSize = true;
            this.lblRequestHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblRequestHeading.Location = new System.Drawing.Point(55, 18);
            this.lblRequestHeading.Name = "lblRequestHeading";
            this.lblRequestHeading.Size = new System.Drawing.Size(388, 48);
            this.lblRequestHeading.TabIndex = 44;
            this.lblRequestHeading.Text = "Request Management";
            // 
            // ReliefRequestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 694);
            this.Controls.Add(this.lblRequestRecords);
            this.Controls.Add(this.btnSearchRequest);
            this.Controls.Add(this.txtSearchRequest);
            this.Controls.Add(this.lblSearchRequest);
            this.Controls.Add(this.dgvRequests);
            this.Controls.Add(this.btnClearRequest);
            this.Controls.Add(this.btnDeleteRequest);
            this.Controls.Add(this.btnUpdateRequest);
            this.Controls.Add(this.btnAddRequest);
            this.Controls.Add(this.txtRequestDeatils);
            this.Controls.Add(this.lblRequestDeatils);
            this.Controls.Add(this.txtRequestStatus);
            this.Controls.Add(this.txtRequestLocation);
            this.Controls.Add(this.txtRequestDate);
            this.Controls.Add(this.txtRequestType);
            this.Controls.Add(this.txtVictimName);
            this.Controls.Add(this.lblRequestStatus);
            this.Controls.Add(this.lblRequestLocation);
            this.Controls.Add(this.lblRequestDate);
            this.Controls.Add(this.lblRequestType);
            this.Controls.Add(this.lblVictimName);
            this.Controls.Add(this.lblRequestHeading);
            this.Name = "ReliefRequestForm";
            this.Text = "ReliefRequestForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRequestRecords;
        private System.Windows.Forms.Button btnSearchRequest;
        private System.Windows.Forms.TextBox txtSearchRequest;
        private System.Windows.Forms.Label lblSearchRequest;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.Button btnClearRequest;
        private System.Windows.Forms.Button btnDeleteRequest;
        private System.Windows.Forms.Button btnUpdateRequest;
        private System.Windows.Forms.Button btnAddRequest;
        private System.Windows.Forms.TextBox txtRequestDeatils;
        private System.Windows.Forms.Label lblRequestDeatils;
        private System.Windows.Forms.TextBox txtRequestStatus;
        private System.Windows.Forms.TextBox txtRequestLocation;
        private System.Windows.Forms.TextBox txtRequestDate;
        private System.Windows.Forms.TextBox txtRequestType;
        private System.Windows.Forms.TextBox txtVictimName;
        private System.Windows.Forms.Label lblRequestStatus;
        private System.Windows.Forms.Label lblRequestLocation;
        private System.Windows.Forms.Label lblRequestDate;
        private System.Windows.Forms.Label lblRequestType;
        private System.Windows.Forms.Label lblVictimName;
        private System.Windows.Forms.Label lblRequestHeading;
    }
}