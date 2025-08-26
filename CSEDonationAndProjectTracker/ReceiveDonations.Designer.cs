namespace CSEDonationAndProjectTracker
{
    partial class ReceiveDonations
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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQtyDon)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDonationT
            // 
            this.lblDonationT.AutoSize = true;
            this.lblDonationT.Location = new System.Drawing.Point(331, 61);
            this.lblDonationT.Name = "lblDonationT";
            this.lblDonationT.Size = new System.Drawing.Size(99, 16);
            this.lblDonationT.TabIndex = 0;
            this.lblDonationT.Text = "Donation Type:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(215, 233);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(844, 266);
            this.dataGridView1.TabIndex = 1;
            // 
            // cbxDonType
            // 
            this.cbxDonType.FormattingEnabled = true;
            this.cbxDonType.Location = new System.Drawing.Point(433, 58);
            this.cbxDonType.Name = "cbxDonType";
            this.cbxDonType.Size = new System.Drawing.Size(121, 24);
            this.cbxDonType.TabIndex = 2;
            // 
            // cbxSpons
            // 
            this.cbxSpons.FormattingEnabled = true;
            this.cbxSpons.Location = new System.Drawing.Point(433, 138);
            this.cbxSpons.Name = "cbxSpons";
            this.cbxSpons.Size = new System.Drawing.Size(121, 24);
            this.cbxSpons.TabIndex = 3;
            // 
            // lblSponsorsR
            // 
            this.lblSponsorsR.AutoSize = true;
            this.lblSponsorsR.Location = new System.Drawing.Point(344, 138);
            this.lblSponsorsR.Name = "lblSponsorsR";
            this.lblSponsorsR.Size = new System.Drawing.Size(68, 16);
            this.lblSponsorsR.TabIndex = 4;
            this.lblSponsorsR.Text = "Sponsors:";
            // 
            // lblQtyDon
            // 
            this.lblQtyDon.AutoSize = true;
            this.lblQtyDon.Location = new System.Drawing.Point(588, 66);
            this.lblQtyDon.Name = "lblQtyDon";
            this.lblQtyDon.Size = new System.Drawing.Size(136, 16);
            this.lblQtyDon.TabIndex = 5;
            this.lblQtyDon.Text = "Quantity of Donations:";
            // 
            // nudQtyDon
            // 
            this.nudQtyDon.Location = new System.Drawing.Point(741, 60);
            this.nudQtyDon.Name = "nudQtyDon";
            this.nudQtyDon.Size = new System.Drawing.Size(120, 22);
            this.nudQtyDon.TabIndex = 7;
            // 
            // btnReceivedD
            // 
            this.btnReceivedD.Location = new System.Drawing.Point(724, 151);
            this.btnReceivedD.Name = "btnReceivedD";
            this.btnReceivedD.Size = new System.Drawing.Size(137, 35);
            this.btnReceivedD.TabIndex = 8;
            this.btnReceivedD.Text = "Receive Donations";
            this.btnReceivedD.UseVisualStyleBackColor = true;
            // 
            // ReceiveDonations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1201, 520);
            this.Controls.Add(this.btnReceivedD);
            this.Controls.Add(this.nudQtyDon);
            this.Controls.Add(this.lblQtyDon);
            this.Controls.Add(this.lblSponsorsR);
            this.Controls.Add(this.cbxSpons);
            this.Controls.Add(this.cbxDonType);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblDonationT);
            this.Name = "ReceiveDonations";
            this.Text = "ReceiveDonations";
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
    }
}