namespace CSEDonationAndProjectTracker
{
    partial class frmDefault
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblHeading = new System.Windows.Forms.Label();
            this.panelContainsMinimiseControls = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMaximise = new System.Windows.Forms.Button();
            this.btnMinimise = new System.Windows.Forms.Button();
            this.panelSideBar = new System.Windows.Forms.Panel();
            this.btnReceiveDonations = new System.Windows.Forms.Button();
            this.lblReceiveDonationsLabel = new System.Windows.Forms.Label();
            this.btnSponsors = new System.Windows.Forms.Button();
            this.lblSponsors = new System.Windows.Forms.Label();
            this.btnEvents = new System.Windows.Forms.Button();
            this.lblEvents = new System.Windows.Forms.Label();
            this.lblVolunteers = new System.Windows.Forms.Label();
            this.btnDonationTypes = new System.Windows.Forms.Button();
            this.btnVolunteers = new System.Windows.Forms.Button();
            this.btnRequestReports = new System.Windows.Forms.Button();
            this.lblDonationTypes = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnCloseSideBar = new System.Windows.Forms.Button();
            this.panelForm = new System.Windows.Forms.Panel();
            this.pictureBigLogo = new System.Windows.Forms.PictureBox();
            this.lblQuote = new System.Windows.Forms.Label();
            this.btnOpenSideBar = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panelContainsMinimiseControls.SuspendLayout();
            this.panelSideBar.SuspendLayout();
            this.panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBigLogo)).BeginInit();
            this.SuspendLayout();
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
            this.panelTop.Size = new System.Drawing.Size(1184, 51);
            this.panelTop.TabIndex = 0;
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
            this.lblHeading.Size = new System.Drawing.Size(475, 54);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "NWU Donations Tracker";
            // 
            // panelContainsMinimiseControls
            // 
            this.panelContainsMinimiseControls.Controls.Add(this.btnClose);
            this.panelContainsMinimiseControls.Controls.Add(this.btnMaximise);
            this.panelContainsMinimiseControls.Controls.Add(this.btnMinimise);
            this.panelContainsMinimiseControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelContainsMinimiseControls.Location = new System.Drawing.Point(1055, 0);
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
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMaximise
            // 
            this.btnMaximise.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Maximise;
            this.btnMaximise.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMaximise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMaximise.Location = new System.Drawing.Point(41, 9);
            this.btnMaximise.Name = "btnMaximise";
            this.btnMaximise.Size = new System.Drawing.Size(32, 32);
            this.btnMaximise.TabIndex = 1;
            this.btnMaximise.UseVisualStyleBackColor = true;
            this.btnMaximise.Click += new System.EventHandler(this.btnMaximise_Click);
            // 
            // btnMinimise
            // 
            this.btnMinimise.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Minimise;
            this.btnMinimise.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMinimise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMinimise.Location = new System.Drawing.Point(3, 9);
            this.btnMinimise.Name = "btnMinimise";
            this.btnMinimise.Size = new System.Drawing.Size(32, 32);
            this.btnMinimise.TabIndex = 0;
            this.btnMinimise.UseVisualStyleBackColor = true;
            this.btnMinimise.Click += new System.EventHandler(this.btnMinimise_Click);
            // 
            // panelSideBar
            // 
            this.panelSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.panelSideBar.Controls.Add(this.btnReceiveDonations);
            this.panelSideBar.Controls.Add(this.lblReceiveDonationsLabel);
            this.panelSideBar.Controls.Add(this.btnSponsors);
            this.panelSideBar.Controls.Add(this.lblSponsors);
            this.panelSideBar.Controls.Add(this.btnEvents);
            this.panelSideBar.Controls.Add(this.lblEvents);
            this.panelSideBar.Controls.Add(this.lblVolunteers);
            this.panelSideBar.Controls.Add(this.btnDonationTypes);
            this.panelSideBar.Controls.Add(this.btnVolunteers);
            this.panelSideBar.Controls.Add(this.btnRequestReports);
            this.panelSideBar.Controls.Add(this.lblDonationTypes);
            this.panelSideBar.Controls.Add(this.label7);
            this.panelSideBar.Controls.Add(this.btnCloseSideBar);
            this.panelSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSideBar.Location = new System.Drawing.Point(0, 51);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(163, 710);
            this.panelSideBar.TabIndex = 1;
            this.panelSideBar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSideBar_Paint_1);
            // 
            // btnReceiveDonations
            // 
            this.btnReceiveDonations.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_RecordDonations;
            this.btnReceiveDonations.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReceiveDonations.Location = new System.Drawing.Point(32, 481);
            this.btnReceiveDonations.Name = "btnReceiveDonations";
            this.btnReceiveDonations.Size = new System.Drawing.Size(70, 70);
            this.btnReceiveDonations.TabIndex = 10;
            this.btnReceiveDonations.UseVisualStyleBackColor = true;
            this.btnReceiveDonations.Click += new System.EventHandler(this.btnReceiveDonations_Click);
            // 
            // lblReceiveDonationsLabel
            // 
            this.lblReceiveDonationsLabel.AutoSize = true;
            this.lblReceiveDonationsLabel.BackColor = System.Drawing.Color.Transparent;
            this.lblReceiveDonationsLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiveDonationsLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblReceiveDonationsLabel.Location = new System.Drawing.Point(4, 554);
            this.lblReceiveDonationsLabel.Name = "lblReceiveDonationsLabel";
            this.lblReceiveDonationsLabel.Size = new System.Drawing.Size(175, 25);
            this.lblReceiveDonationsLabel.TabIndex = 9;
            this.lblReceiveDonationsLabel.Text = "Receive Donations";
            // 
            // btnSponsors
            // 
            this.btnSponsors.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Sponsors;
            this.btnSponsors.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSponsors.Location = new System.Drawing.Point(31, 25);
            this.btnSponsors.Name = "btnSponsors";
            this.btnSponsors.Size = new System.Drawing.Size(70, 70);
            this.btnSponsors.TabIndex = 0;
            this.btnSponsors.UseVisualStyleBackColor = true;
            this.btnSponsors.Click += new System.EventHandler(this.btnSponsors_Click);
            // 
            // lblSponsors
            // 
            this.lblSponsors.AutoSize = true;
            this.lblSponsors.BackColor = System.Drawing.Color.Transparent;
            this.lblSponsors.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSponsors.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSponsors.Location = new System.Drawing.Point(27, 98);
            this.lblSponsors.Name = "lblSponsors";
            this.lblSponsors.Size = new System.Drawing.Size(97, 28);
            this.lblSponsors.TabIndex = 2;
            this.lblSponsors.Text = "Sponsors";
            // 
            // btnEvents
            // 
            this.btnEvents.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Events;
            this.btnEvents.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnEvents.Location = new System.Drawing.Point(32, 143);
            this.btnEvents.Name = "btnEvents";
            this.btnEvents.Size = new System.Drawing.Size(70, 70);
            this.btnEvents.TabIndex = 1;
            this.btnEvents.UseVisualStyleBackColor = true;
            this.btnEvents.Click += new System.EventHandler(this.btnEvents_Click);
            // 
            // lblEvents
            // 
            this.lblEvents.AutoSize = true;
            this.lblEvents.BackColor = System.Drawing.Color.Transparent;
            this.lblEvents.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEvents.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblEvents.Location = new System.Drawing.Point(42, 216);
            this.lblEvents.Name = "lblEvents";
            this.lblEvents.Size = new System.Drawing.Size(74, 28);
            this.lblEvents.TabIndex = 3;
            this.lblEvents.Text = "Events";
            // 
            // lblVolunteers
            // 
            this.lblVolunteers.AutoSize = true;
            this.lblVolunteers.BackColor = System.Drawing.Color.Transparent;
            this.lblVolunteers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVolunteers.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVolunteers.Location = new System.Drawing.Point(20, 320);
            this.lblVolunteers.Name = "lblVolunteers";
            this.lblVolunteers.Size = new System.Drawing.Size(113, 28);
            this.lblVolunteers.TabIndex = 4;
            this.lblVolunteers.Text = "Volunteers";
            // 
            // btnDonationTypes
            // 
            this.btnDonationTypes.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_DonationTypes;
            this.btnDonationTypes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDonationTypes.Location = new System.Drawing.Point(31, 368);
            this.btnDonationTypes.Name = "btnDonationTypes";
            this.btnDonationTypes.Size = new System.Drawing.Size(70, 70);
            this.btnDonationTypes.TabIndex = 1;
            this.btnDonationTypes.UseVisualStyleBackColor = true;
            this.btnDonationTypes.Click += new System.EventHandler(this.btnDonationTypes_Click);
            // 
            // btnVolunteers
            // 
            this.btnVolunteers.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_Volunteers;
            this.btnVolunteers.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnVolunteers.Location = new System.Drawing.Point(31, 247);
            this.btnVolunteers.Name = "btnVolunteers";
            this.btnVolunteers.Size = new System.Drawing.Size(70, 70);
            this.btnVolunteers.TabIndex = 1;
            this.btnVolunteers.UseVisualStyleBackColor = true;
            this.btnVolunteers.Click += new System.EventHandler(this.btnVolunteers_Click);
            // 
            // btnRequestReports
            // 
            this.btnRequestReports.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CMPG223_DonationTypes;
            this.btnRequestReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRequestReports.Location = new System.Drawing.Point(31, 593);
            this.btnRequestReports.Name = "btnRequestReports";
            this.btnRequestReports.Size = new System.Drawing.Size(70, 70);
            this.btnRequestReports.TabIndex = 1;
            this.btnRequestReports.UseVisualStyleBackColor = true;
            this.btnRequestReports.Click += new System.EventHandler(this.btnRequestReports_Click);
            // 
            // lblDonationTypes
            // 
            this.lblDonationTypes.AutoSize = true;
            this.lblDonationTypes.BackColor = System.Drawing.Color.Transparent;
            this.lblDonationTypes.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDonationTypes.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDonationTypes.Location = new System.Drawing.Point(12, 441);
            this.lblDonationTypes.Name = "lblDonationTypes";
            this.lblDonationTypes.Size = new System.Drawing.Size(151, 25);
            this.lblDonationTypes.TabIndex = 5;
            this.lblDonationTypes.Text = "Donation Types";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Location = new System.Drawing.Point(8, 666);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(158, 25);
            this.label7.TabIndex = 6;
            this.label7.Text = "Request Reports";
            // 
            // btnCloseSideBar
            // 
            this.btnCloseSideBar.BackColor = System.Drawing.Color.Transparent;
            this.btnCloseSideBar.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.CloseSidePanel_TransParrent;
            this.btnCloseSideBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCloseSideBar.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnCloseSideBar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCloseSideBar.Location = new System.Drawing.Point(128, 0);
            this.btnCloseSideBar.Name = "btnCloseSideBar";
            this.btnCloseSideBar.Size = new System.Drawing.Size(35, 710);
            this.btnCloseSideBar.TabIndex = 0;
            this.btnCloseSideBar.UseVisualStyleBackColor = false;
            this.btnCloseSideBar.Click += new System.EventHandler(this.btnCloseSideBar_Click);
            // 
            // panelForm
            // 
            this.panelForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(48)))), ((int)(((byte)(55)))));
            this.panelForm.Controls.Add(this.pictureBigLogo);
            this.panelForm.Controls.Add(this.lblQuote);
            this.panelForm.Controls.Add(this.btnOpenSideBar);
            this.panelForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelForm.Location = new System.Drawing.Point(163, 51);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new System.Drawing.Size(1021, 710);
            this.panelForm.TabIndex = 2;
            this.panelForm.Paint += new System.Windows.Forms.PaintEventHandler(this.panelForm_Paint);
            // 
            // pictureBigLogo
            // 
            this.pictureBigLogo.BackColor = System.Drawing.Color.Transparent;
            this.pictureBigLogo.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.Untitled_design1;
            this.pictureBigLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBigLogo.Location = new System.Drawing.Point(35, 0);
            this.pictureBigLogo.Name = "pictureBigLogo";
            this.pictureBigLogo.Size = new System.Drawing.Size(986, 682);
            this.pictureBigLogo.TabIndex = 5;
            this.pictureBigLogo.TabStop = false;
            this.pictureBigLogo.Click += new System.EventHandler(this.pictureBigLogo_Click);
            // 
            // lblQuote
            // 
            this.lblQuote.AutoSize = true;
            this.lblQuote.BackColor = System.Drawing.Color.Transparent;
            this.lblQuote.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblQuote.Font = new System.Drawing.Font("Segoe UI", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuote.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQuote.Location = new System.Drawing.Point(35, 682);
            this.lblQuote.Name = "lblQuote";
            this.lblQuote.Size = new System.Drawing.Size(810, 28);
            this.lblQuote.TabIndex = 4;
            this.lblQuote.Text = "“It’s not how much we give, but how much love we put into giving.” – Mother Teres" +
    "a";
            // 
            // btnOpenSideBar
            // 
            this.btnOpenSideBar.BackColor = System.Drawing.Color.Transparent;
            this.btnOpenSideBar.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.OpenSidePanelTransparrent;
            this.btnOpenSideBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnOpenSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnOpenSideBar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOpenSideBar.Location = new System.Drawing.Point(0, 0);
            this.btnOpenSideBar.Name = "btnOpenSideBar";
            this.btnOpenSideBar.Size = new System.Drawing.Size(35, 710);
            this.btnOpenSideBar.TabIndex = 1;
            this.btnOpenSideBar.UseVisualStyleBackColor = false;
            this.btnOpenSideBar.Click += new System.EventHandler(this.btnOpenSideBar_Click);
            // 
            // frmDefault
            // 
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panelSideBar);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDefault";
            this.Load += new System.EventHandler(this.frmDefault_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panelContainsMinimiseControls.ResumeLayout(false);
            this.panelSideBar.ResumeLayout(false);
            this.panelSideBar.PerformLayout();
            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBigLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        
        private System.Windows.Forms.PictureBox picLogoMenu;
        private System.Windows.Forms.Button btnMinimizeTop;
        private System.Windows.Forms.Button btnMaximizeTop;
        private System.Windows.Forms.Button btnCloseTop;
        private System.Windows.Forms.Panel panelFormMMC;
        private System.Windows.Forms.PictureBox pictureDonationTypes;
        private System.Windows.Forms.PictureBox pictureRequestReports;
        private System.Windows.Forms.PictureBox pictureVolunteers;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelBurgerMenu;
        private System.Windows.Forms.Panel panelSponsors;
        private System.Windows.Forms.PictureBox pictureSponsors;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panelReqReports;
        private System.Windows.Forms.Panel panelEvents;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureEvents;
        private System.Windows.Forms.Panel panelDonationTypes;
        private System.Windows.Forms.Panel panelVolunteers;
        private System.Windows.Forms.Panel panelLineChart;
        private System.Windows.Forms.Panel panelDisplayInfo;
        private System.Windows.Forms.Panel panelPieChart;
        private System.Windows.Forms.Panel panelDbView;
        private System.Windows.Forms.Label lblLineHeading;
        private System.Windows.Forms.Label lblPieHeading;
        private System.Windows.Forms.Label lblHeadEvent;
        private System.Windows.Forms.DataGridView dbViewMainForm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureOpenSidePanel;
        private System.Windows.Forms.PictureBox pictureCloseSideBar;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelSideBar;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelContainsMinimiseControls;
        private System.Windows.Forms.Button btnMinimise;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMaximise;
        private System.Windows.Forms.Button btnCloseSideBar;
        private System.Windows.Forms.Button btnOpenSideBar;
        private System.Windows.Forms.Button btnSponsors;
        private System.Windows.Forms.Button btnRequestReports;
        private System.Windows.Forms.Button btnVolunteers;
        private System.Windows.Forms.Button btnEvents;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSponsors;
        private System.Windows.Forms.Label lblDonationTypes;
        private System.Windows.Forms.Label lblVolunteers;
        private System.Windows.Forms.Label lblEvents;
        private System.Windows.Forms.Label lblQuote;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBigLogo;
        private System.Windows.Forms.Button btnDonationTypes;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblReceiveDonationsLabel;
        private System.Windows.Forms.Button btnReceiveDonations;
    }
}

