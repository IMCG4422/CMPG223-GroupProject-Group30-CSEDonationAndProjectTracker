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
            this.dgvReceive = new System.Windows.Forms.DataGridView();
            this.cbxDonType = new System.Windows.Forms.ComboBox();
            this.cbxSpons = new System.Windows.Forms.ComboBox();
            this.lblSponsorsR = new System.Windows.Forms.Label();
            this.lblQtyDon = new System.Windows.Forms.Label();
            this.nudQtyDon = new System.Windows.Forms.NumericUpDown();
            this.panelRecieveDonations = new System.Windows.Forms.Panel();
            this.btnReturn = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnReceivedD = new System.Windows.Forms.Button();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.panelTop = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblHeading = new System.Windows.Forms.Label();
            this.panelContainsMinimiseControls = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMinimise = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDateRecieved = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQtyDon)).BeginInit();
            this.panelRecieveDonations.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panelContainsMinimiseControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDonationT
            // 
            this.lblDonationT.AutoSize = true;
            this.lblDonationT.BackColor = System.Drawing.Color.Transparent;
            this.lblDonationT.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDonationT.ForeColor = System.Drawing.Color.White;
            this.lblDonationT.Location = new System.Drawing.Point(34, 25);
            this.lblDonationT.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDonationT.Name = "lblDonationT";
            this.lblDonationT.Size = new System.Drawing.Size(213, 37);
            this.lblDonationT.TabIndex = 0;
            this.lblDonationT.Text = "Donation Type:";
            // 
            // dgvReceive
            // 
            this.dgvReceive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReceive.Location = new System.Drawing.Point(54, 420);
            this.dgvReceive.Margin = new System.Windows.Forms.Padding(2);
            this.dgvReceive.Name = "dgvReceive";
            this.dgvReceive.RowHeadersWidth = 51;
            this.dgvReceive.RowTemplate.Height = 24;
            this.dgvReceive.Size = new System.Drawing.Size(1021, 265);
            this.dgvReceive.TabIndex = 1;
            // 
            // cbxDonType
            // 
            this.cbxDonType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxDonType.FormattingEnabled = true;
            this.cbxDonType.Location = new System.Drawing.Point(317, 35);
            this.cbxDonType.Margin = new System.Windows.Forms.Padding(2);
            this.cbxDonType.Name = "cbxDonType";
            this.cbxDonType.Size = new System.Drawing.Size(163, 29);
            this.cbxDonType.TabIndex = 2;
            // 
            // cbxSpons
            // 
            this.cbxSpons.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxSpons.FormattingEnabled = true;
            this.cbxSpons.Location = new System.Drawing.Point(317, 89);
            this.cbxSpons.Margin = new System.Windows.Forms.Padding(2);
            this.cbxSpons.Name = "cbxSpons";
            this.cbxSpons.Size = new System.Drawing.Size(163, 29);
            this.cbxSpons.TabIndex = 3;
            // 
            // lblSponsorsR
            // 
            this.lblSponsorsR.AutoSize = true;
            this.lblSponsorsR.BackColor = System.Drawing.Color.Transparent;
            this.lblSponsorsR.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSponsorsR.ForeColor = System.Drawing.Color.White;
            this.lblSponsorsR.Location = new System.Drawing.Point(34, 79);
            this.lblSponsorsR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSponsorsR.Name = "lblSponsorsR";
            this.lblSponsorsR.Size = new System.Drawing.Size(212, 37);
            this.lblSponsorsR.TabIndex = 4;
            this.lblSponsorsR.Text = "Sponsor Name:";
            // 
            // lblQtyDon
            // 
            this.lblQtyDon.AutoSize = true;
            this.lblQtyDon.BackColor = System.Drawing.Color.Transparent;
            this.lblQtyDon.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyDon.ForeColor = System.Drawing.Color.White;
            this.lblQtyDon.Location = new System.Drawing.Point(34, 137);
            this.lblQtyDon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblQtyDon.Name = "lblQtyDon";
            this.lblQtyDon.Size = new System.Drawing.Size(258, 37);
            this.lblQtyDon.TabIndex = 5;
            this.lblQtyDon.Text = "Quantity Received:";
            // 
            // nudQtyDon
            // 
            this.nudQtyDon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudQtyDon.Location = new System.Drawing.Point(317, 145);
            this.nudQtyDon.Margin = new System.Windows.Forms.Padding(2);
            this.nudQtyDon.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudQtyDon.Name = "nudQtyDon";
            this.nudQtyDon.Size = new System.Drawing.Size(90, 29);
            this.nudQtyDon.TabIndex = 7;
            // 
            // panelRecieveDonations
            // 
            this.panelRecieveDonations.Controls.Add(this.btnReturn);
            this.panelRecieveDonations.Controls.Add(this.label13);
            this.panelRecieveDonations.Controls.Add(this.groupBox2);
            this.panelRecieveDonations.Controls.Add(this.pictureBox5);
            this.panelRecieveDonations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRecieveDonations.Location = new System.Drawing.Point(0, 0);
            this.panelRecieveDonations.Name = "panelRecieveDonations";
            this.panelRecieveDonations.Size = new System.Drawing.Size(1168, 722);
            this.panelRecieveDonations.TabIndex = 10;
            this.panelRecieveDonations.Paint += new System.Windows.Forms.PaintEventHandler(this.panelRecieveDonations_Paint);
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.Transparent;
            this.btnReturn.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CloseSidePanel_TransParrent;
            this.btnReturn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReturn.Location = new System.Drawing.Point(1126, 57);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(30, 30);
            this.btnReturn.TabIndex = 22;
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(1056, 57);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(61, 21);
            this.label13.TabIndex = 21;
            this.label13.Text = "Return";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.dtpDateRecieved);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.lblDonationT);
            this.groupBox2.Controls.Add(this.nudQtyDon);
            this.groupBox2.Controls.Add(this.btnReceivedD);
            this.groupBox2.Controls.Add(this.cbxDonType);
            this.groupBox2.Controls.Add(this.lblQtyDon);
            this.groupBox2.Controls.Add(this.lblSponsorsR);
            this.groupBox2.Controls.Add(this.cbxSpons);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(0, 52);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(635, 352);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Donation Details";
            // 
            // btnReceivedD
            // 
            this.btnReceivedD.BackColor = System.Drawing.Color.Transparent;
            this.btnReceivedD.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.AddGreyScale;
            this.btnReceivedD.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReceivedD.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnReceivedD.Location = new System.Drawing.Point(54, 248);
            this.btnReceivedD.Margin = new System.Windows.Forms.Padding(2);
            this.btnReceivedD.Name = "btnReceivedD";
            this.btnReceivedD.Size = new System.Drawing.Size(100, 80);
            this.btnReceivedD.TabIndex = 8;
            this.btnReceivedD.UseVisualStyleBackColor = false;
            this.btnReceivedD.Click += new System.EventHandler(this.btnReceivedD_Click_1);
            // 
            // pictureBox5
            // 
            this.pictureBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.recieveDonationsGreyScale;
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox5.Location = new System.Drawing.Point(592, 0);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(600, 521);
            this.pictureBox5.TabIndex = 18;
            this.pictureBox5.TabStop = false;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(21)))), ((int)(((byte)(38)))));
            this.panelTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTop.Controls.Add(this.pictureBox2);
            this.panelTop.Controls.Add(this.lblHeading);
            this.panelTop.Controls.Add(this.panelContainsMinimiseControls);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1168, 51);
            this.panelTop.TabIndex = 11;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_CroppedLogoTransparrent;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(12, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(42, 42);
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblHeading.Location = new System.Drawing.Point(60, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(295, 45);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "Recieve Donations";
            // 
            // panelContainsMinimiseControls
            // 
            this.panelContainsMinimiseControls.Controls.Add(this.btnClose);
            this.panelContainsMinimiseControls.Controls.Add(this.btnMinimise);
            this.panelContainsMinimiseControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelContainsMinimiseControls.Location = new System.Drawing.Point(1039, 0);
            this.panelContainsMinimiseControls.Name = "panelContainsMinimiseControls";
            this.panelContainsMinimiseControls.Size = new System.Drawing.Size(127, 49);
            this.panelContainsMinimiseControls.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Close;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Location = new System.Drawing.Point(83, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 32);
            this.btnClose.TabIndex = 2;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Visible = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMinimise
            // 
            this.btnMinimise.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Minimise;
            this.btnMinimise.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMinimise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMinimise.Location = new System.Drawing.Point(45, 9);
            this.btnMinimise.Name = "btnMinimise";
            this.btnMinimise.Size = new System.Drawing.Size(32, 32);
            this.btnMinimise.TabIndex = 0;
            this.btnMinimise.UseVisualStyleBackColor = true;
            this.btnMinimise.Click += new System.EventHandler(this.btnMinimise_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(34, 191);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 37);
            this.label1.TabIndex = 10;
            this.label1.Text = "Date Received:";
            // 
            // dtpDateRecieved
            // 
            this.dtpDateRecieved.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateRecieved.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateRecieved.Location = new System.Drawing.Point(317, 198);
            this.dtpDateRecieved.Margin = new System.Windows.Forms.Padding(2);
            this.dtpDateRecieved.Name = "dtpDateRecieved";
            this.dtpDateRecieved.Size = new System.Drawing.Size(151, 29);
            this.dtpDateRecieved.TabIndex = 11;
            // 
            // frmReceiveDonations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1168, 722);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.dgvReceive);
            this.Controls.Add(this.panelRecieveDonations);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmReceiveDonations";
            this.Text = "Receive Donations";
            this.Load += new System.EventHandler(this.frmReceiveDonations_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQtyDon)).EndInit();
            this.panelRecieveDonations.ResumeLayout(false);
            this.panelRecieveDonations.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panelContainsMinimiseControls.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblDonationT;
        private System.Windows.Forms.DataGridView dgvReceive;
        private System.Windows.Forms.ComboBox cbxDonType;
        private System.Windows.Forms.ComboBox cbxSpons;
        private System.Windows.Forms.Label lblSponsorsR;
        private System.Windows.Forms.Label lblQtyDon;
        private System.Windows.Forms.NumericUpDown nudQtyDon;
        private System.Windows.Forms.Button btnReceivedD;
        private System.Windows.Forms.Panel panelRecieveDonations;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Panel panelContainsMinimiseControls;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMinimise;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpDateRecieved;
    }
}