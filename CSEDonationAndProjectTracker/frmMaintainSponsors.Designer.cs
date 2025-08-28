namespace CSEDonationAndProjectTracker
{
    partial class frmMaintainSponsors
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
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblSearchS = new System.Windows.Forms.Label();
            this.cbxSearchS = new System.Windows.Forms.ComboBox();
            this.dgvSponsors1 = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblOutputAS = new System.Windows.Forms.Label();
            this.txtEmailAdd = new System.Windows.Forms.TextBox();
            this.lblEmailS = new System.Windows.Forms.Label();
            this.btnAddSponsor = new System.Windows.Forms.Button();
            this.txtLastNameAdd = new System.Windows.Forms.TextBox();
            this.txtNameAdd = new System.Windows.Forms.TextBox();
            this.dgvAddSponsors = new System.Windows.Forms.DataGridView();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxVEmail = new System.Windows.Forms.ComboBox();
            this.cbxVSurname = new System.Windows.Forms.ComboBox();
            this.cbxVName = new System.Windows.Forms.ComboBox();
            this.cbxID = new System.Windows.Forms.ComboBox();
            this.dgvUpdateV = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.lblSurnameS = new System.Windows.Forms.Label();
            this.lblNameSearchS = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.lblOutputD = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblNameD = new System.Windows.Forms.Label();
            this.dgvDeleteV = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSponsors1)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAddSponsors)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdateV)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeleteV)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 451);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblSearchS);
            this.tabPage1.Controls.Add(this.cbxSearchS);
            this.tabPage1.Controls.Add(this.dgvSponsors1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 425);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Current Sponsors";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblSearchS
            // 
            this.lblSearchS.AutoSize = true;
            this.lblSearchS.Location = new System.Drawing.Point(254, 76);
            this.lblSearchS.Name = "lblSearchS";
            this.lblSearchS.Size = new System.Drawing.Size(91, 13);
            this.lblSearchS.TabIndex = 6;
            this.lblSearchS.Text = "Search Sponsors:";
            // 
            // cbxSearchS
            // 
            this.cbxSearchS.FormattingEnabled = true;
            this.cbxSearchS.Location = new System.Drawing.Point(367, 73);
            this.cbxSearchS.Name = "cbxSearchS";
            this.cbxSearchS.Size = new System.Drawing.Size(121, 21);
            this.cbxSearchS.TabIndex = 5;
            this.cbxSearchS.SelectedIndexChanged += new System.EventHandler(this.cbxSearchS_SelectedIndexChanged);
            this.cbxSearchS.TextChanged += new System.EventHandler(this.cbxSearchS_TextChanged);
            // 
            // dgvSponsors1
            // 
            this.dgvSponsors1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSponsors1.Location = new System.Drawing.Point(40, 206);
            this.dgvSponsors1.Name = "dgvSponsors1";
            this.dgvSponsors1.Size = new System.Drawing.Size(698, 170);
            this.dgvSponsors1.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblOutputAS);
            this.tabPage3.Controls.Add(this.txtEmailAdd);
            this.tabPage3.Controls.Add(this.lblEmailS);
            this.tabPage3.Controls.Add(this.btnAddSponsor);
            this.tabPage3.Controls.Add(this.txtLastNameAdd);
            this.tabPage3.Controls.Add(this.txtNameAdd);
            this.tabPage3.Controls.Add(this.dgvAddSponsors);
            this.tabPage3.Controls.Add(this.label11);
            this.tabPage3.Controls.Add(this.label10);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(792, 425);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Add New Sponsor";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblOutputAS
            // 
            this.lblOutputAS.AutoSize = true;
            this.lblOutputAS.Location = new System.Drawing.Point(379, 206);
            this.lblOutputAS.Name = "lblOutputAS";
            this.lblOutputAS.Size = new System.Drawing.Size(152, 13);
            this.lblOutputAS.TabIndex = 8;
            this.lblOutputAS.Text = "[Confirm that sponsor is added]";
            // 
            // txtEmailAdd
            // 
            this.txtEmailAdd.Location = new System.Drawing.Point(240, 132);
            this.txtEmailAdd.Name = "txtEmailAdd";
            this.txtEmailAdd.Size = new System.Drawing.Size(100, 20);
            this.txtEmailAdd.TabIndex = 7;
            // 
            // lblEmailS
            // 
            this.lblEmailS.AutoSize = true;
            this.lblEmailS.Location = new System.Drawing.Point(130, 139);
            this.lblEmailS.Name = "lblEmailS";
            this.lblEmailS.Size = new System.Drawing.Size(35, 13);
            this.lblEmailS.TabIndex = 6;
            this.lblEmailS.Text = "Email:";
            // 
            // btnAddSponsor
            // 
            this.btnAddSponsor.Location = new System.Drawing.Point(440, 81);
            this.btnAddSponsor.Name = "btnAddSponsor";
            this.btnAddSponsor.Size = new System.Drawing.Size(75, 23);
            this.btnAddSponsor.TabIndex = 2;
            this.btnAddSponsor.Text = "Add";
            this.btnAddSponsor.UseVisualStyleBackColor = true;
            this.btnAddSponsor.Click += new System.EventHandler(this.btnAddSponsor_Click);
            // 
            // txtLastNameAdd
            // 
            this.txtLastNameAdd.Location = new System.Drawing.Point(240, 79);
            this.txtLastNameAdd.Name = "txtLastNameAdd";
            this.txtLastNameAdd.Size = new System.Drawing.Size(100, 20);
            this.txtLastNameAdd.TabIndex = 5;
            // 
            // txtNameAdd
            // 
            this.txtNameAdd.Location = new System.Drawing.Point(202, 42);
            this.txtNameAdd.Name = "txtNameAdd";
            this.txtNameAdd.Size = new System.Drawing.Size(100, 20);
            this.txtNameAdd.TabIndex = 4;
            // 
            // dgvAddSponsors
            // 
            this.dgvAddSponsors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAddSponsors.Location = new System.Drawing.Point(27, 236);
            this.dgvAddSponsors.Name = "dgvAddSponsors";
            this.dgvAddSponsors.Size = new System.Drawing.Size(743, 166);
            this.dgvAddSponsors.TabIndex = 0;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(130, 86);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(61, 13);
            this.label11.TabIndex = 1;
            this.label11.Text = "Last Name:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(130, 49);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(38, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "Name:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.cbxVEmail);
            this.tabPage2.Controls.Add(this.cbxVSurname);
            this.tabPage2.Controls.Add(this.cbxVName);
            this.tabPage2.Controls.Add(this.cbxID);
            this.tabPage2.Controls.Add(this.dgvUpdateV);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.lblID);
            this.tabPage2.Controls.Add(this.lblSurnameS);
            this.tabPage2.Controls.Add(this.lblNameSearchS);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 425);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Update Sponsors";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(362, 139);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 13);
            this.label1.TabIndex = 23;
            this.label1.Text = "[Confirm that name has been updated]";
            // 
            // cbxVEmail
            // 
            this.cbxVEmail.FormattingEnabled = true;
            this.cbxVEmail.Location = new System.Drawing.Point(148, 116);
            this.cbxVEmail.Name = "cbxVEmail";
            this.cbxVEmail.Size = new System.Drawing.Size(171, 21);
            this.cbxVEmail.TabIndex = 22;
            // 
            // cbxVSurname
            // 
            this.cbxVSurname.FormattingEnabled = true;
            this.cbxVSurname.Location = new System.Drawing.Point(148, 72);
            this.cbxVSurname.Name = "cbxVSurname";
            this.cbxVSurname.Size = new System.Drawing.Size(171, 21);
            this.cbxVSurname.TabIndex = 21;
            // 
            // cbxVName
            // 
            this.cbxVName.FormattingEnabled = true;
            this.cbxVName.Location = new System.Drawing.Point(148, 37);
            this.cbxVName.Name = "cbxVName";
            this.cbxVName.Size = new System.Drawing.Size(171, 21);
            this.cbxVName.TabIndex = 20;
            // 
            // cbxID
            // 
            this.cbxID.FormattingEnabled = true;
            this.cbxID.Location = new System.Drawing.Point(549, 37);
            this.cbxID.Margin = new System.Windows.Forms.Padding(2);
            this.cbxID.Name = "cbxID";
            this.cbxID.Size = new System.Drawing.Size(92, 21);
            this.cbxID.TabIndex = 19;
            // 
            // dgvUpdateV
            // 
            this.dgvUpdateV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdateV.Location = new System.Drawing.Point(115, 165);
            this.dgvUpdateV.Margin = new System.Windows.Forms.Padding(2);
            this.dgvUpdateV.Name = "dgvUpdateV";
            this.dgvUpdateV.RowHeadersWidth = 51;
            this.dgvUpdateV.RowTemplate.Height = 24;
            this.dgvUpdateV.Size = new System.Drawing.Size(646, 222);
            this.dgvUpdateV.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(96, 119);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 17;
            this.label2.Text = "Email:";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(524, 40);
            this.lblID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(21, 13);
            this.lblID.TabIndex = 16;
            this.lblID.Text = "ID:";
            // 
            // lblSurnameS
            // 
            this.lblSurnameS.AutoSize = true;
            this.lblSurnameS.Location = new System.Drawing.Point(31, 75);
            this.lblSurnameS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSurnameS.Name = "lblSurnameS";
            this.lblSurnameS.Size = new System.Drawing.Size(94, 13);
            this.lblSurnameS.TabIndex = 15;
            this.lblSurnameS.Text = "Sponsor Surname:";
            // 
            // lblNameSearchS
            // 
            this.lblNameSearchS.AutoSize = true;
            this.lblNameSearchS.Location = new System.Drawing.Point(45, 40);
            this.lblNameSearchS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNameSearchS.Name = "lblNameSearchS";
            this.lblNameSearchS.Size = new System.Drawing.Size(80, 13);
            this.lblNameSearchS.TabIndex = 14;
            this.lblNameSearchS.Text = "Sponsor Name:";
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.lblOutputD);
            this.tabPage4.Controls.Add(this.comboBox1);
            this.tabPage4.Controls.Add(this.lblNameD);
            this.tabPage4.Controls.Add(this.dgvDeleteV);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(792, 425);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Delete Sponsors";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // lblOutputD
            // 
            this.lblOutputD.AutoSize = true;
            this.lblOutputD.Location = new System.Drawing.Point(322, 161);
            this.lblOutputD.Name = "lblOutputD";
            this.lblOutputD.Size = new System.Drawing.Size(183, 13);
            this.lblOutputD.TabIndex = 8;
            this.lblOutputD.Text = "[Confirm that name has been deleted]";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(212, 48);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 7;
            // 
            // lblNameD
            // 
            this.lblNameD.AutoSize = true;
            this.lblNameD.Location = new System.Drawing.Point(70, 51);
            this.lblNameD.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNameD.Name = "lblNameD";
            this.lblNameD.Size = new System.Drawing.Size(121, 13);
            this.lblNameD.TabIndex = 6;
            this.lblNameD.Text = "Search Name to Delete:";
            // 
            // dgvDeleteV
            // 
            this.dgvDeleteV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDeleteV.Location = new System.Drawing.Point(115, 193);
            this.dgvDeleteV.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDeleteV.Name = "dgvDeleteV";
            this.dgvDeleteV.RowHeadersWidth = 51;
            this.dgvDeleteV.RowTemplate.Height = 24;
            this.dgvDeleteV.Size = new System.Drawing.Size(607, 184);
            this.dgvDeleteV.TabIndex = 5;
            // 
            // frmMaintainSponsors
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmMaintainSponsors";
            this.Text = "Maintain Sponsors";
            this.Load += new System.EventHandler(this.frmMaintainSponsors_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSponsors1)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAddSponsors)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdateV)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeleteV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataGridView dgvSponsors1;
        private System.Windows.Forms.DataGridView dgvAddSponsors;
        private System.Windows.Forms.ComboBox cbxSearchS;
        private System.Windows.Forms.Button btnAddSponsor;
        private System.Windows.Forms.TextBox txtLastNameAdd;
        private System.Windows.Forms.TextBox txtNameAdd;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblSearchS;
        private System.Windows.Forms.Label lblOutputAS;
        private System.Windows.Forms.TextBox txtEmailAdd;
        private System.Windows.Forms.Label lblEmailS;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxVEmail;
        private System.Windows.Forms.ComboBox cbxVSurname;
        private System.Windows.Forms.ComboBox cbxVName;
        private System.Windows.Forms.ComboBox cbxID;
        private System.Windows.Forms.DataGridView dgvUpdateV;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblSurnameS;
        private System.Windows.Forms.Label lblNameSearchS;
        private System.Windows.Forms.Label lblOutputD;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lblNameD;
        private System.Windows.Forms.DataGridView dgvDeleteV;
    }
}