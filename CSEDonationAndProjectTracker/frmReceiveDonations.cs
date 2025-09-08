using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    public partial class frmReceiveDonations : Form
    {
        //private static readonly string conStr = @"Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        private static readonly string conStr = @"Data Source=DANIEL-LAPTOP;Initial Catalog=CSEDatabase;Integrated Security=True";

        SqlConnection conn;
        SqlDataReader reader;
        SqlCommand cmd;
        
        public frmReceiveDonations()
        {
            InitializeComponent();

            //Design for the loading of the form
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }

        private void panelRecieveDonations_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1168, 722);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: Steel blue
            Color bottomColor = ColorTranslator.FromHtml("#4682B4");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void btnMinimise_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            //Application.Exit(); 
        }

        /*
        private void frmReceiveDonations_Load(object sender, EventArgs e)
        {

        }
        */

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmReceiveDonations_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateDonationTypes();
                PopulateSponsors();
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void PopulateDonationTypes()
        {
            
            string query = "SELECT Type_Name FROM DONATION_TYPE";

            using (conn = new SqlConnection(conStr))
            {
                try
                {
                    conn.Open();
                    cmd = new SqlCommand(query, conn);
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        cbxDonType.Items.Add(reader["Type_Name"].ToString());
                    }

                    reader.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public void PopulateSponsors()
        {
            string query = "SELECT Sponsor_FirstName FROM SPONSOR";

            using (conn = new SqlConnection(conStr))
            {
                try
                {
                    conn.Open();
                    cmd = new SqlCommand(query, conn);
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        cbxSpons.Items.Add(reader["Sponsor_FirstName"].ToString());
                    }

                    reader.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnReceivedD_Click(object sender, EventArgs e)
        {
            int quantity = (int)nudQtyDon.Value;

            using (conn = new SqlConnection(conStr))
            {
                try
                {
                    if(cbxDonType.SelectedIndex == -1)
                    {
                        MessageBox.Show("Select a donation type please.");
                    }

                    if(cbxSpons.SelectedIndex == -1)
                    {
                        MessageBox.Show("Select your sponsor name");
                    }
                }
                catch(SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
