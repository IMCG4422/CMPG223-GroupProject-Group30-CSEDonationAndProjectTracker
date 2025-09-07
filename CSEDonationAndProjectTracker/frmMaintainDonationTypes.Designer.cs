using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    partial class frmMaintainDonationTypes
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
            this.tpgView = new System.Windows.Forms.TabPage();
            this.dgvView = new System.Windows.Forms.DataGridView();
            this.panelCurrentDonationTypes = new System.Windows.Forms.Panel();
            this.btnReturnCDT = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxSearchCurrent = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tpgAdd = new System.Windows.Forms.TabPage();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.panelAddNewDonationTypes = new System.Windows.Forms.Panel();
            this.btnReturnANDT = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtAddType = new System.Windows.Forms.TextBox();
            this.txtAddDescription = new System.Windows.Forms.TextBox();
            this.lblConfirmation = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.tpgUpdate = new System.Windows.Forms.TabPage();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.panelUpdateDonationType = new System.Windows.Forms.Panel();
            this.btnReturnU = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.gbxDonationU = new System.Windows.Forms.GroupBox();
            this.txtUpType = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.cbxUpSearch = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtUpDescription = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.nudUpQuantity = new System.Windows.Forms.NumericUpDown();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.tpgDelete = new System.Windows.Forms.TabPage();
            this.panelDeleteDonationType = new System.Windows.Forms.Panel();
            this.btnReturnD = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.gbxDonationD = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDelType = new System.Windows.Forms.TextBox();
            this.cbxDelType = new System.Windows.Forms.ComboBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDelDescription = new System.Windows.Forms.TextBox();
            this.nudDelQuantity = new System.Windows.Forms.NumericUpDown();
            this.dgvDelete = new System.Windows.Forms.DataGridView();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.panelTop = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblHeading = new System.Windows.Forms.Label();
            this.panelContainsMinimiseControls = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMinimise = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tpgView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).BeginInit();
            this.panelCurrentDonationTypes.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tpgAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).BeginInit();
            this.panelAddNewDonationTypes.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.tpgUpdate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).BeginInit();
            this.panelUpdateDonationType.SuspendLayout();
            this.gbxDonationU.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.tpgDelete.SuspendLayout();
            this.panelDeleteDonationType.SuspendLayout();
            this.gbxDonationD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panelContainsMinimiseControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpgView);
            this.tabControl1.Controls.Add(this.tpgAdd);
            this.tabControl1.Controls.Add(this.tpgUpdate);
            this.tabControl1.Controls.Add(this.tpgDelete);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(0, 63);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1557, 826);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.TabIndexChanged += new System.EventHandler(this.tabControl1_TabIndexChanged);
            // 
            // tpgView
            // 
            this.tpgView.Controls.Add(this.dgvView);
            this.tpgView.Controls.Add(this.panelCurrentDonationTypes);
            this.tpgView.Location = new System.Drawing.Point(4, 30);
            this.tpgView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgView.Name = "tpgView";
            this.tpgView.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgView.Size = new System.Drawing.Size(1549, 792);
            this.tpgView.TabIndex = 0;
            this.tpgView.Text = "Current Donation Types";
            this.tpgView.UseVisualStyleBackColor = true;
            // 
            // dgvView
            // 
            this.dgvView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvView.Location = new System.Drawing.Point(67, 443);
            this.dgvView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvView.Name = "dgvView";
            this.dgvView.RowHeadersWidth = 51;
            this.dgvView.RowTemplate.Height = 24;
            this.dgvView.Size = new System.Drawing.Size(1361, 326);
            this.dgvView.TabIndex = 0;
            this.dgvView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvView_CellContentClick);
            // 
            // panelCurrentDonationTypes
            // 
            this.panelCurrentDonationTypes.Controls.Add(this.btnReturnCDT);
            this.panelCurrentDonationTypes.Controls.Add(this.label13);
            this.panelCurrentDonationTypes.Controls.Add(this.groupBox2);
            this.panelCurrentDonationTypes.Controls.Add(this.pictureBox1);
            this.panelCurrentDonationTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCurrentDonationTypes.Location = new System.Drawing.Point(3, 2);
            this.panelCurrentDonationTypes.Margin = new System.Windows.Forms.Padding(4);
            this.panelCurrentDonationTypes.Name = "panelCurrentDonationTypes";
            this.panelCurrentDonationTypes.Size = new System.Drawing.Size(1543, 788);
            this.panelCurrentDonationTypes.TabIndex = 3;
            // 
            // btnReturnCDT
            // 
            this.btnReturnCDT.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CloseSidePanel_TransParrent;
            this.btnReturnCDT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReturnCDT.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReturnCDT.Location = new System.Drawing.Point(1493, 4);
            this.btnReturnCDT.Margin = new System.Windows.Forms.Padding(4);
            this.btnReturnCDT.Name = "btnReturnCDT";
            this.btnReturnCDT.Size = new System.Drawing.Size(40, 37);
            this.btnReturnCDT.TabIndex = 21;
            this.btnReturnCDT.UseVisualStyleBackColor = true;
            this.btnReturnCDT.Click += new System.EventHandler(this.btnReturnCDT_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(1404, 0);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(76, 28);
            this.label13.TabIndex = 20;
            this.label13.Text = "Return";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.cbxSearchCurrent);
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(847, 433);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Search Donation Types";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(19, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(423, 46);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search for specific record";
            // 
            // cbxSearchCurrent
            // 
            this.cbxSearchCurrent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxSearchCurrent.FormattingEnabled = true;
            this.cbxSearchCurrent.Location = new System.Drawing.Point(521, 70);
            this.cbxSearchCurrent.Margin = new System.Windows.Forms.Padding(4);
            this.cbxSearchCurrent.Name = "cbxSearchCurrent";
            this.cbxSearchCurrent.Size = new System.Drawing.Size(283, 36);
            this.cbxSearchCurrent.TabIndex = 9;
            this.cbxSearchCurrent.SelectedIndexChanged += new System.EventHandler(this.cbxSearchCurrent_SelectedIndexChanged);
            this.cbxSearchCurrent.TextChanged += new System.EventHandler(this.cbxSearchCurrent_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(754, -84);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(800, 641);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // tpgAdd
            // 
            this.tpgAdd.Controls.Add(this.dgvAdd);
            this.tpgAdd.Controls.Add(this.panelAddNewDonationTypes);
            this.tpgAdd.Location = new System.Drawing.Point(4, 30);
            this.tpgAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgAdd.Name = "tpgAdd";
            this.tpgAdd.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgAdd.Size = new System.Drawing.Size(1549, 792);
            this.tpgAdd.TabIndex = 1;
            this.tpgAdd.Text = "Add New Donation Type";
            this.tpgAdd.UseVisualStyleBackColor = true;
            this.tpgAdd.Click += new System.EventHandler(this.tpgAdd_Click);
            // 
            // dgvAdd
            // 
            this.dgvAdd.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(67, 443);
            this.dgvAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(1361, 326);
            this.dgvAdd.TabIndex = 1;
            // 
            // panelAddNewDonationTypes
            // 
            this.panelAddNewDonationTypes.Controls.Add(this.btnReturnANDT);
            this.panelAddNewDonationTypes.Controls.Add(this.label11);
            this.panelAddNewDonationTypes.Controls.Add(this.groupBox1);
            this.panelAddNewDonationTypes.Controls.Add(this.lblConfirmation);
            this.panelAddNewDonationTypes.Controls.Add(this.pictureBox3);
            this.panelAddNewDonationTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAddNewDonationTypes.Location = new System.Drawing.Point(3, 2);
            this.panelAddNewDonationTypes.Margin = new System.Windows.Forms.Padding(4);
            this.panelAddNewDonationTypes.Name = "panelAddNewDonationTypes";
            this.panelAddNewDonationTypes.Size = new System.Drawing.Size(1543, 788);
            this.panelAddNewDonationTypes.TabIndex = 12;
            // 
            // btnReturnANDT
            // 
            this.btnReturnANDT.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CloseSidePanel_TransParrent;
            this.btnReturnANDT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReturnANDT.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReturnANDT.Location = new System.Drawing.Point(1493, 4);
            this.btnReturnANDT.Margin = new System.Windows.Forms.Padding(4);
            this.btnReturnANDT.Name = "btnReturnANDT";
            this.btnReturnANDT.Size = new System.Drawing.Size(40, 37);
            this.btnReturnANDT.TabIndex = 20;
            this.btnReturnANDT.UseVisualStyleBackColor = true;
            this.btnReturnANDT.Click += new System.EventHandler(this.btnReturnANDT_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(1400, 0);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(76, 28);
            this.label11.TabIndex = 19;
            this.label11.Text = "Return";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.txtAddType);
            this.groupBox1.Controls.Add(this.txtAddDescription);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(847, 433);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(72, 97);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(204, 46);
            this.label12.TabIndex = 7;
            this.label12.Text = "Description";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(72, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(320, 46);
            this.label10.TabIndex = 5;
            this.label10.Text = "Add donation type";
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.AddGreyScale;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAdd.Location = new System.Drawing.Point(43, 293);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(133, 98);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtAddType
            // 
            this.txtAddType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddType.Location = new System.Drawing.Point(469, 43);
            this.txtAddType.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddType.Name = "txtAddType";
            this.txtAddType.Size = new System.Drawing.Size(224, 34);
            this.txtAddType.TabIndex = 13;
            this.txtAddType.TextChanged += new System.EventHandler(this.txtAddType_TextChanged);
            // 
            // txtAddDescription
            // 
            this.txtAddDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddDescription.Location = new System.Drawing.Point(469, 110);
            this.txtAddDescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddDescription.Name = "txtAddDescription";
            this.txtAddDescription.Size = new System.Drawing.Size(224, 34);
            this.txtAddDescription.TabIndex = 10;
            // 
            // lblConfirmation
            // 
            this.lblConfirmation.AutoSize = true;
            this.lblConfirmation.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation.Location = new System.Drawing.Point(967, 676);
            this.lblConfirmation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmation.Name = "lblConfirmation";
            this.lblConfirmation.Size = new System.Drawing.Size(438, 46);
            this.lblConfirmation.TabIndex = 11;
            this.lblConfirmation.Text = "New Donation type added";
            this.lblConfirmation.Visible = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox3.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox3.Location = new System.Drawing.Point(754, -84);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(800, 641);
            this.pictureBox3.TabIndex = 12;
            this.pictureBox3.TabStop = false;
            // 
            // tpgUpdate
            // 
            this.tpgUpdate.Controls.Add(this.dgvUpdate);
            this.tpgUpdate.Controls.Add(this.panelUpdateDonationType);
            this.tpgUpdate.Location = new System.Drawing.Point(4, 30);
            this.tpgUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgUpdate.Name = "tpgUpdate";
            this.tpgUpdate.Size = new System.Drawing.Size(1549, 792);
            this.tpgUpdate.TabIndex = 2;
            this.tpgUpdate.Text = "Update Donation Types";
            this.tpgUpdate.UseVisualStyleBackColor = true;
            this.tpgUpdate.Click += new System.EventHandler(this.tpgUpdate_Click);
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(67, 443);
            this.dgvUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(1361, 326);
            this.dgvUpdate.TabIndex = 1;
            this.dgvUpdate.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellClick);
            this.dgvUpdate.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellContentClick);
            // 
            // panelUpdateDonationType
            // 
            this.panelUpdateDonationType.Controls.Add(this.btnReturnU);
            this.panelUpdateDonationType.Controls.Add(this.label14);
            this.panelUpdateDonationType.Controls.Add(this.gbxDonationU);
            this.panelUpdateDonationType.Controls.Add(this.pictureBox4);
            this.panelUpdateDonationType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelUpdateDonationType.Location = new System.Drawing.Point(0, 0);
            this.panelUpdateDonationType.Margin = new System.Windows.Forms.Padding(4);
            this.panelUpdateDonationType.Name = "panelUpdateDonationType";
            this.panelUpdateDonationType.Size = new System.Drawing.Size(1549, 792);
            this.panelUpdateDonationType.TabIndex = 16;
            // 
            // btnReturnU
            // 
            this.btnReturnU.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CloseSidePanel_TransParrent;
            this.btnReturnU.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReturnU.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReturnU.Location = new System.Drawing.Point(1503, 4);
            this.btnReturnU.Margin = new System.Windows.Forms.Padding(4);
            this.btnReturnU.Name = "btnReturnU";
            this.btnReturnU.Size = new System.Drawing.Size(40, 37);
            this.btnReturnU.TabIndex = 21;
            this.btnReturnU.UseVisualStyleBackColor = true;
            this.btnReturnU.Click += new System.EventHandler(this.btnReturnU_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(1413, 0);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(76, 28);
            this.label14.TabIndex = 21;
            this.label14.Text = "Return";
            // 
            // gbxDonationU
            // 
            this.gbxDonationU.Controls.Add(this.txtUpType);
            this.gbxDonationU.Controls.Add(this.label2);
            this.gbxDonationU.Controls.Add(this.label6);
            this.gbxDonationU.Controls.Add(this.btnUpdate);
            this.gbxDonationU.Controls.Add(this.cbxUpSearch);
            this.gbxDonationU.Controls.Add(this.label9);
            this.gbxDonationU.Controls.Add(this.txtUpDescription);
            this.gbxDonationU.Controls.Add(this.label8);
            this.gbxDonationU.Controls.Add(this.nudUpQuantity);
            this.gbxDonationU.ForeColor = System.Drawing.Color.White;
            this.gbxDonationU.Location = new System.Drawing.Point(0, 0);
            this.gbxDonationU.Margin = new System.Windows.Forms.Padding(4);
            this.gbxDonationU.Name = "gbxDonationU";
            this.gbxDonationU.Padding = new System.Windows.Forms.Padding(4);
            this.gbxDonationU.Size = new System.Drawing.Size(847, 433);
            this.gbxDonationU.TabIndex = 19;
            this.gbxDonationU.TabStop = false;
            this.gbxDonationU.Text = "Update Existing Donation Types";
            // 
            // txtUpType
            // 
            this.txtUpType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpType.Location = new System.Drawing.Point(540, 107);
            this.txtUpType.Margin = new System.Windows.Forms.Padding(4);
            this.txtUpType.Name = "txtUpType";
            this.txtUpType.Size = new System.Drawing.Size(233, 34);
            this.txtUpType.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(72, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(377, 46);
            this.label2.TabIndex = 19;
            this.label2.Text = "Search Donation Type:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(72, 97);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(263, 46);
            this.label6.TabIndex = 5;
            this.label6.Text = "Donation Type:";
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.UpdateGreyScale;
            this.btnUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnUpdate.Location = new System.Drawing.Point(72, 309);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(133, 98);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // cbxUpSearch
            // 
            this.cbxUpSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxUpSearch.FormattingEnabled = true;
            this.cbxUpSearch.Location = new System.Drawing.Point(540, 41);
            this.cbxUpSearch.Margin = new System.Windows.Forms.Padding(4);
            this.cbxUpSearch.Name = "cbxUpSearch";
            this.cbxUpSearch.Size = new System.Drawing.Size(160, 36);
            this.cbxUpSearch.TabIndex = 18;
            this.cbxUpSearch.SelectedIndexChanged += new System.EventHandler(this.cbxUpSearch_SelectedIndexChanged);
            this.cbxUpSearch.TextChanged += new System.EventHandler(this.cbxUpSearch_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(72, 165);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(315, 46);
            this.label9.TabIndex = 7;
            this.label9.Text = "Quantity on Hand:";
            // 
            // txtUpDescription
            // 
            this.txtUpDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpDescription.Location = new System.Drawing.Point(540, 244);
            this.txtUpDescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpDescription.Name = "txtUpDescription";
            this.txtUpDescription.Size = new System.Drawing.Size(216, 34);
            this.txtUpDescription.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(72, 231);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(204, 46);
            this.label8.TabIndex = 6;
            this.label8.Text = "Description";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // nudUpQuantity
            // 
            this.nudUpQuantity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudUpQuantity.Location = new System.Drawing.Point(540, 178);
            this.nudUpQuantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudUpQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudUpQuantity.Name = "nudUpQuantity";
            this.nudUpQuantity.Size = new System.Drawing.Size(120, 34);
            this.nudUpQuantity.TabIndex = 15;
            this.nudUpQuantity.ValueChanged += new System.EventHandler(this.nudUpQuantity_ValueChanged);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox4.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox4.Location = new System.Drawing.Point(754, -84);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(800, 641);
            this.pictureBox4.TabIndex = 16;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // tpgDelete
            // 
            this.tpgDelete.Controls.Add(this.panelDeleteDonationType);
            this.tpgDelete.Location = new System.Drawing.Point(4, 30);
            this.tpgDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgDelete.Name = "tpgDelete";
            this.tpgDelete.Size = new System.Drawing.Size(1549, 792);
            this.tpgDelete.TabIndex = 3;
            this.tpgDelete.Text = "Delete Donation Types";
            this.tpgDelete.UseVisualStyleBackColor = true;
            this.tpgDelete.Click += new System.EventHandler(this.tpgDelete_Click);
            // 
            // panelDeleteDonationType
            // 
            this.panelDeleteDonationType.Controls.Add(this.btnReturnD);
            this.panelDeleteDonationType.Controls.Add(this.label15);
            this.panelDeleteDonationType.Controls.Add(this.gbxDonationD);
            this.panelDeleteDonationType.Controls.Add(this.dgvDelete);
            this.panelDeleteDonationType.Controls.Add(this.pictureBox5);
            this.panelDeleteDonationType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDeleteDonationType.Location = new System.Drawing.Point(0, 0);
            this.panelDeleteDonationType.Margin = new System.Windows.Forms.Padding(4);
            this.panelDeleteDonationType.Name = "panelDeleteDonationType";
            this.panelDeleteDonationType.Size = new System.Drawing.Size(1549, 792);
            this.panelDeleteDonationType.TabIndex = 17;
            // 
            // btnReturnD
            // 
            this.btnReturnD.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CloseSidePanel_TransParrent;
            this.btnReturnD.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReturnD.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReturnD.Location = new System.Drawing.Point(1492, 4);
            this.btnReturnD.Margin = new System.Windows.Forms.Padding(4);
            this.btnReturnD.Name = "btnReturnD";
            this.btnReturnD.Size = new System.Drawing.Size(40, 37);
            this.btnReturnD.TabIndex = 20;
            this.btnReturnD.UseVisualStyleBackColor = true;
            this.btnReturnD.Click += new System.EventHandler(this.btnReturnD_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(1403, 4);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(76, 28);
            this.label15.TabIndex = 20;
            this.label15.Text = "Return";
            // 
            // gbxDonationD
            // 
            this.gbxDonationD.Controls.Add(this.label7);
            this.gbxDonationD.Controls.Add(this.label5);
            this.gbxDonationD.Controls.Add(this.txtDelType);
            this.gbxDonationD.Controls.Add(this.cbxDelType);
            this.gbxDonationD.Controls.Add(this.btnDelete);
            this.gbxDonationD.Controls.Add(this.label4);
            this.gbxDonationD.Controls.Add(this.label3);
            this.gbxDonationD.Controls.Add(this.txtDelDescription);
            this.gbxDonationD.Controls.Add(this.nudDelQuantity);
            this.gbxDonationD.ForeColor = System.Drawing.Color.White;
            this.gbxDonationD.Location = new System.Drawing.Point(4, 4);
            this.gbxDonationD.Margin = new System.Windows.Forms.Padding(4);
            this.gbxDonationD.Name = "gbxDonationD";
            this.gbxDonationD.Padding = new System.Windows.Forms.Padding(4);
            this.gbxDonationD.Size = new System.Drawing.Size(847, 433);
            this.gbxDonationD.TabIndex = 19;
            this.gbxDonationD.TabStop = false;
            this.gbxDonationD.Text = "Delete Existing Donation Type";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(7, 97);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(263, 46);
            this.label7.TabIndex = 19;
            this.label7.Text = "Donation Type:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(7, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(377, 46);
            this.label5.TabIndex = 7;
            this.label5.Text = "Search Donation Type:";
            // 
            // txtDelType
            // 
            this.txtDelType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDelType.Location = new System.Drawing.Point(601, 112);
            this.txtDelType.Margin = new System.Windows.Forms.Padding(4);
            this.txtDelType.Name = "txtDelType";
            this.txtDelType.ReadOnly = true;
            this.txtDelType.Size = new System.Drawing.Size(208, 34);
            this.txtDelType.TabIndex = 18;
            this.txtDelType.TextChanged += new System.EventHandler(this.txtDelSearch_TextChanged_1);
            // 
            // cbxDelType
            // 
            this.cbxDelType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxDelType.FormattingEnabled = true;
            this.cbxDelType.Location = new System.Drawing.Point(601, 39);
            this.cbxDelType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxDelType.Name = "cbxDelType";
            this.cbxDelType.Size = new System.Drawing.Size(208, 36);
            this.cbxDelType.TabIndex = 13;
            this.cbxDelType.SelectedIndexChanged += new System.EventHandler(this.cbxDelType_SelectedIndexChanged);
            this.cbxDelType.TextChanged += new System.EventHandler(this.cbxDelType_TextChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DeleteGreyScale1;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.Location = new System.Drawing.Point(16, 318);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(133, 98);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(-1, 246);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(315, 46);
            this.label4.TabIndex = 6;
            this.label4.Text = "Quantity on Hand:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(7, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(213, 46);
            this.label3.TabIndex = 5;
            this.label3.Text = "Description:";
            // 
            // txtDelDescription
            // 
            this.txtDelDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDelDescription.Location = new System.Drawing.Point(601, 177);
            this.txtDelDescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDelDescription.Name = "txtDelDescription";
            this.txtDelDescription.ReadOnly = true;
            this.txtDelDescription.Size = new System.Drawing.Size(208, 34);
            this.txtDelDescription.TabIndex = 12;
            // 
            // nudDelQuantity
            // 
            this.nudDelQuantity.Enabled = false;
            this.nudDelQuantity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudDelQuantity.Location = new System.Drawing.Point(380, 258);
            this.nudDelQuantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudDelQuantity.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudDelQuantity.Name = "nudDelQuantity";
            this.nudDelQuantity.ReadOnly = true;
            this.nudDelQuantity.Size = new System.Drawing.Size(120, 34);
            this.nudDelQuantity.TabIndex = 16;
            // 
            // dgvDelete
            // 
            this.dgvDelete.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(67, 443);
            this.dgvDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(1361, 326);
            this.dgvDelete.TabIndex = 1;
            this.dgvDelete.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellClick);
            this.dgvDelete.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellContentClick);
            // 
            // pictureBox5
            // 
            this.pictureBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox5.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox5.Location = new System.Drawing.Point(754, -84);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(800, 641);
            this.pictureBox5.TabIndex = 17;
            this.pictureBox5.TabStop = false;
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
            this.panelTop.Margin = new System.Windows.Forms.Padding(4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1557, 62);
            this.panelTop.TabIndex = 1;
            this.panelTop.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTop_Paint);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_CroppedLogoTransparrent;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(16, 4);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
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
            this.lblHeading.Size = new System.Drawing.Size(475, 54);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "NWU Donations Tracker";
            // 
            // panelContainsMinimiseControls
            // 
            this.panelContainsMinimiseControls.Controls.Add(this.btnClose);
            this.panelContainsMinimiseControls.Controls.Add(this.btnMinimise);
            this.panelContainsMinimiseControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelContainsMinimiseControls.Location = new System.Drawing.Point(1386, 0);
            this.panelContainsMinimiseControls.Margin = new System.Windows.Forms.Padding(4);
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
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(43, 39);
            this.btnClose.TabIndex = 2;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMinimise
            // 
            this.btnMinimise.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Minimise;
            this.btnMinimise.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMinimise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMinimise.Location = new System.Drawing.Point(60, 11);
            this.btnMinimise.Margin = new System.Windows.Forms.Padding(4);
            this.btnMinimise.Name = "btnMinimise";
            this.btnMinimise.Size = new System.Drawing.Size(43, 39);
            this.btnMinimise.TabIndex = 0;
            this.btnMinimise.UseVisualStyleBackColor = true;
            // 
            // frmMaintainDonationTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(21)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(1557, 889);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmMaintainDonationTypes";
            this.Text = "frmMaintainDonationTypes";
            this.Load += new System.EventHandler(this.frmMaintainDonationTypes_Load);
            this.tabControl1.ResumeLayout(false);
            this.tpgView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).EndInit();
            this.panelCurrentDonationTypes.ResumeLayout(false);
            this.panelCurrentDonationTypes.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tpgAdd.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).EndInit();
            this.panelAddNewDonationTypes.ResumeLayout(false);
            this.panelAddNewDonationTypes.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.tpgUpdate.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            this.panelUpdateDonationType.ResumeLayout(false);
            this.panelUpdateDonationType.PerformLayout();
            this.gbxDonationU.ResumeLayout(false);
            this.gbxDonationU.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.tpgDelete.ResumeLayout(false);
            this.panelDeleteDonationType.ResumeLayout(false);
            this.panelDeleteDonationType.PerformLayout();
            this.gbxDonationD.ResumeLayout(false);
            this.gbxDonationD.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panelContainsMinimiseControls.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpgView;
        private System.Windows.Forms.TabPage tpgUpdate;
        private System.Windows.Forms.TabPage tpgDelete;
        private System.Windows.Forms.DataGridView dgvView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tpgAdd;
        private System.Windows.Forms.DataGridView dgvAdd;
        private System.Windows.Forms.DataGridView dgvUpdate;
        private System.Windows.Forms.DataGridView dgvDelete;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtAddDescription;
        private System.Windows.Forms.TextBox txtUpDescription;
        private System.Windows.Forms.TextBox txtDelDescription;
        private System.Windows.Forms.NumericUpDown nudUpQuantity;
        private System.Windows.Forms.NumericUpDown nudDelQuantity;
        private System.Windows.Forms.ComboBox cbxDelType;
        private System.Windows.Forms.Label lblConfirmation;
        private Panel panelCurrentDonationTypes;
        private Panel panelAddNewDonationTypes;
        private Panel panelUpdateDonationType;
        private Panel panelDeleteDonationType;
        private Panel panelTop;
        private PictureBox pictureBox2;
        private Label lblHeading;
        private Panel panelContainsMinimiseControls;
        private Button btnClose;
        private Button btnMinimise;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private TextBox txtAddType;
        private TextBox txtDelType;
        private ComboBox cbxUpSearch;
        private ComboBox cbxSearchCurrent;
        private GroupBox gbxDonationU;
        private Label label2;
        private GroupBox gbxDonationD;
        private Label label7;
        private TextBox txtUpType;
        private GroupBox groupBox2;
        private GroupBox groupBox1;
        private Label label13;
        private Label label11;
        private Label label14;
        private Label label15;
        private Button btnReturnCDT;
        private Button btnReturnANDT;
        private Button btnReturnU;
        private Button btnReturnD;
    }
}