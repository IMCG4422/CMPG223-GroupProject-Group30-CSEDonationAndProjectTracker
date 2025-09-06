namespace CSEDonationAndProjectTracker
{
    partial class frmMaintainEvents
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
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tbcCurrent = new System.Windows.Forms.TabPage();
            this.panelCurrentEvents = new System.Windows.Forms.Panel();
            this.dgvShowCurrent = new System.Windows.Forms.DataGridView();
            this.cbxViewSearch = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tbcAdd = new System.Windows.Forms.TabPage();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.panelAddNewEvent = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtAddDesc = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAddName = new System.Windows.Forms.TextBox();
            this.dtpAddDate = new System.Windows.Forms.DateTimePicker();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.tbcUpdate = new System.Windows.Forms.TabPage();
            this.panelUpdateEvent = new System.Windows.Forms.Panel();
            this.cbxUpdateSearch = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnUpdate = new System.Windows.Forms.PictureBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtUpdateName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpUpdateDate = new System.Windows.Forms.DateTimePicker();
            this.txtUpdateDesc = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.tbcDelete = new System.Windows.Forms.TabPage();
            this.panelDeleteEvent = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.cbxDeleteSearch = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.PictureBox();
            this.txtDeleteName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDeleteDesc = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpDeleteDate = new System.Windows.Forms.DateTimePicker();
            this.dgvDelete = new System.Windows.Forms.DataGridView();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.tbcRecordAtt = new System.Windows.Forms.TabPage();
            this.dgvRecordAtt = new System.Windows.Forms.DataGridView();
            this.panelRecordNumberOfAttendees = new System.Windows.Forms.Panel();
            this.btnRecordAttendance = new System.Windows.Forms.PictureBox();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cbxRecordAtt = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.nudRecordAtt = new System.Windows.Forms.NumericUpDown();
            this.tbcAllocateVol = new System.Windows.Forms.TabPage();
            this.dgvAllocateVol = new System.Windows.Forms.DataGridView();
            this.panelAllocateVolunteerToAnEvent = new System.Windows.Forms.Panel();
            this.btnAllocateVolunteer = new System.Windows.Forms.PictureBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.txtHoursVol = new System.Windows.Forms.TextBox();
            this.cbxVolEvent = new System.Windows.Forms.ComboBox();
            this.cbxVolFName = new System.Windows.Forms.ComboBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.tbcAllocateDon = new System.Windows.Forms.TabPage();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.dgvAllocateDon = new System.Windows.Forms.DataGridView();
            this.panelAllocateDonationsToAnEvent = new System.Windows.Forms.Panel();
            this.label17 = new System.Windows.Forms.Label();
            this.btnAllocateDonations = new System.Windows.Forms.PictureBox();
            this.label16 = new System.Windows.Forms.Label();
            this.lblDonConfirm = new System.Windows.Forms.Label();
            this.cbxDonEvent = new System.Windows.Forms.ComboBox();
            this.cbxDonType = new System.Windows.Forms.ComboBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.directorySearcher1 = new System.DirectoryServices.DirectorySearcher();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.panelTop = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblHeading = new System.Windows.Forms.Label();
            this.panelContainsMinimiseControls = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMaximise = new System.Windows.Forms.Button();
            this.btnMinimise = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label14 = new System.Windows.Forms.Label();
            this.nupAllocateDon = new System.Windows.Forms.NumericUpDown();
            this.tabControl1.SuspendLayout();
            this.tbcCurrent.SuspendLayout();
            this.panelCurrentEvents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowCurrent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tbcAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).BeginInit();
            this.panelAddNewEvent.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnAdd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.tbcUpdate.SuspendLayout();
            this.panelUpdateEvent.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.tbcDelete.SuspendLayout();
            this.panelDeleteEvent.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.tbcRecordAtt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordAtt)).BeginInit();
            this.panelRecordNumberOfAttendees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnRecordAttendance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecordAtt)).BeginInit();
            this.tbcAllocateVol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateVol)).BeginInit();
            this.panelAllocateVolunteerToAnEvent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllocateVolunteer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.tbcAllocateDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateDon)).BeginInit();
            this.panelAllocateDonationsToAnEvent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllocateDonations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panelContainsMinimiseControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupAllocateDon)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tbcCurrent);
            this.tabControl1.Controls.Add(this.tbcAdd);
            this.tabControl1.Controls.Add(this.tbcUpdate);
            this.tabControl1.Controls.Add(this.tbcDelete);
            this.tabControl1.Controls.Add(this.tbcRecordAtt);
            this.tabControl1.Controls.Add(this.tbcAllocateVol);
            this.tabControl1.Controls.Add(this.tbcAllocateDon);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(0, 68);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1557, 821);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tbcCurrent
            // 
            this.tbcCurrent.Controls.Add(this.panelCurrentEvents);
            this.tbcCurrent.Location = new System.Drawing.Point(4, 30);
            this.tbcCurrent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcCurrent.Name = "tbcCurrent";
            this.tbcCurrent.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcCurrent.Size = new System.Drawing.Size(1549, 787);
            this.tbcCurrent.TabIndex = 0;
            this.tbcCurrent.Text = "Current Events";
            this.tbcCurrent.UseVisualStyleBackColor = true;
            // 
            // panelCurrentEvents
            // 
            this.panelCurrentEvents.Controls.Add(this.dgvShowCurrent);
            this.panelCurrentEvents.Controls.Add(this.cbxViewSearch);
            this.panelCurrentEvents.Controls.Add(this.label1);
            this.panelCurrentEvents.Controls.Add(this.pictureBox1);
            this.panelCurrentEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCurrentEvents.Location = new System.Drawing.Point(3, 2);
            this.panelCurrentEvents.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelCurrentEvents.Name = "panelCurrentEvents";
            this.panelCurrentEvents.Size = new System.Drawing.Size(1543, 783);
            this.panelCurrentEvents.TabIndex = 4;
            this.panelCurrentEvents.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCurrentEvents_Paint);
            // 
            // dgvShowCurrent
            // 
            this.dgvShowCurrent.AllowUserToAddRows = false;
            this.dgvShowCurrent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvShowCurrent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShowCurrent.Location = new System.Drawing.Point(81, 378);
            this.dgvShowCurrent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvShowCurrent.Name = "dgvShowCurrent";
            this.dgvShowCurrent.ReadOnly = true;
            this.dgvShowCurrent.RowHeadersWidth = 51;
            this.dgvShowCurrent.RowTemplate.Height = 24;
            this.dgvShowCurrent.Size = new System.Drawing.Size(1361, 298);
            this.dgvShowCurrent.TabIndex = 2;
            this.dgvShowCurrent.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvShowCurrent_CellContentClick);
            // 
            // cbxViewSearch
            // 
            this.cbxViewSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxViewSearch.FormattingEnabled = true;
            this.cbxViewSearch.Location = new System.Drawing.Point(385, 110);
            this.cbxViewSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbxViewSearch.Name = "cbxViewSearch";
            this.cbxViewSearch.Size = new System.Drawing.Size(231, 36);
            this.cbxViewSearch.TabIndex = 3;
            this.toolTip1.SetToolTip(this.cbxViewSearch, "Fill in event to search");
            this.cbxViewSearch.SelectedIndexChanged += new System.EventHandler(this.cbxViewSearch_SelectedIndexChanged);
            this.cbxViewSearch.TextChanged += new System.EventHandler(this.cbxViewSearch_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(72, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(237, 46);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search Events";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.EventsGreyScale;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(827, -90);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(816, 577);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // tbcAdd
            // 
            this.tbcAdd.Controls.Add(this.dgvAdd);
            this.tbcAdd.Controls.Add(this.panelAddNewEvent);
            this.tbcAdd.Location = new System.Drawing.Point(4, 30);
            this.tbcAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcAdd.Name = "tbcAdd";
            this.tbcAdd.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcAdd.Size = new System.Drawing.Size(1549, 787);
            this.tbcAdd.TabIndex = 1;
            this.tbcAdd.Text = "Add New Event";
            this.tbcAdd.UseVisualStyleBackColor = true;
            // 
            // dgvAdd
            // 
            this.dgvAdd.AllowUserToAddRows = false;
            this.dgvAdd.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(81, 378);
            this.dgvAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(1361, 298);
            this.dgvAdd.TabIndex = 0;
            // 
            // panelAddNewEvent
            // 
            this.panelAddNewEvent.Controls.Add(this.groupBox3);
            this.panelAddNewEvent.Controls.Add(this.pictureBox3);
            this.panelAddNewEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAddNewEvent.Location = new System.Drawing.Point(3, 2);
            this.panelAddNewEvent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelAddNewEvent.Name = "panelAddNewEvent";
            this.panelAddNewEvent.Size = new System.Drawing.Size(1543, 783);
            this.panelAddNewEvent.TabIndex = 9;
            this.panelAddNewEvent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAddNewEvent_Paint);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtAddDesc);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.btnAdd);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.txtAddName);
            this.groupBox3.Controls.Add(this.dtpAddDate);
            this.groupBox3.ForeColor = System.Drawing.Color.White;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox3.Size = new System.Drawing.Size(784, 373);
            this.groupBox3.TabIndex = 13;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Event Details";
            // 
            // txtAddDesc
            // 
            this.txtAddDesc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddDesc.Location = new System.Drawing.Point(396, 194);
            this.txtAddDesc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddDesc.Multiline = true;
            this.txtAddDesc.Name = "txtAddDesc";
            this.txtAddDesc.Size = new System.Drawing.Size(336, 84);
            this.txtAddDesc.TabIndex = 2;
            this.toolTip1.SetToolTip(this.txtAddDesc, "Enter the description  of the event ");
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(79, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(204, 46);
            this.label3.TabIndex = 9;
            this.label3.Text = "Description";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAdd.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.AddGreyScale;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnAdd.Location = new System.Drawing.Point(87, 258);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(114, 77);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.TabStop = false;
            this.btnAdd.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(69, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(259, 46);
            this.label5.TabIndex = 10;
            this.label5.Text = "Name Of Event";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(79, 113);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 46);
            this.label4.TabIndex = 6;
            this.label4.Text = "Date";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // txtAddName
            // 
            this.txtAddName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddName.Location = new System.Drawing.Point(396, 47);
            this.txtAddName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddName.Name = "txtAddName";
            this.txtAddName.Size = new System.Drawing.Size(200, 34);
            this.txtAddName.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtAddName, "Enter name of event");
            // 
            // dtpAddDate
            // 
            this.dtpAddDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAddDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAddDate.Location = new System.Drawing.Point(396, 126);
            this.dtpAddDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpAddDate.Name = "dtpAddDate";
            this.dtpAddDate.Size = new System.Drawing.Size(200, 34);
            this.dtpAddDate.TabIndex = 0;
            this.toolTip1.SetToolTip(this.dtpAddDate, "Select the date of the event to date");
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.EventsGreyScale;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox3.Location = new System.Drawing.Point(825, -90);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(816, 577);
            this.pictureBox3.TabIndex = 12;
            this.pictureBox3.TabStop = false;
            // 
            // tbcUpdate
            // 
            this.tbcUpdate.Controls.Add(this.panelUpdateEvent);
            this.tbcUpdate.Location = new System.Drawing.Point(4, 30);
            this.tbcUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcUpdate.Name = "tbcUpdate";
            this.tbcUpdate.Size = new System.Drawing.Size(1549, 787);
            this.tbcUpdate.TabIndex = 2;
            this.tbcUpdate.Text = "Update Events";
            this.tbcUpdate.UseVisualStyleBackColor = true;
            // 
            // panelUpdateEvent
            // 
            this.panelUpdateEvent.Controls.Add(this.cbxUpdateSearch);
            this.panelUpdateEvent.Controls.Add(this.label23);
            this.panelUpdateEvent.Controls.Add(this.groupBox2);
            this.panelUpdateEvent.Controls.Add(this.dgvUpdate);
            this.panelUpdateEvent.Controls.Add(this.pictureBox4);
            this.panelUpdateEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelUpdateEvent.Location = new System.Drawing.Point(0, 0);
            this.panelUpdateEvent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelUpdateEvent.Name = "panelUpdateEvent";
            this.panelUpdateEvent.Size = new System.Drawing.Size(1549, 787);
            this.panelUpdateEvent.TabIndex = 15;
            this.panelUpdateEvent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelUpdateEvent_Paint);
            // 
            // cbxUpdateSearch
            // 
            this.cbxUpdateSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxUpdateSearch.Location = new System.Drawing.Point(961, 39);
            this.cbxUpdateSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxUpdateSearch.Name = "cbxUpdateSearch";
            this.cbxUpdateSearch.Size = new System.Drawing.Size(275, 36);
            this.cbxUpdateSearch.TabIndex = 0;
            this.toolTip1.SetToolTip(this.cbxUpdateSearch, "Select event to update");
            this.cbxUpdateSearch.SelectedIndexChanged += new System.EventHandler(this.cbxUpdateSearch_SelectedIndexChanged);
            this.cbxUpdateSearch.TextChanged += new System.EventHandler(this.cbxUpdateSearch_TextChanged);
            // 
            // label23
            // 
            this.label23.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.ForeColor = System.Drawing.Color.White;
            this.label23.Location = new System.Drawing.Point(801, 27);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(139, 48);
            this.label23.TabIndex = 12;
            this.label23.Text = "Search Name of Event:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnUpdate);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.txtUpdateName);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.dtpUpdateDate);
            this.groupBox2.Controls.Add(this.txtUpdateDesc);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(784, 373);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Event Details";
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.UpdateGreyScale;
            this.btnUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnUpdate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnUpdate.Image = global::CSEDonationAndProjectTracker.Properties.Resources.UpdateGreyScale;
            this.btnUpdate.Location = new System.Drawing.Point(87, 238);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(133, 98);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.TabStop = false;
            this.btnUpdate.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(72, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(336, 44);
            this.label10.TabIndex = 0;
            this.label10.Text = "Name of Event:";
            // 
            // txtUpdateName
            // 
            this.txtUpdateName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpdateName.Location = new System.Drawing.Point(433, 43);
            this.txtUpdateName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdateName.Name = "txtUpdateName";
            this.txtUpdateName.Size = new System.Drawing.Size(216, 34);
            this.txtUpdateName.TabIndex = 13;
            this.toolTip1.SetToolTip(this.txtUpdateName, "Fill in Event name to be Updated");
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(72, 97);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(200, 46);
            this.label8.TabIndex = 7;
            this.label8.Text = "Event Date:";
            // 
            // dtpUpdateDate
            // 
            this.dtpUpdateDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpUpdateDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpUpdateDate.Location = new System.Drawing.Point(433, 106);
            this.dtpUpdateDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpUpdateDate.Name = "dtpUpdateDate";
            this.dtpUpdateDate.Size = new System.Drawing.Size(216, 34);
            this.dtpUpdateDate.TabIndex = 4;
            this.toolTip1.SetToolTip(this.dtpUpdateDate, "Change date to your choosing");
            // 
            // txtUpdateDesc
            // 
            this.txtUpdateDesc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpdateDesc.Location = new System.Drawing.Point(433, 177);
            this.txtUpdateDesc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdateDesc.Multiline = true;
            this.txtUpdateDesc.Name = "txtUpdateDesc";
            this.txtUpdateDesc.Size = new System.Drawing.Size(277, 70);
            this.txtUpdateDesc.TabIndex = 2;
            this.toolTip1.SetToolTip(this.txtUpdateDesc, "Change description to update");
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(72, 165);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(310, 46);
            this.label7.TabIndex = 6;
            this.label7.Text = "Event Description:";
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.AllowUserToAddRows = false;
            this.dgvUpdate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(81, 378);
            this.dgvUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.ReadOnly = true;
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(1361, 298);
            this.dgvUpdate.TabIndex = 0;
            this.dgvUpdate.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellClick_1);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox4.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.EventsGreyScale;
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox4.Location = new System.Drawing.Point(818, 31);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(816, 577);
            this.pictureBox4.TabIndex = 15;
            this.pictureBox4.TabStop = false;
            // 
            // tbcDelete
            // 
            this.tbcDelete.Controls.Add(this.panelDeleteEvent);
            this.tbcDelete.Location = new System.Drawing.Point(4, 30);
            this.tbcDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcDelete.Name = "tbcDelete";
            this.tbcDelete.Size = new System.Drawing.Size(1549, 787);
            this.tbcDelete.TabIndex = 3;
            this.tbcDelete.Text = "Delete Events";
            this.tbcDelete.UseVisualStyleBackColor = true;
            // 
            // panelDeleteEvent
            // 
            this.panelDeleteEvent.Controls.Add(this.label11);
            this.panelDeleteEvent.Controls.Add(this.cbxDeleteSearch);
            this.panelDeleteEvent.Controls.Add(this.groupBox1);
            this.panelDeleteEvent.Controls.Add(this.dgvDelete);
            this.panelDeleteEvent.Controls.Add(this.pictureBox5);
            this.panelDeleteEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDeleteEvent.Location = new System.Drawing.Point(0, 0);
            this.panelDeleteEvent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelDeleteEvent.Name = "panelDeleteEvent";
            this.panelDeleteEvent.Size = new System.Drawing.Size(1549, 787);
            this.panelDeleteEvent.TabIndex = 15;
            this.panelDeleteEvent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDeleteEvent_Paint);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(801, 27);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(325, 46);
            this.label11.TabIndex = 16;
            this.label11.Text = "Search Event Name";
            // 
            // cbxDeleteSearch
            // 
            this.cbxDeleteSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxDeleteSearch.Location = new System.Drawing.Point(1157, 39);
            this.cbxDeleteSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxDeleteSearch.Name = "cbxDeleteSearch";
            this.cbxDeleteSearch.Size = new System.Drawing.Size(248, 36);
            this.cbxDeleteSearch.TabIndex = 8;
            this.toolTip1.SetToolTip(this.cbxDeleteSearch, "Fill in the event to delete ");
            this.cbxDeleteSearch.SelectedIndexChanged += new System.EventHandler(this.cbxDeleteSearch_SelectedIndexChanged);
            this.cbxDeleteSearch.TextChanged += new System.EventHandler(this.cbxDeleteSearch_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.txtDeleteName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtDeleteDesc);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.dtpDeleteDate);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(784, 373);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Event Details";
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DeleteGreyScale;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnDelete.Image = global::CSEDonationAndProjectTracker.Properties.Resources.DeleteGreyScale;
            this.btnDelete.Location = new System.Drawing.Point(87, 238);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(133, 98);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.TabStop = false;
            this.btnDelete.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // txtDeleteName
            // 
            this.txtDeleteName.BackColor = System.Drawing.SystemColors.ControlLight;
            this.txtDeleteName.Enabled = false;
            this.txtDeleteName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDeleteName.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtDeleteName.Location = new System.Drawing.Point(445, 43);
            this.txtDeleteName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDeleteName.Name = "txtDeleteName";
            this.txtDeleteName.ReadOnly = true;
            this.txtDeleteName.Size = new System.Drawing.Size(136, 34);
            this.txtDeleteName.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(72, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(289, 55);
            this.label2.TabIndex = 9;
            this.label2.Text = "Name of Event:";
            // 
            // txtDeleteDesc
            // 
            this.txtDeleteDesc.BackColor = System.Drawing.SystemColors.ControlLight;
            this.txtDeleteDesc.Enabled = false;
            this.txtDeleteDesc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDeleteDesc.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtDeleteDesc.Location = new System.Drawing.Point(445, 177);
            this.txtDeleteDesc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDeleteDesc.Multiline = true;
            this.txtDeleteDesc.Name = "txtDeleteDesc";
            this.txtDeleteDesc.ReadOnly = true;
            this.txtDeleteDesc.Size = new System.Drawing.Size(241, 118);
            this.txtDeleteDesc.TabIndex = 10;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(72, 165);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(310, 46);
            this.label9.TabIndex = 12;
            this.label9.Text = "Event Description:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(72, 97);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(200, 46);
            this.label6.TabIndex = 13;
            this.label6.Text = "Event Date:";
            // 
            // dtpDeleteDate
            // 
            this.dtpDeleteDate.Enabled = false;
            this.dtpDeleteDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDeleteDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDeleteDate.Location = new System.Drawing.Point(445, 107);
            this.dtpDeleteDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDeleteDate.Name = "dtpDeleteDate";
            this.dtpDeleteDate.Size = new System.Drawing.Size(175, 34);
            this.dtpDeleteDate.TabIndex = 11;
            // 
            // dgvDelete
            // 
            this.dgvDelete.AllowUserToAddRows = false;
            this.dgvDelete.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(81, 378);
            this.dgvDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.ReadOnly = true;
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(1361, 298);
            this.dgvDelete.TabIndex = 0;
            this.dgvDelete.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellClick_1);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.EventsGreyScale;
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox5.Location = new System.Drawing.Point(817, 31);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(816, 577);
            this.pictureBox5.TabIndex = 15;
            this.pictureBox5.TabStop = false;
            // 
            // tbcRecordAtt
            // 
            this.tbcRecordAtt.Controls.Add(this.dgvRecordAtt);
            this.tbcRecordAtt.Controls.Add(this.panelRecordNumberOfAttendees);
            this.tbcRecordAtt.Location = new System.Drawing.Point(4, 30);
            this.tbcRecordAtt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcRecordAtt.Name = "tbcRecordAtt";
            this.tbcRecordAtt.Size = new System.Drawing.Size(1549, 787);
            this.tbcRecordAtt.TabIndex = 6;
            this.tbcRecordAtt.Text = "Record Number of Atendees";
            this.tbcRecordAtt.UseVisualStyleBackColor = true;
            // 
            // dgvRecordAtt
            // 
            this.dgvRecordAtt.AllowUserToAddRows = false;
            this.dgvRecordAtt.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecordAtt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecordAtt.Location = new System.Drawing.Point(81, 378);
            this.dgvRecordAtt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvRecordAtt.Name = "dgvRecordAtt";
            this.dgvRecordAtt.ReadOnly = true;
            this.dgvRecordAtt.RowHeadersWidth = 51;
            this.dgvRecordAtt.RowTemplate.Height = 24;
            this.dgvRecordAtt.Size = new System.Drawing.Size(1361, 298);
            this.dgvRecordAtt.TabIndex = 4;
            this.dgvRecordAtt.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecordAtt_CellClick);
            // 
            // panelRecordNumberOfAttendees
            // 
            this.panelRecordNumberOfAttendees.Controls.Add(this.btnRecordAttendance);
            this.panelRecordNumberOfAttendees.Controls.Add(this.pictureBox8);
            this.panelRecordNumberOfAttendees.Controls.Add(this.label18);
            this.panelRecordNumberOfAttendees.Controls.Add(this.cbxRecordAtt);
            this.panelRecordNumberOfAttendees.Controls.Add(this.label13);
            this.panelRecordNumberOfAttendees.Controls.Add(this.nudRecordAtt);
            this.panelRecordNumberOfAttendees.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRecordNumberOfAttendees.Location = new System.Drawing.Point(0, 0);
            this.panelRecordNumberOfAttendees.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelRecordNumberOfAttendees.Name = "panelRecordNumberOfAttendees";
            this.panelRecordNumberOfAttendees.Size = new System.Drawing.Size(1549, 787);
            this.panelRecordNumberOfAttendees.TabIndex = 6;
            this.panelRecordNumberOfAttendees.Paint += new System.Windows.Forms.PaintEventHandler(this.panelRecordNumberOfAttendees_Paint);
            // 
            // btnRecordAttendance
            // 
            this.btnRecordAttendance.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.RecordAttendanceGreyScale;
            this.btnRecordAttendance.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRecordAttendance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnRecordAttendance.Image = global::CSEDonationAndProjectTracker.Properties.Resources.AllocateGreyScale;
            this.btnRecordAttendance.Location = new System.Drawing.Point(87, 238);
            this.btnRecordAttendance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRecordAttendance.Name = "btnRecordAttendance";
            this.btnRecordAttendance.Size = new System.Drawing.Size(133, 98);
            this.btnRecordAttendance.TabIndex = 20;
            this.btnRecordAttendance.TabStop = false;
            this.btnRecordAttendance.Click += new System.EventHandler(this.pictureBox9_Click_1);
            // 
            // pictureBox8
            // 
            this.pictureBox8.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.EventsGreyScale;
            this.pictureBox8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox8.Location = new System.Drawing.Point(825, -90);
            this.pictureBox8.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(816, 577);
            this.pictureBox8.TabIndex = 7;
            this.pictureBox8.TabStop = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.White;
            this.label18.Location = new System.Drawing.Point(72, 97);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(363, 46);
            this.label18.TabIndex = 6;
            this.label18.Text = "Number of Attendees";
            // 
            // cbxRecordAtt
            // 
            this.cbxRecordAtt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxRecordAtt.FormattingEnabled = true;
            this.cbxRecordAtt.Location = new System.Drawing.Point(492, 41);
            this.cbxRecordAtt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxRecordAtt.Name = "cbxRecordAtt";
            this.cbxRecordAtt.Size = new System.Drawing.Size(169, 36);
            this.cbxRecordAtt.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cbxRecordAtt, "Select name of Event");
            this.cbxRecordAtt.SelectedIndexChanged += new System.EventHandler(this.cbxRecordAtt_SelectedIndexChanged);
            this.cbxRecordAtt.TextChanged += new System.EventHandler(this.cbxRecordAtt_TextChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(72, 31);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(253, 46);
            this.label13.TabIndex = 0;
            this.label13.Text = "Name of Event";
            // 
            // nudRecordAtt
            // 
            this.nudRecordAtt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudRecordAtt.Location = new System.Drawing.Point(492, 107);
            this.nudRecordAtt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudRecordAtt.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudRecordAtt.Name = "nudRecordAtt";
            this.nudRecordAtt.Size = new System.Drawing.Size(171, 34);
            this.nudRecordAtt.TabIndex = 2;
            this.toolTip1.SetToolTip(this.nudRecordAtt, "Enter number of attedees");
            // 
            // tbcAllocateVol
            // 
            this.tbcAllocateVol.Controls.Add(this.dgvAllocateVol);
            this.tbcAllocateVol.Controls.Add(this.panelAllocateVolunteerToAnEvent);
            this.tbcAllocateVol.Location = new System.Drawing.Point(4, 30);
            this.tbcAllocateVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcAllocateVol.Name = "tbcAllocateVol";
            this.tbcAllocateVol.Size = new System.Drawing.Size(1549, 787);
            this.tbcAllocateVol.TabIndex = 4;
            this.tbcAllocateVol.Text = "Allocate Volunteers to an Event";
            this.tbcAllocateVol.UseVisualStyleBackColor = true;
            // 
            // dgvAllocateVol
            // 
            this.dgvAllocateVol.AllowUserToAddRows = false;
            this.dgvAllocateVol.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllocateVol.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllocateVol.Location = new System.Drawing.Point(81, 378);
            this.dgvAllocateVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAllocateVol.Name = "dgvAllocateVol";
            this.dgvAllocateVol.ReadOnly = true;
            this.dgvAllocateVol.RowHeadersWidth = 51;
            this.dgvAllocateVol.RowTemplate.Height = 24;
            this.dgvAllocateVol.Size = new System.Drawing.Size(1361, 298);
            this.dgvAllocateVol.TabIndex = 0;
            this.dgvAllocateVol.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAllocateVol_CellClick);
            // 
            // panelAllocateVolunteerToAnEvent
            // 
            this.panelAllocateVolunteerToAnEvent.Controls.Add(this.btnAllocateVolunteer);
            this.panelAllocateVolunteerToAnEvent.Controls.Add(this.label20);
            this.panelAllocateVolunteerToAnEvent.Controls.Add(this.label12);
            this.panelAllocateVolunteerToAnEvent.Controls.Add(this.label15);
            this.panelAllocateVolunteerToAnEvent.Controls.Add(this.label22);
            this.panelAllocateVolunteerToAnEvent.Controls.Add(this.txtHoursVol);
            this.panelAllocateVolunteerToAnEvent.Controls.Add(this.cbxVolEvent);
            this.panelAllocateVolunteerToAnEvent.Controls.Add(this.cbxVolFName);
            this.panelAllocateVolunteerToAnEvent.Controls.Add(this.pictureBox6);
            this.panelAllocateVolunteerToAnEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAllocateVolunteerToAnEvent.Location = new System.Drawing.Point(0, 0);
            this.panelAllocateVolunteerToAnEvent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelAllocateVolunteerToAnEvent.Name = "panelAllocateVolunteerToAnEvent";
            this.panelAllocateVolunteerToAnEvent.Size = new System.Drawing.Size(1549, 787);
            this.panelAllocateVolunteerToAnEvent.TabIndex = 13;
            this.panelAllocateVolunteerToAnEvent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAllocateVolunteerToAnEvent_Paint);
            // 
            // btnAllocateVolunteer
            // 
            this.btnAllocateVolunteer.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.AllocateGreyScale;
            this.btnAllocateVolunteer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAllocateVolunteer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnAllocateVolunteer.Image = global::CSEDonationAndProjectTracker.Properties.Resources.DeleteGreyScale;
            this.btnAllocateVolunteer.Location = new System.Drawing.Point(773, 41);
            this.btnAllocateVolunteer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAllocateVolunteer.Name = "btnAllocateVolunteer";
            this.btnAllocateVolunteer.Size = new System.Drawing.Size(133, 98);
            this.btnAllocateVolunteer.TabIndex = 18;
            this.btnAllocateVolunteer.TabStop = false;
            this.btnAllocateVolunteer.Click += new System.EventHandler(this.pictureBox9_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.White;
            this.label20.Location = new System.Drawing.Point(78, 169);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(322, 46);
            this.label20.TabIndex = 16;
            this.label20.Text = "Hours Volunteered";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(72, 97);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(377, 46);
            this.label12.TabIndex = 14;
            this.label12.Text = "Volunteer First Name: ";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(72, 31);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(271, 46);
            this.label15.TabIndex = 13;
            this.label15.Text = "Name of event: ";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.ForeColor = System.Drawing.Color.White;
            this.label22.Location = new System.Drawing.Point(83, 354);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(302, 23);
            this.label22.TabIndex = 12;
            this.label22.Text = "[Confirm that volunteer is allocated]";
            this.label22.Click += new System.EventHandler(this.label22_Click);
            // 
            // txtHoursVol
            // 
            this.txtHoursVol.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHoursVol.Location = new System.Drawing.Point(485, 180);
            this.txtHoursVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtHoursVol.Name = "txtHoursVol";
            this.txtHoursVol.Size = new System.Drawing.Size(188, 34);
            this.txtHoursVol.TabIndex = 11;
            this.toolTip1.SetToolTip(this.txtHoursVol, "Enter the number of hours vulunteered");
            // 
            // cbxVolEvent
            // 
            this.cbxVolEvent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxVolEvent.FormattingEnabled = true;
            this.cbxVolEvent.Location = new System.Drawing.Point(485, 41);
            this.cbxVolEvent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxVolEvent.Name = "cbxVolEvent";
            this.cbxVolEvent.Size = new System.Drawing.Size(188, 36);
            this.cbxVolEvent.TabIndex = 6;
            this.toolTip1.SetToolTip(this.cbxVolEvent, "Fill in name of Event");
            this.cbxVolEvent.TextChanged += new System.EventHandler(this.cbxVolEvent_TextChanged);
            // 
            // cbxVolFName
            // 
            this.cbxVolFName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxVolFName.FormattingEnabled = true;
            this.cbxVolFName.Location = new System.Drawing.Point(485, 110);
            this.cbxVolFName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxVolFName.Name = "cbxVolFName";
            this.cbxVolFName.Size = new System.Drawing.Size(188, 36);
            this.cbxVolFName.TabIndex = 4;
            this.toolTip1.SetToolTip(this.cbxVolFName, "Select a Volunteer");
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.EventsGreyScale;
            this.pictureBox6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox6.Location = new System.Drawing.Point(817, 31);
            this.pictureBox6.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(816, 577);
            this.pictureBox6.TabIndex = 17;
            this.pictureBox6.TabStop = false;
            // 
            // tbcAllocateDon
            // 
            this.tbcAllocateDon.Controls.Add(this.splitter1);
            this.tbcAllocateDon.Controls.Add(this.panelAllocateDonationsToAnEvent);
            this.tbcAllocateDon.Location = new System.Drawing.Point(4, 30);
            this.tbcAllocateDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcAllocateDon.Name = "tbcAllocateDon";
            this.tbcAllocateDon.Size = new System.Drawing.Size(1549, 787);
            this.tbcAllocateDon.TabIndex = 5;
            this.tbcAllocateDon.Text = "Allocate Donations to an Event";
            this.tbcAllocateDon.UseVisualStyleBackColor = true;
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 787);
            this.splitter1.TabIndex = 0;
            this.splitter1.TabStop = false;
            // 
            // dgvAllocateDon
            // 
            this.dgvAllocateDon.AllowUserToAddRows = false;
            this.dgvAllocateDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllocateDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllocateDon.Location = new System.Drawing.Point(80, 418);
            this.dgvAllocateDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAllocateDon.Name = "dgvAllocateDon";
            this.dgvAllocateDon.ReadOnly = true;
            this.dgvAllocateDon.RowHeadersWidth = 51;
            this.dgvAllocateDon.RowTemplate.Height = 24;
            this.dgvAllocateDon.Size = new System.Drawing.Size(1361, 298);
            this.dgvAllocateDon.TabIndex = 8;
            this.dgvAllocateDon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAllocateDon_CellClick);
            // 
            // panelAllocateDonationsToAnEvent
            // 
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.nupAllocateDon);
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.label14);
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.dgvAllocateDon);
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.label17);
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.btnAllocateDonations);
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.label16);
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.lblDonConfirm);
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.cbxDonEvent);
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.cbxDonType);
            this.panelAllocateDonationsToAnEvent.Controls.Add(this.pictureBox7);
            this.panelAllocateDonationsToAnEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAllocateDonationsToAnEvent.Location = new System.Drawing.Point(0, 0);
            this.panelAllocateDonationsToAnEvent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelAllocateDonationsToAnEvent.Name = "panelAllocateDonationsToAnEvent";
            this.panelAllocateDonationsToAnEvent.Size = new System.Drawing.Size(1549, 787);
            this.panelAllocateDonationsToAnEvent.TabIndex = 17;
            this.panelAllocateDonationsToAnEvent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAllocateDonationsToAnEvent_Paint);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.White;
            this.label17.Location = new System.Drawing.Point(77, 100);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(263, 46);
            this.label17.TabIndex = 18;
            this.label17.Text = "Donation Type ";
            // 
            // btnAllocateDonations
            // 
            this.btnAllocateDonations.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.AllocateGreyScale;
            this.btnAllocateDonations.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAllocateDonations.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnAllocateDonations.Image = global::CSEDonationAndProjectTracker.Properties.Resources.AllocateGreyScale;
            this.btnAllocateDonations.Location = new System.Drawing.Point(773, 41);
            this.btnAllocateDonations.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAllocateDonations.Name = "btnAllocateDonations";
            this.btnAllocateDonations.Size = new System.Drawing.Size(133, 98);
            this.btnAllocateDonations.TabIndex = 19;
            this.btnAllocateDonations.TabStop = false;
            this.btnAllocateDonations.Click += new System.EventHandler(this.pictureBox10_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(72, 31);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(277, 46);
            this.label16.TabIndex = 17;
            this.label16.Text = "Name Of Event: ";
            // 
            // lblDonConfirm
            // 
            this.lblDonConfirm.AutoSize = true;
            this.lblDonConfirm.ForeColor = System.Drawing.Color.White;
            this.lblDonConfirm.Location = new System.Drawing.Point(83, 354);
            this.lblDonConfirm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDonConfirm.Name = "lblDonConfirm";
            this.lblDonConfirm.Size = new System.Drawing.Size(318, 23);
            this.lblDonConfirm.TabIndex = 16;
            this.lblDonConfirm.Text = "[Confirm that donations are allocated]";
            // 
            // cbxDonEvent
            // 
            this.cbxDonEvent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxDonEvent.FormattingEnabled = true;
            this.cbxDonEvent.Location = new System.Drawing.Point(431, 31);
            this.cbxDonEvent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxDonEvent.Name = "cbxDonEvent";
            this.cbxDonEvent.Size = new System.Drawing.Size(240, 36);
            this.cbxDonEvent.TabIndex = 14;
            this.toolTip1.SetToolTip(this.cbxDonEvent, "Select name of Event");
            this.cbxDonEvent.TextChanged += new System.EventHandler(this.cbxDonEvent_TextChanged);
            // 
            // cbxDonType
            // 
            this.cbxDonType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxDonType.FormattingEnabled = true;
            this.cbxDonType.Location = new System.Drawing.Point(431, 103);
            this.cbxDonType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxDonType.Name = "cbxDonType";
            this.cbxDonType.Size = new System.Drawing.Size(240, 36);
            this.cbxDonType.TabIndex = 12;
            this.toolTip1.SetToolTip(this.cbxDonType, "Select type of donation");
            // 
            // pictureBox7
            // 
            this.pictureBox7.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.EventsGreyScale;
            this.pictureBox7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox7.Location = new System.Drawing.Point(817, 31);
            this.pictureBox7.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(816, 577);
            this.pictureBox7.TabIndex = 18;
            this.pictureBox7.TabStop = false;
            // 
            // directorySearcher1
            // 
            this.directorySearcher1.ClientTimeout = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerPageTimeLimit = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerTimeLimit = System.TimeSpan.Parse("-00:00:01");
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(21)))), ((int)(((byte)(38)))));
            this.panelTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTop.Controls.Add(this.pictureBox2);
            this.panelTop.Controls.Add(this.lblHeading);
            this.panelTop.Controls.Add(this.panelContainsMinimiseControls);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1387, 62);
            this.panelTop.TabIndex = 1;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_CroppedLogoTransparrent;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(16, 4);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(56, 52);
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblHeading.Location = new System.Drawing.Point(80, 0);
            this.lblHeading.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(146, 54);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "Events";
            // 
            // panelContainsMinimiseControls
            // 
            this.panelContainsMinimiseControls.Controls.Add(this.btnClose);
            this.panelContainsMinimiseControls.Controls.Add(this.btnMaximise);
            this.panelContainsMinimiseControls.Controls.Add(this.btnMinimise);
            this.panelContainsMinimiseControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelContainsMinimiseControls.Location = new System.Drawing.Point(1216, 0);
            this.panelContainsMinimiseControls.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelContainsMinimiseControls.Name = "panelContainsMinimiseControls";
            this.panelContainsMinimiseControls.Size = new System.Drawing.Size(169, 60);
            this.panelContainsMinimiseControls.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Close;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Location = new System.Drawing.Point(111, 11);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(43, 39);
            this.btnClose.TabIndex = 2;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMaximise
            // 
            this.btnMaximise.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Maximise;
            this.btnMaximise.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMaximise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMaximise.Location = new System.Drawing.Point(55, 11);
            this.btnMaximise.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMaximise.Name = "btnMaximise";
            this.btnMaximise.Size = new System.Drawing.Size(43, 39);
            this.btnMaximise.TabIndex = 1;
            this.btnMaximise.UseVisualStyleBackColor = true;
            // 
            // btnMinimise
            // 
            this.btnMinimise.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Minimise;
            this.btnMinimise.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMinimise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMinimise.Location = new System.Drawing.Point(4, 11);
            this.btnMinimise.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMinimise.Name = "btnMinimise";
            this.btnMinimise.Size = new System.Drawing.Size(43, 39);
            this.btnMinimise.TabIndex = 0;
            this.btnMinimise.UseVisualStyleBackColor = true;
            this.btnMinimise.Click += new System.EventHandler(this.btnMinimise_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(72, 165);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(320, 46);
            this.label14.TabIndex = 20;
            this.label14.Text = "Quantity Allocated";
            // 
            // nupAllocateDon
            // 
            this.nupAllocateDon.Location = new System.Drawing.Point(431, 165);
            this.nupAllocateDon.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nupAllocateDon.Name = "nupAllocateDon";
            this.nupAllocateDon.Size = new System.Drawing.Size(120, 29);
            this.nupAllocateDon.TabIndex = 21;
            // 
            // frmMaintainEvents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(21)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(1387, 788);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmMaintainEvents";
            this.Text = "Maintain Events";
            this.tabControl1.ResumeLayout(false);
            this.tbcCurrent.ResumeLayout(false);
            this.panelCurrentEvents.ResumeLayout(false);
            this.panelCurrentEvents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowCurrent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tbcAdd.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).EndInit();
            this.panelAddNewEvent.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnAdd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.tbcUpdate.ResumeLayout(false);
            this.panelUpdateEvent.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.tbcDelete.ResumeLayout(false);
            this.panelDeleteEvent.ResumeLayout(false);
            this.panelDeleteEvent.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.tbcRecordAtt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordAtt)).EndInit();
            this.panelRecordNumberOfAttendees.ResumeLayout(false);
            this.panelRecordNumberOfAttendees.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnRecordAttendance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecordAtt)).EndInit();
            this.tbcAllocateVol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateVol)).EndInit();
            this.panelAllocateVolunteerToAnEvent.ResumeLayout(false);
            this.panelAllocateVolunteerToAnEvent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllocateVolunteer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.tbcAllocateDon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateDon)).EndInit();
            this.panelAllocateDonationsToAnEvent.ResumeLayout(false);
            this.panelAllocateDonationsToAnEvent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllocateDonations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panelContainsMinimiseControls.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nupAllocateDon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbcCurrent;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.TabPage tbcUpdate;
        private System.Windows.Forms.TabPage tbcDelete;
        private System.Windows.Forms.DataGridView dgvShowCurrent;
        private System.Windows.Forms.Label label1;
        private System.DirectoryServices.DirectorySearcher directorySearcher1;
        private System.Windows.Forms.DataGridView dgvUpdate;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.TextBox txtUpdateDesc;
        private System.Windows.Forms.DateTimePicker dtpUpdateDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxUpdateSearch;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dgvDelete;
        private System.Windows.Forms.TextBox txtDeleteName;
        private System.Windows.Forms.TabPage tbcAllocateVol;
        private System.Windows.Forms.TabPage tbcAllocateDon;
        private System.Windows.Forms.DataGridView dgvAllocateVol;
        private System.Windows.Forms.ComboBox cbxVolFName;
        private System.Windows.Forms.ComboBox cbxVolEvent;
        private System.Windows.Forms.ComboBox cbxDonEvent;
        private System.Windows.Forms.ComboBox cbxDonType;
        private System.Windows.Forms.DataGridView dgvAllocateDon;
        private System.Windows.Forms.TextBox txtHoursVol;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.ComboBox cbxViewSearch;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxDeleteSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpDeleteDate;
        private System.Windows.Forms.TextBox txtDeleteDesc;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label lblDonConfirm;
        private System.Windows.Forms.TabPage tbcRecordAtt;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown nudRecordAtt;
        private System.Windows.Forms.ComboBox cbxRecordAtt;
        private System.Windows.Forms.DataGridView dgvRecordAtt;
        private System.Windows.Forms.TextBox txtUpdateName;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TabPage tbcAdd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpAddDate;
        private System.Windows.Forms.TextBox txtAddDesc;
        private System.Windows.Forms.TextBox txtAddName;
        private System.Windows.Forms.DataGridView dgvAdd;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Panel panelContainsMinimiseControls;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMaximise;
        private System.Windows.Forms.Button btnMinimise;
        private System.Windows.Forms.Panel panelCurrentEvents;
        private System.Windows.Forms.Panel panelAddNewEvent;
        private System.Windows.Forms.Panel panelUpdateEvent;
        private System.Windows.Forms.Panel panelDeleteEvent;
        private System.Windows.Forms.Panel panelAllocateVolunteerToAnEvent;
        private System.Windows.Forms.Panel panelAllocateDonationsToAnEvent;
        private System.Windows.Forms.Panel panelRecordNumberOfAttendees;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.PictureBox btnAdd;
        private System.Windows.Forms.PictureBox btnUpdate;
        private System.Windows.Forms.PictureBox btnDelete;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.PictureBox btnAllocateVolunteer;
        private System.Windows.Forms.PictureBox btnAllocateDonations;
        private System.Windows.Forms.PictureBox btnRecordAttendance;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown nupAllocateDon;
    }
}