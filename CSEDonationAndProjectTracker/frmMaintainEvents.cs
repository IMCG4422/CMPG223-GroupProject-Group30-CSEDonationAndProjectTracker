using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainEvents : Form
    {
        //private readonly string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;TrustServerCertificate=False;";
        //private readonly string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;TrustServerCertificate=False;MultipleActiveResultSets=True;";
        //private readonly string conStr = @"Data Source=DANIEL-LAPTOP;Initial Catalog=CSEDatabase;Integrated Security=True";
        private static readonly string conStr = @"Data Source=MADISON;Initial Catalog=CSEDatabase;Integrated Security=True";


        private SqlConnection conn;
        private SqlCommand cmd;
        private SqlDataAdapter dataAdapter;
        private DataSet ds;
        public frmMaintainEvents()
        {
            InitializeComponent();
            
            loadTable();          
            PopulateComboBox("");
            



            
            cbxViewSearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            
            

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tabControl1.SelectedTab.Name)
            {
                case "tabCurrent":
                    //loadTable();
                    //PopulateComboBox("");
                    break;

                case "tbcAdd":
                    
                    break;

                case "tbcUpdate":
                    
                    PopulateUpdateComboBox("");
                    txtUpdateName.Clear();
                    txtUpdateDesc.Clear();
                    dtpUpdateDate.Value = DateTime.Today;
                    break;

                case "tbcDelete":
                    
                    PopulateDeleteComboBox("");
                    txtDeleteName.Clear();
                    txtDeleteDesc.Clear();
                    dtpDeleteDate.Value = DateTime.Today;
                    break;

                case "tbcAllocateVol":
                    PopulateVolunteerCombos();
                    loadVolunteerTable();
                    break;

                case "tbcAllocateDon":
                    PopulateDonationCombos();
                    loadDonationTable();
                    break;

                case "tbcRecordAtt":
                    populateRecordCombo();
                    break;
            }

        }

        

        private void PopulateDonationCombos()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();

                
                string queryE = "SELECT Event_ID, Event_Name FROM dbo.EVENT ORDER BY Event_Name";

                using (SqlCommand cmdE = new SqlCommand(queryE, conn))
                using (SqlDataReader readerE = cmdE.ExecuteReader())
                {
                    DataTable dtE = new DataTable();
                    dtE.Load(readerE);

                    cbxDonEvent.DataSource = dtE;
                    cbxDonEvent.DisplayMember = "Event_Name";
                    cbxDonEvent.ValueMember = "Event_ID";
                    cbxDonEvent.SelectedIndex = -1;
                } 

                
                string queryV = @"SELECT Type_ID, Type_Description FROM DONATION_TYPE ORDER BY Type_Description";

                using (SqlCommand cmdV = new SqlCommand(queryV, conn))
                using (SqlDataReader readerV = cmdV.ExecuteReader())
                {
                    DataTable dtV = new DataTable();
                    dtV.Load(readerV);

                    cbxDonType.DataSource = dtV;
                    cbxDonType.DisplayMember = "Type_Description";
                    cbxDonType.ValueMember = "Type_ID";
                    cbxDonType.SelectedIndex = -1;
                } 
            }
            


        }

        private void PopulateVolunteerCombos()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();

                
                string queryE = "SELECT Event_ID, Event_Name FROM dbo.EVENT ORDER BY Event_Name";

                using (SqlCommand cmdE = new SqlCommand(queryE, conn))
                using (SqlDataReader readerE = cmdE.ExecuteReader())
                {
                    DataTable dtE = new DataTable();
                    dtE.Load(readerE);

                    cbxVolEvent.DataSource = dtE;
                    cbxVolEvent.DisplayMember = "Event_Name";
                    cbxVolEvent.ValueMember = "Event_ID";
                    cbxVolEvent.SelectedIndex = -1;
                } // readerE is disposed here

                
                string queryV = @"
            SELECT Volunteer_ID, 
                   Volunteer_FirstName + ' ' + Volunteer_LastName AS FullName
            FROM VOLUNTEER 
            ORDER BY Volunteer_LastName, Volunteer_FirstName";

                using (SqlCommand cmdV = new SqlCommand(queryV, conn))
                using (SqlDataReader readerV = cmdV.ExecuteReader())
                {
                    DataTable dtV = new DataTable();
                    dtV.Load(readerV);

                    cbxVolFName.DataSource = dtV;
                    cbxVolFName.DisplayMember = "FullName";
                    cbxVolFName.ValueMember = "Volunteer_ID";
                    cbxVolFName.SelectedIndex = -1;
                } 
            }
        }

        private void populateRecordCombo()
        {
            
            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query =
                    "SELECT Event_ID, Event_Name " +
                    "FROM dbo.EVENT " +
                    "ORDER BY Event_Name";
                cmd = new SqlCommand(query, conn);
                
                DataTable dt = new DataTable();
                
                dt.Load(new SqlCommand(query, conn).ExecuteReader());
                cbxRecordAtt.DisplayMember = "Event_Name";
                cbxRecordAtt.ValueMember = "Event_ID";
                cbxRecordAtt.DataSource = dt;
                cbxRecordAtt.SelectedIndex = -1;
            }
            
        }

        private void PopulateDeleteComboBox(string filterText)
        {
            
            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT Event_ID, Event_Name " +
                       "FROM dbo.EVENT " +
                       "WHERE Event_Name LIKE @SearchPattern " +
                       "ORDER BY Event_Name";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchPattern", "%" + filterText + "%");

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                cbxDeleteSearch.DataSource = dt;
                cbxDeleteSearch.DisplayMember = "Event_Name";
                cbxDeleteSearch.ValueMember = "Event_ID";
                cbxDeleteSearch.SelectedIndex = -1;
            }
            
        }

        private void PopulateUpdateComboBox(string filterText)
        {
            
            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT Event_ID, Event_Name FROM dbo.EVENT " +
                               "WHERE Event_Name LIKE @SearchPattern " +
                               "ORDER BY Event_Name";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchPattern", "%" + filterText + "%");

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                cbxUpdateSearch.DataSource = dt;
                cbxUpdateSearch.DisplayMember = "Event_Name";
                cbxUpdateSearch.ValueMember = "Event_ID";
                cbxUpdateSearch.SelectedIndex = -1;
            }
            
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


        private void FilterGrid(ComboBox searchBox, DataGridView targetGrid)
        {
            
            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query;

                if (string.IsNullOrWhiteSpace(searchBox.Text))
                {
                    
                    query = "SELECT Event_ID, Event_Name, Event_Date, Event_Description, Event_Attendance FROM dbo.EVENT";
                    cmd = new SqlCommand(query, conn);
                }
                else
                {
                    query = "SELECT Event_ID, Event_Name, Event_Date, Event_Description, Event_Attendance " +
                            "FROM dbo.EVENT WHERE Event_Name LIKE @SearchTerm";
                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchBox.Text.Trim() + "%");
                }

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                targetGrid.DataSource = dt;
            }
            
        }

        private void filterDonationGrid(ComboBox searchBox, DataGridView targetGrid)
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query;

                if (string.IsNullOrWhiteSpace(searchBox.Text))
                {
                    query = @"
                SELECT 
                    e.Event_ID,
                    e.Event_Name,
                    ISNULL(dt.Type_Name, 'No Donation') AS Type_Name,
                    ISNULL(ed.Qty_Allocated, 0) AS Qty_Allocated
                FROM dbo.EVENT e
                LEFT JOIN EVENT_DONATION ed ON e.Event_ID = ed.Event_ID
                LEFT JOIN DONATION_TYPE dt ON dt.Type_ID = ed.Type_ID
                ORDER BY e.Event_Name";
                }
                else
                {
                    query = @"
                SELECT 
                    e.Event_ID,
                    e.Event_Name,
                    ISNULL(dt.Type_Name, 'No Donation') AS Type_Name,
                    ISNULL(ed.Qty_Allocated, 0) AS Qty_Allocated
                FROM dbo.EVENT e
                LEFT JOIN EVENT_DONATION ed ON e.Event_ID = ed.Event_ID
                LEFT JOIN DONATION_TYPE dt ON dt.Type_ID = ed.Type_ID
                WHERE e.Event_Name LIKE @SearchTerm
                ORDER BY e.Event_Name";

                }

                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrWhiteSpace(searchBox.Text))
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchBox.Text.Trim() + "%");

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                targetGrid.DataSource = dt;
            }

        }

        private void filterVolunteerGrid(ComboBox searchBox, DataGridView targetGrid)
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query;

                if (string.IsNullOrWhiteSpace(searchBox.Text))
                {
                    query = @"
                SELECT 
                    e.Event_ID,
                    e.Event_Name,
                    ISNULL(v.Volunteer_FirstName + ' ' + v.Volunteer_LastName, 'No Volunteer') AS 'Volunteer Full Name',
                    ISNULL(ev.Hrs_Volunteered, 0) AS Hrs_Volunteered
                FROM dbo.EVENT e
                LEFT JOIN EVENT_VOLUNTEER ev ON e.Event_ID = ev.Event_ID
                LEFT JOIN VOLUNTEER v ON v.Volunteer_ID = ev.Volunteer_ID
                ORDER BY e.Event_Name";
                }
                else
                {
                    query = @"
                SELECT 
                    e.Event_ID,
                    e.Event_Name,
                    ISNULL(v.Volunteer_FirstName + ' ' + v.Volunteer_LastName, 'No Volunteer') AS 'Volunteer Full Name',
                    ISNULL(ev.Hrs_Volunteered, 0) AS Hrs_Volunteered
                FROM dbo.EVENT e
                LEFT JOIN EVENT_VOLUNTEER ev ON e.Event_ID = ev.Event_ID
                LEFT JOIN VOLUNTEER v ON v.Volunteer_ID = ev.Volunteer_ID
                WHERE e.Event_Name LIKE @SearchTerm
                ORDER BY e.Event_Name";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrWhiteSpace(searchBox.Text))
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchBox.Text.Trim() + "%");

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                targetGrid.DataSource = dt;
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
                dgvDelete.DataSource = dt;
                dgvRecordAtt.DataSource = dt;
            }
            
        }

        private void loadDonationTable()
        {


            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = @"
            SELECT 
                e.Event_ID,
                e.Event_Name,
                ISNULL(dt.Type_Name, 'No Donation') AS Type_Name,
                ISNULL(ed.Qty_Allocated, 0) AS Qty_Allocated
            FROM dbo.EVENT e
            LEFT JOIN EVENT_DONATION ed ON e.Event_ID = ed.Event_ID
            LEFT JOIN DONATION_TYPE dt ON dt.Type_ID = ed.Type_ID
            ORDER BY e.Event_Name";

                SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                dgvAllocateDon.DataSource = dt;
            }
            

        }

        private void loadVolunteerTable()
        {


            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = @"
            SELECT 
                e.Event_ID,
                e.Event_Name,
                ISNULL(v.Volunteer_FirstName + ' ' + v.Volunteer_LastName, 'No Volunteer') AS 'Volunteer Full Name',
                ISNULL(ev.Hrs_Volunteered, 0) AS Hrs_Volunteered
            FROM dbo.EVENT e
            LEFT JOIN EVENT_VOLUNTEER ev ON e.Event_ID = ev.Event_ID
            LEFT JOIN VOLUNTEER v ON v.Volunteer_ID = ev.Volunteer_ID
            ORDER BY e.Event_Name";

                SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                dgvAllocateVol.DataSource = dt;
            }
          
        }




        private void cbxViewSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            FilterGrid(cbxViewSearch, dgvShowCurrent);
            
        }

        private void cbxViewSearch_TextChanged(object sender, EventArgs e)
        {
            
            //PopulateComboBox(cbxViewSearch.Text);   
            FilterGrid(cbxViewSearch, dgvShowCurrent);
            
        }

        private void cbxUpdateSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            FilterGrid(cbxUpdateSearch, dgvUpdate);

            if (cbxUpdateSearch.SelectedItem == null)
                return;

            DataRowView drv = cbxUpdateSearch.SelectedItem as DataRowView;
            if (drv == null)
                return;

            int eventId = Convert.ToInt32(drv["Event_ID"]);

            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT Event_Name, Event_Date, Event_Description " +
                               "FROM dbo.EVENT WHERE Event_ID = @EventID";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EventID", eventId);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtUpdateName.Text = reader["Event_Name"].ToString();
                    txtUpdateDesc.Text = reader["Event_Description"].ToString();

                    if (reader["Event_Date"] != DBNull.Value)
                        dtpUpdateDate.Value = Convert.ToDateTime(reader["Event_Date"]);
                }
                reader.Close();
            }
            
        }

        private void cbxUpdateSearch_TextChanged(object sender, EventArgs e)
        {
            
            FilterGrid(cbxUpdateSearch, dgvUpdate);
            
        }

        private void cbxRecordAtt_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            FilterGrid(cbxRecordAtt, dgvRecordAtt);
            
        }

        private void cbxRecordAtt_TextChanged(object sender, EventArgs e)
        {
            
            FilterGrid(cbxRecordAtt, dgvRecordAtt);
            
        }

        private void cbxDeleteSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            FilterGrid(cbxDeleteSearch, dgvDelete);

            if (cbxDeleteSearch.SelectedItem == null)
                return;

            
            DataRowView drv = cbxDeleteSearch.SelectedItem as DataRowView;
            if (drv == null)
                return;

            int eventId = Convert.ToInt32(drv["Event_ID"]);

            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT Event_Name, Event_Date, Event_Description " +
                               "FROM dbo.EVENT " +
                               "WHERE Event_ID = @EventID";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EventID", eventId);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtDeleteName.Text = reader["Event_Name"].ToString();
                    
                    txtDeleteDesc.Text = reader["Event_Description"].ToString();
                    if (reader["Event_Date"] != DBNull.Value)
                    {
                        DateTime eventDate = Convert.ToDateTime(reader["Event_Date"]);
                        dtpDeleteDate.Value = eventDate;
                    }

                }
                reader.Close();
            }
            
        }

        private void cbxDeleteSearch_TextChanged(object sender, EventArgs e)
        {
            
            FilterGrid(cbxDeleteSearch, dgvDelete);
            
        }




        private void dgvUpdate_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex < 0) return;               
            DataGridViewRow row = dgvUpdate.Rows[e.RowIndex];

            int id = Convert.ToInt32(row.Cells["Event_ID"].Value);
            string name = row.Cells["Event_Name"].Value.ToString();
            DateTime date = Convert.ToDateTime(row.Cells["Event_Date"].Value);
            string desc = row.Cells["Event_Description"].Value.ToString();

            cbxUpdateSearch.SelectedValue = id;       
            txtUpdateName.Text = name;
            dtpUpdateDate.Value = date;
            txtUpdateDesc.Text = desc;
            
        }

        private void dgvDelete_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvDelete.Rows[e.RowIndex];

            int id = Convert.ToInt32(row.Cells["Event_ID"].Value);
            string name = row.Cells["Event_Name"].Value.ToString();
            DateTime date = Convert.ToDateTime(row.Cells["Event_Date"].Value);
            string desc = row.Cells["Event_Description"].Value.ToString();

            cbxDeleteSearch.SelectedValue = id;       
            txtDeleteName.Text = name;
            dtpDeleteDate.Value = date;
            txtDeleteDesc.Text = desc;
            
        }

        private void dgvRecordAtt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex < 0) return;                 
            DataGridViewRow row = dgvRecordAtt.Rows[e.RowIndex];

            int eventId = Convert.ToInt32(row.Cells["Event_ID"].Value);
            string name = row.Cells["Event_Name"].Value?.ToString() ?? "";
            int attendees = Convert.ToInt32(row.Cells["Event_Attendance"].Value);

            
            cbxRecordAtt.SelectedValue = eventId;
            nudRecordAtt.Value = attendees;
            
        }

        private void dgvAllocateDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvAllocateDon.Rows[e.RowIndex];

            if (row.Cells["Event_ID"].Value == null) return;
            int eventId = Convert.ToInt32(row.Cells["Event_ID"].Value);

            // Auto-select the event in the top combo
            cbxDonEvent.SelectedValue = eventId;




        }
        private void dgvAllocateVol_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvAllocateVol.Rows[e.RowIndex];

            if (row.Cells["Event_ID"].Value == null) return;
            int eventId = Convert.ToInt32(row.Cells["Event_ID"].Value);

            // Auto-select the event in the top combo
            cbxVolEvent.SelectedValue = eventId;

        }

        private void dgvShowCurrent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void panelCurrentEvents_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: Olive green
            Color bottomColor = ColorTranslator.FromHtml("#556B2F");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelAddNewEvent_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: Olive green
            Color bottomColor = ColorTranslator.FromHtml("#556B2F");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelUpdateEvent_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: Olive green
            Color bottomColor = ColorTranslator.FromHtml("#556B2F");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelDeleteEvent_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: Olive green
            Color bottomColor = ColorTranslator.FromHtml("#556B2F");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelAllocateVolunteerToAnEvent_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: Olive green
            Color bottomColor = ColorTranslator.FromHtml("#556B2F");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelAllocateDonationsToAnEvent_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: Olive green
            Color bottomColor = ColorTranslator.FromHtml("#556B2F");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelRecordNumberOfAttendees_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: Olive green
            Color bottomColor = ColorTranslator.FromHtml("#556B2F");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void btnAllocateVol_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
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
                    MessageBox.Show("Event has been added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtAddName.Clear();
                    txtAddDesc.Clear();
                    dtpAddDate.Value = DateTime.Today;


                    PopulateComboBox("");
                    populateRecordCombo();
                    PopulateDeleteComboBox("");
                    PopulateUpdateComboBox("");
                }
                else
                {
                    MessageBox.Show("Failed to add event.");
                }
                loadTable();
            }

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

            if (cbxUpdateSearch.SelectedItem == null)
            {
                MessageBox.Show("Select an event to update.");
                return;
            }

            DataRowView drv = cbxUpdateSearch.SelectedItem as DataRowView;
            if (drv == null) return;

            int eventId = Convert.ToInt32(drv["Event_ID"]);
            string name = txtUpdateName.Text.Trim();
            DateTime date = dtpUpdateDate.Value.Date;
            string description = txtUpdateDesc.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Event Name cannot be empty.");
                return;
            }

            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                cmd = new SqlCommand("UpdateEvent", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EventID", eventId);
                cmd.Parameters.AddWithValue("@EventName", name);
                cmd.Parameters.AddWithValue("@EventDate", date);
                cmd.Parameters.AddWithValue("@EventDescription", description);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Event has been updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadTable();                 // refresh all grids
                                                 // refresh combo
                    PopulateComboBox("");
                    populateRecordCombo();
                    PopulateDeleteComboBox("");
                    PopulateUpdateComboBox("");
                }
                else
                {
                    MessageBox.Show("Failed to update event.");
                }
            }

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            
            if (cbxDeleteSearch.SelectedItem == null)
            {
                MessageBox.Show("Please select an event to delete.");
                return;
            }

            string eventName = txtDeleteName.Text.Trim();
            int eventId = Convert.ToInt32(cbxDeleteSearch.SelectedValue);

            // Confirmation dialog
            var result = MessageBox.Show(
                $"Are you sure you want to delete the event '{eventName}'?\n\n" +
                "This will also remove all related donations, volunteers, and attendance records.",
                "Confirm Delete",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning);

            if (result == DialogResult.OK)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(conStr))
                    using (SqlCommand cmd = new SqlCommand("DeleteEvent", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EventID", eventId);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Event deleted successfully (including related records).");

                            // Refresh UI
                            PopulateDeleteComboBox("");
                            PopulateComboBox("");
                            populateRecordCombo();
                            PopulateUpdateComboBox("");
                            txtDeleteName.Clear();
                            txtDeleteDesc.Clear();
                            dtpDeleteDate.Value = DateTime.Today;
                            loadTable();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete event.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "An error occurred while deleting the event:\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }

        }

        private void pictureBox9_Click_1(object sender, EventArgs e)
        {
            if (cbxRecordAtt.SelectedItem == null) { MessageBox.Show("Select an event."); return; }

            int eventId = (int)cbxRecordAtt.SelectedValue;
            int attendees = (int)nudRecordAtt.Value;

            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string sql = "UPDATE dbo.EVENT SET Event_Attendance = @Att WHERE Event_ID = @ID";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Att", attendees);
                cmd.Parameters.AddWithValue("@ID", eventId);
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Attendance recorded.");
                    nudRecordAtt.Value = 0;
                    loadTable();

                }
                else
                {
                    MessageBox.Show("Failed to record.");
                }
            }

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (cbxVolEvent.SelectedItem == null || cbxVolFName.SelectedItem == null)
            {
                MessageBox.Show("Select event and volunteer.");
                return;
            }

            int eventId = (int)cbxVolEvent.SelectedValue;
            int volunteer = (int)cbxVolFName.SelectedValue;
            
            string text = txtHoursVol.Text.Trim();

            if (!float.TryParse(text, out float hrsVolunteered) || hrsVolunteered < 0)
            {
                MessageBox.Show("Please enter a valid, non-negative number for Hours Volunteered.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoursVol.Focus();
                return;
            }

            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string sql = "MERGE EVENT_VOLUNTEER AS T " +
                             "USING (VALUES (@EventID, @VolunteerID, @HrsVolunteered)) " +
                             "AS S(Event_ID, Volunteer_ID, Hrs_Volunteered) " +
                             "ON (T.Event_ID = S.Event_ID AND T.Volunteer_ID = S.Volunteer_ID) " +
                             "WHEN NOT MATCHED THEN INSERT (Event_ID, Volunteer_ID, Hrs_Volunteered) " +
                             "VALUES (S.Event_ID, S.Volunteer_ID, S.Hrs_Volunteered);";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@EventID", eventId);
                cmd.Parameters.AddWithValue("@VolunteerID", volunteer);
                cmd.Parameters.AddWithValue("@HrsVolunteered", hrsVolunteered);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Volunteer assigned.");
            loadVolunteerTable();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

            if (cbxDonEvent.SelectedItem == null || cbxDonType.SelectedItem == null)
            {
                MessageBox.Show("Select event and donation type.");
                return;
            }

            int eventId = (int)cbxDonEvent.SelectedValue;
            int typeId = (int)cbxDonType.SelectedValue;
            int qty = (int)nupAllocateDon.Value;          // <-- use the up-down

            if (qty < 0)
            {
                MessageBox.Show("Quantity cannot be negative.", "Invalid Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string sql =
                    "MERGE EVENT_DONATION AS T " +
                    "USING (VALUES (@EventID, @TypeID, @Qty)) " +
                    "AS S(Event_ID, Type_ID, Qty_Allocated) " +
                    "ON (T.Event_ID = S.Event_ID AND T.Type_ID = S.Type_ID) " +
                    "WHEN MATCHED THEN " +
                    "    UPDATE SET Qty_Allocated = S.Qty_Allocated " +
                    "WHEN NOT MATCHED THEN " +
                    "    INSERT (Event_ID, Type_ID, Qty_Allocated) " +
                    "    VALUES (S.Event_ID, S.Type_ID, S.Qty_Allocated);";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@EventID", eventId);
                cmd.Parameters.AddWithValue("@TypeID", typeId);
                cmd.Parameters.AddWithValue("@Qty", qty);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Donation assigned / updated.");
            loadDonationTable();

           
        }

        private void cbxDonEvent_TextChanged(object sender, EventArgs e)
        {
            filterDonationGrid(cbxDonEvent, dgvAllocateDon);
        }

        private void cbxVolEvent_TextChanged(object sender, EventArgs e)
        {
            filterVolunteerGrid(cbxVolEvent, dgvAllocateVol);
        }

        private void btnMinimise_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            //Application.Exit();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnReturnCE_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnANE_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnRNA_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnAVE_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnADE_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnUE_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
