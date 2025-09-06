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
            this.label1 = new System.Windows.Forms.Label();
            this.dgvView = new System.Windows.Forms.DataGridView();
            this.panelCurrentDonationTypes = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tpgAdd = new System.Windows.Forms.TabPage();
            this.label12 = new System.Windows.Forms.Label();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.panelAddNewDonationTypes = new System.Windows.Forms.Panel();
            this.txtAddType = new System.Windows.Forms.TextBox();
            this.lblConfirmation = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtAddDescription = new System.Windows.Forms.TextBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.tpgUpdate = new System.Windows.Forms.TabPage();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.panelUpdateDonationType = new System.Windows.Forms.Panel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.nudUpQuantity = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtUpDescription = new System.Windows.Forms.TextBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.tpgDelete = new System.Windows.Forms.TabPage();
            this.panelDeleteDonationType = new System.Windows.Forms.Panel();
            this.txtDelSearch = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.nudDelQuantity = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvDelete = new System.Windows.Forms.DataGridView();
            this.txtDelDescription = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbxDelType = new System.Windows.Forms.ComboBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.panelTop = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblHeading = new System.Windows.Forms.Label();
            this.panelContainsMinimiseControls = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMaximise = new System.Windows.Forms.Button();
            this.btnMinimise = new System.Windows.Forms.Button();
            this.cbxUpSearch = new System.Windows.Forms.ComboBox();
            this.gbxDonationU = new System.Windows.Forms.GroupBox();
            this.cbxSearchCurrent = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gbxDonationD = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtUpType = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tpgView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).BeginInit();
            this.panelCurrentDonationTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tpgAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).BeginInit();
            this.panelAddNewDonationTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.tpgUpdate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).BeginInit();
            this.panelUpdateDonationType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.tpgDelete.SuspendLayout();
            this.panelDeleteDonationType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panelContainsMinimiseControls.SuspendLayout();
            this.gbxDonationU.SuspendLayout();
            this.gbxDonationD.SuspendLayout();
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
            this.tabControl1.Location = new System.Drawing.Point(0, 51);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1168, 671);
            this.tabControl1.TabIndex = 0;
            // 
            // tpgView
            // 
            this.tpgView.Controls.Add(this.label1);
            this.tpgView.Controls.Add(this.dgvView);
            this.tpgView.Controls.Add(this.panelCurrentDonationTypes);
            this.tpgView.Location = new System.Drawing.Point(4, 26);
            this.tpgView.Margin = new System.Windows.Forms.Padding(2);
            this.tpgView.Name = "tpgView";
            this.tpgView.Padding = new System.Windows.Forms.Padding(2);
            this.tpgView.Size = new System.Drawing.Size(1160, 641);
            this.tpgView.TabIndex = 0;
            this.tpgView.Text = "Current Donation Types";
            this.tpgView.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(54, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(341, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search for specific record";
            // 
            // dgvView
            // 
            this.dgvView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvView.Location = new System.Drawing.Point(61, 307);
            this.dgvView.Margin = new System.Windows.Forms.Padding(2);
            this.dgvView.Name = "dgvView";
            this.dgvView.RowHeadersWidth = 51;
            this.dgvView.RowTemplate.Height = 24;
            this.dgvView.Size = new System.Drawing.Size(1021, 242);
            this.dgvView.TabIndex = 0;
            this.dgvView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvView_CellContentClick);
            // 
            // panelCurrentDonationTypes
            // 
            this.panelCurrentDonationTypes.Controls.Add(this.cbxSearchCurrent);
            this.panelCurrentDonationTypes.Controls.Add(this.pictureBox1);
            this.panelCurrentDonationTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCurrentDonationTypes.Location = new System.Drawing.Point(2, 2);
            this.panelCurrentDonationTypes.Name = "panelCurrentDonationTypes";
            this.panelCurrentDonationTypes.Size = new System.Drawing.Size(1156, 637);
            this.panelCurrentDonationTypes.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(564, -68);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(600, 521);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // tpgAdd
            // 
            this.tpgAdd.Controls.Add(this.label12);
            this.tpgAdd.Controls.Add(this.dgvAdd);
            this.tpgAdd.Controls.Add(this.label10);
            this.tpgAdd.Controls.Add(this.panelAddNewDonationTypes);
            this.tpgAdd.Location = new System.Drawing.Point(4, 26);
            this.tpgAdd.Margin = new System.Windows.Forms.Padding(2);
            this.tpgAdd.Name = "tpgAdd";
            this.tpgAdd.Padding = new System.Windows.Forms.Padding(2);
            this.tpgAdd.Size = new System.Drawing.Size(1160, 641);
            this.tpgAdd.TabIndex = 1;
            this.tpgAdd.Text = "Add New Donation Type";
            this.tpgAdd.UseVisualStyleBackColor = true;
            this.tpgAdd.Click += new System.EventHandler(this.tpgAdd_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(54, 79);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(165, 37);
            this.label12.TabIndex = 7;
            this.label12.Text = "Description";
            // 
            // dgvAdd
            // 
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(61, 307);
            this.dgvAdd.Margin = new System.Windows.Forms.Padding(2);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(1021, 242);
            this.dgvAdd.TabIndex = 1;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(54, 25);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(259, 37);
            this.label10.TabIndex = 5;
            this.label10.Text = "Add donation type";
            // 
            // panelAddNewDonationTypes
            // 
            this.panelAddNewDonationTypes.Controls.Add(this.txtAddType);
            this.panelAddNewDonationTypes.Controls.Add(this.lblConfirmation);
            this.panelAddNewDonationTypes.Controls.Add(this.btnAdd);
            this.panelAddNewDonationTypes.Controls.Add(this.txtAddDescription);
            this.panelAddNewDonationTypes.Controls.Add(this.pictureBox3);
            this.panelAddNewDonationTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAddNewDonationTypes.Location = new System.Drawing.Point(2, 2);
            this.panelAddNewDonationTypes.Name = "panelAddNewDonationTypes";
            this.panelAddNewDonationTypes.Size = new System.Drawing.Size(1156, 637);
            this.panelAddNewDonationTypes.TabIndex = 12;
            // 
            // txtAddType
            // 
            this.txtAddType.Location = new System.Drawing.Point(360, 39);
            this.txtAddType.Name = "txtAddType";
            this.txtAddType.Size = new System.Drawing.Size(169, 25);
            this.txtAddType.TabIndex = 13;
            this.txtAddType.TextChanged += new System.EventHandler(this.txtAddType_TextChanged);
            // 
            // lblConfirmation
            // 
            this.lblConfirmation.AutoSize = true;
            this.lblConfirmation.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation.Location = new System.Drawing.Point(725, 549);
            this.lblConfirmation.Name = "lblConfirmation";
            this.lblConfirmation.Size = new System.Drawing.Size(355, 37);
            this.lblConfirmation.TabIndex = 11;
            this.lblConfirmation.Text = "New Donation type added";
            this.lblConfirmation.Visible = false;
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.AddGreyScale;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAdd.Location = new System.Drawing.Point(59, 186);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 80);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtAddDescription
            // 
            this.txtAddDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddDescription.Location = new System.Drawing.Point(360, 90);
            this.txtAddDescription.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddDescription.Name = "txtAddDescription";
            this.txtAddDescription.Size = new System.Drawing.Size(169, 29);
            this.txtAddDescription.TabIndex = 10;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox3.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox3.Location = new System.Drawing.Point(564, -68);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(600, 521);
            this.pictureBox3.TabIndex = 12;
            this.pictureBox3.TabStop = false;
            // 
            // tpgUpdate
            // 
            this.tpgUpdate.Controls.Add(this.dgvUpdate);
            this.tpgUpdate.Controls.Add(this.panelUpdateDonationType);
            this.tpgUpdate.Location = new System.Drawing.Point(4, 26);
            this.tpgUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.tpgUpdate.Name = "tpgUpdate";
            this.tpgUpdate.Size = new System.Drawing.Size(1160, 641);
            this.tpgUpdate.TabIndex = 2;
            this.tpgUpdate.Text = "Update Donation Types";
            this.tpgUpdate.UseVisualStyleBackColor = true;
            this.tpgUpdate.Click += new System.EventHandler(this.tpgUpdate_Click);
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(61, 307);
            this.dgvUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(1021, 242);
            this.dgvUpdate.TabIndex = 1;
            this.dgvUpdate.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellClick);
            this.dgvUpdate.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellContentClick);
            // 
            // panelUpdateDonationType
            // 
            this.panelUpdateDonationType.Controls.Add(this.gbxDonationU);
            this.panelUpdateDonationType.Controls.Add(this.pictureBox4);
            this.panelUpdateDonationType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelUpdateDonationType.Location = new System.Drawing.Point(0, 0);
            this.panelUpdateDonationType.Name = "panelUpdateDonationType";
            this.panelUpdateDonationType.Size = new System.Drawing.Size(1160, 641);
            this.panelUpdateDonationType.TabIndex = 16;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.UpdateGreyScale;
            this.btnUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnUpdate.Location = new System.Drawing.Point(450, 214);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 80);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(20, 236);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(165, 37);
            this.label8.TabIndex = 6;
            this.label8.Text = "Description";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // nudUpQuantity
            // 
            this.nudUpQuantity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudUpQuantity.Location = new System.Drawing.Point(307, 175);
            this.nudUpQuantity.Margin = new System.Windows.Forms.Padding(2);
            this.nudUpQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudUpQuantity.Name = "nudUpQuantity";
            this.nudUpQuantity.Size = new System.Drawing.Size(90, 29);
            this.nudUpQuantity.TabIndex = 15;
            this.nudUpQuantity.ValueChanged += new System.EventHandler(this.nudUpQuantity_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(5, 175);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(252, 37);
            this.label9.TabIndex = 7;
            this.label9.Text = "Quantity on Hand:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 117);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(213, 37);
            this.label6.TabIndex = 5;
            this.label6.Text = "Donation Type:";
            // 
            // txtUpDescription
            // 
            this.txtUpDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpDescription.Location = new System.Drawing.Point(259, 244);
            this.txtUpDescription.Margin = new System.Windows.Forms.Padding(2);
            this.txtUpDescription.Name = "txtUpDescription";
            this.txtUpDescription.Size = new System.Drawing.Size(163, 29);
            this.txtUpDescription.TabIndex = 11;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox4.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox4.Location = new System.Drawing.Point(564, -68);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(600, 521);
            this.pictureBox4.TabIndex = 16;
            this.pictureBox4.TabStop = false;
            // 
            // tpgDelete
            // 
            this.tpgDelete.Controls.Add(this.panelDeleteDonationType);
            this.tpgDelete.Location = new System.Drawing.Point(4, 26);
            this.tpgDelete.Margin = new System.Windows.Forms.Padding(2);
            this.tpgDelete.Name = "tpgDelete";
            this.tpgDelete.Size = new System.Drawing.Size(1160, 641);
            this.tpgDelete.TabIndex = 3;
            this.tpgDelete.Text = "Delete Donation Types";
            this.tpgDelete.UseVisualStyleBackColor = true;
            this.tpgDelete.Click += new System.EventHandler(this.tpgDelete_Click);
            // 
            // panelDeleteDonationType
            // 
            this.panelDeleteDonationType.Controls.Add(this.gbxDonationD);
            this.panelDeleteDonationType.Controls.Add(this.dgvDelete);
            this.panelDeleteDonationType.Controls.Add(this.pictureBox5);
            this.panelDeleteDonationType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDeleteDonationType.Location = new System.Drawing.Point(0, 0);
            this.panelDeleteDonationType.Name = "panelDeleteDonationType";
            this.panelDeleteDonationType.Size = new System.Drawing.Size(1160, 641);
            this.panelDeleteDonationType.TabIndex = 17;
            // 
            // txtDelSearch
            // 
            this.txtDelSearch.Location = new System.Drawing.Point(451, 91);
            this.txtDelSearch.Name = "txtDelSearch";
            this.txtDelSearch.Size = new System.Drawing.Size(157, 25);
            this.txtDelSearch.TabIndex = 18;
            this.txtDelSearch.TextChanged += new System.EventHandler(this.txtDelSearch_TextChanged_1);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DeleteGreyScale1;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.Location = new System.Drawing.Point(492, 200);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 80);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // nudDelQuantity
            // 
            this.nudDelQuantity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudDelQuantity.Location = new System.Drawing.Point(273, 208);
            this.nudDelQuantity.Margin = new System.Windows.Forms.Padding(2);
            this.nudDelQuantity.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudDelQuantity.Name = "nudDelQuantity";
            this.nudDelQuantity.Size = new System.Drawing.Size(90, 29);
            this.nudDelQuantity.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(5, 134);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(172, 37);
            this.label3.TabIndex = 5;
            this.label3.Text = "Description:";
            // 
            // dgvDelete
            // 
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(61, 307);
            this.dgvDelete.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(1021, 242);
            this.dgvDelete.TabIndex = 1;
            this.dgvDelete.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellClick);
            this.dgvDelete.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellContentClick);
            // 
            // txtDelDescription
            // 
            this.txtDelDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDelDescription.Location = new System.Drawing.Point(451, 144);
            this.txtDelDescription.Margin = new System.Windows.Forms.Padding(2);
            this.txtDelDescription.Name = "txtDelDescription";
            this.txtDelDescription.Size = new System.Drawing.Size(157, 29);
            this.txtDelDescription.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(-1, 200);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(252, 37);
            this.label4.TabIndex = 6;
            this.label4.Text = "Quantity on Hand:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(5, 21);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(305, 37);
            this.label5.TabIndex = 7;
            this.label5.Text = "Search Donation Type:";
            // 
            // cbxDelType
            // 
            this.cbxDelType.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxDelType.FormattingEnabled = true;
            this.cbxDelType.Location = new System.Drawing.Point(451, 32);
            this.cbxDelType.Margin = new System.Windows.Forms.Padding(2);
            this.cbxDelType.Name = "cbxDelType";
            this.cbxDelType.Size = new System.Drawing.Size(157, 28);
            this.cbxDelType.TabIndex = 13;
            this.cbxDelType.SelectedIndexChanged += new System.EventHandler(this.cbxDelType_SelectedIndexChanged);
            // 
            // pictureBox5
            // 
            this.pictureBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox5.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox5.Location = new System.Drawing.Point(564, -68);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(600, 521);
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
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1168, 51);
            this.panelTop.TabIndex = 1;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_CroppedLogoTransparrent;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(12, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(42, 42);
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblHeading.Location = new System.Drawing.Point(60, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(382, 45);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "NWU Donations Tracker";
            // 
            // panelContainsMinimiseControls
            // 
            this.panelContainsMinimiseControls.Controls.Add(this.btnClose);
            this.panelContainsMinimiseControls.Controls.Add(this.btnMaximise);
            this.panelContainsMinimiseControls.Controls.Add(this.btnMinimise);
            this.panelContainsMinimiseControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelContainsMinimiseControls.Location = new System.Drawing.Point(1039, 0);
            this.panelContainsMinimiseControls.Name = "panelContainsMinimiseControls";
            this.panelContainsMinimiseControls.Size = new System.Drawing.Size(127, 49);
            this.panelContainsMinimiseControls.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Close;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Location = new System.Drawing.Point(83, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 32);
            this.btnClose.TabIndex = 2;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMaximise
            // 
            this.btnMaximise.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Maximise;
            this.btnMaximise.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMaximise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMaximise.Location = new System.Drawing.Point(41, 9);
            this.btnMaximise.Name = "btnMaximise";
            this.btnMaximise.Size = new System.Drawing.Size(32, 32);
            this.btnMaximise.TabIndex = 1;
            this.btnMaximise.UseVisualStyleBackColor = true;
            // 
            // btnMinimise
            // 
            this.btnMinimise.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Minimise;
            this.btnMinimise.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMinimise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMinimise.Location = new System.Drawing.Point(3, 9);
            this.btnMinimise.Name = "btnMinimise";
            this.btnMinimise.Size = new System.Drawing.Size(32, 32);
            this.btnMinimise.TabIndex = 0;
            this.btnMinimise.UseVisualStyleBackColor = true;
            // 
            // cbxUpSearch
            // 
            this.cbxUpSearch.FormattingEnabled = true;
            this.cbxUpSearch.Location = new System.Drawing.Point(393, 43);
            this.cbxUpSearch.Name = "cbxUpSearch";
            this.cbxUpSearch.Size = new System.Drawing.Size(121, 25);
            this.cbxUpSearch.TabIndex = 18;
            this.cbxUpSearch.SelectedIndexChanged += new System.EventHandler(this.cbxUpSearch_SelectedIndexChanged);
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
            this.gbxDonationU.Location = new System.Drawing.Point(9, 3);
            this.gbxDonationU.Name = "gbxDonationU";
            this.gbxDonationU.Size = new System.Drawing.Size(561, 299);
            this.gbxDonationU.TabIndex = 19;
            this.gbxDonationU.TabStop = false;
            this.gbxDonationU.Text = "Update Existing Donation Types";
            // 
            // cbxSearchCurrent
            // 
            this.cbxSearchCurrent.FormattingEnabled = true;
            this.cbxSearchCurrent.Location = new System.Drawing.Point(447, 35);
            this.cbxSearchCurrent.Name = "cbxSearchCurrent";
            this.cbxSearchCurrent.Size = new System.Drawing.Size(213, 25);
            this.cbxSearchCurrent.TabIndex = 9;
            this.cbxSearchCurrent.SelectedIndexChanged += new System.EventHandler(this.cbxSearchCurrent_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 31);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(305, 37);
            this.label2.TabIndex = 19;
            this.label2.Text = "Search Donation Type:";
            // 
            // gbxDonationD
            // 
            this.gbxDonationD.Controls.Add(this.label7);
            this.gbxDonationD.Controls.Add(this.label5);
            this.gbxDonationD.Controls.Add(this.txtDelSearch);
            this.gbxDonationD.Controls.Add(this.cbxDelType);
            this.gbxDonationD.Controls.Add(this.btnDelete);
            this.gbxDonationD.Controls.Add(this.label4);
            this.gbxDonationD.Controls.Add(this.label3);
            this.gbxDonationD.Controls.Add(this.txtDelDescription);
            this.gbxDonationD.Controls.Add(this.nudDelQuantity);
            this.gbxDonationD.Location = new System.Drawing.Point(8, 3);
            this.gbxDonationD.Name = "gbxDonationD";
            this.gbxDonationD.Size = new System.Drawing.Size(644, 299);
            this.gbxDonationD.TabIndex = 19;
            this.gbxDonationD.TabStop = false;
            this.gbxDonationD.Text = "Delete Existing Donation Type";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(5, 79);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(213, 37);
            this.label7.TabIndex = 19;
            this.label7.Text = "Donation Type:";
            // 
            // txtUpType
            // 
            this.txtUpType.Location = new System.Drawing.Point(307, 129);
            this.txtUpType.Name = "txtUpType";
            this.txtUpType.Size = new System.Drawing.Size(176, 25);
            this.txtUpType.TabIndex = 20;
            // 
            // frmMaintainDonationTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(21)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(1168, 722);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmMaintainDonationTypes";
            this.Text = "frmMaintainDonationTypes";
            this.Load += new System.EventHandler(this.frmMaintainDonationTypes_Load);
            this.tabControl1.ResumeLayout(false);
            this.tpgView.ResumeLayout(false);
            this.tpgView.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).EndInit();
            this.panelCurrentDonationTypes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tpgAdd.ResumeLayout(false);
            this.tpgAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).EndInit();
            this.panelAddNewDonationTypes.ResumeLayout(false);
            this.panelAddNewDonationTypes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.tpgUpdate.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            this.panelUpdateDonationType.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.tpgDelete.ResumeLayout(false);
            this.panelDeleteDonationType.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panelContainsMinimiseControls.ResumeLayout(false);
            this.gbxDonationU.ResumeLayout(false);
            this.gbxDonationU.PerformLayout();
            this.gbxDonationD.ResumeLayout(false);
            this.gbxDonationD.PerformLayout();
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
        private Button btnMaximise;
        private Button btnMinimise;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private TextBox txtAddType;
        private TextBox txtDelSearch;
        private ComboBox cbxUpSearch;
        private ComboBox cbxSearchCurrent;
        private GroupBox gbxDonationU;
        private Label label2;
        private GroupBox gbxDonationD;
        private Label label7;
        private TextBox txtUpType;
    }
}