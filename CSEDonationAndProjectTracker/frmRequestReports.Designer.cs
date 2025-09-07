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
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbnDesc = new System.Windows.Forms.RadioButton();
            this.rbnAsc = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblOutput = new System.Windows.Forms.Label();
            this.btnCSV = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            this.lblOrder = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalEvents = new System.Windows.Forms.Label();
            this.lblTotalAttendance = new System.Windows.Forms.Label();
            this.lblTopEvent = new System.Windows.Forms.Label();
            this.lblBusiestMonth = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtpEndDate);
            this.groupBox1.Controls.Add(this.dtpStartDate);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(480, 194);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter By:";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(290, 24);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(126, 20);
            this.dtpEndDate.TabIndex = 10;
            this.dtpEndDate.ValueChanged += new System.EventHandler(this.dtpEndDate_ValueChanged);
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(87, 26);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(121, 20);
            this.dtpStartDate.TabIndex = 9;
            this.dtpStartDate.ValueChanged += new System.EventHandler(this.dtpStartDate_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(225, 30);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "between";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbnDesc);
            this.groupBox2.Controls.Add(this.rbnAsc);
            this.groupBox2.Location = new System.Drawing.Point(32, 66);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(303, 101);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Sort By";
            // 
            // rbnDesc
            // 
            this.rbnDesc.AutoSize = true;
            this.rbnDesc.Location = new System.Drawing.Point(6, 69);
            this.rbnDesc.Name = "rbnDesc";
            this.rbnDesc.Size = new System.Drawing.Size(142, 17);
            this.rbnDesc.TabIndex = 3;
            this.rbnDesc.TabStop = true;
            this.rbnDesc.Text = "Top 10 Attendees (desc)";
            this.rbnDesc.UseVisualStyleBackColor = true;
            this.rbnDesc.CheckedChanged += new System.EventHandler(this.rbnDesc_CheckedChanged);
            // 
            // rbnAsc
            // 
            this.rbnAsc.AutoSize = true;
            this.rbnAsc.Location = new System.Drawing.Point(6, 30);
            this.rbnAsc.Name = "rbnAsc";
            this.rbnAsc.Size = new System.Drawing.Size(137, 17);
            this.rbnAsc.TabIndex = 1;
            this.rbnAsc.TabStop = true;
            this.rbnAsc.Text = "Top 10 Attendees (Asc)";
            this.rbnAsc.UseVisualStyleBackColor = true;
            this.rbnAsc.CheckedChanged += new System.EventHandler(this.rbnAsc_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(29, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Date:";
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AllowUserToResizeColumns = false;
            this.dgvReport.AllowUserToResizeRows = false;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(22, 28);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(715, 184);
            this.dgvReport.TabIndex = 2;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnClose);
            this.groupBox3.Controls.Add(this.lblOutput);
            this.groupBox3.Controls.Add(this.btnCSV);
            this.groupBox3.Controls.Add(this.btnPdf);
            this.groupBox3.Controls.Add(this.dgvReport);
            this.groupBox3.Location = new System.Drawing.Point(12, 261);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(758, 260);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Output";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(332, 229);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(527, 234);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(13, 13);
            this.lblOutput.TabIndex = 9;
            this.lblOutput.Text = "[]";
            // 
            // btnCSV
            // 
            this.btnCSV.Location = new System.Drawing.Point(32, 229);
            this.btnCSV.Name = "btnCSV";
            this.btnCSV.Size = new System.Drawing.Size(127, 23);
            this.btnCSV.TabIndex = 5;
            this.btnCSV.Text = "Export as Textfile";
            this.btnCSV.UseVisualStyleBackColor = true;
            this.btnCSV.Click += new System.EventHandler(this.btnCSV_Click);
            // 
            // btnPdf
            // 
            this.btnPdf.Location = new System.Drawing.Point(185, 229);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(127, 23);
            this.btnPdf.TabIndex = 6;
            this.btnPdf.Text = "Export as pdf";
            this.btnPdf.UseVisualStyleBackColor = true;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // lblOrder
            // 
            this.lblOrder.AutoSize = true;
            this.lblOrder.Location = new System.Drawing.Point(158, 232);
            this.lblOrder.Name = "lblOrder";
            this.lblOrder.Size = new System.Drawing.Size(13, 13);
            this.lblOrder.TabIndex = 10;
            this.lblOrder.Text = "[]";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblBusiestMonth);
            this.panel1.Controls.Add(this.lblTopEvent);
            this.panel1.Controls.Add(this.lblTotalAttendance);
            this.panel1.Controls.Add(this.lblTotalEvents);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(519, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(269, 194);
            this.panel1.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(90, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Summary Panel";
            // 
            // lblTotalEvents
            // 
            this.lblTotalEvents.AutoSize = true;
            this.lblTotalEvents.Location = new System.Drawing.Point(36, 46);
            this.lblTotalEvents.Name = "lblTotalEvents";
            this.lblTotalEvents.Size = new System.Drawing.Size(73, 13);
            this.lblTotalEvents.TabIndex = 1;
            this.lblTotalEvents.Text = "Total Events: ";
            // 
            // lblTotalAttendance
            // 
            this.lblTotalAttendance.AutoSize = true;
            this.lblTotalAttendance.Location = new System.Drawing.Point(36, 83);
            this.lblTotalAttendance.Name = "lblTotalAttendance";
            this.lblTotalAttendance.Size = new System.Drawing.Size(92, 13);
            this.lblTotalAttendance.TabIndex = 2;
            this.lblTotalAttendance.Text = "Total Attendance:";
            // 
            // lblTopEvent
            // 
            this.lblTopEvent.AutoSize = true;
            this.lblTopEvent.Location = new System.Drawing.Point(36, 118);
            this.lblTopEvent.Name = "lblTopEvent";
            this.lblTopEvent.Size = new System.Drawing.Size(63, 13);
            this.lblTopEvent.TabIndex = 3;
            this.lblTopEvent.Text = "Top Event: ";
            // 
            // lblBusiestMonth
            // 
            this.lblBusiestMonth.AutoSize = true;
            this.lblBusiestMonth.Location = new System.Drawing.Point(36, 153);
            this.lblBusiestMonth.Name = "lblBusiestMonth";
            this.lblBusiestMonth.Size = new System.Drawing.Size(77, 13);
            this.lblBusiestMonth.TabIndex = 4;
            this.lblBusiestMonth.Text = "Busiest Month:";
            // 
            // frmRequestReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 525);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblOrder);
            this.Controls.Add(this.groupBox3);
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
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbnDesc;
        private System.Windows.Forms.RadioButton rbnAsc;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnCSV;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblOrder;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblBusiestMonth;
        private System.Windows.Forms.Label lblTopEvent;
        private System.Windows.Forms.Label lblTotalAttendance;
        private System.Windows.Forms.Label lblTotalEvents;
        private System.Windows.Forms.Label label1;
    }
}