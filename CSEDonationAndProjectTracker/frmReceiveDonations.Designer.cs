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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cbxDonType = new System.Windows.Forms.ComboBox();
            this.cbxSpons = new System.Windows.Forms.ComboBox();
            this.lblSponsorsR = new System.Windows.Forms.Label();
            this.lblQtyDon = new System.Windows.Forms.Label();
            this.nudQtyDon = new System.Windows.Forms.NumericUpDown();
            this.btnReceivedD = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQtyDon)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDonationT
            // 
            this.lblDonationT.AutoSize = true;
            this.lblDonationT.Location = new System.Drawing.Point(248, 50);
            this.lblDonationT.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDonationT.Name = "lblDonationT";
            this.lblDonationT.Size = new System.Drawing.Size(80, 13);
            this.lblDonationT.TabIndex = 0;
            this.lblDonationT.Text = "Donation Type:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(161, 189);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(633, 216);
            this.dataGridView1.TabIndex = 1;
            // 
            // cbxDonType
            // 
            this.cbxDonType.FormattingEnabled = true;
            this.cbxDonType.Location = new System.Drawing.Point(325, 47);
            this.cbxDonType.Margin = new System.Windows.Forms.Padding(2);
            this.cbxDonType.Name = "cbxDonType";
            this.cbxDonType.Size = new System.Drawing.Size(92, 21);
            this.cbxDonType.TabIndex = 2;
            // 
            // cbxSpons
            // 
            this.cbxSpons.FormattingEnabled = true;
            this.cbxSpons.Location = new System.Drawing.Point(325, 112);
            this.cbxSpons.Margin = new System.Windows.Forms.Padding(2);
            this.cbxSpons.Name = "cbxSpons";
            this.cbxSpons.Size = new System.Drawing.Size(92, 21);
            this.cbxSpons.TabIndex = 3;
            // 
            // lblSponsorsR
            // 
            this.lblSponsorsR.AutoSize = true;
            this.lblSponsorsR.Location = new System.Drawing.Point(258, 112);
            this.lblSponsorsR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSponsorsR.Name = "lblSponsorsR";
            this.lblSponsorsR.Size = new System.Drawing.Size(49, 13);
            this.lblSponsorsR.TabIndex = 4;
            this.lblSponsorsR.Text = "Sponsor:";
            // 
            // lblQtyDon
            // 
            this.lblQtyDon.AutoSize = true;
            this.lblQtyDon.Location = new System.Drawing.Point(454, 51);
            this.lblQtyDon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblQtyDon.Name = "lblQtyDon";
            this.lblQtyDon.Size = new System.Drawing.Size(98, 13);
            this.lblQtyDon.TabIndex = 5;
            this.lblQtyDon.Text = "Quantity Received:";
            // 
            // nudQtyDon
            // 
            this.nudQtyDon.Location = new System.Drawing.Point(556, 49);
            this.nudQtyDon.Margin = new System.Windows.Forms.Padding(2);
            this.nudQtyDon.Name = "nudQtyDon";
            this.nudQtyDon.Size = new System.Drawing.Size(90, 20);
            this.nudQtyDon.TabIndex = 7;
            // 
            // btnReceivedD
            // 
            this.btnReceivedD.Location = new System.Drawing.Point(543, 123);
            this.btnReceivedD.Margin = new System.Windows.Forms.Padding(2);
            this.btnReceivedD.Name = "btnReceivedD";
            this.btnReceivedD.Size = new System.Drawing.Size(103, 28);
            this.btnReceivedD.TabIndex = 8;
            this.btnReceivedD.Text = "Update Donations";
            this.btnReceivedD.UseVisualStyleBackColor = true;
            this.btnReceivedD.Click += new System.EventHandler(this.btnReceivedD_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(375, 163);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(239, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "[Confirmation that donations have been received]";
            // 
            // frmReceiveDonations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(901, 422);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnReceivedD);
            this.Controls.Add(this.nudQtyDon);
            this.Controls.Add(this.lblQtyDon);
            this.Controls.Add(this.lblSponsorsR);
            this.Controls.Add(this.cbxSpons);
            this.Controls.Add(this.cbxDonType);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblDonationT);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmReceiveDonations";
            this.Text = "Receive Donations";
            this.Load += new System.EventHandler(this.frmReceiveDonations_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQtyDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDonationT;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cbxDonType;
        private System.Windows.Forms.ComboBox cbxSpons;
        private System.Windows.Forms.Label lblSponsorsR;
        private System.Windows.Forms.Label lblQtyDon;
        private System.Windows.Forms.NumericUpDown nudQtyDon;
        private System.Windows.Forms.Button btnReceivedD;
        private System.Windows.Forms.Label label1;
    }
}