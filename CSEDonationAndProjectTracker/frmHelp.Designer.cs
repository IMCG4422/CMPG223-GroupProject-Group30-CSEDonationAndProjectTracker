namespace CSEDonationAndProjectTracker
{
    partial class frmHelp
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
            this.pbxHelpForm = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbxHelpForm)).BeginInit();
            this.SuspendLayout();
            // 
            // pbxHelpForm
            // 
            this.pbxHelpForm.BackColor = System.Drawing.Color.Transparent;
            this.pbxHelpForm.BackgroundImage = global::CSEDonationAndProjectTracker.Properties.Resources.Reports_GreyScale;
            this.pbxHelpForm.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pbxHelpForm.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pbxHelpForm.Image = global::CSEDonationAndProjectTracker.Properties.Resources.Group_3;
            this.pbxHelpForm.Location = new System.Drawing.Point(0, 1);
            this.pbxHelpForm.Name = "pbxHelpForm";
            this.pbxHelpForm.Size = new System.Drawing.Size(800, 469);
            this.pbxHelpForm.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxHelpForm.TabIndex = 13;
            this.pbxHelpForm.TabStop = false;
            // 
            // frmHelp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 470);
            this.Controls.Add(this.pbxHelpForm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmHelp";
            this.Text = "Help on Reports";
            this.Load += new System.EventHandler(this.frmHelp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbxHelpForm)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbxHelpForm;
    }
}