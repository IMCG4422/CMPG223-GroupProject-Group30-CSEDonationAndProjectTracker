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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tbcPage1 = new System.Windows.Forms.TabPage();
            this.cbxViewSearch = new System.Windows.Forms.ComboBox();
            this.dgvShowCurrent = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.tbcPage2 = new System.Windows.Forms.TabPage();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpAddDate = new System.Windows.Forms.DateTimePicker();
            this.txtAddDesc = new System.Windows.Forms.TextBox();
            this.txtAddName = new System.Windows.Forms.TextBox();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.tbcUpdate = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtUpdateName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpUpdateDate = new System.Windows.Forms.DateTimePicker();
            this.txtUpdateDesc = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.cbxUpdateSearch = new System.Windows.Forms.ComboBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.tbcDelete = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDeleteName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDeleteDesc = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpDeleteDate = new System.Windows.Forms.DateTimePicker();
            this.cbxDeleteSearch = new System.Windows.Forms.ComboBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.dgvDelete = new System.Windows.Forms.DataGridView();
            this.tbcAllocateVol = new System.Windows.Forms.TabPage();
            this.label22 = new System.Windows.Forms.Label();
            this.txtHoursVol = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtVolLName = new System.Windows.Forms.TextBox();
            this.btnAllocateVol = new System.Windows.Forms.Button();
            this.cbxVolEvent = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.cbxVolFName = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.dgvAllocateVol = new System.Windows.Forms.DataGridView();
            this.label20 = new System.Windows.Forms.Label();
            this.tbcAllocateDon = new System.Windows.Forms.TabPage();
            this.lblDonConfirm = new System.Windows.Forms.Label();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.btnAllocateDon = new System.Windows.Forms.Button();
            this.cbxDonEvent = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.cbxDonType = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.dgvAllocateDon = new System.Windows.Forms.DataGridView();
            this.tbcRecordAtt = new System.Windows.Forms.TabPage();
            this.btnRecordAtt = new System.Windows.Forms.Button();
            this.dgvRecordAtt = new System.Windows.Forms.DataGridView();
            this.label18 = new System.Windows.Forms.Label();
            this.nudRecordAtt = new System.Windows.Forms.NumericUpDown();
            this.cbxRecordAtt = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.directorySearcher1 = new System.DirectoryServices.DirectorySearcher();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.tabControl1.SuspendLayout();
            this.tbcPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowCurrent)).BeginInit();
            this.tbcPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).BeginInit();
            this.tbcUpdate.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).BeginInit();
            this.tbcDelete.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).BeginInit();
            this.tbcAllocateVol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateVol)).BeginInit();
            this.tbcAllocateDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateDon)).BeginInit();
            this.tbcRecordAtt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordAtt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecordAtt)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tbcPage1);
            this.tabControl1.Controls.Add(this.tbcPage2);
            this.tabControl1.Controls.Add(this.tbcUpdate);
            this.tabControl1.Controls.Add(this.tbcDelete);
            this.tabControl1.Controls.Add(this.tbcAllocateVol);
            this.tabControl1.Controls.Add(this.tbcAllocateDon);
            this.tabControl1.Controls.Add(this.tbcRecordAtt);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1119, 550);
            this.tabControl1.TabIndex = 0;
            // 
            // tbcPage1
            // 
            this.tbcPage1.Controls.Add(this.cbxViewSearch);
            this.tbcPage1.Controls.Add(this.dgvShowCurrent);
            this.tbcPage1.Controls.Add(this.label1);
            this.tbcPage1.Location = new System.Drawing.Point(4, 25);
            this.tbcPage1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcPage1.Name = "tbcPage1";
            this.tbcPage1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcPage1.Size = new System.Drawing.Size(1111, 521);
            this.tbcPage1.TabIndex = 0;
            this.tbcPage1.Text = "Current Events";
            this.tbcPage1.UseVisualStyleBackColor = true;
            // 
            // cbxViewSearch
            // 
            this.cbxViewSearch.FormattingEnabled = true;
            this.cbxViewSearch.Location = new System.Drawing.Point(609, 63);
            this.cbxViewSearch.Margin = new System.Windows.Forms.Padding(4);
            this.cbxViewSearch.Name = "cbxViewSearch";
            this.cbxViewSearch.Size = new System.Drawing.Size(160, 24);
            this.cbxViewSearch.TabIndex = 3;
            this.cbxViewSearch.SelectedIndexChanged += new System.EventHandler(this.cbxViewSearch_SelectedIndexChanged);
            this.cbxViewSearch.TextChanged += new System.EventHandler(this.cbxViewSearch_TextChanged);
            // 
            // dgvShowCurrent
            // 
            this.dgvShowCurrent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShowCurrent.Location = new System.Drawing.Point(21, 198);
            this.dgvShowCurrent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvShowCurrent.Name = "dgvShowCurrent";
            this.dgvShowCurrent.RowHeadersWidth = 51;
            this.dgvShowCurrent.RowTemplate.Height = 24;
            this.dgvShowCurrent.Size = new System.Drawing.Size(1079, 225);
            this.dgvShowCurrent.TabIndex = 2;
            this.dgvShowCurrent.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvShowCurrent_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(483, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search Events";
            // 
            // tbcPage2
            // 
            this.tbcPage2.Controls.Add(this.btnAdd);
            this.tbcPage2.Controls.Add(this.label5);
            this.tbcPage2.Controls.Add(this.label4);
            this.tbcPage2.Controls.Add(this.label3);
            this.tbcPage2.Controls.Add(this.dtpAddDate);
            this.tbcPage2.Controls.Add(this.txtAddDesc);
            this.tbcPage2.Controls.Add(this.txtAddName);
            this.tbcPage2.Controls.Add(this.dgvAdd);
            this.tbcPage2.Location = new System.Drawing.Point(4, 25);
            this.tbcPage2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcPage2.Name = "tbcPage2";
            this.tbcPage2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcPage2.Size = new System.Drawing.Size(1111, 521);
            this.tbcPage2.TabIndex = 1;
            this.tbcPage2.Text = "Add New Event";
            this.tbcPage2.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(878, 156);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(139, 48);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(43, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Name Of Event";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(43, 156);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Date";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(507, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Description";
            // 
            // dtpAddDate
            // 
            this.dtpAddDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAddDate.Location = new System.Drawing.Point(192, 156);
            this.dtpAddDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpAddDate.Name = "dtpAddDate";
            this.dtpAddDate.Size = new System.Drawing.Size(200, 22);
            this.dtpAddDate.TabIndex = 0;
            // 
            // txtAddDesc
            // 
            this.txtAddDesc.Location = new System.Drawing.Point(612, 60);
            this.txtAddDesc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddDesc.Name = "txtAddDesc";
            this.txtAddDesc.Size = new System.Drawing.Size(337, 22);
            this.txtAddDesc.TabIndex = 2;
            this.txtAddDesc.Text = "Please Enter a brief decsription";
            // 
            // txtAddName
            // 
            this.txtAddName.Location = new System.Drawing.Point(192, 66);
            this.txtAddName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddName.Name = "txtAddName";
            this.txtAddName.Size = new System.Drawing.Size(200, 22);
            this.txtAddName.TabIndex = 1;
            // 
            // dgvAdd
            // 
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(8, 230);
            this.dgvAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(1097, 230);
            this.dgvAdd.TabIndex = 0;
            // 
            // tbcUpdate
            // 
            this.tbcUpdate.Controls.Add(this.groupBox2);
            this.tbcUpdate.Controls.Add(this.label23);
            this.tbcUpdate.Controls.Add(this.cbxUpdateSearch);
            this.tbcUpdate.Controls.Add(this.btnUpdate);
            this.tbcUpdate.Controls.Add(this.dgvUpdate);
            this.tbcUpdate.Location = new System.Drawing.Point(4, 25);
            this.tbcUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcUpdate.Name = "tbcUpdate";
            this.tbcUpdate.Size = new System.Drawing.Size(1111, 521);
            this.tbcUpdate.TabIndex = 2;
            this.tbcUpdate.Text = "Update Events";
            this.tbcUpdate.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.txtUpdateName);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.dtpUpdateDate);
            this.groupBox2.Controls.Add(this.txtUpdateDesc);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Location = new System.Drawing.Point(8, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(425, 213);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Event Details";
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(6, 38);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(116, 16);
            this.label10.TabIndex = 0;
            this.label10.Text = "Name of Event:";
            // 
            // txtUpdateName
            // 
            this.txtUpdateName.Location = new System.Drawing.Point(129, 35);
            this.txtUpdateName.Name = "txtUpdateName";
            this.txtUpdateName.Size = new System.Drawing.Size(190, 22);
            this.txtUpdateName.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 83);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 16);
            this.label8.TabIndex = 7;
            this.label8.Text = "Event Date:";
            // 
            // dtpUpdateDate
            // 
            this.dtpUpdateDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpUpdateDate.Location = new System.Drawing.Point(129, 78);
            this.dtpUpdateDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpUpdateDate.Name = "dtpUpdateDate";
            this.dtpUpdateDate.Size = new System.Drawing.Size(200, 22);
            this.dtpUpdateDate.TabIndex = 4;
            // 
            // txtUpdateDesc
            // 
            this.txtUpdateDesc.Location = new System.Drawing.Point(129, 121);
            this.txtUpdateDesc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdateDesc.Multiline = true;
            this.txtUpdateDesc.Name = "txtUpdateDesc";
            this.txtUpdateDesc.Size = new System.Drawing.Size(237, 78);
            this.txtUpdateDesc.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 124);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(115, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "Event Description:";
            // 
            // label23
            // 
            this.label23.Location = new System.Drawing.Point(27, 254);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(116, 16);
            this.label23.TabIndex = 12;
            this.label23.Text = "Search Name of Event:";
            // 
            // cbxUpdateSearch
            // 
            this.cbxUpdateSearch.Location = new System.Drawing.Point(164, 246);
            this.cbxUpdateSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxUpdateSearch.Name = "cbxUpdateSearch";
            this.cbxUpdateSearch.Size = new System.Drawing.Size(121, 24);
            this.cbxUpdateSearch.TabIndex = 0;
            this.cbxUpdateSearch.SelectedIndexChanged += new System.EventHandler(this.cbxUpdateSearch_SelectedIndexChanged);
            this.cbxUpdateSearch.TextChanged += new System.EventHandler(this.cbxUpdateSearch_TextChanged);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(930, 222);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(139, 48);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Update Event";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.AllowUserToAddRows = false;
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(30, 282);
            this.dgvUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(1039, 226);
            this.dgvUpdate.TabIndex = 0;
            this.dgvUpdate.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellClick_1);
            // 
            // tbcDelete
            // 
            this.tbcDelete.Controls.Add(this.groupBox1);
            this.tbcDelete.Controls.Add(this.cbxDeleteSearch);
            this.tbcDelete.Controls.Add(this.btnDelete);
            this.tbcDelete.Controls.Add(this.label11);
            this.tbcDelete.Controls.Add(this.dgvDelete);
            this.tbcDelete.Location = new System.Drawing.Point(4, 25);
            this.tbcDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcDelete.Name = "tbcDelete";
            this.tbcDelete.Size = new System.Drawing.Size(1111, 521);
            this.tbcDelete.TabIndex = 3;
            this.tbcDelete.Text = "Delete Events";
            this.tbcDelete.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtDeleteName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtDeleteDesc);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.dtpDeleteDate);
            this.groupBox1.Location = new System.Drawing.Point(8, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(414, 240);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Event Details";
            // 
            // txtDeleteName
            // 
            this.txtDeleteName.Location = new System.Drawing.Point(154, 20);
            this.txtDeleteName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDeleteName.Name = "txtDeleteName";
            this.txtDeleteName.ReadOnly = true;
            this.txtDeleteName.Size = new System.Drawing.Size(136, 22);
            this.txtDeleteName.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(6, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Name of Event:";
            // 
            // txtDeleteDesc
            // 
            this.txtDeleteDesc.Location = new System.Drawing.Point(154, 101);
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
            this.label9.Location = new System.Drawing.Point(6, 101);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(115, 16);
            this.label9.TabIndex = 12;
            this.label9.Text = "Event Description:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 57);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 16);
            this.label6.TabIndex = 13;
            this.label6.Text = "Event Date:";
            // 
            // dtpDeleteDate
            // 
            this.dtpDeleteDate.Enabled = false;
            this.dtpDeleteDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDeleteDate.Location = new System.Drawing.Point(154, 57);
            this.dtpDeleteDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDeleteDate.Name = "dtpDeleteDate";
            this.dtpDeleteDate.Size = new System.Drawing.Size(174, 22);
            this.dtpDeleteDate.TabIndex = 11;
            // 
            // cbxDeleteSearch
            // 
            this.cbxDeleteSearch.Location = new System.Drawing.Point(204, 276);
            this.cbxDeleteSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxDeleteSearch.Name = "cbxDeleteSearch";
            this.cbxDeleteSearch.Size = new System.Drawing.Size(151, 24);
            this.cbxDeleteSearch.TabIndex = 8;
            this.cbxDeleteSearch.SelectedIndexChanged += new System.EventHandler(this.cbxDeleteSearch_SelectedIndexChanged);
            this.cbxDeleteSearch.TextChanged += new System.EventHandler(this.cbxDeleteSearch_TextChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(877, 239);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(167, 50);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(49, 284);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(127, 16);
            this.label11.TabIndex = 2;
            this.label11.Text = "Search Event Name";
            // 
            // dgvDelete
            // 
            this.dgvDelete.AllowUserToAddRows = false;
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(43, 312);
            this.dgvDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(1039, 196);
            this.dgvDelete.TabIndex = 0;
            this.dgvDelete.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellClick_1);
            // 
            // tbcAllocateVol
            // 
            this.tbcAllocateVol.Controls.Add(this.label22);
            this.tbcAllocateVol.Controls.Add(this.txtHoursVol);
            this.tbcAllocateVol.Controls.Add(this.label19);
            this.tbcAllocateVol.Controls.Add(this.txtVolLName);
            this.tbcAllocateVol.Controls.Add(this.btnAllocateVol);
            this.tbcAllocateVol.Controls.Add(this.cbxVolEvent);
            this.tbcAllocateVol.Controls.Add(this.label15);
            this.tbcAllocateVol.Controls.Add(this.cbxVolFName);
            this.tbcAllocateVol.Controls.Add(this.label14);
            this.tbcAllocateVol.Controls.Add(this.dgvAllocateVol);
            this.tbcAllocateVol.Controls.Add(this.label20);
            this.tbcAllocateVol.Location = new System.Drawing.Point(4, 25);
            this.tbcAllocateVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcAllocateVol.Name = "tbcAllocateVol";
            this.tbcAllocateVol.Size = new System.Drawing.Size(1111, 521);
            this.tbcAllocateVol.TabIndex = 4;
            this.tbcAllocateVol.Text = "Allocate Volunteers to an Event";
            this.tbcAllocateVol.UseVisualStyleBackColor = true;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(511, 154);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(214, 16);
            this.label22.TabIndex = 12;
            this.label22.Text = "[Confirm that volunteer is allocated]";
            // 
            // txtHoursVol
            // 
            this.txtHoursVol.Location = new System.Drawing.Point(173, 292);
            this.txtHoursVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtHoursVol.Name = "txtHoursVol";
            this.txtHoursVol.Size = new System.Drawing.Size(188, 22);
            this.txtHoursVol.TabIndex = 11;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(19, 236);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(131, 16);
            this.label19.TabIndex = 9;
            this.label19.Text = "Volunters Last Name";
            // 
            // txtVolLName
            // 
            this.txtVolLName.Location = new System.Drawing.Point(173, 230);
            this.txtVolLName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtVolLName.Name = "txtVolLName";
            this.txtVolLName.Size = new System.Drawing.Size(188, 22);
            this.txtVolLName.TabIndex = 8;
            // 
            // btnAllocateVol
            // 
            this.btnAllocateVol.Location = new System.Drawing.Point(285, 386);
            this.btnAllocateVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAllocateVol.Name = "btnAllocateVol";
            this.btnAllocateVol.Size = new System.Drawing.Size(140, 42);
            this.btnAllocateVol.TabIndex = 7;
            this.btnAllocateVol.Text = "Allocate Volunteers";
            this.btnAllocateVol.UseVisualStyleBackColor = true;
            // 
            // cbxVolEvent
            // 
            this.cbxVolEvent.FormattingEnabled = true;
            this.cbxVolEvent.Location = new System.Drawing.Point(173, 75);
            this.cbxVolEvent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxVolEvent.Name = "cbxVolEvent";
            this.cbxVolEvent.Size = new System.Drawing.Size(188, 24);
            this.cbxVolEvent.TabIndex = 6;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(19, 82);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(100, 16);
            this.label15.TabIndex = 5;
            this.label15.Text = "Name of event: ";
            // 
            // cbxVolFName
            // 
            this.cbxVolFName.FormattingEnabled = true;
            this.cbxVolFName.Location = new System.Drawing.Point(173, 150);
            this.cbxVolFName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxVolFName.Name = "cbxVolFName";
            this.cbxVolFName.Size = new System.Drawing.Size(188, 24);
            this.cbxVolFName.TabIndex = 4;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(19, 158);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(138, 16);
            this.label14.TabIndex = 3;
            this.label14.Text = "Volunteer First Name: ";
            // 
            // dgvAllocateVol
            // 
            this.dgvAllocateVol.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllocateVol.Location = new System.Drawing.Point(485, 191);
            this.dgvAllocateVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAllocateVol.Name = "dgvAllocateVol";
            this.dgvAllocateVol.RowHeadersWidth = 51;
            this.dgvAllocateVol.RowTemplate.Height = 24;
            this.dgvAllocateVol.Size = new System.Drawing.Size(593, 249);
            this.dgvAllocateVol.TabIndex = 0;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(19, 298);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(119, 16);
            this.label20.TabIndex = 10;
            this.label20.Text = "Hours Volunteered";
            // 
            // tbcAllocateDon
            // 
            this.tbcAllocateDon.Controls.Add(this.lblDonConfirm);
            this.tbcAllocateDon.Controls.Add(this.splitter1);
            this.tbcAllocateDon.Controls.Add(this.btnAllocateDon);
            this.tbcAllocateDon.Controls.Add(this.cbxDonEvent);
            this.tbcAllocateDon.Controls.Add(this.label16);
            this.tbcAllocateDon.Controls.Add(this.cbxDonType);
            this.tbcAllocateDon.Controls.Add(this.label17);
            this.tbcAllocateDon.Controls.Add(this.dgvAllocateDon);
            this.tbcAllocateDon.Location = new System.Drawing.Point(4, 25);
            this.tbcAllocateDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcAllocateDon.Name = "tbcAllocateDon";
            this.tbcAllocateDon.Size = new System.Drawing.Size(1111, 521);
            this.tbcAllocateDon.TabIndex = 5;
            this.tbcAllocateDon.Text = "Allocate Donations to an Event";
            this.tbcAllocateDon.UseVisualStyleBackColor = true;
            // 
            // lblDonConfirm
            // 
            this.lblDonConfirm.AutoSize = true;
            this.lblDonConfirm.Location = new System.Drawing.Point(489, 159);
            this.lblDonConfirm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDonConfirm.Name = "lblDonConfirm";
            this.lblDonConfirm.Size = new System.Drawing.Size(228, 16);
            this.lblDonConfirm.TabIndex = 16;
            this.lblDonConfirm.Text = "[Confirm that donations are allocated]";
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 521);
            this.splitter1.TabIndex = 0;
            this.splitter1.TabStop = false;
            // 
            // btnAllocateDon
            // 
            this.btnAllocateDon.Location = new System.Drawing.Point(217, 306);
            this.btnAllocateDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAllocateDon.Name = "btnAllocateDon";
            this.btnAllocateDon.Size = new System.Drawing.Size(140, 42);
            this.btnAllocateDon.TabIndex = 15;
            this.btnAllocateDon.Text = "Allocate Donations";
            this.btnAllocateDon.UseVisualStyleBackColor = true;
            // 
            // cbxDonEvent
            // 
            this.cbxDonEvent.FormattingEnabled = true;
            this.cbxDonEvent.Location = new System.Drawing.Point(169, 80);
            this.cbxDonEvent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxDonEvent.Name = "cbxDonEvent";
            this.cbxDonEvent.Size = new System.Drawing.Size(188, 24);
            this.cbxDonEvent.TabIndex = 14;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(21, 89);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(103, 16);
            this.label16.TabIndex = 13;
            this.label16.Text = "Name Of Event: ";
            // 
            // cbxDonType
            // 
            this.cbxDonType.FormattingEnabled = true;
            this.cbxDonType.Location = new System.Drawing.Point(169, 159);
            this.cbxDonType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxDonType.Name = "cbxDonType";
            this.cbxDonType.Size = new System.Drawing.Size(188, 24);
            this.cbxDonType.TabIndex = 12;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(25, 162);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(99, 16);
            this.label17.TabIndex = 11;
            this.label17.Text = "Donation Type ";
            // 
            // dgvAllocateDon
            // 
            this.dgvAllocateDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllocateDon.Location = new System.Drawing.Point(493, 190);
            this.dgvAllocateDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAllocateDon.Name = "dgvAllocateDon";
            this.dgvAllocateDon.RowHeadersWidth = 51;
            this.dgvAllocateDon.RowTemplate.Height = 24;
            this.dgvAllocateDon.Size = new System.Drawing.Size(593, 249);
            this.dgvAllocateDon.TabIndex = 8;
            // 
            // tbcRecordAtt
            // 
            this.tbcRecordAtt.Controls.Add(this.btnRecordAtt);
            this.tbcRecordAtt.Controls.Add(this.dgvRecordAtt);
            this.tbcRecordAtt.Controls.Add(this.label18);
            this.tbcRecordAtt.Controls.Add(this.nudRecordAtt);
            this.tbcRecordAtt.Controls.Add(this.cbxRecordAtt);
            this.tbcRecordAtt.Controls.Add(this.label13);
            this.tbcRecordAtt.Location = new System.Drawing.Point(4, 25);
            this.tbcRecordAtt.Name = "tbcRecordAtt";
            this.tbcRecordAtt.Size = new System.Drawing.Size(1111, 521);
            this.tbcRecordAtt.TabIndex = 6;
            this.tbcRecordAtt.Text = "Record Number of Atendees";
            this.tbcRecordAtt.UseVisualStyleBackColor = true;
            // 
            // btnRecordAtt
            // 
            this.btnRecordAtt.Location = new System.Drawing.Point(767, 111);
            this.btnRecordAtt.Name = "btnRecordAtt";
            this.btnRecordAtt.Size = new System.Drawing.Size(161, 53);
            this.btnRecordAtt.TabIndex = 5;
            this.btnRecordAtt.Text = "Record Attendence";
            this.btnRecordAtt.UseVisualStyleBackColor = true;
            this.btnRecordAtt.Click += new System.EventHandler(this.btnRecordAtt_Click);
            // 
            // dgvRecordAtt
            // 
            this.dgvRecordAtt.AllowUserToAddRows = false;
            this.dgvRecordAtt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecordAtt.Location = new System.Drawing.Point(21, 198);
            this.dgvRecordAtt.Name = "dgvRecordAtt";
            this.dgvRecordAtt.RowHeadersWidth = 51;
            this.dgvRecordAtt.RowTemplate.Height = 24;
            this.dgvRecordAtt.Size = new System.Drawing.Size(1042, 211);
            this.dgvRecordAtt.TabIndex = 4;
            this.dgvRecordAtt.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecordAtt_CellClick);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(94, 134);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(133, 16);
            this.label18.TabIndex = 3;
            this.label18.Text = "Number of Attendees";
            // 
            // nudRecordAtt
            // 
            this.nudRecordAtt.Location = new System.Drawing.Point(308, 128);
            this.nudRecordAtt.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudRecordAtt.Name = "nudRecordAtt";
            this.nudRecordAtt.Size = new System.Drawing.Size(120, 22);
            this.nudRecordAtt.TabIndex = 2;
            // 
            // cbxRecordAtt
            // 
            this.cbxRecordAtt.FormattingEnabled = true;
            this.cbxRecordAtt.Location = new System.Drawing.Point(308, 63);
            this.cbxRecordAtt.Name = "cbxRecordAtt";
            this.cbxRecordAtt.Size = new System.Drawing.Size(121, 24);
            this.cbxRecordAtt.TabIndex = 1;
            this.cbxRecordAtt.SelectedIndexChanged += new System.EventHandler(this.cbxRecordAtt_SelectedIndexChanged);
            this.cbxRecordAtt.TextChanged += new System.EventHandler(this.cbxRecordAtt_TextChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(94, 63);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(95, 16);
            this.label13.TabIndex = 0;
            this.label13.Text = "Nmae of Event";
            // 
            // directorySearcher1
            // 
            this.directorySearcher1.ClientTimeout = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerPageTimeLimit = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerTimeLimit = System.TimeSpan.Parse("-00:00:01");
            // 
            // frmMaintainEvents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1116, 544);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmMaintainEvents";
            this.Text = "Maintain Events";
            this.tabControl1.ResumeLayout(false);
            this.tbcPage1.ResumeLayout(false);
            this.tbcPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowCurrent)).EndInit();
            this.tbcPage2.ResumeLayout(false);
            this.tbcPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).EndInit();
            this.tbcUpdate.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            this.tbcDelete.ResumeLayout(false);
            this.tbcDelete.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).EndInit();
            this.tbcAllocateVol.ResumeLayout(false);
            this.tbcAllocateVol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateVol)).EndInit();
            this.tbcAllocateDon.ResumeLayout(false);
            this.tbcAllocateDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateDon)).EndInit();
            this.tbcRecordAtt.ResumeLayout(false);
            this.tbcRecordAtt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordAtt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecordAtt)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbcPage1;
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
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.ComboBox cbxUpdateSearch;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dgvDelete;
        private System.Windows.Forms.TextBox txtDeleteName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TabPage tbcAllocateVol;
        private System.Windows.Forms.TabPage tbcAllocateDon;
        private System.Windows.Forms.DataGridView dgvAllocateVol;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cbxVolFName;
        private System.Windows.Forms.ComboBox cbxVolEvent;
        private System.Windows.Forms.Button btnAllocateVol;
        private System.Windows.Forms.Button btnAllocateDon;
        private System.Windows.Forms.ComboBox cbxDonEvent;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox cbxDonType;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.DataGridView dgvAllocateDon;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtVolLName;
        private System.Windows.Forms.TextBox txtHoursVol;
        private System.Windows.Forms.Label label20;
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
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.NumericUpDown nudRecordAtt;
        private System.Windows.Forms.ComboBox cbxRecordAtt;
        private System.Windows.Forms.Button btnRecordAtt;
        private System.Windows.Forms.DataGridView dgvRecordAtt;
        private System.Windows.Forms.TextBox txtUpdateName;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TabPage tbcPage2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpAddDate;
        private System.Windows.Forms.TextBox txtAddDesc;
        private System.Windows.Forms.TextBox txtAddName;
        private System.Windows.Forms.DataGridView dgvAdd;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}