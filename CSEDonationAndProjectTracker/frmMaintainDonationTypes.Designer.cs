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
            this.txtRecord = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvView = new System.Windows.Forms.DataGridView();
            this.tpgAdd = new System.Windows.Forms.TabPage();
            this.lblConfirmation = new System.Windows.Forms.Label();
            this.txtAddDescription = new System.Windows.Forms.TextBox();
            this.cbxAddType = new System.Windows.Forms.ComboBox();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.tpgUpdate = new System.Windows.Forms.TabPage();
            this.nudUpQuantity = new System.Windows.Forms.NumericUpDown();
            this.cbxUpType = new System.Windows.Forms.ComboBox();
            this.txtUpDescription = new System.Windows.Forms.TextBox();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tpgDelete = new System.Windows.Forms.TabPage();
            this.nudDelQuantity = new System.Windows.Forms.NumericUpDown();
            this.cbxDelType = new System.Windows.Forms.ComboBox();
            this.txtDelDescription = new System.Windows.Forms.TextBox();
            this.dgvDelete = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblHeading = new System.Windows.Forms.Label();
            this.panelContainsMinimiseControls = new System.Windows.Forms.Panel();
            this.panelCurrentDonationTypes = new System.Windows.Forms.Panel();
            this.panelAddNewDonationType = new System.Windows.Forms.Panel();
            this.panelUpdateDonationType = new System.Windows.Forms.Panel();
            this.panelDeleteDonationType = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMaximise = new System.Windows.Forms.Button();
            this.btnMinimise = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAdd = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnUpdate = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.btnDelete = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tpgView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).BeginInit();
            this.tpgAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).BeginInit();
            this.tpgUpdate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).BeginInit();
            this.tpgDelete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).BeginInit();
            this.panelTop.SuspendLayout();
            this.panelContainsMinimiseControls.SuspendLayout();
            this.panelCurrentDonationTypes.SuspendLayout();
            this.panelAddNewDonationType.SuspendLayout();
            this.panelUpdateDonationType.SuspendLayout();
            this.panelDeleteDonationType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAdd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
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
            this.tabControl1.Location = new System.Drawing.Point(0, 47);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1168, 675);
            this.tabControl1.TabIndex = 0;
            // 
            // tpgView
            // 
            this.tpgView.Controls.Add(this.dgvView);
            this.tpgView.Controls.Add(this.panelCurrentDonationTypes);
            this.tpgView.Location = new System.Drawing.Point(4, 26);
            this.tpgView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgView.Name = "tpgView";
            this.tpgView.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgView.Size = new System.Drawing.Size(1160, 645);
            this.tpgView.TabIndex = 0;
            this.tpgView.Text = "Current Donation Types";
            this.tpgView.UseVisualStyleBackColor = true;
            // 
            // txtRecord
            // 
            this.txtRecord.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRecord.Location = new System.Drawing.Point(440, 87);
            this.txtRecord.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRecord.Name = "txtRecord";
            this.txtRecord.Size = new System.Drawing.Size(225, 29);
            this.txtRecord.TabIndex = 2;
            this.txtRecord.TextChanged += new System.EventHandler(this.txtRecord_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(54, 79);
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
            this.dgvView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvView.Name = "dgvView";
            this.dgvView.RowHeadersWidth = 51;
            this.dgvView.RowTemplate.Height = 24;
            this.dgvView.Size = new System.Drawing.Size(1021, 242);
            this.dgvView.TabIndex = 0;
            this.dgvView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvView_CellContentClick);
            // 
            // tpgAdd
            // 
            this.tpgAdd.Controls.Add(this.panelAddNewDonationType);
            this.tpgAdd.Location = new System.Drawing.Point(4, 26);
            this.tpgAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgAdd.Name = "tpgAdd";
            this.tpgAdd.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgAdd.Size = new System.Drawing.Size(1160, 645);
            this.tpgAdd.TabIndex = 1;
            this.tpgAdd.Text = "Add New Donation Type";
            this.tpgAdd.UseVisualStyleBackColor = true;
            this.tpgAdd.Click += new System.EventHandler(this.tpgAdd_Click);
            // 
            // lblConfirmation
            // 
            this.lblConfirmation.AutoSize = true;
            this.lblConfirmation.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation.Location = new System.Drawing.Point(706, 551);
            this.lblConfirmation.Name = "lblConfirmation";
            this.lblConfirmation.Size = new System.Drawing.Size(376, 37);
            this.lblConfirmation.TabIndex = 11;
            this.lblConfirmation.Text = "New Donation type added✓";
            this.lblConfirmation.Visible = false;
            // 
            // txtAddDescription
            // 
            this.txtAddDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddDescription.Location = new System.Drawing.Point(335, 87);
            this.txtAddDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDescription.Name = "txtAddDescription";
            this.txtAddDescription.Size = new System.Drawing.Size(196, 29);
            this.txtAddDescription.TabIndex = 10;
            // 
            // cbxAddType
            // 
            this.cbxAddType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddType.FormattingEnabled = true;
            this.cbxAddType.Location = new System.Drawing.Point(335, 33);
            this.cbxAddType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxAddType.Name = "cbxAddType";
            this.cbxAddType.Size = new System.Drawing.Size(196, 29);
            this.cbxAddType.TabIndex = 8;
            // 
            // dgvAdd
            // 
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(61, 307);
            this.dgvAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(1021, 242);
            this.dgvAdd.TabIndex = 1;
            // 
            // tpgUpdate
            // 
            this.tpgUpdate.Controls.Add(this.panelUpdateDonationType);
            this.tpgUpdate.Location = new System.Drawing.Point(4, 26);
            this.tpgUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgUpdate.Name = "tpgUpdate";
            this.tpgUpdate.Size = new System.Drawing.Size(1160, 645);
            this.tpgUpdate.TabIndex = 2;
            this.tpgUpdate.Text = "Update Donation Types";
            this.tpgUpdate.UseVisualStyleBackColor = true;
            this.tpgUpdate.Click += new System.EventHandler(this.tpgUpdate_Click);
            // 
            // nudUpQuantity
            // 
            this.nudUpQuantity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudUpQuantity.Location = new System.Drawing.Point(355, 123);
            this.nudUpQuantity.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudUpQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudUpQuantity.Name = "nudUpQuantity";
            this.nudUpQuantity.Size = new System.Drawing.Size(137, 29);
            this.nudUpQuantity.TabIndex = 15;
            this.nudUpQuantity.ValueChanged += new System.EventHandler(this.nudUpQuantity_ValueChanged);
            // 
            // cbxUpType
            // 
            this.cbxUpType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxUpType.FormattingEnabled = true;
            this.cbxUpType.Location = new System.Drawing.Point(355, 35);
            this.cbxUpType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxUpType.Name = "cbxUpType";
            this.cbxUpType.Size = new System.Drawing.Size(139, 29);
            this.cbxUpType.TabIndex = 14;
            this.cbxUpType.SelectedIndexChanged += new System.EventHandler(this.cbxUpType_SelectedIndexChanged);
            // 
            // txtUpDescription
            // 
            this.txtUpDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpDescription.Location = new System.Drawing.Point(355, 185);
            this.txtUpDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtUpDescription.Name = "txtUpDescription";
            this.txtUpDescription.Size = new System.Drawing.Size(137, 29);
            this.txtUpDescription.TabIndex = 11;
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(61, 307);
            this.dgvUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(1021, 242);
            this.dgvUpdate.TabIndex = 1;
            this.dgvUpdate.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellClick);
            this.dgvUpdate.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellContentClick);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(58, 175);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(165, 37);
            this.label8.TabIndex = 6;
            this.label8.Text = "Description";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(54, 25);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(297, 74);
            this.label6.TabIndex = 5;
            this.label6.Text = "Select Donation Type \r\nto be updated";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(58, 123);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(237, 37);
            this.label9.TabIndex = 7;
            this.label9.Text = "Quantity in Stock";
            // 
            // tpgDelete
            // 
            this.tpgDelete.Controls.Add(this.panelDeleteDonationType);
            this.tpgDelete.Location = new System.Drawing.Point(4, 26);
            this.tpgDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgDelete.Name = "tpgDelete";
            this.tpgDelete.Size = new System.Drawing.Size(1160, 645);
            this.tpgDelete.TabIndex = 3;
            this.tpgDelete.Text = "Delete Donation Types";
            this.tpgDelete.UseVisualStyleBackColor = true;
            this.tpgDelete.Click += new System.EventHandler(this.tpgDelete_Click);
            // 
            // nudDelQuantity
            // 
            this.nudDelQuantity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudDelQuantity.Location = new System.Drawing.Point(442, 79);
            this.nudDelQuantity.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudDelQuantity.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudDelQuantity.Name = "nudDelQuantity";
            this.nudDelQuantity.Size = new System.Drawing.Size(90, 29);
            this.nudDelQuantity.TabIndex = 16;
            // 
            // cbxDelType
            // 
            this.cbxDelType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxDelType.FormattingEnabled = true;
            this.cbxDelType.Location = new System.Drawing.Point(442, 28);
            this.cbxDelType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxDelType.Name = "cbxDelType";
            this.cbxDelType.Size = new System.Drawing.Size(167, 29);
            this.cbxDelType.TabIndex = 13;
            this.cbxDelType.SelectedIndexChanged += new System.EventHandler(this.cbxDelType_SelectedIndexChanged);
            // 
            // txtDelDescription
            // 
            this.txtDelDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDelDescription.Location = new System.Drawing.Point(442, 134);
            this.txtDelDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDelDescription.Name = "txtDelDescription";
            this.txtDelDescription.Size = new System.Drawing.Size(167, 29);
            this.txtDelDescription.TabIndex = 12;
            // 
            // dgvDelete
            // 
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(61, 307);
            this.dgvDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(1021, 242);
            this.dgvDelete.TabIndex = 1;
            this.dgvDelete.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellClick);
            this.dgvDelete.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellContentClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(54, 25);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(382, 32);
            this.label5.TabIndex = 7;
            this.label5.Text = "Select Donation Type to Deleted";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(54, 79);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 37);
            this.label4.TabIndex = 6;
            this.label4.Text = "Quantity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(54, 134);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(165, 37);
            this.label3.TabIndex = 5;
            this.label3.Text = "Description";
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
            // panelCurrentDonationTypes
            // 
            this.panelCurrentDonationTypes.Controls.Add(this.label1);
            this.panelCurrentDonationTypes.Controls.Add(this.txtRecord);
            this.panelCurrentDonationTypes.Controls.Add(this.pictureBox1);
            this.panelCurrentDonationTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCurrentDonationTypes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelCurrentDonationTypes.Location = new System.Drawing.Point(2, 2);
            this.panelCurrentDonationTypes.Name = "panelCurrentDonationTypes";
            this.panelCurrentDonationTypes.Size = new System.Drawing.Size(1156, 641);
            this.panelCurrentDonationTypes.TabIndex = 3;
            this.panelCurrentDonationTypes.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCurrentDonationTypes_Paint);
            // 
            // panelAddNewDonationType
            // 
            this.panelAddNewDonationType.BackColor = System.Drawing.Color.Transparent;
            this.panelAddNewDonationType.Controls.Add(this.label12);
            this.panelAddNewDonationType.Controls.Add(this.label10);
            this.panelAddNewDonationType.Controls.Add(this.btnAdd);
            this.panelAddNewDonationType.Controls.Add(this.dgvAdd);
            this.panelAddNewDonationType.Controls.Add(this.txtAddDescription);
            this.panelAddNewDonationType.Controls.Add(this.cbxAddType);
            this.panelAddNewDonationType.Controls.Add(this.lblConfirmation);
            this.panelAddNewDonationType.Controls.Add(this.pictureBox3);
            this.panelAddNewDonationType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAddNewDonationType.Location = new System.Drawing.Point(2, 2);
            this.panelAddNewDonationType.Name = "panelAddNewDonationType";
            this.panelAddNewDonationType.Size = new System.Drawing.Size(1156, 641);
            this.panelAddNewDonationType.TabIndex = 12;
            this.panelAddNewDonationType.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAddNewDonationType_Paint);
            // 
            // panelUpdateDonationType
            // 
            this.panelUpdateDonationType.Controls.Add(this.label8);
            this.panelUpdateDonationType.Controls.Add(this.txtUpDescription);
            this.panelUpdateDonationType.Controls.Add(this.label9);
            this.panelUpdateDonationType.Controls.Add(this.label6);
            this.panelUpdateDonationType.Controls.Add(this.nudUpQuantity);
            this.panelUpdateDonationType.Controls.Add(this.btnUpdate);
            this.panelUpdateDonationType.Controls.Add(this.cbxUpType);
            this.panelUpdateDonationType.Controls.Add(this.dgvUpdate);
            this.panelUpdateDonationType.Controls.Add(this.pictureBox4);
            this.panelUpdateDonationType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelUpdateDonationType.Location = new System.Drawing.Point(0, 0);
            this.panelUpdateDonationType.Name = "panelUpdateDonationType";
            this.panelUpdateDonationType.Size = new System.Drawing.Size(1160, 645);
            this.panelUpdateDonationType.TabIndex = 16;
            this.panelUpdateDonationType.Paint += new System.Windows.Forms.PaintEventHandler(this.panelUpdateDonationType_Paint);
            // 
            // panelDeleteDonationType
            // 
            this.panelDeleteDonationType.Controls.Add(this.dgvDelete);
            this.panelDeleteDonationType.Controls.Add(this.txtDelDescription);
            this.panelDeleteDonationType.Controls.Add(this.label5);
            this.panelDeleteDonationType.Controls.Add(this.nudDelQuantity);
            this.panelDeleteDonationType.Controls.Add(this.label4);
            this.panelDeleteDonationType.Controls.Add(this.btnDelete);
            this.panelDeleteDonationType.Controls.Add(this.label3);
            this.panelDeleteDonationType.Controls.Add(this.cbxDelType);
            this.panelDeleteDonationType.Controls.Add(this.pictureBox5);
            this.panelDeleteDonationType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDeleteDonationType.Location = new System.Drawing.Point(0, 0);
            this.panelDeleteDonationType.Name = "panelDeleteDonationType";
            this.panelDeleteDonationType.Size = new System.Drawing.Size(1160, 645);
            this.panelDeleteDonationType.TabIndex = 17;
            this.panelDeleteDonationType.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDeleteDonationType_Paint);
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
            this.btnMinimise.Click += new System.EventHandler(this.btnMinimise_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(629, -35);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(553, 498);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.AddGreyScale;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnAdd.Location = new System.Drawing.Point(61, 222);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 80);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.TabStop = false;
            this.btnAdd.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox3.Location = new System.Drawing.Point(629, -35);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(553, 498);
            this.pictureBox3.TabIndex = 13;
            this.pictureBox3.TabStop = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.UpdateGreyScale;
            this.btnUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnUpdate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnUpdate.Location = new System.Drawing.Point(61, 222);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 80);
            this.btnUpdate.TabIndex = 13;
            this.btnUpdate.TabStop = false;
            this.btnUpdate.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox4.Location = new System.Drawing.Point(629, -35);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(553, 498);
            this.pictureBox4.TabIndex = 16;
            this.pictureBox4.TabStop = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DeleteGreyScale;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnDelete.Location = new System.Drawing.Point(61, 222);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 80);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.TabStop = false;
            this.btnDelete.Click += new System.EventHandler(this.pictureBox1_Click_2);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.DonationTypesGreyScale;
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox5.Location = new System.Drawing.Point(629, -35);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(553, 498);
            this.pictureBox5.TabIndex = 17;
            this.pictureBox5.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(56, 25);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(259, 37);
            this.label10.TabIndex = 14;
            this.label10.Text = "Add donation type";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(56, 87);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(165, 37);
            this.label12.TabIndex = 15;
            this.label12.Text = "Description";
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
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmMaintainDonationTypes";
            this.Text = "frmMaintainDonationTypes";
            this.Load += new System.EventHandler(this.frmMaintainDonationTypes_Load);
            this.tabControl1.ResumeLayout(false);
            this.tpgView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).EndInit();
            this.tpgAdd.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).EndInit();
            this.tpgUpdate.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            this.tpgDelete.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelContainsMinimiseControls.ResumeLayout(false);
            this.panelCurrentDonationTypes.ResumeLayout(false);
            this.panelCurrentDonationTypes.PerformLayout();
            this.panelAddNewDonationType.ResumeLayout(false);
            this.panelAddNewDonationType.PerformLayout();
            this.panelUpdateDonationType.ResumeLayout(false);
            this.panelUpdateDonationType.PerformLayout();
            this.panelDeleteDonationType.ResumeLayout(false);
            this.panelDeleteDonationType.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAdd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpgView;
        private System.Windows.Forms.TabPage tpgUpdate;
        private System.Windows.Forms.TabPage tpgDelete;
        private System.Windows.Forms.DataGridView dgvView;
        private System.Windows.Forms.TextBox txtRecord;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tpgAdd;
        private System.Windows.Forms.DataGridView dgvAdd;
        private System.Windows.Forms.DataGridView dgvUpdate;
        private System.Windows.Forms.DataGridView dgvDelete;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAddDescription;
        private System.Windows.Forms.ComboBox cbxAddType;
        private System.Windows.Forms.TextBox txtUpDescription;
        private System.Windows.Forms.TextBox txtDelDescription;
        private System.Windows.Forms.NumericUpDown nudUpQuantity;
        private System.Windows.Forms.ComboBox cbxUpType;
        private System.Windows.Forms.NumericUpDown nudDelQuantity;
        private System.Windows.Forms.ComboBox cbxDelType;
        private System.Windows.Forms.Label lblConfirmation;
        private Panel panelCurrentDonationTypes;
        private Panel panelAddNewDonationType;
        private Panel panelUpdateDonationType;
        private Panel panelDeleteDonationType;
        private Panel panelTop;
        private PictureBox pictureBox2;
        private Label lblHeading;
        private Panel panelContainsMinimiseControls;
        private Button btnClose;
        private Button btnMaximise;
        private Button btnMinimise;
        private PictureBox btnAdd;
        private PictureBox btnUpdate;
        private PictureBox btnDelete;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private Label label12;
        private Label label10;
    }
}