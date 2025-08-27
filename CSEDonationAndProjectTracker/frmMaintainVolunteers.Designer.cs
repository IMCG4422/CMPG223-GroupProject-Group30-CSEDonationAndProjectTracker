namespace CSEDonationAndProjectTracker
{
    partial class frmMaintainVolunteers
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
            this.tpgCurrentVol = new System.Windows.Forms.TabPage();
            this.cbxSearchVolunteers = new System.Windows.Forms.ComboBox();
            this.lblSearchVol = new System.Windows.Forms.Label();
            this.dgvShowCurrentV = new System.Windows.Forms.DataGridView();
            this.tpgAddVol = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.dgvAddV = new System.Windows.Forms.DataGridView();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblSurname = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.tpgUpdateVol = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxVEmail = new System.Windows.Forms.ComboBox();
            this.cbxVSurname = new System.Windows.Forms.ComboBox();
            this.cbxVName = new System.Windows.Forms.ComboBox();
            this.dgvUpdateV = new System.Windows.Forms.DataGridView();
            this.lblEmailS = new System.Windows.Forms.Label();
            this.lblSurnameS = new System.Windows.Forms.Label();
            this.lblNameSearch = new System.Windows.Forms.Label();
            this.tpgDeleteVol = new System.Windows.Forms.TabPage();
            this.lblOutputD = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblNameD = new System.Windows.Forms.Label();
            this.dgvDeleteV = new System.Windows.Forms.DataGridView();
            this.button5 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tpgCurrentVol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowCurrentV)).BeginInit();
            this.tpgAddVol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAddV)).BeginInit();
            this.tpgUpdateVol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdateV)).BeginInit();
            this.tpgDeleteVol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeleteV)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpgCurrentVol);
            this.tabControl1.Controls.Add(this.tpgAddVol);
            this.tabControl1.Controls.Add(this.tpgUpdateVol);
            this.tabControl1.Controls.Add(this.tpgDeleteVol);
            this.tabControl1.Location = new System.Drawing.Point(-4, 1);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(915, 417);
            this.tabControl1.TabIndex = 0;
            // 
            // tpgCurrentVol
            // 
            this.tpgCurrentVol.Controls.Add(this.cbxSearchVolunteers);
            this.tpgCurrentVol.Controls.Add(this.lblSearchVol);
            this.tpgCurrentVol.Controls.Add(this.dgvShowCurrentV);
            this.tpgCurrentVol.Location = new System.Drawing.Point(4, 22);
            this.tpgCurrentVol.Margin = new System.Windows.Forms.Padding(2);
            this.tpgCurrentVol.Name = "tpgCurrentVol";
            this.tpgCurrentVol.Padding = new System.Windows.Forms.Padding(2);
            this.tpgCurrentVol.Size = new System.Drawing.Size(907, 391);
            this.tpgCurrentVol.TabIndex = 0;
            this.tpgCurrentVol.Text = "Current Volunteers";
            this.tpgCurrentVol.UseVisualStyleBackColor = true;
            // 
            // cbxSearchVolunteers
            // 
            this.cbxSearchVolunteers.FormattingEnabled = true;
            this.cbxSearchVolunteers.Location = new System.Drawing.Point(453, 92);
            this.cbxSearchVolunteers.Name = "cbxSearchVolunteers";
            this.cbxSearchVolunteers.Size = new System.Drawing.Size(121, 21);
            this.cbxSearchVolunteers.TabIndex = 2;
            // 
            // lblSearchVol
            // 
            this.lblSearchVol.AutoSize = true;
            this.lblSearchVol.Location = new System.Drawing.Point(339, 95);
            this.lblSearchVol.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchVol.Name = "lblSearchVol";
            this.lblSearchVol.Size = new System.Drawing.Size(97, 13);
            this.lblSearchVol.TabIndex = 1;
            this.lblSearchVol.Text = "Search Volunteers:";
            // 
            // dgvShowCurrentV
            // 
            this.dgvShowCurrentV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShowCurrentV.Location = new System.Drawing.Point(71, 187);
            this.dgvShowCurrentV.Margin = new System.Windows.Forms.Padding(2);
            this.dgvShowCurrentV.Name = "dgvShowCurrentV";
            this.dgvShowCurrentV.RowHeadersWidth = 51;
            this.dgvShowCurrentV.RowTemplate.Height = 24;
            this.dgvShowCurrentV.Size = new System.Drawing.Size(752, 202);
            this.dgvShowCurrentV.TabIndex = 0;
            // 
            // tpgAddVol
            // 
            this.tpgAddVol.Controls.Add(this.button5);
            this.tpgAddVol.Controls.Add(this.label2);
            this.tpgAddVol.Controls.Add(this.textBox4);
            this.tpgAddVol.Controls.Add(this.textBox3);
            this.tpgAddVol.Controls.Add(this.textBox2);
            this.tpgAddVol.Controls.Add(this.dgvAddV);
            this.tpgAddVol.Controls.Add(this.lblEmail);
            this.tpgAddVol.Controls.Add(this.lblSurname);
            this.tpgAddVol.Controls.Add(this.lblName);
            this.tpgAddVol.Location = new System.Drawing.Point(4, 22);
            this.tpgAddVol.Margin = new System.Windows.Forms.Padding(2);
            this.tpgAddVol.Name = "tpgAddVol";
            this.tpgAddVol.Padding = new System.Windows.Forms.Padding(2);
            this.tpgAddVol.Size = new System.Drawing.Size(907, 391);
            this.tpgAddVol.TabIndex = 1;
            this.tpgAddVol.Text = "Add New Volunteer";
            this.tpgAddVol.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(346, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(178, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "[Confirm that name has been added]";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(90, 113);
            this.textBox4.Margin = new System.Windows.Forms.Padding(2);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(114, 20);
            this.textBox4.TabIndex = 6;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(90, 69);
            this.textBox3.Margin = new System.Windows.Forms.Padding(2);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(114, 20);
            this.textBox3.TabIndex = 5;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(90, 33);
            this.textBox2.Margin = new System.Windows.Forms.Padding(2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(114, 20);
            this.textBox2.TabIndex = 4;
            // 
            // dgvAddV
            // 
            this.dgvAddV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAddV.Location = new System.Drawing.Point(32, 198);
            this.dgvAddV.Margin = new System.Windows.Forms.Padding(2);
            this.dgvAddV.Name = "dgvAddV";
            this.dgvAddV.RowHeadersWidth = 51;
            this.dgvAddV.RowTemplate.Height = 24;
            this.dgvAddV.Size = new System.Drawing.Size(810, 179);
            this.dgvAddV.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(14, 113);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(35, 13);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email:";
            // 
            // lblSurname
            // 
            this.lblSurname.AutoSize = true;
            this.lblSurname.Location = new System.Drawing.Point(10, 75);
            this.lblSurname.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(52, 13);
            this.lblSurname.TabIndex = 1;
            this.lblSurname.Text = "Surname:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(11, 33);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(38, 13);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            // 
            // tpgUpdateVol
            // 
            this.tpgUpdateVol.Controls.Add(this.button1);
            this.tpgUpdateVol.Controls.Add(this.label1);
            this.tpgUpdateVol.Controls.Add(this.cbxVEmail);
            this.tpgUpdateVol.Controls.Add(this.cbxVSurname);
            this.tpgUpdateVol.Controls.Add(this.cbxVName);
            this.tpgUpdateVol.Controls.Add(this.dgvUpdateV);
            this.tpgUpdateVol.Controls.Add(this.lblEmailS);
            this.tpgUpdateVol.Controls.Add(this.lblSurnameS);
            this.tpgUpdateVol.Controls.Add(this.lblNameSearch);
            this.tpgUpdateVol.Location = new System.Drawing.Point(4, 22);
            this.tpgUpdateVol.Margin = new System.Windows.Forms.Padding(2);
            this.tpgUpdateVol.Name = "tpgUpdateVol";
            this.tpgUpdateVol.Size = new System.Drawing.Size(907, 391);
            this.tpgUpdateVol.TabIndex = 2;
            this.tpgUpdateVol.Text = "Update Volunteers";
            this.tpgUpdateVol.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(363, 124);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "[Confirm that name has been updated]";
            // 
            // cbxVEmail
            // 
            this.cbxVEmail.FormattingEnabled = true;
            this.cbxVEmail.Location = new System.Drawing.Point(149, 101);
            this.cbxVEmail.Name = "cbxVEmail";
            this.cbxVEmail.Size = new System.Drawing.Size(171, 21);
            this.cbxVEmail.TabIndex = 12;
            // 
            // cbxVSurname
            // 
            this.cbxVSurname.FormattingEnabled = true;
            this.cbxVSurname.Location = new System.Drawing.Point(149, 57);
            this.cbxVSurname.Name = "cbxVSurname";
            this.cbxVSurname.Size = new System.Drawing.Size(171, 21);
            this.cbxVSurname.TabIndex = 11;
            // 
            // cbxVName
            // 
            this.cbxVName.FormattingEnabled = true;
            this.cbxVName.Location = new System.Drawing.Point(149, 22);
            this.cbxVName.Name = "cbxVName";
            this.cbxVName.Size = new System.Drawing.Size(171, 21);
            this.cbxVName.TabIndex = 10;
            // 
            // dgvUpdateV
            // 
            this.dgvUpdateV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdateV.Location = new System.Drawing.Point(116, 150);
            this.dgvUpdateV.Margin = new System.Windows.Forms.Padding(2);
            this.dgvUpdateV.Name = "dgvUpdateV";
            this.dgvUpdateV.RowHeadersWidth = 51;
            this.dgvUpdateV.RowTemplate.Height = 24;
            this.dgvUpdateV.Size = new System.Drawing.Size(646, 222);
            this.dgvUpdateV.TabIndex = 8;
            // 
            // lblEmailS
            // 
            this.lblEmailS.AutoSize = true;
            this.lblEmailS.Location = new System.Drawing.Point(97, 104);
            this.lblEmailS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEmailS.Name = "lblEmailS";
            this.lblEmailS.Size = new System.Drawing.Size(35, 13);
            this.lblEmailS.TabIndex = 7;
            this.lblEmailS.Text = "Email:";
            // 
            // lblSurnameS
            // 
            this.lblSurnameS.AutoSize = true;
            this.lblSurnameS.Location = new System.Drawing.Point(32, 60);
            this.lblSurnameS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSurnameS.Name = "lblSurnameS";
            this.lblSurnameS.Size = new System.Drawing.Size(100, 13);
            this.lblSurnameS.TabIndex = 5;
            this.lblSurnameS.Text = "Volunteer Surname:";
            // 
            // lblNameSearch
            // 
            this.lblNameSearch.AutoSize = true;
            this.lblNameSearch.Location = new System.Drawing.Point(46, 25);
            this.lblNameSearch.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNameSearch.Name = "lblNameSearch";
            this.lblNameSearch.Size = new System.Drawing.Size(86, 13);
            this.lblNameSearch.TabIndex = 4;
            this.lblNameSearch.Text = "Volunteer Name:";
            // 
            // tpgDeleteVol
            // 
            this.tpgDeleteVol.Controls.Add(this.button2);
            this.tpgDeleteVol.Controls.Add(this.lblOutputD);
            this.tpgDeleteVol.Controls.Add(this.comboBox1);
            this.tpgDeleteVol.Controls.Add(this.lblNameD);
            this.tpgDeleteVol.Controls.Add(this.dgvDeleteV);
            this.tpgDeleteVol.Location = new System.Drawing.Point(4, 22);
            this.tpgDeleteVol.Margin = new System.Windows.Forms.Padding(2);
            this.tpgDeleteVol.Name = "tpgDeleteVol";
            this.tpgDeleteVol.Size = new System.Drawing.Size(907, 391);
            this.tpgDeleteVol.TabIndex = 3;
            this.tpgDeleteVol.Text = "Delete Volunteers";
            this.tpgDeleteVol.UseVisualStyleBackColor = true;
            // 
            // lblOutputD
            // 
            this.lblOutputD.AutoSize = true;
            this.lblOutputD.Location = new System.Drawing.Point(317, 139);
            this.lblOutputD.Name = "lblOutputD";
            this.lblOutputD.Size = new System.Drawing.Size(183, 13);
            this.lblOutputD.TabIndex = 4;
            this.lblOutputD.Text = "[Confirm that name has been deleted]";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(207, 26);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 3;
            // 
            // lblNameD
            // 
            this.lblNameD.AutoSize = true;
            this.lblNameD.Location = new System.Drawing.Point(65, 29);
            this.lblNameD.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNameD.Name = "lblNameD";
            this.lblNameD.Size = new System.Drawing.Size(121, 13);
            this.lblNameD.TabIndex = 2;
            this.lblNameD.Text = "Search Name to Delete:";
            // 
            // dgvDeleteV
            // 
            this.dgvDeleteV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDeleteV.Location = new System.Drawing.Point(110, 171);
            this.dgvDeleteV.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDeleteV.Name = "dgvDeleteV";
            this.dgvDeleteV.RowHeadersWidth = 51;
            this.dgvDeleteV.RowTemplate.Height = 24;
            this.dgvDeleteV.Size = new System.Drawing.Size(607, 184);
            this.dgvDeleteV.TabIndex = 0;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(509, 65);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 23);
            this.button5.TabIndex = 8;
            this.button5.Text = "Add";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(554, 57);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 14;
            this.button1.Text = "Update";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(547, 74);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 5;
            this.button2.Text = "Delete";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // frmMaintainVolunteers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 418);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmMaintainVolunteers";
            this.Text = "Maintain Volunteers";
            this.tabControl1.ResumeLayout(false);
            this.tpgCurrentVol.ResumeLayout(false);
            this.tpgCurrentVol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowCurrentV)).EndInit();
            this.tpgAddVol.ResumeLayout(false);
            this.tpgAddVol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAddV)).EndInit();
            this.tpgUpdateVol.ResumeLayout(false);
            this.tpgUpdateVol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdateV)).EndInit();
            this.tpgDeleteVol.ResumeLayout(false);
            this.tpgDeleteVol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeleteV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpgCurrentVol;
        private System.Windows.Forms.TabPage tpgAddVol;
        private System.Windows.Forms.TabPage tpgUpdateVol;
        private System.Windows.Forms.TabPage tpgDeleteVol;
        private System.Windows.Forms.DataGridView dgvShowCurrentV;
        private System.Windows.Forms.Label lblSearchVol;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DataGridView dgvAddV;
        private System.Windows.Forms.Label lblEmailS;
        private System.Windows.Forms.Label lblSurnameS;
        private System.Windows.Forms.Label lblNameSearch;
        private System.Windows.Forms.DataGridView dgvUpdateV;
        private System.Windows.Forms.Label lblNameD;
        private System.Windows.Forms.DataGridView dgvDeleteV;
        private System.Windows.Forms.ComboBox cbxSearchVolunteers;
        private System.Windows.Forms.ComboBox cbxVName;
        private System.Windows.Forms.ComboBox cbxVSurname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxVEmail;
        private System.Windows.Forms.Label lblOutputD;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}