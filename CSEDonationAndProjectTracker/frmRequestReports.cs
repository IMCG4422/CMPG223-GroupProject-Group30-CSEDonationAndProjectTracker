using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    public partial class frmRequestReports : Form
    {
        public string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;Connect Timeout=30";
        SqlConnection conn;
        SqlDataAdapter adapt;
        SqlCommand cmd;
        DataSet ds;


        public frmRequestReports()
        {
            InitializeComponent();
        }

        private void frmRequestReports_Load(object sender, EventArgs e)
        {
            try
            {
                // Set default dates for pickers
                dtpStartDate.Value = DateTime.Now.AddMonths(-1);
                dtpEndDate.Value = DateTime.Now;

                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();

                    string query = "SELECT * FROM EVENT";
                    SqlDataAdapter adapt = new SqlDataAdapter(query, conn);

                    DataTable dt = new DataTable(); 
                    adapt.Fill(dt);

                    dgvReport.DataSource = dt; // bind directly
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
            }
        }

       
    }
}
