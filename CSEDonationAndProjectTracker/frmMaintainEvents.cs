using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainEvents : Form
    {
        private readonly string constr = 

        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;TrustServerCertificate=False;";

        private readonly string conStr =
    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;TrustServerCertificate=False;";

        // 2️  Reusable objects (declare once, use many)

        private SqlConnection conn;
        private SqlCommand cmd;
        private SqlDataAdapter dataAdapter;
        private DataSet ds;
        public frmMaintainEvents()
        {
            InitializeComponent();
            loadTable();          // initial grid fill
            PopulateComboBox("");
            cbxViewSearch.DropDownStyle = ComboBoxStyle.DropDown; // allow typing
            cbxViewSearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbxViewSearch.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void PopulateComboBox(string filterText)
        {
            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query =
                    "SELECT DISTINCT Event_Name " +
                    "FROM dbo.EVENT " +
                    "WHERE Event_Name LIKE @SearchPattern " +
                    "ORDER BY Event_Name";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchPattern", "%" + filterText + "%");

                SqlDataReader reader = cmd.ExecuteReader();

                cbxViewSearch.Items.Clear();                 // clear old items
                while (reader.Read())
                    cbxViewSearch.Items.Add(reader["Event_Name"].ToString());

                reader.Close();
            }
        }

        private void FilterGrid()
        {
            using ( conn = new SqlConnection(conStr))
            {
               
                conn.Open();
                string query =
                    "SELECT Event_ID, Event_Name, Event_Date, Event_Description, Event_Attendance " +
                    "FROM dbo.EVENT " +
                    "WHERE Event_Name LIKE @SearchTerm";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchTerm", "%" + cbxViewSearch.Text.Trim() + "%");

                dataAdapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);

                dgvShowCurrent.DataSource = dt;
                

                
            }


        }

        private void loadTable()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT Event_ID, Event_Name, Event_Date, Event_Description,  Event_Attendance  FROM dbo.EVENT";
                cmd = new SqlCommand(query, conn);
                dataAdapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                dgvShowCurrent.DataSource = dt;
                dgvAdd.DataSource = dt;
                dgvUpdate.DataSource = dt;


            }
        }

        private void cbxViewSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterGrid();
        }

        private void cbxViewSearch_TextChanged(object sender, EventArgs e)
        {
            //PopulateComboBox(cbxViewSearch.Text);   
            FilterGrid();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtAddName.Text.Trim();
            DateTime date = dtpAddDate.Value.Date;
            string description = txtAddDesc.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Event Name is required.");
                return;
            }

            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                cmd = new SqlCommand("AddEvent", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EventName", name);
                cmd.Parameters.AddWithValue("@EventDate", date);
                cmd.Parameters.AddWithValue("@EventDescription", description);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Event added successfully.");
                    txtAddName.Clear();
                    txtAddDesc.Clear();
                    dtpAddDate.Value = DateTime.Today;

                    // refresh view & combo
                    FilterGrid();
                    PopulateComboBox("");
                }
                else
                {
                    MessageBox.Show("Failed to add event.");
                }
                loadTable();
            }
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            
            

                
        }

        private void cbxUpdateSearch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxUpdateSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
