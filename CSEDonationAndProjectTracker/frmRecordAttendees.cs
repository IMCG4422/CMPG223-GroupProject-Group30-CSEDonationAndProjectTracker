using System;
using System.Collections.Generic;
using System.ComponentModel;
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

    public partial class frmRecordAttendees : Form
    {
        SqlConnection conn;
        SqlDataAdapter adapter;
        String conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

        public String eventName = "";
        public DateTime eventDate;
        public int attendees;
        public frmRecordAttendees()
        {
            InitializeComponent();
        }

        private void frmRecordAttendees_Load(object sender, EventArgs e)
        {

        }

        private void btnRecord_Click(object sender, EventArgs e)
        {

            try
            {
                if (cbxName.SelectedItem != null)
                    eventName = cbxName.SelectedItem.ToString();
                else
                    throw new Exception("Please select an event name.");

                eventDate = dtpDate.Value;
                attendees = (int)nudNumber.Value;

                insertIntoEvents(eventName,eventDate,attendees);
                LoadAttendance();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void insertIntoEvents(string eventName, DateTime eventDate, int attendees)
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "INSERT INTO Event(EventName, EventDate, Attendees) VALUES (@eventName, @eventDate, @attendees)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@eventName", eventName);
                    cmd.Parameters.AddWithValue("@eventDate", eventDate);  
                    cmd.Parameters.AddWithValue("@attendees", attendees);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void LoadAttendance()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT * FROM Event";  // Or choose the columns you want
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvOutput.DataSource = dt; // Bind to your DataGridView
            }
        }
    }
}
