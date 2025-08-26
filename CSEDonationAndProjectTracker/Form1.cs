using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace CSEDonationAndProjectTracker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panelSideBar.Visible = false;
            btnMaximizeTop.Enabled = false;

        }

        private void btnCloseTop_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMaximizeTop_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                panelLineChart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void btnMinimizeTop_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void picLogoMenu_Click(object sender, EventArgs e)
        {

        }

        private void panelSideBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Clicked");
            this.WindowState = FormWindowState.Minimized;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            base.OnPaint(e);

            Rectangle rect = this.ClientRectangle;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                ColorTranslator.FromHtml("#234648"),  // Lighter color
                ColorTranslator.FromHtml("#A5D7D8"),  // Darker color
                LinearGradientMode.ForwardDiagonal))  // Bottom-left to Top-right
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureOpenSidePanel_Click(object sender, EventArgs e)
        {
            panelSideBar.Visible = true;

            if (panelSideBar.Visible == true)
            {
                pictureOpenSidePanel.Visible = false;
            }

            pictureCloseSideBar.Visible = true;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            panelSideBar.Visible = false;

            if (panelSideBar.Visible == false)
            {
                pictureCloseSideBar.Visible = false;
            }

            pictureOpenSidePanel.Visible = true;
        }
    }
}
