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
            LoadSponsors();
            
        }

        private void LoadData()
        {
            //Loadads the datagridview
            using (SqlConnection con = new SqlConnection(conStr))
            {
                try
                {
                    con.Open();
                    string query = @"SELECT  
                                    s.Sponsor_ID,
                                    s.Sponsor_FirstName,
                                    s.Sponsor_LastName,
                                    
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
            

            if (string.IsNullOrEmpty(cbxType.Text.Trim()) || string.IsNullOrEmpty(cbxSponsor.Text.Trim()) || (int)nudQtyDon.Value <= 0)//Checks is fields are empty or if quantity is less than or equal to 0
            {
                MessageBox.Show("Please enter all fields and a quantity greater than 0.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //For inserting donations to the database
            using (SqlConnection con = new SqlConnection(conStr))
{
                try
                {
                    con.Open();

                    const string query =
                        @"INSERT INTO SPONSOR_DONATION (Sponsor_ID, Type_ID, Qty_Received, Date_Received)
                        VALUES (@sponsorId, @typeId, @qtyReceived, @dateReceived);

                        UPDATE DONATION_TYPE
                        SET qty_stored = qty_stored + @qtyReceived
                        WHERE Type_ID = @typeId;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // values come from the combo boxes you populated earlier
                        cmd.Parameters.AddWithValue("@sponsorId", (int)cbxSponsor.SelectedValue);
                        cmd.Parameters.AddWithValue("@typeId", (int)cbxType.SelectedValue);
                        cmd.Parameters.AddWithValue("@qtyReceived", int.Parse(nudQtyDon.Text)); 
                        cmd.Parameters.AddWithValue("@dateReceived", dtpDateRecieved.Value.Date);  

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Donation saved.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding donation: " + ex.Message,
                                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // Clear fields after adding
            cbxType.Text = "";
            cbxSponsor.Text = "";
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
                cbxType.SelectedIndex = -1;
            }
        }
        private void LoadSponsors()
        {
            const string sql =
                "SELECT Sponsor_ID, " +
                       "Sponsor_FirstName + ' ' + Sponsor_LastName AS FullName " +
                "FROM   SPONSOR " +
                "ORDER  BY Sponsor_LastName, Sponsor_FirstName;";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbxSponsor.DisplayMember = "FullName";   // what the user sees
                cbxSponsor.ValueMember = "Sponsor_ID"; // what you use in code
                cbxSponsor.DataSource = dt;

                // keep box empty until user picks
                cbxSponsor.SelectedIndex = -1;
            }
        }
    }
}
