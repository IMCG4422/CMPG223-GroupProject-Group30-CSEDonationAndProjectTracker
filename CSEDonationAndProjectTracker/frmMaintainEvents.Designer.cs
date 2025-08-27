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
            this.dgvShowCurrent = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearchEvet = new System.Windows.Forms.TextBox();
            this.tbcPage2 = new System.Windows.Forms.TabPage();
            this.btnRefreshAdd = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAddSearch = new System.Windows.Forms.TextBox();
            this.dtpAddDate = new System.Windows.Forms.DateTimePicker();
            this.txtAddDesctription = new System.Windows.Forms.TextBox();
            this.txtAddName = new System.Windows.Forms.TextBox();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.tbcUpdate = new System.Windows.Forms.TabPage();
            this.cbxEventID = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnUpdateRefresh = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpUpdateDate = new System.Windows.Forms.DateTimePicker();
            this.txtUpdateSearch = new System.Windows.Forms.TextBox();
            this.txtUpdateDescription = new System.Windows.Forms.TextBox();
            this.txtUpdateName = new System.Windows.Forms.TextBox();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.tbcDelete = new System.Windows.Forms.TabPage();
            this.btnDelete = new System.Windows.Forms.Button();
            this.tbxDeleteRefresh = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.txtDeleteSearch = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbxDeleteUserID = new System.Windows.Forms.ComboBox();
            this.dgvDelete = new System.Windows.Forms.DataGridView();
            this.tbcAllocateVol = new System.Windows.Forms.TabPage();
            this.txtHourVol = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtVolLName = new System.Windows.Forms.TextBox();
            this.btnAllocateVol = new System.Windows.Forms.Button();
            this.cbxEventName = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.cbxVolFirstName = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtSearchAllocateVol = new System.Windows.Forms.TextBox();
            this.dgvAllocateVol = new System.Windows.Forms.DataGridView();
            this.label20 = new System.Windows.Forms.Label();
            this.tbcAllocateDon = new System.Windows.Forms.TabPage();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.btnAllocateDonation = new System.Windows.Forms.Button();
            this.cbxEventForDonations = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.cbxDonationType = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txtSearchAllocateDon = new System.Windows.Forms.TextBox();
            this.dgvAllocateDon = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.directorySearcher1 = new System.DirectoryServices.DirectorySearcher();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.tabControl1.SuspendLayout();
            this.tbcPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowCurrent)).BeginInit();
            this.tbcPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).BeginInit();
            this.tbcUpdate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).BeginInit();
            this.tbcDelete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).BeginInit();
            this.tbcAllocateVol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateVol)).BeginInit();
            this.tbcAllocateDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateDon)).BeginInit();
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
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1119, 550);
            this.tabControl1.TabIndex = 0;
            // 
            // tbcPage1
            // 
            this.tbcPage1.Controls.Add(this.dgvShowCurrent);
            this.tbcPage1.Controls.Add(this.label1);
            this.tbcPage1.Controls.Add(this.txtSearchEvet);
            this.tbcPage1.Location = new System.Drawing.Point(4, 25);
            this.tbcPage1.Name = "tbcPage1";
            this.tbcPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tbcPage1.Size = new System.Drawing.Size(1111, 521);
            this.tbcPage1.TabIndex = 0;
            this.tbcPage1.Text = "View";
            this.tbcPage1.UseVisualStyleBackColor = true;
            // 
            // dgvShowCurrent
            // 
            this.dgvShowCurrent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShowCurrent.Location = new System.Drawing.Point(21, 198);
            this.dgvShowCurrent.Name = "dgvShowCurrent";
            this.dgvShowCurrent.RowHeadersWidth = 51;
            this.dgvShowCurrent.RowTemplate.Height = 24;
            this.dgvShowCurrent.Size = new System.Drawing.Size(1079, 225);
            this.dgvShowCurrent.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(490, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search Events";
            // 
            // txtSearchEvet
            // 
            this.txtSearchEvet.Location = new System.Drawing.Point(621, 100);
            this.txtSearchEvet.Name = "txtSearchEvet";
            this.txtSearchEvet.Size = new System.Drawing.Size(176, 22);
            this.txtSearchEvet.TabIndex = 0;
            // 
            // tbcPage2
            // 
            this.tbcPage2.Controls.Add(this.btnRefreshAdd);
            this.tbcPage2.Controls.Add(this.btnAdd);
            this.tbcPage2.Controls.Add(this.label5);
            this.tbcPage2.Controls.Add(this.label4);
            this.tbcPage2.Controls.Add(this.label3);
            this.tbcPage2.Controls.Add(this.label2);
            this.tbcPage2.Controls.Add(this.txtAddSearch);
            this.tbcPage2.Controls.Add(this.dtpAddDate);
            this.tbcPage2.Controls.Add(this.txtAddDesctription);
            this.tbcPage2.Controls.Add(this.txtAddName);
            this.tbcPage2.Controls.Add(this.dgvAdd);
            this.tbcPage2.Location = new System.Drawing.Point(4, 25);
            this.tbcPage2.Name = "tbcPage2";
            this.tbcPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tbcPage2.Size = new System.Drawing.Size(1111, 521);
            this.tbcPage2.TabIndex = 1;
            this.tbcPage2.Text = "Add";
            this.tbcPage2.UseVisualStyleBackColor = true;
            // 
            // btnRefreshAdd
            // 
            this.btnRefreshAdd.Location = new System.Drawing.Point(919, 139);
            this.btnRefreshAdd.Name = "btnRefreshAdd";
            this.btnRefreshAdd.Size = new System.Drawing.Size(138, 48);
            this.btnRefreshAdd.TabIndex = 9;
            this.btnRefreshAdd.Text = "Refresh Table";
            this.btnRefreshAdd.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(337, 348);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(138, 48);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(43, 77);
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
            this.label3.Location = new System.Drawing.Point(43, 257);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Description";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(595, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Search Name Of Event";
            // 
            // txtAddSearch
            // 
            this.txtAddSearch.Location = new System.Drawing.Point(800, 80);
            this.txtAddSearch.Name = "txtAddSearch";
            this.txtAddSearch.Size = new System.Drawing.Size(266, 22);
            this.txtAddSearch.TabIndex = 3;
            // 
            // dtpAddDate
            // 
            this.dtpAddDate.Location = new System.Drawing.Point(192, 156);
            this.dtpAddDate.Name = "dtpAddDate";
            this.dtpAddDate.Size = new System.Drawing.Size(200, 22);
            this.dtpAddDate.TabIndex = 0;
            // 
            // txtAddDesctription
            // 
            this.txtAddDesctription.Location = new System.Drawing.Point(179, 251);
            this.txtAddDesctription.Name = "txtAddDesctription";
            this.txtAddDesctription.Size = new System.Drawing.Size(337, 22);
            this.txtAddDesctription.TabIndex = 2;
            this.txtAddDesctription.Text = "Please Enter a brief decsription4";
            // 
            // txtAddName
            // 
            this.txtAddName.Location = new System.Drawing.Point(192, 77);
            this.txtAddName.Name = "txtAddName";
            this.txtAddName.Size = new System.Drawing.Size(133, 22);
            this.txtAddName.TabIndex = 1;
            // 
            // dgvAdd
            // 
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(540, 193);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(568, 230);
            this.dgvAdd.TabIndex = 0;
            // 
            // tbcUpdate
            // 
            this.tbcUpdate.Controls.Add(this.cbxEventID);
            this.tbcUpdate.Controls.Add(this.label10);
            this.tbcUpdate.Controls.Add(this.btnUpdate);
            this.tbcUpdate.Controls.Add(this.btnUpdateRefresh);
            this.tbcUpdate.Controls.Add(this.label9);
            this.tbcUpdate.Controls.Add(this.label8);
            this.tbcUpdate.Controls.Add(this.label7);
            this.tbcUpdate.Controls.Add(this.label6);
            this.tbcUpdate.Controls.Add(this.dtpUpdateDate);
            this.tbcUpdate.Controls.Add(this.txtUpdateSearch);
            this.tbcUpdate.Controls.Add(this.txtUpdateDescription);
            this.tbcUpdate.Controls.Add(this.txtUpdateName);
            this.tbcUpdate.Controls.Add(this.dgvUpdate);
            this.tbcUpdate.Location = new System.Drawing.Point(4, 25);
            this.tbcUpdate.Name = "tbcUpdate";
            this.tbcUpdate.Size = new System.Drawing.Size(1111, 521);
            this.tbcUpdate.TabIndex = 2;
            this.tbcUpdate.Text = "Update";
            this.tbcUpdate.UseVisualStyleBackColor = true;
            // 
            // cbxEventID
            // 
            this.cbxEventID.Location = new System.Drawing.Point(134, 56);
            this.cbxEventID.Name = "cbxEventID";
            this.cbxEventID.Size = new System.Drawing.Size(121, 24);
            this.cbxEventID.TabIndex = 0;
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(26, 59);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(75, 21);
            this.label10.TabIndex = 0;
            this.label10.Text = "Event ID";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(329, 315);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(138, 48);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnUpdateRefresh
            // 
            this.btnUpdateRefresh.Location = new System.Drawing.Point(797, 149);
            this.btnUpdateRefresh.Name = "btnUpdateRefresh";
            this.btnUpdateRefresh.Size = new System.Drawing.Size(119, 47);
            this.btnUpdateRefresh.TabIndex = 9;
            this.btnUpdateRefresh.Text = "Refresh Table";
            this.btnUpdateRefresh.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(26, 123);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(44, 16);
            this.label9.TabIndex = 8;
            this.label9.Text = "Name";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(26, 179);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(36, 16);
            this.label8.TabIndex = 7;
            this.label8.Text = "Date";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(26, 262);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "Description";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(578, 109);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Search Name";
            // 
            // dtpUpdateDate
            // 
            this.dtpUpdateDate.Location = new System.Drawing.Point(134, 173);
            this.dtpUpdateDate.Name = "dtpUpdateDate";
            this.dtpUpdateDate.Size = new System.Drawing.Size(200, 22);
            this.dtpUpdateDate.TabIndex = 4;
            // 
            // txtUpdateSearch
            // 
            this.txtUpdateSearch.Location = new System.Drawing.Point(717, 106);
            this.txtUpdateSearch.Name = "txtUpdateSearch";
            this.txtUpdateSearch.Size = new System.Drawing.Size(192, 22);
            this.txtUpdateSearch.TabIndex = 3;
            // 
            // txtUpdateDescription
            // 
            this.txtUpdateDescription.Location = new System.Drawing.Point(134, 256);
            this.txtUpdateDescription.Name = "txtUpdateDescription";
            this.txtUpdateDescription.Size = new System.Drawing.Size(333, 22);
            this.txtUpdateDescription.TabIndex = 2;
            // 
            // txtUpdateName
            // 
            this.txtUpdateName.Location = new System.Drawing.Point(134, 117);
            this.txtUpdateName.Name = "txtUpdateName";
            this.txtUpdateName.Size = new System.Drawing.Size(145, 22);
            this.txtUpdateName.TabIndex = 1;
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(490, 211);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(618, 296);
            this.dgvUpdate.TabIndex = 0;
            // 
            // tbcDelete
            // 
            this.tbcDelete.Controls.Add(this.btnDelete);
            this.tbcDelete.Controls.Add(this.tbxDeleteRefresh);
            this.tbcDelete.Controls.Add(this.label12);
            this.tbcDelete.Controls.Add(this.txtDeleteSearch);
            this.tbcDelete.Controls.Add(this.label11);
            this.tbcDelete.Controls.Add(this.cbxDeleteUserID);
            this.tbcDelete.Controls.Add(this.dgvDelete);
            this.tbcDelete.Location = new System.Drawing.Point(4, 25);
            this.tbcDelete.Name = "tbcDelete";
            this.tbcDelete.Size = new System.Drawing.Size(1111, 521);
            this.tbcDelete.TabIndex = 3;
            this.tbcDelete.Text = "Delete";
            this.tbcDelete.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(52, 246);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(237, 85);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // tbxDeleteRefresh
            // 
            this.tbxDeleteRefresh.Location = new System.Drawing.Point(923, 131);
            this.tbxDeleteRefresh.Name = "tbxDeleteRefresh";
            this.tbxDeleteRefresh.Size = new System.Drawing.Size(75, 23);
            this.tbxDeleteRefresh.TabIndex = 5;
            this.tbxDeleteRefresh.Text = "Refresh Table";
            this.tbxDeleteRefresh.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(49, 131);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(57, 16);
            this.label12.TabIndex = 4;
            this.label12.Text = "Event ID";
            // 
            // txtDeleteSearch
            // 
            this.txtDeleteSearch.Location = new System.Drawing.Point(678, 73);
            this.txtDeleteSearch.Name = "txtDeleteSearch";
            this.txtDeleteSearch.Size = new System.Drawing.Size(397, 22);
            this.txtDeleteSearch.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(522, 79);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(127, 16);
            this.label11.TabIndex = 2;
            this.label11.Text = "Search Event Name";
            // 
            // cbxDeleteUserID
            // 
            this.cbxDeleteUserID.FormattingEnabled = true;
            this.cbxDeleteUserID.Location = new System.Drawing.Point(157, 123);
            this.cbxDeleteUserID.Name = "cbxDeleteUserID";
            this.cbxDeleteUserID.Size = new System.Drawing.Size(132, 24);
            this.cbxDeleteUserID.TabIndex = 1;
            // 
            // dgvDelete
            // 
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(315, 178);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(770, 297);
            this.dgvDelete.TabIndex = 0;
            // 
            // tbcAllocateVol
            // 
            this.tbcAllocateVol.Controls.Add(this.txtHourVol);
            this.tbcAllocateVol.Controls.Add(this.label19);
            this.tbcAllocateVol.Controls.Add(this.txtVolLName);
            this.tbcAllocateVol.Controls.Add(this.btnAllocateVol);
            this.tbcAllocateVol.Controls.Add(this.cbxEventName);
            this.tbcAllocateVol.Controls.Add(this.label15);
            this.tbcAllocateVol.Controls.Add(this.cbxVolFirstName);
            this.tbcAllocateVol.Controls.Add(this.label14);
            this.tbcAllocateVol.Controls.Add(this.label13);
            this.tbcAllocateVol.Controls.Add(this.txtSearchAllocateVol);
            this.tbcAllocateVol.Controls.Add(this.dgvAllocateVol);
            this.tbcAllocateVol.Controls.Add(this.label20);
            this.tbcAllocateVol.Location = new System.Drawing.Point(4, 25);
            this.tbcAllocateVol.Name = "tbcAllocateVol";
            this.tbcAllocateVol.Size = new System.Drawing.Size(1111, 521);
            this.tbcAllocateVol.TabIndex = 4;
            this.tbcAllocateVol.Text = "Allocate Volunteers";
            this.tbcAllocateVol.UseVisualStyleBackColor = true;
            // 
            // txtHourVol
            // 
            this.txtHourVol.Location = new System.Drawing.Point(174, 292);
            this.txtHourVol.Name = "txtHourVol";
            this.txtHourVol.Size = new System.Drawing.Size(188, 22);
            this.txtHourVol.TabIndex = 11;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(18, 236);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(131, 16);
            this.label19.TabIndex = 9;
            this.label19.Text = "Volunters Last Name";
            // 
            // txtVolLName
            // 
            this.txtVolLName.Location = new System.Drawing.Point(174, 230);
            this.txtVolLName.Name = "txtVolLName";
            this.txtVolLName.Size = new System.Drawing.Size(188, 22);
            this.txtVolLName.TabIndex = 8;
            // 
            // btnAllocateVol
            // 
            this.btnAllocateVol.Location = new System.Drawing.Point(286, 387);
            this.btnAllocateVol.Name = "btnAllocateVol";
            this.btnAllocateVol.Size = new System.Drawing.Size(140, 42);
            this.btnAllocateVol.TabIndex = 7;
            this.btnAllocateVol.Text = "Allocate";
            this.btnAllocateVol.UseVisualStyleBackColor = true;
            // 
            // cbxEventName
            // 
            this.cbxEventName.FormattingEnabled = true;
            this.cbxEventName.Location = new System.Drawing.Point(174, 75);
            this.cbxEventName.Name = "cbxEventName";
            this.cbxEventName.Size = new System.Drawing.Size(188, 24);
            this.cbxEventName.TabIndex = 6;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(18, 83);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(100, 16);
            this.label15.TabIndex = 5;
            this.label15.Text = "Name of event: ";
            // 
            // cbxVolFirstName
            // 
            this.cbxVolFirstName.FormattingEnabled = true;
            this.cbxVolFirstName.Location = new System.Drawing.Point(174, 150);
            this.cbxVolFirstName.Name = "cbxVolFirstName";
            this.cbxVolFirstName.Size = new System.Drawing.Size(188, 24);
            this.cbxVolFirstName.TabIndex = 4;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(18, 158);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(138, 16);
            this.label14.TabIndex = 3;
            this.label14.Text = "Volunteer First Name: ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(658, 89);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(110, 16);
            this.label13.TabIndex = 2;
            this.label13.Text = "Search For Event";
            // 
            // txtSearchAllocateVol
            // 
            this.txtSearchAllocateVol.Location = new System.Drawing.Point(800, 83);
            this.txtSearchAllocateVol.Name = "txtSearchAllocateVol";
            this.txtSearchAllocateVol.Size = new System.Drawing.Size(270, 22);
            this.txtSearchAllocateVol.TabIndex = 1;
            // 
            // dgvAllocateVol
            // 
            this.dgvAllocateVol.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllocateVol.Location = new System.Drawing.Point(486, 191);
            this.dgvAllocateVol.Name = "dgvAllocateVol";
            this.dgvAllocateVol.RowHeadersWidth = 51;
            this.dgvAllocateVol.RowTemplate.Height = 24;
            this.dgvAllocateVol.Size = new System.Drawing.Size(593, 249);
            this.dgvAllocateVol.TabIndex = 0;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(18, 298);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(119, 16);
            this.label20.TabIndex = 10;
            this.label20.Text = "Hours Volunteered";
            // 
            // tbcAllocateDon
            // 
            this.tbcAllocateDon.Controls.Add(this.splitter1);
            this.tbcAllocateDon.Controls.Add(this.btnAllocateDonation);
            this.tbcAllocateDon.Controls.Add(this.cbxEventForDonations);
            this.tbcAllocateDon.Controls.Add(this.label16);
            this.tbcAllocateDon.Controls.Add(this.cbxDonationType);
            this.tbcAllocateDon.Controls.Add(this.label17);
            this.tbcAllocateDon.Controls.Add(this.label18);
            this.tbcAllocateDon.Controls.Add(this.txtSearchAllocateDon);
            this.tbcAllocateDon.Controls.Add(this.dgvAllocateDon);
            this.tbcAllocateDon.Location = new System.Drawing.Point(4, 25);
            this.tbcAllocateDon.Name = "tbcAllocateDon";
            this.tbcAllocateDon.Size = new System.Drawing.Size(1111, 521);
            this.tbcAllocateDon.TabIndex = 5;
            this.tbcAllocateDon.Text = "Allocate Donations";
            this.tbcAllocateDon.UseVisualStyleBackColor = true;
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 521);
            this.splitter1.TabIndex = 0;
            this.splitter1.TabStop = false;
            // 
            // btnAllocateDonation
            // 
            this.btnAllocateDonation.Location = new System.Drawing.Point(217, 306);
            this.btnAllocateDonation.Name = "btnAllocateDonation";
            this.btnAllocateDonation.Size = new System.Drawing.Size(140, 42);
            this.btnAllocateDonation.TabIndex = 15;
            this.btnAllocateDonation.Text = "Allocate";
            this.btnAllocateDonation.UseVisualStyleBackColor = true;
            // 
            // cbxEventForDonations
            // 
            this.cbxEventForDonations.FormattingEnabled = true;
            this.cbxEventForDonations.Location = new System.Drawing.Point(169, 80);
            this.cbxEventForDonations.Name = "cbxEventForDonations";
            this.cbxEventForDonations.Size = new System.Drawing.Size(188, 24);
            this.cbxEventForDonations.TabIndex = 14;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(21, 88);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(103, 16);
            this.label16.TabIndex = 13;
            this.label16.Text = "Name Of Event: ";
            // 
            // cbxDonationType
            // 
            this.cbxDonationType.FormattingEnabled = true;
            this.cbxDonationType.Location = new System.Drawing.Point(169, 159);
            this.cbxDonationType.Name = "cbxDonationType";
            this.cbxDonationType.Size = new System.Drawing.Size(188, 24);
            this.cbxDonationType.TabIndex = 12;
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
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(609, 88);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(110, 16);
            this.label18.TabIndex = 10;
            this.label18.Text = "Search For Event";
            // 
            // txtSearchAllocateDon
            // 
            this.txtSearchAllocateDon.Location = new System.Drawing.Point(807, 82);
            this.txtSearchAllocateDon.Name = "txtSearchAllocateDon";
            this.txtSearchAllocateDon.Size = new System.Drawing.Size(270, 22);
            this.txtSearchAllocateDon.TabIndex = 9;
            // 
            // dgvAllocateDon
            // 
            this.dgvAllocateDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllocateDon.Location = new System.Drawing.Point(493, 190);
            this.dgvAllocateDon.Name = "dgvAllocateDon";
            this.dgvAllocateDon.RowHeadersWidth = 51;
            this.dgvAllocateDon.RowTemplate.Height = 24;
            this.dgvAllocateDon.Size = new System.Drawing.Size(593, 249);
            this.dgvAllocateDon.TabIndex = 8;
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
            this.tbcUpdate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            this.tbcDelete.ResumeLayout(false);
            this.tbcDelete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).EndInit();
            this.tbcAllocateVol.ResumeLayout(false);
            this.tbcAllocateVol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateVol)).EndInit();
            this.tbcAllocateDon.ResumeLayout(false);
            this.tbcAllocateDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocateDon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbcPage1;
        private System.Windows.Forms.TabPage tbcPage2;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.TabPage tbcUpdate;
        private System.Windows.Forms.TabPage tbcDelete;
        private System.Windows.Forms.TextBox txtSearchEvet;
        private System.Windows.Forms.DataGridView dgvShowCurrent;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAddDesctription;
        private System.Windows.Forms.TextBox txtAddName;
        private System.Windows.Forms.DataGridView dgvAdd;
        private System.DirectoryServices.DirectorySearcher directorySearcher1;
        private System.Windows.Forms.DateTimePicker dtpAddDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAddSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvUpdate;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.TextBox txtUpdateDescription;
        private System.Windows.Forms.TextBox txtUpdateName;
        private System.Windows.Forms.TextBox txtUpdateSearch;
        private System.Windows.Forms.DateTimePicker dtpUpdateDate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnRefreshAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnUpdateRefresh;
        private System.Windows.Forms.ComboBox cbxEventID;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbxDeleteUserID;
        private System.Windows.Forms.DataGridView dgvDelete;
        private System.Windows.Forms.TextBox txtDeleteSearch;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button tbxDeleteRefresh;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TabPage tbcAllocateVol;
        private System.Windows.Forms.TabPage tbcAllocateDon;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtSearchAllocateVol;
        private System.Windows.Forms.DataGridView dgvAllocateVol;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cbxVolFirstName;
        private System.Windows.Forms.ComboBox cbxEventName;
        private System.Windows.Forms.Button btnAllocateVol;
        private System.Windows.Forms.Button btnAllocateDonation;
        private System.Windows.Forms.ComboBox cbxEventForDonations;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox cbxDonationType;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtSearchAllocateDon;
        private System.Windows.Forms.DataGridView dgvAllocateDon;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtVolLName;
        private System.Windows.Forms.TextBox txtHourVol;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Splitter splitter1;
    }
}