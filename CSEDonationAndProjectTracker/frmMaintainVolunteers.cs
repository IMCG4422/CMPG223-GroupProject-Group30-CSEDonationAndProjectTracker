using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainVolunteers : Form
    {
        string constr = @"Data Source=KENPACHI;Initial Catalog=CSEDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";
        SqlConnection conn;
        SqlDataAdapter Adapter;
        DataSet ds;
        public frmMaintainVolunteers()
        {
            InitializeComponent();
        }
        private void PopulateComboBox(string filterText)
        {
            if (string.IsNullOrWhiteSpace(filterText) || filterText.Length < 2)
            {
                cbxSearchVolunteers.Items.Clear();
                return;
            }
            using (SqlConnection conn = new SqlConnection(constr))
            {
                conn.Open();
                string query = "SELECT Volunteer_FirstName FROM dbo.VOLUNTEER WHERE Volunteer_FirstName LIKE @Search";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + filterText + "%");

                SqlDataReader reader = cmd.ExecuteReader();
                cbxSearchVolunteers.Items.Clear(); // Clear existing items
                while (reader.Read())
                {
                    cbxSearchVolunteers.Items.Add(reader["Volunteer_FirstName"].ToString()); // Add new item
                }
                reader.Close();
                Adapter = new SqlDataAdapter();
                ds =new DataSet();
                Adapter.SelectCommand = cmd;
                Adapter.Fill(ds, "dbo.VOLUNTEER");
                dgvShowCurrentV.DataSource = ds;
                dgvShowCurrentV.DataMember = "dbo.VOLUNTEER";
            }
        }

        private void cbxSearchVolunteers_SelectedIndexChanged(object sender, EventArgs e)
        {

            //PopulateComboBox(cbxSearchVolunteers.Text);

        }

        private void cbxSearchVolunteers_TextChanged(object sender, EventArgs e)
        {
            PopulateComboBox(cbxSearchVolunteers.Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string firstName = txtNameAdd.Text;
            string lastName = txtSurnameAdd.Text;
            string email = txtEmailAdd.Text;

            // Error Handling
            if (firstName =="" || lastName == "" || email =="")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(constr))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("AddVolunteer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@Email", email);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Volunteer added successfully.");
                        // Optionally clear the text boxes OR YOU CAN SAY refreshes the form
                        txtNameAdd.Clear();
                        txtSurnameAdd.Clear();
                        txtEmailAdd.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add volunteer.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
