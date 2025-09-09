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
        //private static readonly string conStr = @"Data Source=DANIEL-LAPTOP;Initial Catalog=CSEDatabase;Integrated Security=True";
        //private static readonly string conStr = @"Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        private static readonly string conStr = @"Data Source=MADISON;Initial Catalog=CSEDatabase;Integrated Security=True";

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
                    dgvReceive.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnReceivedD_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbxDonType.Text.Trim()) || string.IsNullOrEmpty(cbxSpons.Text.Trim()) || (int)nudQtyDon.Value <= 0)//Checks is fields are empty or if quantity is less than or equal to 0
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
                        SET Qty_Stored = Qty_Stored + @qtyReceived
                        WHERE Type_ID = @typeId;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // values come from the combo boxes you populated earlier
                        cmd.Parameters.AddWithValue("@sponsorId", (int)cbxSpons.SelectedValue);
                        cmd.Parameters.AddWithValue("@typeId", (int)cbxDonType.SelectedValue);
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
            cbxDonType.Text = "";
            cbxSpons.Text = "";
            nudQtyDon.Value = 0;

            LoadData(); // Refresh the DataGridView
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
                cbxDonType.DisplayMember = "Type_Name";
                cbxDonType.ValueMember = "Type_ID";
                cbxDonType.DataSource = dt;

                // optional – blank row at top
                cbxDonType.SelectedIndex = -1;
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

                cbxSpons.DisplayMember = "FullName";   // what the user sees
                cbxSpons.ValueMember = "Sponsor_ID"; // what you use in code
                cbxSpons.DataSource = dt;

                // keep box empty until user picks
                cbxSpons.SelectedIndex = -1;
            }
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
            /*
            try
            {
                PopulateDonationTypes();
                PopulateSponsors();
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            */
        }

        /*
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
        */
        
    }
}
