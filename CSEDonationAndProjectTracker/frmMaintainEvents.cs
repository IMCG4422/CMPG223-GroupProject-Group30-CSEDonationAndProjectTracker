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
        private readonly string conStr =
    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";


        // 2️  Reusable objects (declare once, use many)

        private SqlConnection conn;
        private SqlCommand cmd;
        private SqlDataAdapter dataAdapter;
        private DataSet ds;
        public frmMaintainEvents()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void PopulateComboBox(string filterText)
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query =
                    "SELECT DISTINCT Event_Name " +
                    "FROM dbo.EVENT " +
                    "WHERE Event_Name LIKE @SearchPattern " +
                    "ORDER BY Event_Name";

                SqlCommand cmd = new SqlCommand(query, conn);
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
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT EventID, Event_Name, Event_Date, Event_Description " +
        "FROM dbo.EVENT " +
        "WHERE Event_Name LIKE @SearchTerm ";

                cmd = new SqlCommand(query, conn);
                
                cmd.Parameters.AddWithValue("@SearchTerm", cbxViewSearch.Text.Trim());
                DataTable dt = new DataTable();

                dataAdapter = new SqlDataAdapter();
                ds = new DataSet();

                dataAdapter.SelectCommand = cmd;
                dataAdapter.Fill(ds, "dbo.EVENT");

                dgvShowCurrent.DataSource = ds;
                dgvShowCurrent.DataMember = "dbo.EVENT";

                //dt.Load(cmd.ExecuteReader());
                //dgvShowCurrent.DataSource = dt;

                //using (SqlDataAdapter da = new SqlDataAdapter("usp_Event_Search", conn))
                //cmd.CommandType = CommandType.StoredProcedure;
                //conn.Open();
            }


        }

        private void cbxViewSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterGrid();
        }

        private void cbxViewSearch_TextChanged(object sender, EventArgs e)
        {
            PopulateComboBox(cbxViewSearch.Text);   
            FilterGrid();
        }
    }
}
