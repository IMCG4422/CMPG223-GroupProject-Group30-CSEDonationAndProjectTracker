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
            this.txtAddDescription = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.tpgUpdate = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbxUpType = new System.Windows.Forms.ComboBox();
            this.nudUpQuantity = new System.Windows.Forms.NumericUpDown();
            this.txtUpDescription = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtUpSearch = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.tpgDelete = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbxDelType = new System.Windows.Forms.ComboBox();
            this.nudDelQuantity = new System.Windows.Forms.NumericUpDown();
            this.txtDelDescription = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDelSearch = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvDelete = new System.Windows.Forms.DataGridView();
            this.txtAddType = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tpgView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).BeginInit();
            this.tpgAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).BeginInit();
            this.tpgUpdate.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).BeginInit();
            this.tpgDelete.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpgView);
            this.tabControl1.Controls.Add(this.tpgAdd);
            this.tabControl1.Controls.Add(this.tpgUpdate);
            this.tabControl1.Controls.Add(this.tpgDelete);
            this.tabControl1.Location = new System.Drawing.Point(3, 1);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1060, 530);
            this.tabControl1.TabIndex = 0;
            // 
            // tpgView
            // 
            this.tpgView.Controls.Add(this.txtRecord);
            this.tpgView.Controls.Add(this.label1);
            this.tpgView.Controls.Add(this.dgvView);
            this.tpgView.Location = new System.Drawing.Point(4, 25);
            this.tpgView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgView.Name = "tpgView";
            this.tpgView.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgView.Size = new System.Drawing.Size(1052, 501);
            this.tpgView.TabIndex = 0;
            this.tpgView.Text = "Current Donation Types";
            this.tpgView.UseVisualStyleBackColor = true;
            // 
            // txtRecord
            // 
            this.txtRecord.Location = new System.Drawing.Point(603, 102);
            this.txtRecord.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRecord.Name = "txtRecord";
            this.txtRecord.Size = new System.Drawing.Size(100, 22);
            this.txtRecord.TabIndex = 2;
            this.txtRecord.TextChanged += new System.EventHandler(this.txtRecord_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(389, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search for specific record";
            // 
            // dgvView
            // 
            this.dgvView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvView.Location = new System.Drawing.Point(53, 254);
            this.dgvView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvView.Name = "dgvView";
            this.dgvView.RowHeadersWidth = 51;
            this.dgvView.RowTemplate.Height = 24;
            this.dgvView.Size = new System.Drawing.Size(947, 193);
            this.dgvView.TabIndex = 0;
            this.dgvView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvView_CellContentClick);
            // 
            // tpgAdd
            // 
            this.tpgAdd.Controls.Add(this.txtAddType);
            this.tpgAdd.Controls.Add(this.txtAddDescription);
            this.tpgAdd.Controls.Add(this.btnAdd);
            this.tpgAdd.Controls.Add(this.label12);
            this.tpgAdd.Controls.Add(this.dgvAdd);
            this.tpgAdd.Controls.Add(this.label10);
            this.tpgAdd.Location = new System.Drawing.Point(4, 25);
            this.tpgAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgAdd.Name = "tpgAdd";
            this.tpgAdd.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgAdd.Size = new System.Drawing.Size(1052, 501);
            this.tpgAdd.TabIndex = 1;
            this.tpgAdd.Text = "Add New Donation Type";
            this.tpgAdd.UseVisualStyleBackColor = true;
            this.tpgAdd.Click += new System.EventHandler(this.tpgAdd_Click);
            // 
            // txtAddDescription
            // 
            this.txtAddDescription.Location = new System.Drawing.Point(281, 126);
            this.txtAddDescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddDescription.Name = "txtAddDescription";
            this.txtAddDescription.Size = new System.Drawing.Size(100, 22);
            this.txtAddDescription.TabIndex = 10;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(530, 126);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(86, 132);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(75, 16);
            this.label12.TabIndex = 7;
            this.label12.Text = "Description";
            // 
            // dgvAdd
            // 
            this.dgvAdd.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(29, 273);
            this.dgvAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(984, 196);
            this.dgvAdd.TabIndex = 1;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(86, 63);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(116, 16);
            this.label10.TabIndex = 5;
            this.label10.Text = "Add donation type";
            // 
            // tpgUpdate
            // 
            this.tpgUpdate.Controls.Add(this.groupBox1);
            this.tpgUpdate.Controls.Add(this.label7);
            this.tpgUpdate.Controls.Add(this.txtUpSearch);
            this.tpgUpdate.Controls.Add(this.btnUpdate);
            this.tpgUpdate.Controls.Add(this.dgvUpdate);
            this.tpgUpdate.Location = new System.Drawing.Point(4, 25);
            this.tpgUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgUpdate.Name = "tpgUpdate";
            this.tpgUpdate.Size = new System.Drawing.Size(1052, 501);
            this.tpgUpdate.TabIndex = 2;
            this.tpgUpdate.Text = "Update Donation Types";
            this.tpgUpdate.UseVisualStyleBackColor = true;
            this.tpgUpdate.Click += new System.EventHandler(this.tpgUpdate_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbxUpType);
            this.groupBox1.Controls.Add(this.nudUpQuantity);
            this.groupBox1.Controls.Add(this.txtUpDescription);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Location = new System.Drawing.Point(74, 99);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(488, 160);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Update";
            // 
            // cbxUpType
            // 
            this.cbxUpType.FormattingEnabled = true;
            this.cbxUpType.Location = new System.Drawing.Point(342, 23);
            this.cbxUpType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxUpType.Name = "cbxUpType";
            this.cbxUpType.Size = new System.Drawing.Size(121, 24);
            this.cbxUpType.TabIndex = 14;
            this.cbxUpType.SelectedIndexChanged += new System.EventHandler(this.cbxUpType_SelectedIndexChanged);
            // 
            // nudUpQuantity
            // 
            this.nudUpQuantity.Location = new System.Drawing.Point(343, 61);
            this.nudUpQuantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudUpQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudUpQuantity.Name = "nudUpQuantity";
            this.nudUpQuantity.Size = new System.Drawing.Size(120, 22);
            this.nudUpQuantity.TabIndex = 15;
            this.nudUpQuantity.ValueChanged += new System.EventHandler(this.nudUpQuantity_ValueChanged);
            // 
            // txtUpDescription
            // 
            this.txtUpDescription.Location = new System.Drawing.Point(372, 104);
            this.txtUpDescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpDescription.Name = "txtUpDescription";
            this.txtUpDescription.Size = new System.Drawing.Size(100, 22);
            this.txtUpDescription.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(17, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(223, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Select Donation Type to be updated";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(17, 67);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(105, 16);
            this.label9.TabIndex = 7;
            this.label9.Text = "Quantity in Stock";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(17, 110);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 16);
            this.label8.TabIndex = 6;
            this.label8.Text = "Description";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(71, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(113, 16);
            this.label7.TabIndex = 19;
            this.label7.Text = "Search for update";
            // 
            // txtUpSearch
            // 
            this.txtUpSearch.Location = new System.Drawing.Point(362, 17);
            this.txtUpSearch.Name = "txtUpSearch";
            this.txtUpSearch.Size = new System.Drawing.Size(100, 22);
            this.txtUpSearch.TabIndex = 18;
            this.txtUpSearch.TextChanged += new System.EventHandler(this.txtUpSearch_TextChanged);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(765, 236);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUpdate.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(48, 286);
            this.dgvUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(963, 175);
            this.dgvUpdate.TabIndex = 1;
            this.dgvUpdate.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellClick);
            this.dgvUpdate.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUpdate_CellContentClick);
            // 
            // tpgDelete
            // 
            this.tpgDelete.Controls.Add(this.groupBox2);
            this.tpgDelete.Controls.Add(this.label2);
            this.tpgDelete.Controls.Add(this.txtDelSearch);
            this.tpgDelete.Controls.Add(this.btnDelete);
            this.tpgDelete.Controls.Add(this.dgvDelete);
            this.tpgDelete.Location = new System.Drawing.Point(4, 25);
            this.tpgDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgDelete.Name = "tpgDelete";
            this.tpgDelete.Size = new System.Drawing.Size(1052, 501);
            this.tpgDelete.TabIndex = 3;
            this.tpgDelete.Text = "Delete Donation Types";
            this.tpgDelete.UseVisualStyleBackColor = true;
            this.tpgDelete.Click += new System.EventHandler(this.tpgDelete_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbxDelType);
            this.groupBox2.Controls.Add(this.nudDelQuantity);
            this.groupBox2.Controls.Add(this.txtDelDescription);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(72, 95);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(453, 186);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Delete";
            // 
            // cbxDelType
            // 
            this.cbxDelType.FormattingEnabled = true;
            this.cbxDelType.Location = new System.Drawing.Point(294, 20);
            this.cbxDelType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxDelType.Name = "cbxDelType";
            this.cbxDelType.Size = new System.Drawing.Size(121, 24);
            this.cbxDelType.TabIndex = 13;
            this.cbxDelType.SelectedIndexChanged += new System.EventHandler(this.cbxDelType_SelectedIndexChanged);
            // 
            // nudDelQuantity
            // 
            this.nudDelQuantity.Location = new System.Drawing.Point(295, 71);
            this.nudDelQuantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudDelQuantity.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudDelQuantity.Name = "nudDelQuantity";
            this.nudDelQuantity.Size = new System.Drawing.Size(120, 22);
            this.nudDelQuantity.TabIndex = 16;
            // 
            // txtDelDescription
            // 
            this.txtDelDescription.Location = new System.Drawing.Point(315, 120);
            this.txtDelDescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDelDescription.Name = "txtDelDescription";
            this.txtDelDescription.Size = new System.Drawing.Size(100, 22);
            this.txtDelDescription.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(202, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Select Donation Type to Deleted";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Quantity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Description";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(78, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 16);
            this.label2.TabIndex = 18;
            this.label2.Text = "Search for delete";
            // 
            // txtDelSearch
            // 
            this.txtDelSearch.Location = new System.Drawing.Point(321, 32);
            this.txtDelSearch.Name = "txtDelSearch";
            this.txtDelSearch.Size = new System.Drawing.Size(100, 22);
            this.txtDelSearch.TabIndex = 17;
            this.txtDelSearch.TextChanged += new System.EventHandler(this.txtDelSearch_TextChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(726, 224);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dgvDelete
            // 
            this.dgvDelete.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(38, 298);
            this.dgvDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(969, 186);
            this.dgvDelete.TabIndex = 1;
            this.dgvDelete.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellClick);
            this.dgvDelete.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelete_CellContentClick);
            // 
            // txtAddType
            // 
            this.txtAddType.Location = new System.Drawing.Point(295, 63);
            this.txtAddType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddType.Name = "txtAddType";
            this.txtAddType.Size = new System.Drawing.Size(100, 22);
            this.txtAddType.TabIndex = 11;
            // 
            // frmMaintainDonationTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1077, 545);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmMaintainDonationTypes";
            this.Text = "frmMaintainDonationTypes";
            this.Load += new System.EventHandler(this.frmMaintainDonationTypes_Load);
            this.tabControl1.ResumeLayout(false);
            this.tpgView.ResumeLayout(false);
            this.tpgView.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).EndInit();
            this.tpgAdd.ResumeLayout(false);
            this.tpgAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).EndInit();
            this.tpgUpdate.ResumeLayout(false);
            this.tpgUpdate.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            this.tpgDelete.ResumeLayout(false);
            this.tpgDelete.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).EndInit();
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
        private System.Windows.Forms.ComboBox cbxUpType;
        private System.Windows.Forms.NumericUpDown nudDelQuantity;
        private System.Windows.Forms.ComboBox cbxDelType;
        private TextBox txtUpSearch;
        private Label label2;
        private TextBox txtDelSearch;
        private Label label7;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox txtAddType;
    }
}