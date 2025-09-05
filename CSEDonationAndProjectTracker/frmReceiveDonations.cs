using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CSEDonationAndProjectTracker
{
    public partial class frmReceiveDonations : Form
    {
        string conStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
        
        public frmReceiveDonations()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                try
                {
                    con.Open();
                    string query = "SELECT DonationType, Sponsor, QuantityReceived FROM Donations";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRecieve.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnReceivedD_Click(object sender, EventArgs e)
        {
            string donationType = txtType.Text.Trim();
            string sponsor = txtSponsor.Text.Trim();
            int quantity = (int)nudQtyDon.Value;

            if (string.IsNullOrEmpty(donationType) || string.IsNullOrEmpty(sponsor) || quantity <= 0)
            {
                MessageBox.Show("Please enter all fields and a quantity greater than 0.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(conStr))
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO DONATION_TYPE AND SPONSOR_DONATION (Type_Name, Qty_Recieved, Qty_Stored) VALUES (@DonationType, @Sponsor, @QuantityReceived)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@DonationType", donationType);
                        cmd.Parameters.AddWithValue("@Sponsor", sponsor);
                        cmd.Parameters.AddWithValue("@QuantityReceived", quantity);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding donation: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Optionally clear fields after adding
            txtType.Clear();
            txtSponsor.Clear();
            nudQtyDon.Value = 0;

            LoadData(); // Refresh the DataGridView
        }
    }
}
