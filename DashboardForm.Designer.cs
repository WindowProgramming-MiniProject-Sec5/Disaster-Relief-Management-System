namespace form1
{
    partial class DashboardForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSystemTitle = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnTeams = new System.Windows.Forms.Button();
            this.btnAgencies = new System.Windows.Forms.Button();
            this.btnResources = new System.Windows.Forms.Button();
            this.btnRequests = new System.Windows.Forms.Button();
            this.btnVictims = new System.Windows.Forms.Button();
            this.btnDisasters = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.lstNotifications = new System.Windows.Forms.ListBox();
            this.lblNotifications = new System.Windows.Forms.Label();
            this.lstRecentAcivities = new System.Windows.Forms.ListBox();
            this.lblRecentActivities = new System.Windows.Forms.Label();
            this.pnlResourcesCard = new System.Windows.Forms.Panel();
            this.lblResourceCount = new System.Windows.Forms.Label();
            this.lblAvailableResources = new System.Windows.Forms.Label();
            this.pnlRequestCard = new System.Windows.Forms.Panel();
            this.lblRequestCount = new System.Windows.Forms.Label();
            this.lblPendingRequests = new System.Windows.Forms.Label();
            this.pnlVictimsCard = new System.Windows.Forms.Panel();
            this.lblVictimsCount = new System.Windows.Forms.Label();
            this.lblTotalVictims = new System.Windows.Forms.Label();
            this.pnlDisastersCard = new System.Windows.Forms.Panel();
            this.pnlDisasterCard = new System.Windows.Forms.Panel();
            this.lblDisasterCount = new System.Windows.Forms.Label();
            this.lblDisasterCard = new System.Windows.Forms.Label();
            this.lblDisastersCount = new System.Windows.Forms.Label();
            this.lnlTotalDisaters = new System.Windows.Forms.Label();
            this.lblDashboardHeading = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooterText = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlMainContent.SuspendLayout();
            this.pnlResourcesCard.SuspendLayout();
            this.pnlRequestCard.SuspendLayout();
            this.pnlVictimsCard.SuspendLayout();
            this.pnlDisastersCard.SuspendLayout();
            this.pnlDisasterCard.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlHeader.Controls.Add(this.lblSystemTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1924, 100);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSystemTitle
            // 
            this.lblSystemTitle.AutoSize = true;
            this.lblSystemTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSystemTitle.ForeColor = System.Drawing.Color.White;
            this.lblSystemTitle.Location = new System.Drawing.Point(3, 24);
            this.lblSystemTitle.Name = "lblSystemTitle";
            this.lblSystemTitle.Size = new System.Drawing.Size(489, 38);
            this.lblSystemTitle.TabIndex = 0;
            this.lblSystemTitle.Text = "Disaster Relief Management System";
            this.lblSystemTitle.Click += new System.EventHandler(this.lblSystemTitle_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnTeams);
            this.pnlSidebar.Controls.Add(this.btnAgencies);
            this.pnlSidebar.Controls.Add(this.btnResources);
            this.pnlSidebar.Controls.Add(this.btnRequests);
            this.pnlSidebar.Controls.Add(this.btnVictims);
            this.pnlSidebar.Controls.Add(this.btnDisasters);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 100);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 594);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 435);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 48);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnReports
            // 
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(0, 381);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(200, 48);
            this.btnReports.TabIndex = 7;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnTeams
            // 
            this.btnTeams.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTeams.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTeams.ForeColor = System.Drawing.Color.White;
            this.btnTeams.Location = new System.Drawing.Point(0, 327);
            this.btnTeams.Name = "btnTeams";
            this.btnTeams.Size = new System.Drawing.Size(200, 48);
            this.btnTeams.TabIndex = 6;
            this.btnTeams.Text = "Response Teams";
            this.btnTeams.UseVisualStyleBackColor = true;
            this.btnTeams.Click += new System.EventHandler(this.btnTeams_Click);
            // 
            // btnAgencies
            // 
            this.btnAgencies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgencies.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgencies.ForeColor = System.Drawing.Color.White;
            this.btnAgencies.Location = new System.Drawing.Point(0, 273);
            this.btnAgencies.Name = "btnAgencies";
            this.btnAgencies.Size = new System.Drawing.Size(200, 48);
            this.btnAgencies.TabIndex = 5;
            this.btnAgencies.Text = "Relief Agencies";
            this.btnAgencies.UseVisualStyleBackColor = true;
            this.btnAgencies.Click += new System.EventHandler(this.btnAgencies_Click);
            // 
            // btnResources
            // 
            this.btnResources.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResources.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResources.ForeColor = System.Drawing.Color.White;
            this.btnResources.Location = new System.Drawing.Point(-3, 219);
            this.btnResources.Name = "btnResources";
            this.btnResources.Size = new System.Drawing.Size(203, 52);
            this.btnResources.TabIndex = 4;
            this.btnResources.Text = "Resource Management";
            this.btnResources.UseVisualStyleBackColor = true;
            this.btnResources.Click += new System.EventHandler(this.btnResources_Click);
            // 
            // btnRequests
            // 
            this.btnRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRequests.ForeColor = System.Drawing.Color.White;
            this.btnRequests.Location = new System.Drawing.Point(0, 165);
            this.btnRequests.Name = "btnRequests";
            this.btnRequests.Size = new System.Drawing.Size(200, 48);
            this.btnRequests.TabIndex = 3;
            this.btnRequests.Text = "Relief Requests";
            this.btnRequests.UseVisualStyleBackColor = true;
            this.btnRequests.Click += new System.EventHandler(this.btnRequests_Click);
            // 
            // btnVictims
            // 
            this.btnVictims.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVictims.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVictims.ForeColor = System.Drawing.Color.White;
            this.btnVictims.Location = new System.Drawing.Point(0, 111);
            this.btnVictims.Name = "btnVictims";
            this.btnVictims.Size = new System.Drawing.Size(200, 48);
            this.btnVictims.TabIndex = 2;
            this.btnVictims.Text = "Victim Management";
            this.btnVictims.UseVisualStyleBackColor = true;
            this.btnVictims.Click += new System.EventHandler(this.btnVictims_Click);
            // 
            // btnDisasters
            // 
            this.btnDisasters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisasters.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisasters.ForeColor = System.Drawing.Color.White;
            this.btnDisasters.Location = new System.Drawing.Point(0, 57);
            this.btnDisasters.Name = "btnDisasters";
            this.btnDisasters.Size = new System.Drawing.Size(200, 48);
            this.btnDisasters.TabIndex = 1;
            this.btnDisasters.Text = "Disaster Management";
            this.btnDisasters.UseVisualStyleBackColor = true;
            this.btnDisasters.Click += new System.EventHandler(this.btnDisasters_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 6);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(200, 45);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.button1_Click);
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.Controls.Add(this.lstNotifications);
            this.pnlMainContent.Controls.Add(this.lblNotifications);
            this.pnlMainContent.Controls.Add(this.lstRecentAcivities);
            this.pnlMainContent.Controls.Add(this.lblRecentActivities);
            this.pnlMainContent.Controls.Add(this.pnlResourcesCard);
            this.pnlMainContent.Controls.Add(this.pnlRequestCard);
            this.pnlMainContent.Controls.Add(this.pnlVictimsCard);
            this.pnlMainContent.Controls.Add(this.pnlDisastersCard);
            this.pnlMainContent.Controls.Add(this.lblDashboardHeading);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(200, 100);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(1724, 594);
            this.pnlMainContent.TabIndex = 3;
            this.pnlMainContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMainContent_Paint);
            // 
            // lstNotifications
            // 
            this.lstNotifications.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstNotifications.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstNotifications.FormattingEnabled = true;
            this.lstNotifications.ItemHeight = 28;
            this.lstNotifications.Location = new System.Drawing.Point(559, 273);
            this.lstNotifications.Name = "lstNotifications";
            this.lstNotifications.Size = new System.Drawing.Size(410, 170);
            this.lstNotifications.TabIndex = 9;
            // 
            // lblNotifications
            // 
            this.lblNotifications.AutoSize = true;
            this.lblNotifications.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotifications.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblNotifications.Location = new System.Drawing.Point(551, 212);
            this.lblNotifications.Name = "lblNotifications";
            this.lblNotifications.Size = new System.Drawing.Size(238, 48);
            this.lblNotifications.TabIndex = 8;
            this.lblNotifications.Text = "Notifications";
            // 
            // lstRecentAcivities
            // 
            this.lstRecentAcivities.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstRecentAcivities.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstRecentAcivities.FormattingEnabled = true;
            this.lstRecentAcivities.ItemHeight = 28;
            this.lstRecentAcivities.Location = new System.Drawing.Point(14, 273);
            this.lstRecentAcivities.Name = "lstRecentAcivities";
            this.lstRecentAcivities.Size = new System.Drawing.Size(410, 170);
            this.lstRecentAcivities.TabIndex = 6;
            // 
            // lblRecentActivities
            // 
            this.lblRecentActivities.AutoSize = true;
            this.lblRecentActivities.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentActivities.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblRecentActivities.Location = new System.Drawing.Point(6, 212);
            this.lblRecentActivities.Name = "lblRecentActivities";
            this.lblRecentActivities.Size = new System.Drawing.Size(299, 48);
            this.lblRecentActivities.TabIndex = 5;
            this.lblRecentActivities.Text = "Recent Activities";
            // 
            // pnlResourcesCard
            // 
            this.pnlResourcesCard.BackColor = System.Drawing.Color.Coral;
            this.pnlResourcesCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResourcesCard.Controls.Add(this.lblResourceCount);
            this.pnlResourcesCard.Controls.Add(this.lblAvailableResources);
            this.pnlResourcesCard.Location = new System.Drawing.Point(792, 69);
            this.pnlResourcesCard.Name = "pnlResourcesCard";
            this.pnlResourcesCard.Size = new System.Drawing.Size(200, 100);
            this.pnlResourcesCard.TabIndex = 4;
            // 
            // lblResourceCount
            // 
            this.lblResourceCount.AutoSize = true;
            this.lblResourceCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResourceCount.Location = new System.Drawing.Point(55, 35);
            this.lblResourceCount.Name = "lblResourceCount";
            this.lblResourceCount.Size = new System.Drawing.Size(46, 54);
            this.lblResourceCount.TabIndex = 1;
            this.lblResourceCount.Text = "0";
            // 
            // lblAvailableResources
            // 
            this.lblAvailableResources.AutoSize = true;
            this.lblAvailableResources.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableResources.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblAvailableResources.Location = new System.Drawing.Point(3, 7);
            this.lblAvailableResources.Name = "lblAvailableResources";
            this.lblAvailableResources.Size = new System.Drawing.Size(201, 28);
            this.lblAvailableResources.TabIndex = 0;
            this.lblAvailableResources.Text = "Available Resources";
            // 
            // pnlRequestCard
            // 
            this.pnlRequestCard.BackColor = System.Drawing.Color.LightYellow;
            this.pnlRequestCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRequestCard.Controls.Add(this.lblRequestCount);
            this.pnlRequestCard.Controls.Add(this.lblPendingRequests);
            this.pnlRequestCard.Location = new System.Drawing.Point(529, 69);
            this.pnlRequestCard.Name = "pnlRequestCard";
            this.pnlRequestCard.Size = new System.Drawing.Size(200, 100);
            this.pnlRequestCard.TabIndex = 3;
            // 
            // lblRequestCount
            // 
            this.lblRequestCount.AutoSize = true;
            this.lblRequestCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestCount.Location = new System.Drawing.Point(55, 35);
            this.lblRequestCount.Name = "lblRequestCount";
            this.lblRequestCount.Size = new System.Drawing.Size(46, 54);
            this.lblRequestCount.TabIndex = 1;
            this.lblRequestCount.Text = "0";
            // 
            // lblPendingRequests
            // 
            this.lblPendingRequests.AutoSize = true;
            this.lblPendingRequests.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingRequests.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblPendingRequests.Location = new System.Drawing.Point(3, 7);
            this.lblPendingRequests.Name = "lblPendingRequests";
            this.lblPendingRequests.Size = new System.Drawing.Size(179, 28);
            this.lblPendingRequests.TabIndex = 0;
            this.lblPendingRequests.Text = "Pending Requests";
            // 
            // pnlVictimsCard
            // 
            this.pnlVictimsCard.BackColor = System.Drawing.Color.Honeydew;
            this.pnlVictimsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVictimsCard.Controls.Add(this.lblVictimsCount);
            this.pnlVictimsCard.Controls.Add(this.lblTotalVictims);
            this.pnlVictimsCard.Location = new System.Drawing.Point(269, 69);
            this.pnlVictimsCard.Name = "pnlVictimsCard";
            this.pnlVictimsCard.Size = new System.Drawing.Size(200, 100);
            this.pnlVictimsCard.TabIndex = 2;
            // 
            // lblVictimsCount
            // 
            this.lblVictimsCount.AutoSize = true;
            this.lblVictimsCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVictimsCount.Location = new System.Drawing.Point(67, 35);
            this.lblVictimsCount.Name = "lblVictimsCount";
            this.lblVictimsCount.Size = new System.Drawing.Size(46, 54);
            this.lblVictimsCount.TabIndex = 1;
            this.lblVictimsCount.Text = "0";
            // 
            // lblTotalVictims
            // 
            this.lblTotalVictims.AutoSize = true;
            this.lblTotalVictims.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalVictims.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTotalVictims.Location = new System.Drawing.Point(3, 7);
            this.lblTotalVictims.Name = "lblTotalVictims";
            this.lblTotalVictims.Size = new System.Drawing.Size(135, 28);
            this.lblTotalVictims.TabIndex = 0;
            this.lblTotalVictims.Text = "Total Victims";
            // 
            // pnlDisastersCard
            // 
            this.pnlDisastersCard.BackColor = System.Drawing.Color.LightSteelBlue;
            this.pnlDisastersCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDisastersCard.Controls.Add(this.pnlDisasterCard);
            this.pnlDisastersCard.Controls.Add(this.lblDisastersCount);
            this.pnlDisastersCard.Controls.Add(this.lnlTotalDisaters);
            this.pnlDisastersCard.Location = new System.Drawing.Point(14, 69);
            this.pnlDisastersCard.Name = "pnlDisastersCard";
            this.pnlDisastersCard.Size = new System.Drawing.Size(200, 100);
            this.pnlDisastersCard.TabIndex = 1;
            // 
            // pnlDisasterCard
            // 
            this.pnlDisasterCard.BackColor = System.Drawing.Color.LightSteelBlue;
            this.pnlDisasterCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDisasterCard.Controls.Add(this.lblDisasterCount);
            this.pnlDisasterCard.Controls.Add(this.lblDisasterCard);
            this.pnlDisasterCard.Location = new System.Drawing.Point(-1, -1);
            this.pnlDisasterCard.Name = "pnlDisasterCard";
            this.pnlDisasterCard.Size = new System.Drawing.Size(200, 100);
            this.pnlDisasterCard.TabIndex = 2;
            // 
            // lblDisasterCount
            // 
            this.lblDisasterCount.AutoSize = true;
            this.lblDisasterCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisasterCount.Location = new System.Drawing.Point(55, 35);
            this.lblDisasterCount.Name = "lblDisasterCount";
            this.lblDisasterCount.Size = new System.Drawing.Size(46, 54);
            this.lblDisasterCount.TabIndex = 1;
            this.lblDisasterCount.Text = "0";
            // 
            // lblDisasterCard
            // 
            this.lblDisasterCard.AutoSize = true;
            this.lblDisasterCard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisasterCard.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDisasterCard.Location = new System.Drawing.Point(3, 7);
            this.lblDisasterCard.Name = "lblDisasterCard";
            this.lblDisasterCard.Size = new System.Drawing.Size(151, 28);
            this.lblDisasterCard.TabIndex = 0;
            this.lblDisasterCard.Text = "Total Disasters";
            // 
            // lblDisastersCount
            // 
            this.lblDisastersCount.AutoSize = true;
            this.lblDisastersCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisastersCount.Location = new System.Drawing.Point(55, 35);
            this.lblDisastersCount.Name = "lblDisastersCount";
            this.lblDisastersCount.Size = new System.Drawing.Size(46, 54);
            this.lblDisastersCount.TabIndex = 1;
            this.lblDisastersCount.Text = "0";
            // 
            // lnlTotalDisaters
            // 
            this.lnlTotalDisaters.AutoSize = true;
            this.lnlTotalDisaters.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnlTotalDisaters.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lnlTotalDisaters.Location = new System.Drawing.Point(3, 7);
            this.lnlTotalDisaters.Name = "lnlTotalDisaters";
            this.lnlTotalDisaters.Size = new System.Drawing.Size(151, 28);
            this.lnlTotalDisaters.TabIndex = 0;
            this.lnlTotalDisaters.Text = "Total Disasters";
            // 
            // lblDashboardHeading
            // 
            this.lblDashboardHeading.AutoSize = true;
            this.lblDashboardHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDashboardHeading.Location = new System.Drawing.Point(6, 6);
            this.lblDashboardHeading.Name = "lblDashboardHeading";
            this.lblDashboardHeading.Size = new System.Drawing.Size(372, 48);
            this.lblDashboardHeading.TabIndex = 0;
            this.lblDashboardHeading.Text = "Dashboard Overview";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlFooter.Controls.Add(this.lblFooterText);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(200, 659);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1724, 35);
            this.pnlFooter.TabIndex = 11;
            // 
            // lblFooterText
            // 
            this.lblFooterText.AutoSize = true;
            this.lblFooterText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFooterText.ForeColor = System.Drawing.Color.White;
            this.lblFooterText.Location = new System.Drawing.Point(351, 0);
            this.lblFooterText.Name = "lblFooterText";
            this.lblFooterText.Size = new System.Drawing.Size(393, 28);
            this.lblFooterText.TabIndex = 0;
            this.lblFooterText.Text = "Disaster Relief Management System ©️ 2026";
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 694);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DRMS Dashboard";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlMainContent.PerformLayout();
            this.pnlResourcesCard.ResumeLayout(false);
            this.pnlResourcesCard.PerformLayout();
            this.pnlRequestCard.ResumeLayout(false);
            this.pnlRequestCard.PerformLayout();
            this.pnlVictimsCard.ResumeLayout(false);
            this.pnlVictimsCard.PerformLayout();
            this.pnlDisastersCard.ResumeLayout(false);
            this.pnlDisastersCard.PerformLayout();
            this.pnlDisasterCard.ResumeLayout(false);
            this.pnlDisasterCard.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSystemTitle;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnDisasters;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnTeams;
        private System.Windows.Forms.Button btnAgencies;
        private System.Windows.Forms.Button btnResources;
        private System.Windows.Forms.Button btnRequests;
        private System.Windows.Forms.Button btnVictims;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlMainContent;
        public System.Windows.Forms.ListBox lstNotifications;
        private System.Windows.Forms.Label lblNotifications;
        public System.Windows.Forms.ListBox lstRecentAcivities;
        private System.Windows.Forms.Label lblRecentActivities;
        private System.Windows.Forms.Panel pnlResourcesCard;
        private System.Windows.Forms.Label lblResourceCount;
        private System.Windows.Forms.Label lblAvailableResources;
        private System.Windows.Forms.Panel pnlRequestCard;
        private System.Windows.Forms.Label lblRequestCount;
        private System.Windows.Forms.Label lblPendingRequests;
        private System.Windows.Forms.Panel pnlVictimsCard;
        private System.Windows.Forms.Label lblVictimsCount;
        private System.Windows.Forms.Label lblTotalVictims;
        private System.Windows.Forms.Panel pnlDisastersCard;
        private System.Windows.Forms.Panel pnlDisasterCard;
        private System.Windows.Forms.Label lblDisasterCount;
        private System.Windows.Forms.Label lblDisasterCard;
        private System.Windows.Forms.Label lblDisastersCount;
        private System.Windows.Forms.Label lnlTotalDisaters;
        private System.Windows.Forms.Label lblDashboardHeading;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooterText;
    }
}