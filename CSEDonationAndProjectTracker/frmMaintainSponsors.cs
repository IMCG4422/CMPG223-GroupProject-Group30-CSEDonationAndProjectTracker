using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainSponsors : Form
    {
        

        //string connectionString = @"Data Source=DESKTOP-T6A3DV8\\SQLSERVER;Initial Catalog=CSEDatabase;Integrated Security=True;TrustServerCertificate=True";
        string connectionString = @"Data Source=DESKTOP-T6A3DV8\SQLSERVER;Initial Catalog=CSEDatabase;Integrated Security=True;TrustServerCertificate=True";

        DataTable allSponsors = new DataTable();
        public frmMaintainSponsors()
        {
            InitializeComponent();
        }

        private void frmMaintainSponsors_Load(object sender, EventArgs e)
        {
            
            LoadSponsors(); 
            
        }
        private void LoadSponsors()
        {
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("GetSponsor", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    allSponsors.Clear();
                    da.Fill(allSponsors);

                    if (!allSponsors.Columns.Contains("FullName"))
                    {
                        allSponsors.Columns.Add("FullName", typeof(string));
                    }

                    foreach (DataRow row in allSponsors.Rows)
                    {
                        row["FullName"] = row["Sponsor_FirstName"].ToString() + " " + row["Sponsor_LastName"].ToString();
                    }

                    // Fill ComboBox
                    cbxSearchS.DataSource = allSponsors;
                    cbxSearchS.DisplayMember = "Sponsor_FirstName";
                    cbxSearchS.ValueMember = "Sponsor_ID";

                    cbxSearchS.SelectedIndex = -1;
                    cbxSearchS.Text = string.Empty;

                    // Fill DataGridView with all sponsors initially
                    dgvSponsors1.DataSource = allSponsors;
                }
            }
                    
        }

        private void cbxSearchS_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (cbxSearchS.SelectedValue != null && int.TryParse(cbxSearchS.SelectedValue.ToString(), out int sponsorID))
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.SPONSOR WHERE Sponsor_ID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", sponsorID);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvSponsors1.DataSource = dt;
                    }
                }
            }
            
        }

        private void cbxSearchS_TextChanged(object sender, EventArgs e)
        {
            
            string filterText = cbxSearchS.Text.Trim();

            if (string.IsNullOrEmpty(filterText))
            {
                dgvSponsors1.DataSource = allSponsors;  // show all if empty
            }
            else
            {
                DataView dv = new DataView(allSponsors);
                //dv.RowFilter = $"Sponsor_FirstName LIKE '%{filterText}%'";
                //dv.RowFilter = $"Sponsor_FirstName LIKE '%{filterText}%' OR Sponsor_LastName LIKE '%{filterText}%'";
                dv.RowFilter = $"Sponsor_FirstName LIKE '%{filterText}%' OR FullName LIKE '%{filterText}%'";
                dgvSponsors1.DataSource = dv;
            }
            

        }

        private void btnAddSponsor_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtNameAdd.Text) ||
                string.IsNullOrWhiteSpace(txtLastNameAdd.Text) ||
                string.IsNullOrWhiteSpace(txtEmailAdd.Text))
            {
                MessageBox.Show("Please fill in all fields before adding a sponsor.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO dbo.SPONSOR (Sponsor_FirstName, Sponsor_LastName, Sponsor_Email) VALUES (@fname, @lname, @mail)", conn))
                {
                    cmd.Parameters.AddWithValue("@fname", txtNameAdd.Text.Trim());
                    cmd.Parameters.AddWithValue("@lname", txtLastNameAdd.Text.Trim());
                    cmd.Parameters.AddWithValue("@mail", txtEmailAdd.Text.Trim());

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Sponsor has been added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh grids
                        LoadSponsorsAddTab();
                        LoadSponsors(); // Update first tab as well

                        // Clear textboxes
                        txtNameAdd.Clear();
                        txtLastNameAdd.Clear();
                        txtEmailAdd.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add sponsor. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void LoadSponsorsAddTab()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_Email FROM dbo.SPONSOR", conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAddSponsors.DataSource = dt;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblID_Click(object sender, EventArgs e)
        {

        }

        private void txtNameAdd_TextChanged(object sender, EventArgs e)
        {

        }
        
        
        //Design Gradients
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

            Rectangle rect = new Rectangle(0, 0, 1154, 644);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");  // deep navy/blue

            // Bottom: peach-pink (muted for dark mode)
            Color bottomColor = ColorTranslator.FromHtml("#C97B6A");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }

        }

        
        private void panelAddNewSponsors_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1154, 644);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");  // deep navy/blue

            // Bottom: peach-pink (muted for dark mode)
            Color bottomColor = ColorTranslator.FromHtml("#C97B6A");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelUpdateSponsors_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1154, 644);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");  // deep navy/blue

            // Bottom: peach-pink (muted for dark mode)
            Color bottomColor = ColorTranslator.FromHtml("#C97B6A");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelDeleteSponsors_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1154, 644);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");  // deep navy/blue

            // Bottom: peach-pink (muted for dark mode)
            Color bottomColor = ColorTranslator.FromHtml("#C97B6A");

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

        private void btnMaximise_Click(object sender, EventArgs e)
        {
            /*
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                panelLineChart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
            */
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
    

