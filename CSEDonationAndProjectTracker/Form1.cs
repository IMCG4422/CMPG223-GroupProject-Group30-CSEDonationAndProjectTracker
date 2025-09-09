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
using PdfSharp.Fonts;

namespace CSEDonationAndProjectTracker
{
    public partial class frmDefault : Form
    {
        //Group30
        //Daniel Charles 30284228
        //Bruce Chauke 49418513
        //Uko Eru 47922249
        //Darren Gibbs 51113236
        //Ian McGear 53243730
        //Buhle Sabisa 52029395
        //Amantle Sekoboane 50801198
        //Madison Versfeld 51884534

        public frmDefault()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;

        }

        //Load event for the form
        private void frmDefault_Load(object sender, EventArgs e)
        {
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            panelSideBar.Visible = false;
        }

        //Buttons that are on the top of form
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
        private void btnMinimise_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        //SideBar buttons and paint events
        private void btnOpenSideBar_Click(object sender, EventArgs e)
        {
            panelSideBar.Visible = true;

            if (panelSideBar.Visible == true)
            {
                btnOpenSideBar.Visible = false;
            }

            btnCloseSideBar.Visible = true;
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



        //Code for the gradient of the panels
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


        //Code for the buttons that take us to new forms
        private void btnSponsors_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hide the the current form

            using (var dlg = new frmMaintainSponsors()
            {
                StartPosition = FormStartPosition.CenterScreen
            })
            {
                dlg.ShowDialog();
            }

            this.Show();
            this.Activate();
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hide the the current form

            using (var dlg = new frmMaintainEvents()
            {
                StartPosition = FormStartPosition.CenterScreen
            })
            {
                dlg.ShowDialog();
            }

            this.Show();
            this.Activate();
        }

        private void btnVolunteers_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hide the the current form

            using (var dlg = new frmMaintainVolunteers()
            {
                StartPosition = FormStartPosition.CenterScreen
            })
            {
                dlg.ShowDialog();
            }

            this.Show();
            this.Activate();
        }

        private void btnDonationTypes_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hide the the current form

            using (var dlg = new frmMaintainDonationTypes()
            {
                StartPosition = FormStartPosition.CenterScreen
            })
            {
                dlg.ShowDialog();
            }

            this.Show();
            this.Activate();
        }

        private void btnRequestReports_Click(object sender, EventArgs e)
        {
            
            this.Hide(); //Hide the the current form

            using (var dlg = new frmRequestReports()
            {
                StartPosition = FormStartPosition.CenterScreen
            })
            {
                dlg.ShowDialog();
            }

            this.Show();
            this.Activate();
            
        }

        private void btnReceiveDonations_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hide the the current form

            using (var dlg = new frmReceiveDonations()
            {
                StartPosition = FormStartPosition.CenterScreen
            })
            {
                dlg.ShowDialog();
            }

            this.Show();
            this.Activate();
        }

        private void btnMaximise_Click(object sender, EventArgs e)
        {

        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblHeading_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
