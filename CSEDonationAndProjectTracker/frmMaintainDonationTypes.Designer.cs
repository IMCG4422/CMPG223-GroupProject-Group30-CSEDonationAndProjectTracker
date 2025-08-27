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
            this.tpgUpdate = new System.Windows.Forms.TabPage();
            this.tpgDelete = new System.Windows.Forms.TabPage();
            this.dgvView = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRecord = new System.Windows.Forms.TextBox();
            this.tpgAdd = new System.Windows.Forms.TabPage();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.dgvDelete = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.gbxDelete = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtAddSearch = new System.Windows.Forms.TextBox();
            this.txtUpSearch = new System.Windows.Forms.TextBox();
            this.txtDelSearch = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxAddType = new System.Windows.Forms.ComboBox();
            this.nudAddQuantity = new System.Windows.Forms.NumericUpDown();
            this.txtAddDescription = new System.Windows.Forms.TextBox();
            this.txtUpDescription = new System.Windows.Forms.TextBox();
            this.txtUpID = new System.Windows.Forms.TextBox();
            this.txtDelID = new System.Windows.Forms.TextBox();
            this.txtDelDescription = new System.Windows.Forms.TextBox();
            this.cbxDelType = new System.Windows.Forms.ComboBox();
            this.cbxUpType = new System.Windows.Forms.ComboBox();
            this.nudUpQuantity = new System.Windows.Forms.NumericUpDown();
            this.nudDelQuantity = new System.Windows.Forms.NumericUpDown();
            this.tabControl1.SuspendLayout();
            this.tpgView.SuspendLayout();
            this.tpgUpdate.SuspendLayout();
            this.tpgDelete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).BeginInit();
            this.tpgAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.gbxDelete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAddQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpgView);
            this.tabControl1.Controls.Add(this.tpgAdd);
            this.tabControl1.Controls.Add(this.tpgUpdate);
            this.tabControl1.Controls.Add(this.tpgDelete);
            this.tabControl1.Location = new System.Drawing.Point(29, 23);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(976, 489);
            this.tabControl1.TabIndex = 0;
            // 
            // tpgView
            // 
            this.tpgView.Controls.Add(this.txtRecord);
            this.tpgView.Controls.Add(this.label1);
            this.tpgView.Controls.Add(this.dgvView);
            this.tpgView.Location = new System.Drawing.Point(4, 25);
            this.tpgView.Name = "tpgView";
            this.tpgView.Padding = new System.Windows.Forms.Padding(3);
            this.tpgView.Size = new System.Drawing.Size(968, 460);
            this.tpgView.TabIndex = 0;
            this.tpgView.Text = "View";
            this.tpgView.UseVisualStyleBackColor = true;
            // 
            // tpgUpdate
            // 
            this.tpgUpdate.Controls.Add(this.txtUpSearch);
            this.tpgUpdate.Controls.Add(this.btnUpdate);
            this.tpgUpdate.Controls.Add(this.label15);
            this.tpgUpdate.Controls.Add(this.groupBox2);
            this.tpgUpdate.Controls.Add(this.dgvUpdate);
            this.tpgUpdate.Location = new System.Drawing.Point(4, 25);
            this.tpgUpdate.Name = "tpgUpdate";
            this.tpgUpdate.Size = new System.Drawing.Size(968, 460);
            this.tpgUpdate.TabIndex = 2;
            this.tpgUpdate.Text = "Update";
            this.tpgUpdate.UseVisualStyleBackColor = true;
            // 
            // tpgDelete
            // 
            this.tpgDelete.Controls.Add(this.txtDelSearch);
            this.tpgDelete.Controls.Add(this.btnDelete);
            this.tpgDelete.Controls.Add(this.label16);
            this.tpgDelete.Controls.Add(this.gbxDelete);
            this.tpgDelete.Controls.Add(this.dgvDelete);
            this.tpgDelete.Location = new System.Drawing.Point(4, 25);
            this.tpgDelete.Name = "tpgDelete";
            this.tpgDelete.Size = new System.Drawing.Size(968, 460);
            this.tpgDelete.TabIndex = 3;
            this.tpgDelete.Text = "Delete";
            this.tpgDelete.UseVisualStyleBackColor = true;
            // 
            // dgvView
            // 
            this.dgvView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvView.Location = new System.Drawing.Point(258, 254);
            this.dgvView.Name = "dgvView";
            this.dgvView.RowHeadersWidth = 51;
            this.dgvView.RowTemplate.Height = 24;
            this.dgvView.Size = new System.Drawing.Size(526, 150);
            this.dgvView.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(390, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search for specific record";
            // 
            // txtRecord
            // 
            this.txtRecord.Location = new System.Drawing.Point(602, 102);
            this.txtRecord.Name = "txtRecord";
            this.txtRecord.Size = new System.Drawing.Size(100, 22);
            this.txtRecord.TabIndex = 2;
            // 
            // tpgAdd
            // 
            this.tpgAdd.Controls.Add(this.txtAddSearch);
            this.tpgAdd.Controls.Add(this.btnAdd);
            this.tpgAdd.Controls.Add(this.label14);
            this.tpgAdd.Controls.Add(this.groupBox1);
            this.tpgAdd.Controls.Add(this.dgvAdd);
            this.tpgAdd.Location = new System.Drawing.Point(4, 25);
            this.tpgAdd.Name = "tpgAdd";
            this.tpgAdd.Padding = new System.Windows.Forms.Padding(3);
            this.tpgAdd.Size = new System.Drawing.Size(968, 460);
            this.tpgAdd.TabIndex = 1;
            this.tpgAdd.Text = "Add";
            this.tpgAdd.UseVisualStyleBackColor = true;
            // 
            // dgvAdd
            // 
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(229, 273);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(526, 150);
            this.dgvAdd.TabIndex = 1;
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(216, 286);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(526, 150);
            this.dgvUpdate.TabIndex = 1;
            // 
            // dgvDelete
            // 
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(114, 248);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(641, 150);
            this.dgvDelete.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtAddDescription);
            this.groupBox1.Controls.Add(this.nudAddQuantity);
            this.groupBox1.Controls.Add(this.cbxAddType);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Location = new System.Drawing.Point(37, 31);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(327, 194);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Add";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.nudUpQuantity);
            this.groupBox2.Controls.Add(this.cbxUpType);
            this.groupBox2.Controls.Add(this.txtUpID);
            this.groupBox2.Controls.Add(this.txtUpDescription);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(60, 43);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(286, 181);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Update";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // gbxDelete
            // 
            this.gbxDelete.Controls.Add(this.nudDelQuantity);
            this.gbxDelete.Controls.Add(this.cbxDelType);
            this.gbxDelete.Controls.Add(this.txtDelDescription);
            this.gbxDelete.Controls.Add(this.txtDelID);
            this.gbxDelete.Controls.Add(this.label2);
            this.gbxDelete.Controls.Add(this.label5);
            this.gbxDelete.Controls.Add(this.label4);
            this.gbxDelete.Controls.Add(this.label3);
            this.gbxDelete.Location = new System.Drawing.Point(114, 49);
            this.gbxDelete.Name = "gbxDelete";
            this.gbxDelete.Size = new System.Drawing.Size(381, 160);
            this.gbxDelete.TabIndex = 3;
            this.gbxDelete.TabStop = false;
            this.gbxDelete.Text = "Delete";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 131);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "lD";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Description";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 69);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Quantity";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Donation Type";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(24, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Donation Type";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(24, 117);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 16);
            this.label8.TabIndex = 6;
            this.label8.Text = "Description";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(24, 77);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(55, 16);
            this.label9.TabIndex = 7;
            this.label9.Text = "Quantity";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(20, 30);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 16);
            this.label10.TabIndex = 5;
            this.label10.Text = "Donation Type";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(20, 73);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(58, 16);
            this.label11.TabIndex = 6;
            this.label11.Text = "Quantity ";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(20, 119);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(75, 16);
            this.label12.TabIndex = 7;
            this.label12.Text = "Description";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(483, 61);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(153, 16);
            this.label14.TabIndex = 5;
            this.label14.Text = "Search for added record";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(459, 57);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(163, 16);
            this.label15.TabIndex = 5;
            this.label15.Text = "Search for updated record";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(542, 60);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(165, 16);
            this.label16.TabIndex = 5;
            this.label16.Text = "Search for record to delete";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(770, 144);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(729, 137);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(486, 150);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // txtAddSearch
            // 
            this.txtAddSearch.Location = new System.Drawing.Point(696, 58);
            this.txtAddSearch.Name = "txtAddSearch";
            this.txtAddSearch.Size = new System.Drawing.Size(100, 22);
            this.txtAddSearch.TabIndex = 8;
            // 
            // txtUpSearch
            // 
            this.txtUpSearch.Location = new System.Drawing.Point(704, 57);
            this.txtUpSearch.Name = "txtUpSearch";
            this.txtUpSearch.Size = new System.Drawing.Size(100, 22);
            this.txtUpSearch.TabIndex = 9;
            // 
            // txtDelSearch
            // 
            this.txtDelSearch.Location = new System.Drawing.Point(745, 57);
            this.txtDelSearch.Name = "txtDelSearch";
            this.txtDelSearch.Size = new System.Drawing.Size(100, 22);
            this.txtDelSearch.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(24, 151);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(20, 16);
            this.label7.TabIndex = 8;
            this.label7.Text = "lD";
            // 
            // cbxAddType
            // 
            this.cbxAddType.FormattingEnabled = true;
            this.cbxAddType.Location = new System.Drawing.Point(164, 27);
            this.cbxAddType.Name = "cbxAddType";
            this.cbxAddType.Size = new System.Drawing.Size(121, 24);
            this.cbxAddType.TabIndex = 8;
            // 
            // nudAddQuantity
            // 
            this.nudAddQuantity.Location = new System.Drawing.Point(165, 73);
            this.nudAddQuantity.Name = "nudAddQuantity";
            this.nudAddQuantity.Size = new System.Drawing.Size(120, 22);
            this.nudAddQuantity.TabIndex = 9;
            // 
            // txtAddDescription
            // 
            this.txtAddDescription.Location = new System.Drawing.Point(164, 120);
            this.txtAddDescription.Name = "txtAddDescription";
            this.txtAddDescription.Size = new System.Drawing.Size(100, 22);
            this.txtAddDescription.TabIndex = 10;
            // 
            // txtUpDescription
            // 
            this.txtUpDescription.Location = new System.Drawing.Point(146, 114);
            this.txtUpDescription.Name = "txtUpDescription";
            this.txtUpDescription.Size = new System.Drawing.Size(100, 22);
            this.txtUpDescription.TabIndex = 11;
            // 
            // txtUpID
            // 
            this.txtUpID.Location = new System.Drawing.Point(146, 148);
            this.txtUpID.Name = "txtUpID";
            this.txtUpID.Size = new System.Drawing.Size(100, 22);
            this.txtUpID.TabIndex = 12;
            // 
            // txtDelID
            // 
            this.txtDelID.Location = new System.Drawing.Point(204, 125);
            this.txtDelID.Name = "txtDelID";
            this.txtDelID.Size = new System.Drawing.Size(100, 22);
            this.txtDelID.TabIndex = 11;
            // 
            // txtDelDescription
            // 
            this.txtDelDescription.Location = new System.Drawing.Point(204, 96);
            this.txtDelDescription.Name = "txtDelDescription";
            this.txtDelDescription.Size = new System.Drawing.Size(100, 22);
            this.txtDelDescription.TabIndex = 12;
            // 
            // cbxDelType
            // 
            this.cbxDelType.FormattingEnabled = true;
            this.cbxDelType.Location = new System.Drawing.Point(204, 23);
            this.cbxDelType.Name = "cbxDelType";
            this.cbxDelType.Size = new System.Drawing.Size(121, 24);
            this.cbxDelType.TabIndex = 13;
            // 
            // cbxUpType
            // 
            this.cbxUpType.FormattingEnabled = true;
            this.cbxUpType.Location = new System.Drawing.Point(145, 34);
            this.cbxUpType.Name = "cbxUpType";
            this.cbxUpType.Size = new System.Drawing.Size(121, 24);
            this.cbxUpType.TabIndex = 14;
            // 
            // nudUpQuantity
            // 
            this.nudUpQuantity.Location = new System.Drawing.Point(146, 71);
            this.nudUpQuantity.Name = "nudUpQuantity";
            this.nudUpQuantity.Size = new System.Drawing.Size(120, 22);
            this.nudUpQuantity.TabIndex = 15;
            // 
            // nudDelQuantity
            // 
            this.nudDelQuantity.Location = new System.Drawing.Point(205, 63);
            this.nudDelQuantity.Name = "nudDelQuantity";
            this.nudDelQuantity.Size = new System.Drawing.Size(120, 22);
            this.nudDelQuantity.TabIndex = 16;
            // 
            // frmMaintainDonationTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 545);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmMaintainDonationTypes";
            this.Text = "frmMaintainDonationTypes";
            this.tabControl1.ResumeLayout(false);
            this.tpgView.ResumeLayout(false);
            this.tpgView.PerformLayout();
            this.tpgUpdate.ResumeLayout(false);
            this.tpgUpdate.PerformLayout();
            this.tpgDelete.ResumeLayout(false);
            this.tpgDelete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).EndInit();
            this.tpgAdd.ResumeLayout(false);
            this.tpgAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelete)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.gbxDelete.ResumeLayout(false);
            this.gbxDelete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAddQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelQuantity)).EndInit();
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
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvAdd;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvUpdate;
        private System.Windows.Forms.DataGridView dgvDelete;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbxDelete;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAddSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtUpSearch;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtDelSearch;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtAddDescription;
        private System.Windows.Forms.NumericUpDown nudAddQuantity;
        private System.Windows.Forms.ComboBox cbxAddType;
        private System.Windows.Forms.TextBox txtUpID;
        private System.Windows.Forms.TextBox txtUpDescription;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDelDescription;
        private System.Windows.Forms.TextBox txtDelID;
        private System.Windows.Forms.NumericUpDown nudUpQuantity;
        private System.Windows.Forms.ComboBox cbxUpType;
        private System.Windows.Forms.NumericUpDown nudDelQuantity;
        private System.Windows.Forms.ComboBox cbxDelType;
    }
}