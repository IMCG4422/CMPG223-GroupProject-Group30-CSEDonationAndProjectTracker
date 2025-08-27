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
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtAddDescription = new System.Windows.Forms.TextBox();
            this.cbxAddType = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.tpgUpdate = new System.Windows.Forms.TabPage();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.nudUpQuantity = new System.Windows.Forms.NumericUpDown();
            this.cbxUpType = new System.Windows.Forms.ComboBox();
            this.txtUpDescription = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.tpgDelete = new System.Windows.Forms.TabPage();
            this.btnDelete = new System.Windows.Forms.Button();
            this.nudDelQuantity = new System.Windows.Forms.NumericUpDown();
            this.cbxDelType = new System.Windows.Forms.ComboBox();
            this.txtDelDescription = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvDelete = new System.Windows.Forms.DataGridView();
            this.label13 = new System.Windows.Forms.Label();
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
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpgView);
            this.tabControl1.Controls.Add(this.tpgAdd);
            this.tabControl1.Controls.Add(this.tpgUpdate);
            this.tabControl1.Controls.Add(this.tpgDelete);
            this.tabControl1.Location = new System.Drawing.Point(2, 1);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(795, 431);
            this.tabControl1.TabIndex = 0;
            // 
            // tpgView
            // 
            this.tpgView.Controls.Add(this.txtRecord);
            this.tpgView.Controls.Add(this.label1);
            this.tpgView.Controls.Add(this.dgvView);
            this.tpgView.Location = new System.Drawing.Point(4, 22);
            this.tpgView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgView.Name = "tpgView";
            this.tpgView.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgView.Size = new System.Drawing.Size(787, 405);
            this.tpgView.TabIndex = 0;
            this.tpgView.Text = "Current Donation Types";
            this.tpgView.UseVisualStyleBackColor = true;
            // 
            // txtRecord
            // 
            this.txtRecord.Location = new System.Drawing.Point(452, 83);
            this.txtRecord.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRecord.Name = "txtRecord";
            this.txtRecord.Size = new System.Drawing.Size(76, 20);
            this.txtRecord.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(292, 88);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search for specific record";
            // 
            // dgvView
            // 
            this.dgvView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvView.Location = new System.Drawing.Point(194, 206);
            this.dgvView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvView.Name = "dgvView";
            this.dgvView.RowHeadersWidth = 51;
            this.dgvView.RowTemplate.Height = 24;
            this.dgvView.Size = new System.Drawing.Size(394, 122);
            this.dgvView.TabIndex = 0;
            // 
            // tpgAdd
            // 
            this.tpgAdd.Controls.Add(this.label13);
            this.tpgAdd.Controls.Add(this.txtAddDescription);
            this.tpgAdd.Controls.Add(this.btnAdd);
            this.tpgAdd.Controls.Add(this.cbxAddType);
            this.tpgAdd.Controls.Add(this.label12);
            this.tpgAdd.Controls.Add(this.dgvAdd);
            this.tpgAdd.Controls.Add(this.label10);
            this.tpgAdd.Location = new System.Drawing.Point(4, 22);
            this.tpgAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgAdd.Name = "tpgAdd";
            this.tpgAdd.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgAdd.Size = new System.Drawing.Size(787, 405);
            this.tpgAdd.TabIndex = 1;
            this.tpgAdd.Text = "Add New Donation Type";
            this.tpgAdd.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(364, 122);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(56, 19);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // txtAddDescription
            // 
            this.txtAddDescription.Location = new System.Drawing.Point(155, 121);
            this.txtAddDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDescription.Name = "txtAddDescription";
            this.txtAddDescription.Size = new System.Drawing.Size(76, 20);
            this.txtAddDescription.TabIndex = 10;
            // 
            // cbxAddType
            // 
            this.cbxAddType.FormattingEnabled = true;
            this.cbxAddType.Location = new System.Drawing.Point(155, 45);
            this.cbxAddType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxAddType.Name = "cbxAddType";
            this.cbxAddType.Size = new System.Drawing.Size(92, 21);
            this.cbxAddType.TabIndex = 8;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(47, 120);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(60, 13);
            this.label12.TabIndex = 7;
            this.label12.Text = "Description";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(47, 47);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(77, 13);
            this.label10.TabIndex = 5;
            this.label10.Text = "Donation Type";
            // 
            // dgvAdd
            // 
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(172, 222);
            this.dgvAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(394, 122);
            this.dgvAdd.TabIndex = 1;
            // 
            // tpgUpdate
            // 
            this.tpgUpdate.Controls.Add(this.nudUpQuantity);
            this.tpgUpdate.Controls.Add(this.cbxUpType);
            this.tpgUpdate.Controls.Add(this.btnUpdate);
            this.tpgUpdate.Controls.Add(this.txtUpDescription);
            this.tpgUpdate.Controls.Add(this.dgvUpdate);
            this.tpgUpdate.Controls.Add(this.label8);
            this.tpgUpdate.Controls.Add(this.label6);
            this.tpgUpdate.Controls.Add(this.label9);
            this.tpgUpdate.Location = new System.Drawing.Point(4, 22);
            this.tpgUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgUpdate.Name = "tpgUpdate";
            this.tpgUpdate.Size = new System.Drawing.Size(787, 405);
            this.tpgUpdate.TabIndex = 2;
            this.tpgUpdate.Text = "Update Donation Types";
            this.tpgUpdate.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(547, 111);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(56, 19);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // nudUpQuantity
            // 
            this.nudUpQuantity.Location = new System.Drawing.Point(153, 79);
            this.nudUpQuantity.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudUpQuantity.Name = "nudUpQuantity";
            this.nudUpQuantity.Size = new System.Drawing.Size(90, 20);
            this.nudUpQuantity.TabIndex = 15;
            // 
            // cbxUpType
            // 
            this.cbxUpType.FormattingEnabled = true;
            this.cbxUpType.Location = new System.Drawing.Point(140, 46);
            this.cbxUpType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxUpType.Name = "cbxUpType";
            this.cbxUpType.Size = new System.Drawing.Size(92, 21);
            this.cbxUpType.TabIndex = 14;
            // 
            // txtUpDescription
            // 
            this.txtUpDescription.Location = new System.Drawing.Point(141, 111);
            this.txtUpDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtUpDescription.Name = "txtUpDescription";
            this.txtUpDescription.Size = new System.Drawing.Size(76, 20);
            this.txtUpDescription.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(49, 113);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 13);
            this.label8.TabIndex = 6;
            this.label8.Text = "Description";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(49, 81);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 13);
            this.label9.TabIndex = 7;
            this.label9.Text = "Quantity in Stock";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(49, 46);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Donation Type";
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(162, 232);
            this.dgvUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(394, 122);
            this.dgvUpdate.TabIndex = 1;
            // 
            // tpgDelete
            // 
            this.tpgDelete.Controls.Add(this.nudDelQuantity);
            this.tpgDelete.Controls.Add(this.cbxDelType);
            this.tpgDelete.Controls.Add(this.btnDelete);
            this.tpgDelete.Controls.Add(this.txtDelDescription);
            this.tpgDelete.Controls.Add(this.dgvDelete);
            this.tpgDelete.Controls.Add(this.label5);
            this.tpgDelete.Controls.Add(this.label4);
            this.tpgDelete.Controls.Add(this.label3);
            this.tpgDelete.Location = new System.Drawing.Point(4, 22);
            this.tpgDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpgDelete.Name = "tpgDelete";
            this.tpgDelete.Size = new System.Drawing.Size(787, 405);
            this.tpgDelete.TabIndex = 3;
            this.tpgDelete.Text = "Delete Donation Types";
            this.tpgDelete.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(532, 78);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(56, 19);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // nudDelQuantity
            // 
            this.nudDelQuantity.Location = new System.Drawing.Point(205, 76);
            this.nudDelQuantity.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudDelQuantity.Name = "nudDelQuantity";
            this.nudDelQuantity.Size = new System.Drawing.Size(90, 20);
            this.nudDelQuantity.TabIndex = 16;
            // 
            // cbxDelType
            // 
            this.cbxDelType.FormattingEnabled = true;
            this.cbxDelType.Location = new System.Drawing.Point(204, 44);
            this.cbxDelType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbxDelType.Name = "cbxDelType";
            this.cbxDelType.Size = new System.Drawing.Size(92, 21);
            this.cbxDelType.TabIndex = 13;
            // 
            // txtDelDescription
            // 
            this.txtDelDescription.Location = new System.Drawing.Point(204, 103);
            this.txtDelDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDelDescription.Name = "txtDelDescription";
            this.txtDelDescription.Size = new System.Drawing.Size(76, 20);
            this.txtDelDescription.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(63, 46);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Donation Type";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(63, 81);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Quantity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(63, 108);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Description";
            // 
            // dgvDelete
            // 
            this.dgvDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDelete.Location = new System.Drawing.Point(86, 202);
            this.dgvDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvDelete.Name = "dgvDelete";
            this.dgvDelete.RowHeadersWidth = 51;
            this.dgvDelete.RowTemplate.Height = 24;
            this.dgvDelete.Size = new System.Drawing.Size(481, 122);
            this.dgvDelete.TabIndex = 1;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(282, 195);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(216, 13);
            this.label13.TabIndex = 11;
            this.label13.Text = "[Confirm that donation type has been added]";
            // 
            // frmMaintainDonationTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 443);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmMaintainDonationTypes";
            this.Text = "frmMaintainDonationTypes";
            this.tabControl1.ResumeLayout(false);
            this.tpgView.ResumeLayout(false);
            this.tpgView.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).EndInit();
            this.tpgAdd.ResumeLayout(false);
            this.tpgAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).EndInit();
            this.tpgUpdate.ResumeLayout(false);
            this.tpgUpdate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            this.tpgDelete.ResumeLayout(false);
            this.tpgDelete.PerformLayout();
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
        private System.Windows.Forms.ComboBox cbxAddType;
        private System.Windows.Forms.TextBox txtUpDescription;
        private System.Windows.Forms.TextBox txtDelDescription;
        private System.Windows.Forms.NumericUpDown nudUpQuantity;
        private System.Windows.Forms.ComboBox cbxUpType;
        private System.Windows.Forms.NumericUpDown nudDelQuantity;
        private System.Windows.Forms.ComboBox cbxDelType;
        private System.Windows.Forms.Label label13;
    }
}