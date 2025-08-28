using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainSponsors : Form
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Uko\Documents\GitHub\CSEDonationAndProjectTracker\CSEDonationAndProjectTracker\CSEDatabase.mdf;Integrated Security = True";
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
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Use the GetSponsor stored procedure
                    using (SqlCommand cmd = new SqlCommand("GetSponsor", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Fill DataGridView
                        dgvSponsors1.DataSource = dt;

                        // Fill ComboBox with formatted display
                        cbxSearchS.DataSource = dt;
                        cbxSearchS.DisplayMember = "Sponsor_FirstName"; // Show only first name initially
                        cbxSearchS.ValueMember = "Sponsor_ID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sponsors: " + ex.Message);
            }
        }

    }
}