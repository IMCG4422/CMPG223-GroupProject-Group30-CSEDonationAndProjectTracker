namespace CSEDonationAndProjectTracker
{
    partial class Volunteers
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
            this.tpgAddVol = new System.Windows.Forms.TabPage();
            this.tpgUpdateVol = new System.Windows.Forms.TabPage();
            this.tpgDeleteVol = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblSearchVol = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblSurname = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.txtSurnameS = new System.Windows.Forms.TextBox();
            this.txtEmailS = new System.Windows.Forms.TextBox();
            this.lblNameS = new System.Windows.Forms.Label();
            this.lblSurnameS = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.lblEmailS = new System.Windows.Forms.Label();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.cbxID = new System.Windows.Forms.ComboBox();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.txtNameD = new System.Windows.Forms.TextBox();
            this.lblNameD = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tpgCurrentVol.SuspendLayout();
            this.tpgAddVol.SuspendLayout();
            this.tpgUpdateVol.SuspendLayout();
            this.tpgDeleteVol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpgCurrentVol);
            this.tabControl1.Controls.Add(this.tpgAddVol);
            this.tabControl1.Controls.Add(this.tpgUpdateVol);
            this.tabControl1.Controls.Add(this.tpgDeleteVol);
            this.tabControl1.Location = new System.Drawing.Point(-6, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1220, 513);
            this.tabControl1.TabIndex = 0;
            // 
            // tpgCurrentVol
            // 
            this.tpgCurrentVol.Controls.Add(this.textBox1);
            this.tpgCurrentVol.Controls.Add(this.lblSearchVol);
            this.tpgCurrentVol.Controls.Add(this.dataGridView1);
            this.tpgCurrentVol.Location = new System.Drawing.Point(4, 25);
            this.tpgCurrentVol.Name = "tpgCurrentVol";
            this.tpgCurrentVol.Padding = new System.Windows.Forms.Padding(3);
            this.tpgCurrentVol.Size = new System.Drawing.Size(1212, 484);
            this.tpgCurrentVol.TabIndex = 0;
            this.tpgCurrentVol.Text = "Current Volunteers";
            this.tpgCurrentVol.UseVisualStyleBackColor = true;
            // 
            // tpgAddVol
            // 
            this.tpgAddVol.Controls.Add(this.textBox4);
            this.tpgAddVol.Controls.Add(this.textBox3);
            this.tpgAddVol.Controls.Add(this.textBox2);
            this.tpgAddVol.Controls.Add(this.dataGridView2);
            this.tpgAddVol.Controls.Add(this.lblEmail);
            this.tpgAddVol.Controls.Add(this.lblSurname);
            this.tpgAddVol.Controls.Add(this.lblName);
            this.tpgAddVol.Location = new System.Drawing.Point(4, 25);
            this.tpgAddVol.Name = "tpgAddVol";
            this.tpgAddVol.Padding = new System.Windows.Forms.Padding(3);
            this.tpgAddVol.Size = new System.Drawing.Size(1212, 484);
            this.tpgAddVol.TabIndex = 1;
            this.tpgAddVol.Text = "Add Volunteers";
            this.tpgAddVol.UseVisualStyleBackColor = true;
            // 
            // tpgUpdateVol
            // 
            this.tpgUpdateVol.Controls.Add(this.cbxID);
            this.tpgUpdateVol.Controls.Add(this.dataGridView3);
            this.tpgUpdateVol.Controls.Add(this.lblEmailS);
            this.tpgUpdateVol.Controls.Add(this.lblID);
            this.tpgUpdateVol.Controls.Add(this.lblSurnameS);
            this.tpgUpdateVol.Controls.Add(this.lblNameS);
            this.tpgUpdateVol.Controls.Add(this.txtEmailS);
            this.tpgUpdateVol.Controls.Add(this.txtSurnameS);
            this.tpgUpdateVol.Controls.Add(this.txtSearch);
            this.tpgUpdateVol.Location = new System.Drawing.Point(4, 25);
            this.tpgUpdateVol.Name = "tpgUpdateVol";
            this.tpgUpdateVol.Size = new System.Drawing.Size(1212, 484);
            this.tpgUpdateVol.TabIndex = 2;
            this.tpgUpdateVol.Text = "Update Volunteers";
            this.tpgUpdateVol.UseVisualStyleBackColor = true;
            // 
            // tpgDeleteVol
            // 
            this.tpgDeleteVol.Controls.Add(this.lblNameD);
            this.tpgDeleteVol.Controls.Add(this.txtNameD);
            this.tpgDeleteVol.Controls.Add(this.dataGridView4);
            this.tpgDeleteVol.Location = new System.Drawing.Point(4, 25);
            this.tpgDeleteVol.Name = "tpgDeleteVol";
            this.tpgDeleteVol.Size = new System.Drawing.Size(1212, 484);
            this.tpgDeleteVol.TabIndex = 3;
            this.tpgDeleteVol.Text = "Delete Volunteers";
            this.tpgDeleteVol.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(95, 230);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1003, 248);
            this.dataGridView1.TabIndex = 0;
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
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(578, 114);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(159, 22);
            this.textBox1.TabIndex = 3;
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
            // lblSurname
            // 
            this.lblSurname.AutoSize = true;
            this.lblSurname.Location = new System.Drawing.Point(14, 92);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(64, 16);
            this.lblSurname.TabIndex = 1;
            this.lblSurname.Text = "Surname:";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(18, 139);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(44, 16);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email:";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(42, 244);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(1080, 220);
            this.dataGridView2.TabIndex = 3;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(120, 41);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(151, 22);
            this.textBox2.TabIndex = 4;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(120, 85);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(151, 22);
            this.textBox3.TabIndex = 5;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(120, 139);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(151, 22);
            this.textBox4.TabIndex = 6;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(500, 55);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(230, 22);
            this.txtSearch.TabIndex = 0;
            // 
            // txtSurnameS
            // 
            this.txtSurnameS.Location = new System.Drawing.Point(284, 125);
            this.txtSurnameS.Name = "txtSurnameS";
            this.txtSurnameS.Size = new System.Drawing.Size(100, 22);
            this.txtSurnameS.TabIndex = 1;
            // 
            // txtEmailS
            // 
            this.txtEmailS.Location = new System.Drawing.Point(547, 128);
            this.txtEmailS.Name = "txtEmailS";
            this.txtEmailS.Size = new System.Drawing.Size(100, 22);
            this.txtEmailS.TabIndex = 3;
            // 
            // lblNameS
            // 
            this.lblNameS.AutoSize = true;
            this.lblNameS.Location = new System.Drawing.Point(403, 61);
            this.lblNameS.Name = "lblNameS";
            this.lblNameS.Size = new System.Drawing.Size(93, 16);
            this.lblNameS.TabIndex = 4;
            this.lblNameS.Text = "Search Name:";
            // 
            // lblSurnameS
            // 
            this.lblSurnameS.AutoSize = true;
            this.lblSurnameS.Location = new System.Drawing.Point(202, 131);
            this.lblSurnameS.Name = "lblSurnameS";
            this.lblSurnameS.Size = new System.Drawing.Size(64, 16);
            this.lblSurnameS.TabIndex = 5;
            this.lblSurnameS.Text = "Surname:";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(779, 130);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(23, 16);
            this.lblID.TabIndex = 6;
            this.lblID.Text = "ID:";
            // 
            // lblEmailS
            // 
            this.lblEmailS.AutoSize = true;
            this.lblEmailS.Location = new System.Drawing.Point(497, 130);
            this.lblEmailS.Name = "lblEmailS";
            this.lblEmailS.Size = new System.Drawing.Size(44, 16);
            this.lblEmailS.TabIndex = 7;
            this.lblEmailS.Text = "Email:";
            // 
            // dataGridView3
            // 
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Location = new System.Drawing.Point(154, 185);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 51;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(862, 273);
            this.dataGridView3.TabIndex = 8;
            // 
            // cbxID
            // 
            this.cbxID.FormattingEnabled = true;
            this.cbxID.Location = new System.Drawing.Point(808, 128);
            this.cbxID.Name = "cbxID";
            this.cbxID.Size = new System.Drawing.Size(121, 24);
            this.cbxID.TabIndex = 9;
            // 
            // dataGridView4
            // 
            this.dataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Location = new System.Drawing.Point(147, 210);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.RowHeadersWidth = 51;
            this.dataGridView4.RowTemplate.Height = 24;
            this.dataGridView4.Size = new System.Drawing.Size(809, 227);
            this.dataGridView4.TabIndex = 0;
            // 
            // txtNameD
            // 
            this.txtNameD.Location = new System.Drawing.Point(443, 139);
            this.txtNameD.Name = "txtNameD";
            this.txtNameD.Size = new System.Drawing.Size(213, 22);
            this.txtNameD.TabIndex = 1;
            // 
            // lblNameD
            // 
            this.lblNameD.AutoSize = true;
            this.lblNameD.Location = new System.Drawing.Point(341, 144);
            this.lblNameD.Name = "lblNameD";
            this.lblNameD.Size = new System.Drawing.Size(47, 16);
            this.lblNameD.TabIndex = 2;
            this.lblNameD.Text = "Name:";
            // 
            // Volunteers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1226, 514);
            this.Controls.Add(this.tabControl1);
            this.Name = "Volunteers";
            this.Text = "Volunteers";
            this.tabControl1.ResumeLayout(false);
            this.tpgCurrentVol.ResumeLayout(false);
            this.tpgCurrentVol.PerformLayout();
            this.tpgAddVol.ResumeLayout(false);
            this.tpgAddVol.PerformLayout();
            this.tpgUpdateVol.ResumeLayout(false);
            this.tpgUpdateVol.PerformLayout();
            this.tpgDeleteVol.ResumeLayout(false);
            this.tpgDeleteVol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpgCurrentVol;
        private System.Windows.Forms.TabPage tpgAddVol;
        private System.Windows.Forms.TabPage tpgUpdateVol;
        private System.Windows.Forms.TabPage tpgDeleteVol;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblSearchVol;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Label lblEmailS;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblSurnameS;
        private System.Windows.Forms.Label lblNameS;
        private System.Windows.Forms.TextBox txtEmailS;
        private System.Windows.Forms.TextBox txtSurnameS;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.ComboBox cbxID;
        private System.Windows.Forms.Label lblNameD;
        private System.Windows.Forms.TextBox txtNameD;
        private System.Windows.Forms.DataGridView dataGridView4;
    }
}