using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    public partial class frmReceiveDonations : Form
    {
        string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase1;Integrated Security=True";
        
        public frmReceiveDonations()
        {
            InitializeComponent();
            LoadData();
            LoadDonationTypes();
            cbxType.SelectedIndex = -1;
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                try
                {
                    con.Open();
                    string query = @"SELECT  
                                    s.Sponsor_ID,
                                    s.Sponsor_FirstName,
                                    s.Sponsor_LastName,
                                    dt.Type_ID,
                                    dt.Type_Name,
                                    sd.Qty_Received,
                                    sd.Date_Received
                                    FROM SPONSOR AS s
                                    JOIN SPONSOR_DONATION AS sd ON sd.Sponsor_ID = s.Sponsor_ID
                                    JOIN DONATION_TYPE    AS dt ON dt.Type_ID    = sd.Type_ID;";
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
            string donationType = cbxType.Text.Trim();
            string sponsor = cbxSponsor.Text.Trim();
            DateTime date = dtpDateRecieved.Value;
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
                    string query =
                        @"IF NOT EXISTS (SELECT 1
                         FROM SPONSOR
                         WHERE Sponsor_FirstName = @sponsorF
                         AND Sponsor_LastName  = @sponsorL)
                         INSERT INTO SPONSOR (Sponsor_FirstName, Sponsor_LastName)
                         VALUES (@sponsorF, @sponsorL);

                          DECLARE @sponsorId INT = (SELECT Sponsor_ID
                          FROM SPONSOR
                          WHERE Sponsor_FirstName = @sponsorF
                          AND Sponsor_LastName  = @sponsorL);

                         IF NOT EXISTS (SELECT 1
                         FROM DONATION_TYPE
                         WHERE Type_Name = @donationType)
                         INSERT INTO DONATION_TYPE (Type_Name, qty_stored)
                         VALUES (@donationType, 0);          

                         DECLARE @typeId INT = (SELECT Type_ID
                         FROM DONATION_TYPE
                         WHERE Type_Name = @donationType);

                         INSERT INTO SPONSOR_DONATION (Sponsor_ID, Type_ID, Qty_Received, Date_Received)
                         VALUES (@sponsorId, @typeId, @qtyReceived, @dateReceived)

                         UPDATE DONATION_TYPE
                         SET    qty_stored = qty_stored + @qtyReceived
                        WHERE  Type_ID    = @typeId;";


                        //"INSERT INTO DONATION_TYPE AND SPONSOR_DONATION AND SPONSOR(Type_Name, Qty_Recieved, Date_Recieved, Sponsor_FirstName, Sponsor_LastName) VALUES (@donationType, @qtyReceived,@dateRecieved, @sponsorF,@sponsorL)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@donationType", donationType);
                        cmd.Parameters.AddWithValue("@sponsorL", sponsorL);
                        cmd.Parameters.AddWithValue("@sponsorF", sponsorF);
                        cmd.Parameters.AddWithValue("@dateReceived", date);
                        cmd.Parameters.AddWithValue("@qtyReceived", quantity);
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
            //cbxType.Clear();
            txtFSponsor.Clear();
            nudQtyDon.Value = 0;

            LoadData(); // Refresh the DataGridView
        }

        private void txtType_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoadDonationTypes()
        {
            const string sql = "SELECT Type_ID, Type_Name FROM DONATION_TYPE ORDER BY Type_Name;";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                // display the name, but keep the ID as ValueMember
                cbxType.DisplayMember = "Type_Name";
                cbxType.ValueMember = "Type_ID";
                cbxType.DataSource = dt;

                // optional – blank row at top
                // cbxType.SelectedIndex = -1;
            }
        }
    }
}
