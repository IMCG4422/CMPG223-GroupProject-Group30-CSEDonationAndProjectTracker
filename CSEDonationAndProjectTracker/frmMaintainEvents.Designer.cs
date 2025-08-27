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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.tbcPage2 = new System.Windows.Forms.TabPage();
            this.btnRefreshAdd = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbxSearchEvent = new System.Windows.Forms.TextBox();
            this.dtpAddDate = new System.Windows.Forms.DateTimePicker();
            this.tbxAddDesctription = new System.Windows.Forms.TextBox();
            this.tbxAddName = new System.Windows.Forms.TextBox();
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
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.tbxUpdateDescription = new System.Windows.Forms.TextBox();
            this.tbxUpdateName = new System.Windows.Forms.TextBox();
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
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.btnAllocateVol = new System.Windows.Forms.Button();
            this.cbxEventName = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.cbxVolFirstName = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.tbxSearchAllocateVol = new System.Windows.Forms.TextBox();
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
            this.tbxSearchAllocateDon = new System.Windows.Forms.TextBox();
            this.dgvAllocateDon = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.directorySearcher1 = new System.DirectoryServices.DirectorySearcher();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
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
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControl1.Controls.Add(this.tbcPage1);
            this.tabControl1.Controls.Add(this.tbcPage2);
            this.tabControl1.Controls.Add(this.tbcUpdate);
            this.tabControl1.Controls.Add(this.tbcDelete);
            this.tabControl1.Controls.Add(this.tbcAllocateVol);
            this.tabControl1.Controls.Add(this.tbcAllocateDon);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(102, 44);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(907, 567);
            this.tabControl1.TabIndex = 0;
            // 
            // tbcPage1
            // 
            this.tbcPage1.BackColor = System.Drawing.Color.Gray;
            this.tbcPage1.Controls.Add(this.dgvShowCurrent);
            this.tbcPage1.Controls.Add(this.label1);
            this.tbcPage1.Controls.Add(this.textBox1);
            this.tbcPage1.Location = new System.Drawing.Point(4, 25);
            this.tbcPage1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbcPage1.Name = "tbcPage1";
            this.tbcPage1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbcPage1.Size = new System.Drawing.Size(899, 538);
            this.tbcPage1.TabIndex = 0;
            this.tbcPage1.Text = "Current Event";
            // 
            // dgvShowCurrent
            // 
            this.dgvShowCurrent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShowCurrent.Location = new System.Drawing.Point(194, 231);
            this.dgvShowCurrent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvShowCurrent.Name = "dgvShowCurrent";
            this.dgvShowCurrent.RowHeadersWidth = 51;
            this.dgvShowCurrent.RowTemplate.Height = 24;
            this.dgvShowCurrent.Size = new System.Drawing.Size(578, 202);
            this.dgvShowCurrent.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(362, 54);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search Events";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(456, 50);
            this.textBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(133, 22);
            this.textBox1.TabIndex = 0;
            // 
            // tbcPage2
            // 
            this.tbcPage2.Controls.Add(this.btnRefreshAdd);
            this.tbcPage2.Controls.Add(this.btnAdd);
            this.tbcPage2.Controls.Add(this.label5);
            this.tbcPage2.Controls.Add(this.label4);
            this.tbcPage2.Controls.Add(this.label3);
            this.tbcPage2.Controls.Add(this.label2);
            this.tbcPage2.Controls.Add(this.tbxSearchEvent);
            this.tbcPage2.Controls.Add(this.dtpAddDate);
            this.tbcPage2.Controls.Add(this.tbxAddDesctription);
            this.tbcPage2.Controls.Add(this.tbxAddName);
            this.tbcPage2.Controls.Add(this.dgvAdd);
            this.tbcPage2.Location = new System.Drawing.Point(4, 25);
            this.tbcPage2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbcPage2.Name = "tbcPage2";
            this.tbcPage2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbcPage2.Size = new System.Drawing.Size(899, 538);
            this.tbcPage2.TabIndex = 1;
            this.tbcPage2.Text = "Add";
            this.tbcPage2.UseVisualStyleBackColor = true;
            // 
            // btnRefreshAdd
            // 
            this.btnRefreshAdd.Location = new System.Drawing.Point(689, 113);
            this.btnRefreshAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRefreshAdd.Name = "btnRefreshAdd";
            this.btnRefreshAdd.Size = new System.Drawing.Size(104, 39);
            this.btnRefreshAdd.TabIndex = 9;
            this.btnRefreshAdd.Text = "Refresh Table";
            this.btnRefreshAdd.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(253, 283);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(104, 39);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(32, 63);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Name Of Event";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(32, 127);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Date";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 209);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Description";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(446, 67);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Search Name Of Event";
            // 
            // tbxSearchEvent
            // 
            this.tbxSearchEvent.Location = new System.Drawing.Point(600, 65);
            this.tbxSearchEvent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbxSearchEvent.Name = "tbxSearchEvent";
            this.tbxSearchEvent.Size = new System.Drawing.Size(200, 22);
            this.tbxSearchEvent.TabIndex = 3;
            // 
            // dtpAddDate
            // 
            this.dtpAddDate.Location = new System.Drawing.Point(144, 127);
            this.dtpAddDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpAddDate.Name = "dtpAddDate";
            this.dtpAddDate.Size = new System.Drawing.Size(151, 22);
            this.dtpAddDate.TabIndex = 0;
            // 
            // tbxAddDesctription
            // 
            this.tbxAddDesctription.Location = new System.Drawing.Point(134, 204);
            this.tbxAddDesctription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbxAddDesctription.Name = "tbxAddDesctription";
            this.tbxAddDesctription.Size = new System.Drawing.Size(254, 22);
            this.tbxAddDesctription.TabIndex = 2;
            this.tbxAddDesctription.Text = "Please Enter a brief decsription4";
            // 
            // tbxAddName
            // 
            this.tbxAddName.Location = new System.Drawing.Point(144, 63);
            this.tbxAddName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbxAddName.Name = "tbxAddName";
            this.tbxAddName.Size = new System.Drawing.Size(101, 22);
            this.tbxAddName.TabIndex = 1;
            // 
            // dgvAdd
            // 
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(405, 157);
            this.dgvAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(426, 187);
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
            this.tbcUpdate.Controls.Add(this.textBox4);
            this.tbcUpdate.Controls.Add(this.tbxUpdateDescription);
            this.tbcUpdate.Controls.Add(this.tbxUpdateName);
            this.tbcUpdate.Controls.Add(this.dgvUpdate);
            this.tbcUpdate.Location = new System.Drawing.Point(4, 25);
            this.tbcUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbcUpdate.Name = "tbcUpdate";
            this.tbcUpdate.Size = new System.Drawing.Size(899, 538);
            this.tbcUpdate.TabIndex = 2;
            this.tbcUpdate.Text = "Update";
            this.tbcUpdate.UseVisualStyleBackColor = true;
            // 
            // cbxEventID
            // 
            this.cbxEventID.Location = new System.Drawing.Point(100, 37);
            this.cbxEventID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxEventID.Name = "cbxEventID";
            this.cbxEventID.Size = new System.Drawing.Size(92, 21);
            this.cbxEventID.TabIndex = 0;
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(20, 39);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(38, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "Event ID";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(219, 302);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(104, 39);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnUpdateRefresh
            // 
            this.btnUpdateRefresh.Location = new System.Drawing.Point(598, 121);
            this.btnUpdateRefresh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpdateRefresh.Name = "btnUpdateRefresh";
            this.btnUpdateRefresh.Size = new System.Drawing.Size(89, 38);
            this.btnUpdateRefresh.TabIndex = 9;
            this.btnUpdateRefresh.Text = "Refresh Table";
            this.btnUpdateRefresh.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(20, 78);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 13);
            this.label9.TabIndex = 8;
            this.label9.Text = "Search Name";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 145);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(73, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Search Name";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 251);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Search Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(434, 89);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Search Name";
            // 
            // dtpUpdateDate
            // 
            this.dtpUpdateDate.Location = new System.Drawing.Point(100, 141);
            this.dtpUpdateDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpUpdateDate.Name = "dtpUpdateDate";
            this.dtpUpdateDate.Size = new System.Drawing.Size(151, 22);
            this.dtpUpdateDate.TabIndex = 4;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(538, 86);
            this.textBox4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(145, 22);
            this.textBox4.TabIndex = 3;
            // 
            // tbxUpdateDescription
            // 
            this.tbxUpdateDescription.Location = new System.Drawing.Point(100, 246);
            this.tbxUpdateDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbxUpdateDescription.Name = "tbxUpdateDescription";
            this.tbxUpdateDescription.Size = new System.Drawing.Size(251, 22);
            this.tbxUpdateDescription.TabIndex = 2;
            // 
            // tbxUpdateName
            // 
            this.tbxUpdateName.Location = new System.Drawing.Point(100, 73);
            this.tbxUpdateName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbxUpdateName.Name = "tbxUpdateName";
            this.tbxUpdateName.Size = new System.Drawing.Size(110, 22);
            this.tbxUpdateName.TabIndex = 1;
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(368, 171);
            this.dgvUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(464, 240);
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
            this.tbcDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbcDelete.Name = "tbcDelete";
            this.tbcDelete.Size = new System.Drawing.Size(899, 538);
            this.tbcDelete.TabIndex = 3;
            this.tbcDelete.Text = "Delete";
            this.tbcDelete.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(39, 200);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(178, 69);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // tbxDeleteRefresh
            // 
            this.tbxDeleteRefresh.Location = new System.Drawing.Point(692, 106);
            this.tbxDeleteRefresh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbxDeleteRefresh.Name = "tbxDeleteRefresh";
            this.tbxDeleteRefresh.Size = new System.Drawing.Size(56, 19);
            this.tbxDeleteRefresh.TabIndex = 5;
            this.tbxDeleteRefresh.Text = "Refresh Table";
            this.tbxDeleteRefresh.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(37, 106);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(49, 13);
            this.label12.TabIndex = 4;
            this.label12.Text = "Event ID";
            // 
            // txtDeleteSearch
            // 
            this.txtDeleteSearch.Location = new System.Drawing.Point(508, 59);
            this.txtDeleteSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteSearch.Name = "txtDeleteSearch";
            this.txtDeleteSearch.Size = new System.Drawing.Size(299, 22);
            this.txtDeleteSearch.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(392, 64);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(104, 13);
            this.label11.TabIndex = 2;
            this.label11.Text = "Search Event Name";
            // 
            // cbxDeleteUserID
            // 
            this.cbxDeleteUserID.FormattingEnabled = true;
            this.cbxDeleteUserID.Location = new System.Drawing.Point(118, 100);
            this.cbxDeleteUserID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxDeleteUserID.Name = "cbxDeleteUserID";
            this.cbxDeleteUserID.Size = new System.Drawing.Size(100, 21);
            this.cbxDeleteUserID.TabIndex = 1;
            // 
            // dgvDelete
            // 
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(236, 145);
            this.dgvDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(578, 241);
            this.dgvDelete.TabIndex = 0;
            // 
            // tbcAllocateVol
            // 
            this.tbcAllocateVol.Controls.Add(this.textBox3);
            this.tbcAllocateVol.Controls.Add(this.label19);
            this.tbcAllocateVol.Controls.Add(this.textBox2);
            this.tbcAllocateVol.Controls.Add(this.btnAllocateVol);
            this.tbcAllocateVol.Controls.Add(this.cbxEventName);
            this.tbcAllocateVol.Controls.Add(this.label15);
            this.tbcAllocateVol.Controls.Add(this.cbxVolFirstName);
            this.tbcAllocateVol.Controls.Add(this.label14);
            this.tbcAllocateVol.Controls.Add(this.label13);
            this.tbcAllocateVol.Controls.Add(this.tbxSearchAllocateVol);
            this.tbcAllocateVol.Controls.Add(this.dgvAllocateVol);
            this.tbcAllocateVol.Controls.Add(this.label20);
            this.tbcAllocateVol.Location = new System.Drawing.Point(4, 25);
            this.tbcAllocateVol.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbcAllocateVol.Name = "tbcAllocateVol";
            this.tbcAllocateVol.Size = new System.Drawing.Size(899, 538);
            this.tbcAllocateVol.TabIndex = 4;
            this.tbcAllocateVol.Text = "Allocate Volunteers";
            this.tbcAllocateVol.UseVisualStyleBackColor = true;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(130, 237);
            this.textBox3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(142, 22);
            this.textBox3.TabIndex = 11;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(14, 192);
            this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(111, 13);
            this.label19.TabIndex = 9;
            this.label19.Text = "Volunters Last Name";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(130, 187);
            this.textBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(142, 22);
            this.textBox2.TabIndex = 8;
            // 
            // btnAllocateVol
            // 
            this.btnAllocateVol.Location = new System.Drawing.Point(214, 314);
            this.btnAllocateVol.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAllocateVol.Name = "btnAllocateVol";
            this.btnAllocateVol.Size = new System.Drawing.Size(105, 34);
            this.btnAllocateVol.TabIndex = 7;
            this.btnAllocateVol.Text = "Allocate";
            this.btnAllocateVol.UseVisualStyleBackColor = true;
            // 
            // cbxEventName
            // 
            this.cbxEventName.FormattingEnabled = true;
            this.cbxEventName.Location = new System.Drawing.Point(130, 61);
            this.cbxEventName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxEventName.Name = "cbxEventName";
            this.cbxEventName.Size = new System.Drawing.Size(142, 21);
            this.cbxEventName.TabIndex = 6;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(14, 67);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(87, 13);
            this.label15.TabIndex = 5;
            this.label15.Text = "Name of event: ";
            // 
            // cbxVolFirstName
            // 
            this.cbxVolFirstName.FormattingEnabled = true;
            this.cbxVolFirstName.Location = new System.Drawing.Point(130, 122);
            this.cbxVolFirstName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxVolFirstName.Name = "cbxVolFirstName";
            this.cbxVolFirstName.Size = new System.Drawing.Size(142, 21);
            this.cbxVolFirstName.TabIndex = 4;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(14, 128);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(120, 13);
            this.label14.TabIndex = 3;
            this.label14.Text = "Volunteer First Name: ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(494, 72);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(92, 13);
            this.label13.TabIndex = 2;
            this.label13.Text = "Search For Event";
            // 
            // tbxSearchAllocateVol
            // 
            this.tbxSearchAllocateVol.Location = new System.Drawing.Point(600, 67);
            this.tbxSearchAllocateVol.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbxSearchAllocateVol.Name = "tbxSearchAllocateVol";
            this.tbxSearchAllocateVol.Size = new System.Drawing.Size(204, 22);
            this.tbxSearchAllocateVol.TabIndex = 1;
            // 
            // dgvAllocateVol
            // 
            this.dgvAllocateVol.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllocateVol.Location = new System.Drawing.Point(364, 155);
            this.dgvAllocateVol.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvAllocateVol.Name = "dgvAllocateVol";
            this.dgvAllocateVol.RowHeadersWidth = 51;
            this.dgvAllocateVol.RowTemplate.Height = 24;
            this.dgvAllocateVol.Size = new System.Drawing.Size(445, 202);
            this.dgvAllocateVol.TabIndex = 0;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(14, 242);
            this.label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(104, 13);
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
            this.tbcAllocateDon.Controls.Add(this.tbxSearchAllocateDon);
            this.tbcAllocateDon.Controls.Add(this.dgvAllocateDon);
            this.tbcAllocateDon.Location = new System.Drawing.Point(4, 25);
            this.tbcAllocateDon.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbcAllocateDon.Name = "tbcAllocateDon";
            this.tbcAllocateDon.Size = new System.Drawing.Size(899, 538);
            this.tbcAllocateDon.TabIndex = 5;
            this.tbcAllocateDon.Text = "Allocate Donations";
            this.tbcAllocateDon.UseVisualStyleBackColor = true;
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(2, 538);
            this.splitter1.TabIndex = 0;
            this.splitter1.TabStop = false;
            // 
            // btnAllocateDonation
            // 
            this.btnAllocateDonation.Location = new System.Drawing.Point(163, 249);
            this.btnAllocateDonation.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAllocateDonation.Name = "btnAllocateDonation";
            this.btnAllocateDonation.Size = new System.Drawing.Size(105, 34);
            this.btnAllocateDonation.TabIndex = 15;
            this.btnAllocateDonation.Text = "Allocate";
            this.btnAllocateDonation.UseVisualStyleBackColor = true;
            // 
            // cbxEventForDonations
            // 
            this.cbxEventForDonations.FormattingEnabled = true;
            this.cbxEventForDonations.Location = new System.Drawing.Point(127, 65);
            this.cbxEventForDonations.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxEventForDonations.Name = "cbxEventForDonations";
            this.cbxEventForDonations.Size = new System.Drawing.Size(142, 21);
            this.cbxEventForDonations.TabIndex = 14;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(16, 72);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(89, 13);
            this.label16.TabIndex = 13;
            this.label16.Text = "Name Of Event: ";
            // 
            // cbxDonationType
            // 
            this.cbxDonationType.FormattingEnabled = true;
            this.cbxDonationType.Location = new System.Drawing.Point(127, 129);
            this.cbxDonationType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxDonationType.Name = "cbxDonationType";
            this.cbxDonationType.Size = new System.Drawing.Size(142, 21);
            this.cbxDonationType.TabIndex = 12;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(19, 132);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(84, 13);
            this.label17.TabIndex = 11;
            this.label17.Text = "Donation Type ";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(457, 72);
            this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(92, 13);
            this.label18.TabIndex = 10;
            this.label18.Text = "Search For Event";
            // 
            // tbxSearchAllocateDon
            // 
            this.tbxSearchAllocateDon.Location = new System.Drawing.Point(605, 67);
            this.tbxSearchAllocateDon.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbxSearchAllocateDon.Name = "tbxSearchAllocateDon";
            this.tbxSearchAllocateDon.Size = new System.Drawing.Size(204, 22);
            this.tbxSearchAllocateDon.TabIndex = 9;
            // 
            // dgvAllocateDon
            // 
            this.dgvAllocateDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllocateDon.Location = new System.Drawing.Point(370, 154);
            this.dgvAllocateDon.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvAllocateDon.Name = "dgvAllocateDon";
            this.dgvAllocateDon.RowHeadersWidth = 51;
            this.dgvAllocateDon.RowTemplate.Height = 24;
            this.dgvAllocateDon.Size = new System.Drawing.Size(445, 202);
            this.dgvAllocateDon.TabIndex = 8;
            // 
            // directorySearcher1
            // 
            this.directorySearcher1.ClientTimeout = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerPageTimeLimit = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerTimeLimit = System.TimeSpan.Parse("-00:00:01");
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(20)))), ((int)(((byte)(38)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1009, 44);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 44);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(101, 567);
            this.panel2.TabIndex = 2;
            // 
            // frmMaintainEvents
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1009, 611);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridView dgvShowCurrent;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbxAddDesctription;
        private System.Windows.Forms.TextBox tbxAddName;
        private System.Windows.Forms.DataGridView dgvAdd;
        private System.DirectoryServices.DirectorySearcher directorySearcher1;
        private System.Windows.Forms.DateTimePicker dtpAddDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbxSearchEvent;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvUpdate;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.TextBox tbxUpdateDescription;
        private System.Windows.Forms.TextBox tbxUpdateName;
        private System.Windows.Forms.TextBox textBox4;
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
        private System.Windows.Forms.TextBox tbxSearchAllocateVol;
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
        private System.Windows.Forms.TextBox tbxSearchAllocateDon;
        private System.Windows.Forms.DataGridView dgvAllocateDon;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}