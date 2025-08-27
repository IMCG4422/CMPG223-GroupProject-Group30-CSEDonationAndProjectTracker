using System;
using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    partial class Donation_type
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
            this.tbpView = new System.Windows.Forms.TabPage();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvView = new System.Windows.Forms.DataGridView();
            this.tbpUpdate = new System.Windows.Forms.TabPage();
            this.dgvUpdate = new System.Windows.Forms.DataGridView();
            this.txtUpQuantity = new System.Windows.Forms.TextBox();
            this.cbxUpType = new System.Windows.Forms.ComboBox();
            this.lblUpDescription = new System.Windows.Forms.Label();
            this.lblUpQuantity = new System.Windows.Forms.Label();
            this.lblName2 = new System.Windows.Forms.Label();
            this.tbpDelete = new System.Windows.Forms.TabPage();
            this.lblDelDescription = new System.Windows.Forms.Label();
            this.lblDelQuantity = new System.Windows.Forms.Label();
            this.lblDelType = new System.Windows.Forms.Label();
            this.txt = new System.Windows.Forms.TextBox();
            this.cbxDelType = new System.Windows.Forms.ComboBox();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.lblName = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.cbxType = new System.Windows.Forms.ComboBox();
            this.dgvAdd = new System.Windows.Forms.DataGridView();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.tbpAdd = new System.Windows.Forms.TabPage();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtDelDescription = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUpdate = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.lblAdd = new System.Windows.Forms.Label();
            this.lblUpdate = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblDelete = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tbpView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).BeginInit();
            this.tbpUpdate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).BeginInit();
            this.tbpDelete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).BeginInit();
            this.tbpAdd.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tbpView);
            this.tabControl1.Controls.Add(this.tbpAdd);
            this.tabControl1.Controls.Add(this.tbpUpdate);
            this.tabControl1.Controls.Add(this.tbpDelete);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(923, 571);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tbpView
            // 
            this.tbpView.Controls.Add(this.lblSearch);
            this.tbpView.Controls.Add(this.txtSearch);
            this.tbpView.Controls.Add(this.dgvView);
            this.tbpView.Location = new System.Drawing.Point(4, 25);
            this.tbpView.Name = "tbpView";
            this.tbpView.Padding = new System.Windows.Forms.Padding(3);
            this.tbpView.Size = new System.Drawing.Size(915, 542);
            this.tbpView.TabIndex = 0;
            this.tbpView.Text = "View";
            this.tbpView.UseVisualStyleBackColor = true;
            this.tbpView.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(184, 131);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(159, 16);
            this.lblSearch.TabIndex = 3;
            this.lblSearch.Text = "Search for specific record";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(587, 125);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(100, 22);
            this.txtSearch.TabIndex = 2;
            // 
            // dgvView
            // 
            this.dgvView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvView.Location = new System.Drawing.Point(187, 271);
            this.dgvView.Name = "dgvView";
            this.dgvView.RowHeadersWidth = 51;
            this.dgvView.RowTemplate.Height = 24;
            this.dgvView.Size = new System.Drawing.Size(500, 164);
            this.dgvView.TabIndex = 1;
            this.dgvView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvView_CellContentClick);
            // 
            // tbpUpdate
            // 
            this.tbpUpdate.Controls.Add(this.groupBox1);
            this.tbpUpdate.Controls.Add(this.lblUpdate);
            this.tbpUpdate.Controls.Add(this.txtUpdate);
            this.tbpUpdate.Controls.Add(this.label1);
            this.tbpUpdate.Controls.Add(this.btnUpdate);
            this.tbpUpdate.Controls.Add(this.dgvUpdate);
            this.tbpUpdate.Location = new System.Drawing.Point(4, 25);
            this.tbpUpdate.Name = "tbpUpdate";
            this.tbpUpdate.Size = new System.Drawing.Size(915, 542);
            this.tbpUpdate.TabIndex = 2;
            this.tbpUpdate.Text = "Update";
            this.tbpUpdate.UseVisualStyleBackColor = true;
            this.tbpUpdate.Click += new System.EventHandler(this.tbpUpdate_Click);
            // 
            // dgvUpdate
            // 
            this.dgvUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdate.Location = new System.Drawing.Point(68, 348);
            this.dgvUpdate.Name = "dgvUpdate";
            this.dgvUpdate.RowHeadersWidth = 51;
            this.dgvUpdate.RowTemplate.Height = 24;
            this.dgvUpdate.Size = new System.Drawing.Size(691, 150);
            this.dgvUpdate.TabIndex = 7;
            // 
            // txtUpQuantity
            // 
            this.txtUpQuantity.Location = new System.Drawing.Point(230, 96);
            this.txtUpQuantity.Name = "txtUpQuantity";
            this.txtUpQuantity.Size = new System.Drawing.Size(100, 22);
            this.txtUpQuantity.TabIndex = 6;
            // 
            // cbxUpType
            // 
            this.cbxUpType.FormattingEnabled = true;
            this.cbxUpType.Location = new System.Drawing.Point(209, 30);
            this.cbxUpType.Name = "cbxUpType";
            this.cbxUpType.Size = new System.Drawing.Size(121, 24);
            this.cbxUpType.TabIndex = 4;
            // 
            // lblUpDescription
            // 
            this.lblUpDescription.AutoSize = true;
            this.lblUpDescription.Location = new System.Drawing.Point(22, 174);
            this.lblUpDescription.Name = "lblUpDescription";
            this.lblUpDescription.Size = new System.Drawing.Size(75, 16);
            this.lblUpDescription.TabIndex = 3;
            this.lblUpDescription.Text = "Description";
            // 
            // lblUpQuantity
            // 
            this.lblUpQuantity.AutoSize = true;
            this.lblUpQuantity.Location = new System.Drawing.Point(22, 113);
            this.lblUpQuantity.Name = "lblUpQuantity";
            this.lblUpQuantity.Size = new System.Drawing.Size(55, 16);
            this.lblUpQuantity.TabIndex = 2;
            this.lblUpQuantity.Text = "Quantity";
            // 
            // lblName2
            // 
            this.lblName2.AutoSize = true;
            this.lblName2.Location = new System.Drawing.Point(22, 38);
            this.lblName2.Name = "lblName2";
            this.lblName2.Size = new System.Drawing.Size(110, 16);
            this.lblName2.TabIndex = 1;
            this.lblName2.Text = "Type of Donation";
            // 
            // tbpDelete
            // 
            this.tbpDelete.Controls.Add(this.lblDelete);
            this.tbpDelete.Controls.Add(this.groupBox2);
            this.tbpDelete.Controls.Add(this.textBox3);
            this.tbpDelete.Controls.Add(this.label2);
            this.tbpDelete.Controls.Add(this.btnDelete);
            this.tbpDelete.Controls.Add(this.dataGridView4);
            this.tbpDelete.Location = new System.Drawing.Point(4, 25);
            this.tbpDelete.Name = "tbpDelete";
            this.tbpDelete.Size = new System.Drawing.Size(915, 542);
            this.tbpDelete.TabIndex = 3;
            this.tbpDelete.Text = "Delete";
            this.tbpDelete.UseVisualStyleBackColor = true;
            // 
            // lblDelDescription
            // 
            this.lblDelDescription.AutoSize = true;
            this.lblDelDescription.Location = new System.Drawing.Point(6, 125);
            this.lblDelDescription.Name = "lblDelDescription";
            this.lblDelDescription.Size = new System.Drawing.Size(75, 16);
            this.lblDelDescription.TabIndex = 10;
            this.lblDelDescription.Text = "Description";
            // 
            // lblDelQuantity
            // 
            this.lblDelQuantity.AutoSize = true;
            this.lblDelQuantity.Location = new System.Drawing.Point(6, 77);
            this.lblDelQuantity.Name = "lblDelQuantity";
            this.lblDelQuantity.Size = new System.Drawing.Size(55, 16);
            this.lblDelQuantity.TabIndex = 9;
            this.lblDelQuantity.Text = "Quantity";
            // 
            // lblDelType
            // 
            this.lblDelType.AutoSize = true;
            this.lblDelType.Location = new System.Drawing.Point(6, 38);
            this.lblDelType.Name = "lblDelType";
            this.lblDelType.Size = new System.Drawing.Size(110, 16);
            this.lblDelType.TabIndex = 8;
            this.lblDelType.Text = "Type of Donation";
            // 
            // txt
            // 
            this.txt.Location = new System.Drawing.Point(180, 74);
            this.txt.Name = "txt";
            this.txt.Size = new System.Drawing.Size(100, 22);
            this.txt.TabIndex = 7;
            // 
            // cbxDelType
            // 
            this.cbxDelType.FormattingEnabled = true;
            this.cbxDelType.Location = new System.Drawing.Point(159, 30);
            this.cbxDelType.Name = "cbxDelType";
            this.cbxDelType.Size = new System.Drawing.Size(121, 24);
            this.cbxDelType.TabIndex = 6;
            // 
            // dataGridView4
            // 
            this.dataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Location = new System.Drawing.Point(93, 341);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.RowHeadersWidth = 51;
            this.dataGridView4.RowTemplate.Height = 24;
            this.dataGridView4.Size = new System.Drawing.Size(744, 159);
            this.dataGridView4.TabIndex = 2;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(137, 82);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(110, 16);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Type of Donation";
            this.lblName.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(137, 140);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(55, 16);
            this.lblQuantity.TabIndex = 1;
            this.lblQuantity.Text = "Quantity";
            this.lblQuantity.Click += new System.EventHandler(this.label3_Click);
            // 
            // cbxType
            // 
            this.cbxType.FormattingEnabled = true;
            this.cbxType.Location = new System.Drawing.Point(493, 82);
            this.cbxType.Name = "cbxType";
            this.cbxType.Size = new System.Drawing.Size(121, 24);
            this.cbxType.TabIndex = 2;
            this.cbxType.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // dgvAdd
            // 
            this.dgvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdd.Location = new System.Drawing.Point(102, 349);
            this.dgvAdd.Name = "dgvAdd";
            this.dgvAdd.RowHeadersWidth = 51;
            this.dgvAdd.RowTemplate.Height = 24;
            this.dgvAdd.Size = new System.Drawing.Size(660, 150);
            this.dgvAdd.TabIndex = 3;
            this.dgvAdd.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(503, 140);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 22);
            this.txtQuantity.TabIndex = 4;
            this.txtQuantity.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(137, 216);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(75, 16);
            this.lblDescription.TabIndex = 5;
            this.lblDescription.Text = "Descrpition";
            this.lblDescription.Click += new System.EventHandler(this.label4_Click);
            // 
            // tbpAdd
            // 
            this.tbpAdd.Controls.Add(this.lblAdd);
            this.tbpAdd.Controls.Add(this.btnAdd);
            this.tbpAdd.Controls.Add(this.txtDescription);
            this.tbpAdd.Controls.Add(this.lblDescription);
            this.tbpAdd.Controls.Add(this.txtQuantity);
            this.tbpAdd.Controls.Add(this.dgvAdd);
            this.tbpAdd.Controls.Add(this.cbxType);
            this.tbpAdd.Controls.Add(this.lblQuantity);
            this.tbpAdd.Controls.Add(this.lblName);
            this.tbpAdd.Location = new System.Drawing.Point(4, 25);
            this.tbpAdd.Name = "tbpAdd";
            this.tbpAdd.Padding = new System.Windows.Forms.Padding(3);
            this.tbpAdd.Size = new System.Drawing.Size(915, 542);
            this.tbpAdd.TabIndex = 1;
            this.tbpAdd.Text = "Add";
            this.tbpAdd.UseVisualStyleBackColor = true;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(503, 210);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(100, 22);
            this.txtDescription.TabIndex = 6;
            // 
            // txtDelDescription
            // 
            this.txtDelDescription.Location = new System.Drawing.Point(180, 119);
            this.txtDelDescription.Name = "txtDelDescription";
            this.txtDelDescription.Size = new System.Drawing.Size(100, 22);
            this.txtDelDescription.TabIndex = 11;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(667, 182);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(684, 272);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 13;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(528, 286);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 13;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(230, 168);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(453, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 16);
            this.label1.TabIndex = 15;
            this.label1.Text = "Search for specific record";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(399, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(159, 16);
            this.label2.TabIndex = 13;
            this.label2.Text = "Search for specific record";
            // 
            // txtUpdate
            // 
            this.txtUpdate.Location = new System.Drawing.Point(684, 89);
            this.txtUpdate.Name = "txtUpdate";
            this.txtUpdate.Size = new System.Drawing.Size(100, 22);
            this.txtUpdate.TabIndex = 16;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(642, 87);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 22);
            this.textBox3.TabIndex = 14;
            // 
            // lblAdd
            // 
            this.lblAdd.AutoSize = true;
            this.lblAdd.Location = new System.Drawing.Point(375, 26);
            this.lblAdd.Name = "lblAdd";
            this.lblAdd.Size = new System.Drawing.Size(32, 16);
            this.lblAdd.TabIndex = 14;
            this.lblAdd.Text = "Add";
            // 
            // lblUpdate
            // 
            this.lblUpdate.AutoSize = true;
            this.lblUpdate.Location = new System.Drawing.Point(341, 33);
            this.lblUpdate.Name = "lblUpdate";
            this.lblUpdate.Size = new System.Drawing.Size(52, 16);
            this.lblUpdate.TabIndex = 17;
            this.lblUpdate.Text = "Update";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.txtUpQuantity);
            this.groupBox1.Controls.Add(this.cbxUpType);
            this.groupBox1.Controls.Add(this.lblName2);
            this.groupBox1.Controls.Add(this.lblUpQuantity);
            this.groupBox1.Controls.Add(this.lblUpDescription);
            this.groupBox1.Location = new System.Drawing.Point(24, 59);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(354, 217);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Update";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtDelDescription);
            this.groupBox2.Controls.Add(this.txt);
            this.groupBox2.Controls.Add(this.cbxDelType);
            this.groupBox2.Controls.Add(this.lblDelDescription);
            this.groupBox2.Controls.Add(this.lblDelType);
            this.groupBox2.Controls.Add(this.lblDelQuantity);
            this.groupBox2.Location = new System.Drawing.Point(33, 63);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(319, 216);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Delete";
            // 
            // lblDelete
            // 
            this.lblDelete.AutoSize = true;
            this.lblDelete.Location = new System.Drawing.Point(399, 27);
            this.lblDelete.Name = "lblDelete";
            this.lblDelete.Size = new System.Drawing.Size(47, 16);
            this.lblDelete.TabIndex = 18;
            this.lblDelete.Text = "Delete";
            // 
            // Donation_type
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1166, 626);
            this.Controls.Add(this.tabControl1);
            this.Name = "Donation_type";
            this.Text = "Donation_type";
            this.tabControl1.ResumeLayout(false);
            this.tbpView.ResumeLayout(false);
            this.tbpView.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvView)).EndInit();
            this.tbpUpdate.ResumeLayout(false);
            this.tbpUpdate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdate)).EndInit();
            this.tbpDelete.ResumeLayout(false);
            this.tbpDelete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdd)).EndInit();
            this.tbpAdd.ResumeLayout(false);
            this.tbpAdd.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        private void label4_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void tbpUpdate_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void dgvView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbpView;
        private System.Windows.Forms.DataGridView dgvView;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TabPage tbpUpdate;
        private System.Windows.Forms.TabPage tbpDelete;
        private System.Windows.Forms.TextBox txtUpQuantity;
        private System.Windows.Forms.ComboBox cbxUpType;
        private System.Windows.Forms.Label lblUpDescription;
        private System.Windows.Forms.Label lblUpQuantity;
        private System.Windows.Forms.Label lblName2;
        private System.Windows.Forms.DataGridView dgvUpdate;
        private System.Windows.Forms.DataGridView dataGridView4;
        private System.Windows.Forms.ComboBox cbxDelType;
        private System.Windows.Forms.TextBox txt;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblDelDescription;
        private System.Windows.Forms.Label lblDelQuantity;
        private System.Windows.Forms.Label lblDelType;
        private System.Windows.Forms.TabPage tbpAdd;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.DataGridView dgvAdd;
        private System.Windows.Forms.ComboBox cbxType;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtUpdate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtDelDescription;
        private System.Windows.Forms.Label lblAdd;
        private System.Windows.Forms.Label lblUpdate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblDelete;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}