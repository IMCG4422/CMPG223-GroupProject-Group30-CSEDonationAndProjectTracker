using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    public partial class frmRequestReports : Form
    {
        public string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;Connect Timeout=30";

        public frmRequestReports()
        {
            InitializeComponent();
        }

        private string GetSortColumn()
        {
            if (rbnDT_asc.Checked || rbnDT_desc.Checked)
                return "dt.Type_Name";               // Donation Type
            else if (rbnEN_asc.Checked || rbnEN_desc.Checked)
                return "e.Event_Name";               // Event Name
            else if (rbnDate_asc.Checked || rbnDate_desc.Checked)
                return "d.Event_Date";
            else
                return "dt.Type_Name"; // default
        }

        private string GetSortOrder()
        {
            if (rbnDT_asc.Checked || rbnEN_asc.Checked || rbnDate_asc.Checked)
                return "ASC";
            else if (rbnDT_desc.Checked || rbnEN_desc.Checked || rbnDate_desc.Checked)
                return "DESC";
            else
                return "ASC"; // default
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboDonationTypes.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a donation type.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    string query = @"
                SELECT 
                    dt.Type_Name, 
                    e.Event_Name, 
                    e.Event_Date, 
                    v.Volunteer_FirstName + ' ' + v.Volunteer_LastName AS VolunteerName, 
                    d.Donation_Amount, 
                    d.Donation_Date
                FROM DONATION d
                JOIN DONATION_TYPE dt ON d.Type_ID = dt.Type_ID
                LEFT JOIN EVENT e ON d.Event_ID = e.Event_ID
                LEFT JOIN VOLUNTEER v ON d.Volunteer_ID = v.Volunteer_ID
                WHERE dt.Type_ID = @TypeID";

                    // Optional filters
                    if (cboEvents.SelectedIndex != -1)
                        query += " AND e.Event_ID = @EventID";

                    if (cboVolunteer.SelectedIndex != -1)
                        query += " AND v.Volunteer_ID = @VolunteerID";

                    if (chkFilterByDate.Checked) // only filter if box is ticked
                        query += " AND d.Donation_Date BETWEEN @StartDate AND @EndDate";

                    query += " ORDER BY " + GetSortColumn() + " " + GetSortOrder();

                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TypeID", cboDonationTypes.SelectedValue);

                    if (cboEvents.SelectedIndex != -1)
                        cmd.Parameters.AddWithValue("@EventID", cboEvents.SelectedValue);

                    if (cboVolunteer.SelectedIndex != -1)
                        cmd.Parameters.AddWithValue("@VolunteerID", cboVolunteer.SelectedValue);

                    if (chkFilterByDate.Checked)
                    {
                        cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value.Date);
                        cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1));
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvReport.DataSource = dt;

                    // Show how many rows came back
                    lblOutput.Text = "Rows returned: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message);
            }
        }



        private void frmRequestReports_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDonationTypes();
                LoadVolunteers();
                LoadEvents();

                // Set default dates for pickers
                dtpStartDate.Value = DateTime.Now.AddMonths(-6);
                dtpEndDate.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
            }
        }

        private void LoadDonationTypes()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT Type_ID, Type_Name FROM DONATION_TYPE";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboDonationTypes.DataSource = dt;
                cboDonationTypes.DisplayMember = "Type_Name";
                cboDonationTypes.ValueMember = "Type_ID";
                cboDonationTypes.SelectedIndex = -1;
            }
        }

        private void LoadVolunteers()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT Volunteer_ID, (Volunteer_FirstName + ' ' + Volunteer_LastName) AS VolunteerName FROM VOLUNTEER";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboVolunteer.DataSource = dt;
                cboVolunteer.DisplayMember = "VolunteerName";
                cboVolunteer.ValueMember = "Volunteer_ID";
                cboVolunteer.SelectedIndex = -1;
            }
        }

        private void LoadEvents()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT Event_ID, Event_Name FROM EVENT";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboEvents.DataSource = dt;
                cboEvents.DisplayMember = "Event_Name";
                cboEvents.ValueMember = "Event_ID";
                cboEvents.SelectedIndex = -1;
            }
        }
    }
}
