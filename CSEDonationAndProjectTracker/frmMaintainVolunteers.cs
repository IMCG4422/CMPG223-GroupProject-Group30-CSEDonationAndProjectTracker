using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainVolunteers : Form
    {
        private readonly string constr  = @"Data Source=KENPACHI;Initial Catalog=CSEDatabase;Integrated Security=True;";
       //string constr = @"Data Source=KENPACHI;Initial Catalog = CSEDatabase; Integrated Security = True;Trust Server Certificate=False";
       SqlConnection conn;
       SqlDataAdapter Adapter;
       DataSet ds;
       //DataTable dt;
        SqlCommand cmd;
        public frmMaintainVolunteers()
        {
            InitializeComponent();
            LoadTable();
            PopulateComboBox("");
            cbxSearchVolunteers.SelectedIndexChanged += cbxSearchVolunteers_SelectedIndexChanged;
            cbxSearchVolunteers.TextChanged += cbxSearchVolunteers_TextChanged;
        }
        private void LoadTable()
        {
            using (conn = new SqlConnection(constr))
            {
                conn.Open();
                string query = @"SELECT * FROM dbo.VOLUNTEER";
                 
                 cmd = new SqlCommand(query, conn);
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
               // Adapter = new SqlDataAdapter(cmd);
                
                //Adapter.Fill(dt);

                dgvShowCurrentV.DataSource = dt;
                dgvAddV.DataSource = dt;
                dgvDeleteV.DataSource = dt;
                dgvUpdateV.DataSource = dt;

            }

        }
        private void PopulateComboBox(string filterText)
        {
           /* if (string.IsNullOrWhiteSpace(filterText) || filterText.Length < 2)
            {
                cbxSearchVolunteers.Items.Clear();
                return;
            }
           */
            using (SqlConnection conn = new SqlConnection(constr))
            {
                conn.Open();
                string query = "SELECT Volunteer_FirstName FROM dbo.VOLUNTEER WHERE Volunteer_FirstName LIKE @Search";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + filterText + "%");

                SqlDataReader reader = cmd.ExecuteReader();
                cbxSearchVolunteers.Items.Clear(); // Clear existing items
                while (reader.Read())
                {
                    cbxSearchVolunteers.Items.Add(reader["Volunteer_FirstName"].ToString()); // Add new item
                }
                reader.Close();

            }
        }
        private void FilterGrid()
        {
            using ( conn = new SqlConnection(constr))
            {
                conn.Open();
                string query =
                    "SELECT Volunteer_ID, Volunteer_FirstName, Volunteer_LastName, Volunteer_Email " +
                    "FROM dbo.VOLUNTEER " +
                    "WHERE Volunteer_FirstName LIKE @Search";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + cbxSearchVolunteers.Text.Trim() + "%");

                 //Adapter = new SqlDataAdapter(cmd);
                 DataTable dt = new DataTable();
                //Adapter.Fill(dt);
                dt.Load(cmd.ExecuteReader());

                dgvShowCurrentV.DataSource = dt;

            }
        }

        private void cbxSearchVolunteers_SelectedIndexChanged(object sender, EventArgs e)
        {

            //PopulateComboBox(cbxSearchVolunteers.Text);
            FilterGrid();

        }

        private void cbxSearchVolunteers_TextChanged(object sender, EventArgs e)
        {
            //PopulateComboBox(cbxSearchVolunteers.Text);
            FilterGrid();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string firstName = txtNameAdd.Text.Trim();
            string lastName = txtSurnameAdd.Text.Trim();
            string email = txtEmailAdd.Text.Trim();

            // Error Handling
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            using ( conn = new SqlConnection(constr))
            {
                try
                {
                    conn.Open();
                    cmd = new SqlCommand("AddVolunteer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.ExecuteNonQuery();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        label2.Text = "Volunteer added successfully.";
                        // Optionally clear the text boxes OR YOU CAN SAY refreshes the form
                        txtNameAdd.Clear();
                        txtSurnameAdd.Clear();
                        txtEmailAdd.Clear();
                    }
                    else
                    {
                        label2.Text = "Failed to add volunteer.";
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
