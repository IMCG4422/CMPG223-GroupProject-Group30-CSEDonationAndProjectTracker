namespace CSEDonationAndProjectTracker
{
    partial class frmReceiveDonations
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
            this.lblDonationT = new System.Windows.Forms.Label();
            this.dgvRecieve = new System.Windows.Forms.DataGridView();
            this.lblSponsorsR = new System.Windows.Forms.Label();
            this.lblQtyDon = new System.Windows.Forms.Label();
            this.nudQtyDon = new System.Windows.Forms.NumericUpDown();
            this.btnReceivedD = new System.Windows.Forms.Button();
            this.dtpDateRecieved = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxType = new System.Windows.Forms.ComboBox();
            this.cbxSponsor = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecieve)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQtyDon)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDonationT
            // 
            this.lblDonationT.AutoSize = true;
            this.lblDonationT.Location = new System.Drawing.Point(54, 25);
            this.lblDonationT.Name = "lblDonationT";
            this.lblDonationT.Size = new System.Drawing.Size(99, 16);
            this.lblDonationT.TabIndex = 0;
            this.lblDonationT.Text = "Donation Type:";
            // 
            // dgvRecieve
            // 
            this.dgvRecieve.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecieve.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecieve.Location = new System.Drawing.Point(84, 289);
            this.dgvRecieve.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvRecieve.Name = "dgvRecieve";
            this.dgvRecieve.RowHeadersWidth = 51;
            this.dgvRecieve.RowTemplate.Height = 24;
            this.dgvRecieve.Size = new System.Drawing.Size(975, 219);
            this.dgvRecieve.TabIndex = 1;
            // 
            // lblSponsorsR
            // 
            this.lblSponsorsR.AutoSize = true;
            this.lblSponsorsR.Location = new System.Drawing.Point(54, 79);
            this.lblSponsorsR.Name = "lblSponsorsR";
            this.lblSponsorsR.Size = new System.Drawing.Size(58, 16);
            this.lblSponsorsR.TabIndex = 4;
            this.lblSponsorsR.Text = "Sponsor";
            // 
            // lblQtyDon
            // 
            this.lblQtyDon.AutoSize = true;
            this.lblQtyDon.Location = new System.Drawing.Point(54, 134);
            this.lblQtyDon.Name = "lblQtyDon";
            this.lblQtyDon.Size = new System.Drawing.Size(120, 16);
            this.lblQtyDon.TabIndex = 5;
            this.lblQtyDon.Text = "Quantity Received:";
            // 
            // nudQtyDon
            // 
            this.nudQtyDon.Location = new System.Drawing.Point(243, 128);
            this.nudQtyDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudQtyDon.Name = "nudQtyDon";
            this.nudQtyDon.Size = new System.Drawing.Size(120, 22);
            this.nudQtyDon.TabIndex = 7;
            // 
            // btnReceivedD
            // 
            this.btnReceivedD.Location = new System.Drawing.Point(54, 251);
            this.btnReceivedD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReceivedD.Name = "btnReceivedD";
            this.btnReceivedD.Size = new System.Drawing.Size(137, 34);
            this.btnReceivedD.TabIndex = 8;
            this.btnReceivedD.Text = "Update Donations";
            this.btnReceivedD.UseVisualStyleBackColor = true;
            this.btnReceivedD.Click += new System.EventHandler(this.btnReceivedD_Click);
            // 
            // dtpDateRecieved
            // 
            this.dtpDateRecieved.Location = new System.Drawing.Point(243, 182);
            this.dtpDateRecieved.Name = "dtpDateRecieved";
            this.dtpDateRecieved.Size = new System.Drawing.Size(200, 22);
            this.dtpDateRecieved.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(54, 188);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 13;
            this.label1.Text = "Date Received:";
            // 
            // cbxType
            // 
            this.cbxType.FormattingEnabled = true;
            this.cbxType.Location = new System.Drawing.Point(243, 22);
            this.cbxType.Name = "cbxType";
            this.cbxType.Size = new System.Drawing.Size(121, 24);
            this.cbxType.TabIndex = 16;
            // 
            // cbxSponsor
            // 
            this.cbxSponsor.FormattingEnabled = true;
            this.cbxSponsor.Location = new System.Drawing.Point(244, 71);
            this.cbxSponsor.Name = "cbxSponsor";
            this.cbxSponsor.Size = new System.Drawing.Size(121, 24);
            this.cbxSponsor.TabIndex = 17;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(31, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(432, 241);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Recieve Donation";
            // 
            // frmReceiveDonations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1201, 519);
            this.Controls.Add(this.cbxSponsor);
            this.Controls.Add(this.cbxType);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpDateRecieved);
            this.Controls.Add(this.btnReceivedD);
            this.Controls.Add(this.nudQtyDon);
            this.Controls.Add(this.lblQtyDon);
            this.Controls.Add(this.lblSponsorsR);
            this.Controls.Add(this.dgvRecieve);
            this.Controls.Add(this.lblDonationT);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmReceiveDonations";
            this.Text = "Receive Donations";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecieve)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQtyDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDonationT;
        private System.Windows.Forms.DataGridView dgvRecieve;
        private System.Windows.Forms.Label lblSponsorsR;
        private System.Windows.Forms.Label lblQtyDon;
        private System.Windows.Forms.NumericUpDown nudQtyDon;
        private System.Windows.Forms.Button btnReceivedD;
        private System.Windows.Forms.DateTimePicker dtpDateRecieved;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxType;
        private System.Windows.Forms.ComboBox cbxSponsor;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}