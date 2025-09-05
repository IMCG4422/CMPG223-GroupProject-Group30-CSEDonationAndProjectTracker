namespace CSEDonationAndProjectTracker
{
    partial class frmRequestReports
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkFilterByDate = new System.Windows.Forms.CheckBox();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.cboEvents = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboVolunteer = new System.Windows.Forms.ComboBox();
            this.cboDonationTypes = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbnDate_desc = new System.Windows.Forms.RadioButton();
            this.rbnDate_asc = new System.Windows.Forms.RadioButton();
            this.rbnDT_desc = new System.Windows.Forms.RadioButton();
            this.rbnDT_asc = new System.Windows.Forms.RadioButton();
            this.rbnEN_desc = new System.Windows.Forms.RadioButton();
            this.rbnEN_asc = new System.Windows.Forms.RadioButton();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblOutput = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkFilterByDate);
            this.groupBox1.Controls.Add(this.dtpEndDate);
            this.groupBox1.Controls.Add(this.dtpStartDate);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.cboEvents);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cboVolunteer);
            this.groupBox1.Controls.Add(this.cboDonationTypes);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(433, 194);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // chkFilterByDate
            // 
            this.chkFilterByDate.AutoSize = true;
            this.chkFilterByDate.Location = new System.Drawing.Point(266, 122);
            this.chkFilterByDate.Name = "chkFilterByDate";
            this.chkFilterByDate.Size = new System.Drawing.Size(91, 17);
            this.chkFilterByDate.TabIndex = 11;
            this.chkFilterByDate.Text = "Filter by Date:";
            this.chkFilterByDate.UseVisualStyleBackColor = true;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(290, 157);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(121, 20);
            this.dtpEndDate.TabIndex = 10;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(99, 156);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(121, 20);
            this.dtpStartDate.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(236, 159);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "between";
            // 
            // cboEvents
            // 
            this.cboEvents.FormattingEnabled = true;
            this.cboEvents.Location = new System.Drawing.Point(99, 118);
            this.cboEvents.Name = "cboEvents";
            this.cboEvents.Size = new System.Drawing.Size(121, 21);
            this.cboEvents.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 164);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Date:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 121);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Event:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Volunteer:";
            // 
            // cboVolunteer
            // 
            this.cboVolunteer.FormattingEnabled = true;
            this.cboVolunteer.Location = new System.Drawing.Point(99, 73);
            this.cboVolunteer.Name = "cboVolunteer";
            this.cboVolunteer.Size = new System.Drawing.Size(121, 21);
            this.cboVolunteer.TabIndex = 1;
            // 
            // cboDonationTypes
            // 
            this.cboDonationTypes.FormattingEnabled = true;
            this.cboDonationTypes.Location = new System.Drawing.Point(99, 28);
            this.cboDonationTypes.Name = "cboDonationTypes";
            this.cboDonationTypes.Size = new System.Drawing.Size(121, 21);
            this.cboDonationTypes.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Donation Types:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbnDate_desc);
            this.groupBox2.Controls.Add(this.rbnDate_asc);
            this.groupBox2.Controls.Add(this.rbnDT_desc);
            this.groupBox2.Controls.Add(this.rbnDT_asc);
            this.groupBox2.Controls.Add(this.rbnEN_desc);
            this.groupBox2.Controls.Add(this.rbnEN_asc);
            this.groupBox2.Location = new System.Drawing.Point(467, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(303, 177);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Sort By";
            // 
            // rbnDate_desc
            // 
            this.rbnDate_desc.AutoSize = true;
            this.rbnDate_desc.Location = new System.Drawing.Point(166, 119);
            this.rbnDate_desc.Name = "rbnDate_desc";
            this.rbnDate_desc.Size = new System.Drawing.Size(80, 17);
            this.rbnDate_desc.TabIndex = 8;
            this.rbnDate_desc.TabStop = true;
            this.rbnDate_desc.Text = "Date (desc)";
            this.rbnDate_desc.UseVisualStyleBackColor = true;
            // 
            // rbnDate_asc
            // 
            this.rbnDate_asc.AutoSize = true;
            this.rbnDate_asc.Location = new System.Drawing.Point(6, 117);
            this.rbnDate_asc.Name = "rbnDate_asc";
            this.rbnDate_asc.Size = new System.Drawing.Size(74, 17);
            this.rbnDate_asc.TabIndex = 7;
            this.rbnDate_asc.TabStop = true;
            this.rbnDate_asc.Text = "Date (asc)";
            this.rbnDate_asc.UseVisualStyleBackColor = true;
            // 
            // rbnDT_desc
            // 
            this.rbnDT_desc.AutoSize = true;
            this.rbnDT_desc.Location = new System.Drawing.Point(166, 74);
            this.rbnDT_desc.Name = "rbnDT_desc";
            this.rbnDT_desc.Size = new System.Drawing.Size(121, 17);
            this.rbnDT_desc.TabIndex = 6;
            this.rbnDT_desc.TabStop = true;
            this.rbnDT_desc.Text = "DonationType(desc)";
            this.rbnDT_desc.UseVisualStyleBackColor = true;
            // 
            // rbnDT_asc
            // 
            this.rbnDT_asc.AutoSize = true;
            this.rbnDT_asc.Location = new System.Drawing.Point(6, 72);
            this.rbnDT_asc.Name = "rbnDT_asc";
            this.rbnDT_asc.Size = new System.Drawing.Size(115, 17);
            this.rbnDT_asc.TabIndex = 5;
            this.rbnDT_asc.TabStop = true;
            this.rbnDT_asc.Text = "DonationType(asc)";
            this.rbnDT_asc.UseVisualStyleBackColor = true;
            // 
            // rbnEN_desc
            // 
            this.rbnEN_desc.AutoSize = true;
            this.rbnEN_desc.Location = new System.Drawing.Point(166, 30);
            this.rbnEN_desc.Name = "rbnEN_desc";
            this.rbnEN_desc.Size = new System.Drawing.Size(116, 17);
            this.rbnEN_desc.TabIndex = 3;
            this.rbnEN_desc.TabStop = true;
            this.rbnEN_desc.Text = "Event Name (desc)";
            this.rbnEN_desc.UseVisualStyleBackColor = true;
            // 
            // rbnEN_asc
            // 
            this.rbnEN_asc.AutoSize = true;
            this.rbnEN_asc.Location = new System.Drawing.Point(6, 30);
            this.rbnEN_asc.Name = "rbnEN_asc";
            this.rbnEN_asc.Size = new System.Drawing.Size(110, 17);
            this.rbnEN_asc.TabIndex = 1;
            this.rbnEN_asc.TabStop = true;
            this.rbnEN_asc.Text = "Event Name (asc)";
            this.rbnEN_asc.UseVisualStyleBackColor = true;
            // 
            // dgvReport
            // 
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(22, 28);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(715, 184);
            this.dgvReport.TabIndex = 2;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblOutput);
            this.groupBox3.Controls.Add(this.btnClose);
            this.groupBox3.Controls.Add(this.btnClear);
            this.groupBox3.Controls.Add(this.dgvReport);
            this.groupBox3.Location = new System.Drawing.Point(12, 261);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(758, 260);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "groupBox3";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(583, 229);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(127, 23);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(431, 229);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(127, 23);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(548, 204);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(127, 23);
            this.btnGenerate.TabIndex = 4;
            this.btnGenerate.Text = "Generate Report";
            this.btnGenerate.UseVisualStyleBackColor = true;
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(309, 234);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(13, 13);
            this.lblOutput.TabIndex = 9;
            this.lblOutput.Text = "[]";
            // 
            // frmRequestReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 525);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmRequestReports";
            this.Text = "frmRequestReports";
            this.Load += new System.EventHandler(this.frmRequestReports_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboEvents;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboVolunteer;
        private System.Windows.Forms.ComboBox cboDonationTypes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbnDate_asc;
        private System.Windows.Forms.RadioButton rbnDT_desc;
        private System.Windows.Forms.RadioButton rbnDT_asc;
        private System.Windows.Forms.RadioButton rbnEN_desc;
        private System.Windows.Forms.RadioButton rbnEN_asc;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.RadioButton rbnDate_desc;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.CheckBox chkFilterByDate;
        private System.Windows.Forms.Label lblOutput;
    }
}