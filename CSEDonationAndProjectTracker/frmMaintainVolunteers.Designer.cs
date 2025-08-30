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
            this.button5 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEmailAdd = new System.Windows.Forms.TextBox();
            this.txtSurnameAdd = new System.Windows.Forms.TextBox();
            this.txtNameAdd = new System.Windows.Forms.TextBox();
            this.dgvAddV = new System.Windows.Forms.DataGridView();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblSurname = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.tpgUpdateVol = new System.Windows.Forms.TabPage();
            this.btnUpdateV = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxVEmail = new System.Windows.Forms.ComboBox();
            this.cbxVSurname = new System.Windows.Forms.ComboBox();
            this.cbxVName = new System.Windows.Forms.ComboBox();
            this.dgvUpdateV = new System.Windows.Forms.DataGridView();
            this.lblEmailS = new System.Windows.Forms.Label();
            this.lblSurnameS = new System.Windows.Forms.Label();
            this.lblNameSearch = new System.Windows.Forms.Label();
            this.tpgDeleteVol = new System.Windows.Forms.TabPage();
            this.button2 = new System.Windows.Forms.Button();
            this.lblOutputD = new System.Windows.Forms.Label();
            this.cbxVDelete = new System.Windows.Forms.ComboBox();
            this.lblNameD = new System.Windows.Forms.Label();
            this.dgvDeleteV = new System.Windows.Forms.DataGridView();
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
            this.tabControl1.Location = new System.Drawing.Point(-5, 1);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1220, 513);
            this.tabControl1.TabIndex = 0;
            // 
            // tpgCurrentVol
            // 
            this.tpgCurrentVol.Controls.Add(this.cbxSearchVolunteers);
            this.tpgCurrentVol.Controls.Add(this.lblSearchVol);
            this.tpgCurrentVol.Controls.Add(this.dgvShowCurrentV);
            this.tpgCurrentVol.Location = new System.Drawing.Point(4, 25);
            this.tpgCurrentVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgCurrentVol.Name = "tpgCurrentVol";
            this.tpgCurrentVol.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgCurrentVol.Size = new System.Drawing.Size(1212, 484);
            this.tpgCurrentVol.TabIndex = 0;
            this.tpgCurrentVol.Text = "Current Volunteers";
            this.tpgCurrentVol.UseVisualStyleBackColor = true;
            // 
            // cbxSearchVolunteers
            // 
            this.cbxSearchVolunteers.FormattingEnabled = true;
            this.cbxSearchVolunteers.Location = new System.Drawing.Point(604, 113);
            this.cbxSearchVolunteers.Margin = new System.Windows.Forms.Padding(4);
            this.cbxSearchVolunteers.Name = "cbxSearchVolunteers";
            this.cbxSearchVolunteers.Size = new System.Drawing.Size(160, 24);
            this.cbxSearchVolunteers.TabIndex = 2;
            // 
            // lblSearchVol
            // 
            this.lblSearchVol.AutoSize = true;
            this.lblSearchVol.Location = new System.Drawing.Point(452, 117);
            this.lblSearchVol.Name = "lblSearchVol";
            this.lblSearchVol.Size = new System.Drawing.Size(120, 16);
            this.lblSearchVol.TabIndex = 1;
            this.lblSearchVol.Text = "Search Volunteers:";
            // 
            // dgvShowCurrentV
            // 
            this.dgvShowCurrentV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShowCurrentV.Location = new System.Drawing.Point(95, 230);
            this.dgvShowCurrentV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvShowCurrentV.Name = "dgvShowCurrentV";
            this.dgvShowCurrentV.RowHeadersWidth = 51;
            this.dgvShowCurrentV.RowTemplate.Height = 24;
            this.dgvShowCurrentV.Size = new System.Drawing.Size(1003, 249);
            this.dgvShowCurrentV.TabIndex = 0;
            // 
            // tpgAddVol
            // 
            this.tpgAddVol.Controls.Add(this.button5);
            this.tpgAddVol.Controls.Add(this.label2);
            this.tpgAddVol.Controls.Add(this.txtEmailAdd);
            this.tpgAddVol.Controls.Add(this.txtSurnameAdd);
            this.tpgAddVol.Controls.Add(this.txtNameAdd);
            this.tpgAddVol.Controls.Add(this.dgvAddV);
            this.tpgAddVol.Controls.Add(this.lblEmail);
            this.tpgAddVol.Controls.Add(this.lblSurname);
            this.tpgAddVol.Controls.Add(this.lblName);
            this.tpgAddVol.Location = new System.Drawing.Point(4, 25);
            this.tpgAddVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgAddVol.Name = "tpgAddVol";
            this.tpgAddVol.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgAddVol.Size = new System.Drawing.Size(1212, 484);
            this.tpgAddVol.TabIndex = 1;
            this.tpgAddVol.Text = "Add New Volunteer";
            this.tpgAddVol.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(679, 80);
            this.button5.Margin = new System.Windows.Forms.Padding(4);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(100, 28);
            this.button5.TabIndex = 8;
            this.button5.Text = "Add";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(461, 209);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(223, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "[Confirm that name has been added]";
            // 
            // txtEmailAdd
            // 
            this.txtEmailAdd.Location = new System.Drawing.Point(120, 139);
            this.txtEmailAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEmailAdd.Name = "txtEmailAdd";
            this.txtEmailAdd.Size = new System.Drawing.Size(151, 22);
            this.txtEmailAdd.TabIndex = 6;
            // 
            // txtSurnameAdd
            // 
            this.txtSurnameAdd.Location = new System.Drawing.Point(120, 85);
            this.txtSurnameAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSurnameAdd.Name = "txtSurnameAdd";
            this.txtSurnameAdd.Size = new System.Drawing.Size(151, 22);
            this.txtSurnameAdd.TabIndex = 5;
            // 
            // txtNameAdd
            // 
            this.txtNameAdd.Location = new System.Drawing.Point(120, 41);
            this.txtNameAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNameAdd.Name = "txtNameAdd";
            this.txtNameAdd.Size = new System.Drawing.Size(151, 22);
            this.txtNameAdd.TabIndex = 4;
            // 
            // dgvAddV
            // 
            this.dgvAddV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAddV.Location = new System.Drawing.Point(43, 244);
            this.dgvAddV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAddV.Name = "dgvAddV";
            this.dgvAddV.RowHeadersWidth = 51;
            this.dgvAddV.RowTemplate.Height = 24;
            this.dgvAddV.Size = new System.Drawing.Size(1080, 220);
            this.dgvAddV.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(19, 139);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(44, 16);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email:";
            // 
            // lblSurname
            // 
            this.lblSurname.AutoSize = true;
            this.lblSurname.Location = new System.Drawing.Point(13, 92);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(64, 16);
            this.lblSurname.TabIndex = 1;
            this.lblSurname.Text = "Surname:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 41);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(47, 16);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            // 
            // tpgUpdateVol
            // 
            this.tpgUpdateVol.Controls.Add(this.btnUpdateV);
            this.tpgUpdateVol.Controls.Add(this.label1);
            this.tpgUpdateVol.Controls.Add(this.cbxVEmail);
            this.tpgUpdateVol.Controls.Add(this.cbxVSurname);
            this.tpgUpdateVol.Controls.Add(this.cbxVName);
            this.tpgUpdateVol.Controls.Add(this.dgvUpdateV);
            this.tpgUpdateVol.Controls.Add(this.lblEmailS);
            this.tpgUpdateVol.Controls.Add(this.lblSurnameS);
            this.tpgUpdateVol.Controls.Add(this.lblNameSearch);
            this.tpgUpdateVol.Location = new System.Drawing.Point(4, 25);
            this.tpgUpdateVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgUpdateVol.Name = "tpgUpdateVol";
            this.tpgUpdateVol.Size = new System.Drawing.Size(1212, 484);
            this.tpgUpdateVol.TabIndex = 2;
            this.tpgUpdateVol.Text = "Update Volunteers";
            this.tpgUpdateVol.UseVisualStyleBackColor = true;
            this.tpgUpdateVol.Click += new System.EventHandler(this.tpgUpdateVol_Click);
            // 
            // btnUpdateV
            // 
            this.btnUpdateV.Location = new System.Drawing.Point(739, 70);
            this.btnUpdateV.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdateV.Name = "btnUpdateV";
            this.btnUpdateV.Size = new System.Drawing.Size(100, 28);
            this.btnUpdateV.TabIndex = 14;
            this.btnUpdateV.Text = "Update";
            this.btnUpdateV.UseVisualStyleBackColor = true;
            this.btnUpdateV.Click += new System.EventHandler(this.btnUpdateV_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(484, 153);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(233, 16);
            this.label1.TabIndex = 13;
            this.label1.Text = "[Confirm that name has been updated]";
            // 
            // cbxVEmail
            // 
            this.cbxVEmail.FormattingEnabled = true;
            this.cbxVEmail.Location = new System.Drawing.Point(199, 124);
            this.cbxVEmail.Margin = new System.Windows.Forms.Padding(4);
            this.cbxVEmail.Name = "cbxVEmail";
            this.cbxVEmail.Size = new System.Drawing.Size(227, 24);
            this.cbxVEmail.TabIndex = 12;
            // 
            // cbxVSurname
            // 
            this.cbxVSurname.FormattingEnabled = true;
            this.cbxVSurname.Location = new System.Drawing.Point(199, 70);
            this.cbxVSurname.Margin = new System.Windows.Forms.Padding(4);
            this.cbxVSurname.Name = "cbxVSurname";
            this.cbxVSurname.Size = new System.Drawing.Size(227, 24);
            this.cbxVSurname.TabIndex = 11;
            // 
            // cbxVName
            // 
            this.cbxVName.FormattingEnabled = true;
            this.cbxVName.Location = new System.Drawing.Point(199, 27);
            this.cbxVName.Margin = new System.Windows.Forms.Padding(4);
            this.cbxVName.Name = "cbxVName";
            this.cbxVName.Size = new System.Drawing.Size(227, 24);
            this.cbxVName.TabIndex = 10;
            this.cbxVName.SelectedIndexChanged += new System.EventHandler(this.cbxVName_SelectedIndexChanged);
            this.cbxVName.TextChanged += new System.EventHandler(this.cbxVName_TextChanged);
            // 
            // dgvUpdateV
            // 
            this.dgvUpdateV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdateV.Location = new System.Drawing.Point(155, 185);
            this.dgvUpdateV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvUpdateV.Name = "dgvUpdateV";
            this.dgvUpdateV.RowHeadersWidth = 51;
            this.dgvUpdateV.RowTemplate.Height = 24;
            this.dgvUpdateV.Size = new System.Drawing.Size(861, 273);
            this.dgvUpdateV.TabIndex = 8;
            this.dgvUpdateV.SelectionChanged += new System.EventHandler(this.dgvUpdateV_SelectionChanged);
            // 
            // lblEmailS
            // 
            this.lblEmailS.AutoSize = true;
            this.lblEmailS.Location = new System.Drawing.Point(129, 128);
            this.lblEmailS.Name = "lblEmailS";
            this.lblEmailS.Size = new System.Drawing.Size(44, 16);
            this.lblEmailS.TabIndex = 7;
            this.lblEmailS.Text = "Email:";
            // 
            // lblSurnameS
            // 
            this.lblSurnameS.AutoSize = true;
            this.lblSurnameS.Location = new System.Drawing.Point(43, 74);
            this.lblSurnameS.Name = "lblSurnameS";
            this.lblSurnameS.Size = new System.Drawing.Size(124, 16);
            this.lblSurnameS.TabIndex = 5;
            this.lblSurnameS.Text = "Volunteer Surname:";
            // 
            // lblNameSearch
            // 
            this.lblNameSearch.AutoSize = true;
            this.lblNameSearch.Location = new System.Drawing.Point(61, 31);
            this.lblNameSearch.Name = "lblNameSearch";
            this.lblNameSearch.Size = new System.Drawing.Size(107, 16);
            this.lblNameSearch.TabIndex = 4;
            this.lblNameSearch.Text = "Volunteer Name:";
            // 
            // tpgDeleteVol
            // 
            this.tpgDeleteVol.Controls.Add(this.button2);
            this.tpgDeleteVol.Controls.Add(this.lblOutputD);
            this.tpgDeleteVol.Controls.Add(this.cbxVDelete);
            this.tpgDeleteVol.Controls.Add(this.lblNameD);
            this.tpgDeleteVol.Controls.Add(this.dgvDeleteV);
            this.tpgDeleteVol.Location = new System.Drawing.Point(4, 25);
            this.tpgDeleteVol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tpgDeleteVol.Name = "tpgDeleteVol";
            this.tpgDeleteVol.Size = new System.Drawing.Size(1212, 484);
            this.tpgDeleteVol.TabIndex = 3;
            this.tpgDeleteVol.Text = "Delete Volunteers";
            this.tpgDeleteVol.UseVisualStyleBackColor = true;
            this.tpgDeleteVol.Click += new System.EventHandler(this.tpgDeleteVol_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(729, 91);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 28);
            this.button2.TabIndex = 5;
            this.button2.Text = "Delete";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblOutputD
            // 
            this.lblOutputD.AutoSize = true;
            this.lblOutputD.Location = new System.Drawing.Point(423, 171);
            this.lblOutputD.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOutputD.Name = "lblOutputD";
            this.lblOutputD.Size = new System.Drawing.Size(229, 16);
            this.lblOutputD.TabIndex = 4;
            this.lblOutputD.Text = "[Confirm that name has been deleted]";
            // 
            // cbxVDelete
            // 
            this.cbxVDelete.FormattingEnabled = true;
            this.cbxVDelete.Location = new System.Drawing.Point(276, 32);
            this.cbxVDelete.Margin = new System.Windows.Forms.Padding(4);
            this.cbxVDelete.Name = "cbxVDelete";
            this.cbxVDelete.Size = new System.Drawing.Size(160, 24);
            this.cbxVDelete.TabIndex = 3;
            this.cbxVDelete.SelectedIndexChanged += new System.EventHandler(this.cbxVDelete_SelectedIndexChanged);
            this.cbxVDelete.TextChanged += new System.EventHandler(this.cbxVDelete_TextChanged);
            // 
            // lblNameD
            // 
            this.lblNameD.AutoSize = true;
            this.lblNameD.Location = new System.Drawing.Point(87, 36);
            this.lblNameD.Name = "lblNameD";
            this.lblNameD.Size = new System.Drawing.Size(150, 16);
            this.lblNameD.TabIndex = 2;
            this.lblNameD.Text = "Search Name to Delete:";
            // 
            // dgvDeleteV
            // 
            this.dgvDeleteV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDeleteV.Location = new System.Drawing.Point(147, 210);
            this.dgvDeleteV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvDeleteV.Name = "dgvDeleteV";
            this.dgvDeleteV.RowHeadersWidth = 51;
            this.dgvDeleteV.RowTemplate.Height = 24;
            this.dgvDeleteV.Size = new System.Drawing.Size(809, 226);
            this.dgvDeleteV.TabIndex = 0;
            // 
            // frmMaintainVolunteers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1227, 576);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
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
        private System.Windows.Forms.TextBox txtEmailAdd;
        private System.Windows.Forms.TextBox txtSurnameAdd;
        private System.Windows.Forms.TextBox txtNameAdd;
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
        private System.Windows.Forms.ComboBox cbxVDelete;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button btnUpdateV;
        private System.Windows.Forms.Button button2;
    }
}