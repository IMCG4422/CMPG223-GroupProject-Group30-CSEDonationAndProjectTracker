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
    public partial class frmDefault : Form
    {
        public frmDefault()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;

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


        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureOpenSidePanel_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnOpenSideBar_Click(object sender, EventArgs e)
        {
            panelSideBar.Visible = true;

            if (panelSideBar.Visible == true)
            {
                btnOpenSideBar.Visible = false;
            }

            btnCloseSideBar.Visible = true;
        }

        private void lblDonationTypes_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCloseSideBar_Click(object sender, EventArgs e)
        {
            panelSideBar.Visible = false;

            if (panelSideBar.Visible == false)
            {
                btnCloseSideBar.Visible = false;
            }

            btnOpenSideBar.Visible = true;
        }

        private void panelTop_Paint_1(object sender, PaintEventArgs e)
        {

        }

        //Load event for the form
        private void frmDefault_Load(object sender, EventArgs e)
        {
            panelSideBar.Visible = false;
        }

        //Event for the minimise button
        private void btnMinimise_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {
            // No base call → we fully paint the background ourselves
            Rectangle rect = this.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            // Start (top-left): blue-grey; End (bottom-right): lighter green
            Color start = ColorTranslator.FromHtml("#1E252E"); // sidebar/top tone
            Color end = ColorTranslator.FromHtml("#8BC5C7"); // lighter green/teal

            using (var brush = new LinearGradientBrush(
                       rect, start, end, LinearGradientMode.ForwardDiagonal)) // TL -> BR
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void lblVolunteers_Click(object sender, EventArgs e)
        {

        }

        private void panelSideBar_Paint_1(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            Rectangle rect = panel.ClientRectangle;

            if (rect.Width <= 0 || rect.Height <= 0) return;

            // Define colors
            Color colorLeft = Color.FromArgb(68, 68, 68);       // Left side dark gray
            Color colorRight = ColorTranslator.FromHtml("#173037"); // Greenish tone you used for main form
            Color colorTop = Color.FromArgb(9, 21, 38);         // Top bar dark tone

            // Create a PathGradientBrush for a smooth multi-direction gradient
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, colorLeft, colorRight, LinearGradientMode.Horizontal))
            {
                // Create a ColorBlend for a more complex gradient including top bar color
                ColorBlend blend = new ColorBlend();
                blend.Colors = new Color[] { colorTop, colorLeft, colorRight };
                blend.Positions = new float[] { 0.0f, 0.4f, 1.0f };

                brush.InterpolationColors = blend;

                e.Graphics.FillRectangle(brush, rect);
            }
        }
    }
}
