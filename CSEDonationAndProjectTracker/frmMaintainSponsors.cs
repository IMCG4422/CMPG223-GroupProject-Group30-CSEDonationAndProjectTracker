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
using System.Drawing.Drawing2D;
using System.Linq.Expressions;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainSponsors : Form
    {
        //private static readonly string conStr = @"Data Source=DESKTOP-T6A3DV8\SQLSERVER;Initial Catalog=CSEDatabase;Integrated Security=True;TrustServerCertificate=True";
        //private static readonly string conStr = @"Data Source=DANIEL-LAPTOP;Initial Catalog=CSEDatabase;Integrated Security=True";
        private static readonly string conStr = @"Data Source=MADISON;Initial Catalog=CSEDatabase;Integrated Security=True";

        DataTable allSponsors = new DataTable();
        DataTable deleteSponsors = new DataTable();
        DataTable updateSponsors = new DataTable();

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }


        public frmMaintainSponsors()
        {
            InitializeComponent();
        }

        private void frmMaintainSponsors_Load(object sender, EventArgs e)
        {
            dgvUpdateV.CellClick += dgvUpdateV_CellClick;
            cbxDeleteSponsor.TextChanged += cbxDeleteSponsor_TextChanged;
            cbxDeleteSponsor.SelectedIndexChanged += cbxDeleteSponsor_SelectedIndexChanged;
            LoadSponsors();
            LoadDeleteTab();
            LoadUpdateTab();
            LoadSearchCombo();
        }

        private void LoadSearchCombo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    string query = "SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName FROM SPONSOR";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Add FullName column
                    if (!dt.Columns.Contains("FullName"))
                        dt.Columns.Add("FullName", typeof(string));

                    foreach (DataRow row in dt.Rows)
                        row["FullName"] = row["Sponsor_FirstName"].ToString() + " " + row["Sponsor_LastName"].ToString();

                    // Bind to ComboBox
                    cbxSearchS.DataSource = dt;
                    cbxSearchS.DisplayMember = "FullName";
                    cbxSearchS.ValueMember = "Sponsor_ID";
                    cbxSearchS.SelectedIndex = -1;

                    // Setup AutoComplete
                    AutoCompleteStringCollection auto = new AutoCompleteStringCollection();
                    foreach (DataRow row in dt.Rows)
                        auto.Add(row["FullName"].ToString());

                    cbxSearchS.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cbxSearchS.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    cbxSearchS.AutoCompleteCustomSource = auto;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sponsors:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void LoadSponsors()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    //string query = "SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_FirstName + ' ' + Sponsor_LastName AS FullName FROM SPONSOR";
                    string query = "SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_Email, Sponsor_FirstName + ' ' + Sponsor_LastName AS FullName FROM SPONSOR";
                    //string query = "SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_Email FROM SPONSOR";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);

                    allSponsors.Clear(); // important to reuse the same DataTable
                    da.Fill(allSponsors);

                    // Bind to DataGridView
                    dgvSponsors1.DataSource = allSponsors;

                    // Bind to Update ComboBox
                    cbxSelectUpdate.DataSource = allSponsors.Copy();
                    cbxSelectUpdate.DisplayMember = "FullName";
                    cbxSelectUpdate.ValueMember = "Sponsor_ID";
                    cbxSelectUpdate.SelectedIndex = -1;

                    // Bind to Delete ComboBox
                    cbxDeleteSponsor.DataSource = allSponsors.Copy();
                    cbxDeleteSponsor.DisplayMember = "FullName";
                    cbxDeleteSponsor.ValueMember = "Sponsor_ID";
                    cbxDeleteSponsor.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sponsors:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbxSearchS_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbxSearchS.SelectedValue != null && int.TryParse(cbxSearchS.SelectedValue.ToString(), out int sponsorID))
            {
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.SPONSOR WHERE Sponsor_ID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", sponsorID);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvSponsors1.DataSource = dt;
                    }
                }
            }

        }
        


        private void cbxSearchS_TextChanged(object sender, EventArgs e)
        {
            string filterText = cbxSearchS.Text.Trim();

            if (string.IsNullOrEmpty(filterText))
            {
                dgvSponsors1.DataSource = allSponsors;
            }
            else
            {
                DataView dv = new DataView(allSponsors);
                dv.RowFilter = $"Sponsor_FirstName LIKE '%{filterText}%' OR Sponsor_LastName LIKE '%{filterText}%' OR FullName LIKE '%{filterText}%'";
                dgvSponsors1.DataSource = dv;
            }
        }

        private bool SponsorExists(string firstName, string lastName, string email)
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT COUNT(*) FROM SPONSOR WHERE Sponsor_FirstName=@FirstName AND Sponsor_LastName=@LastName AND Sponsor_Email=@Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FirstName", firstName);
                cmd.Parameters.AddWithValue("@LastName", lastName);
                cmd.Parameters.AddWithValue("@Email", email);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            
        }

        private void LoadSponsorsAddTab()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    string query = "SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_Email FROM SPONSOR";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAddSponsors.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading add tab data:\n" + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblID_Click(object sender, EventArgs e)
        {

        }

        private void txtNameAdd_TextChanged(object sender, EventArgs e)
        {

        }


        //Design Gradients
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

            Rectangle rect = new Rectangle(0, 0, 1176, 680);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");  // deep navy/blue

            // Bottom: peach-pink (muted for dark mode)
            Color bottomColor = ColorTranslator.FromHtml("#C97B6A");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }

        }


        private void panelAddNewSponsors_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1154, 644);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");  // deep navy/blue

            // Bottom: peach-pink (muted for dark mode)
            Color bottomColor = ColorTranslator.FromHtml("#C97B6A");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelUpdateSponsors_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1154, 644);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");  // deep navy/blue

            // Bottom: peach-pink (muted for dark mode)
            Color bottomColor = ColorTranslator.FromHtml("#C97B6A");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelDeleteSponsors_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1154, 644);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");  // deep navy/blue

            // Bottom: peach-pink (muted for dark mode)
            Color bottomColor = ColorTranslator.FromHtml("#C97B6A");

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

        private void btnMaximise_Click(object sender, EventArgs e)
        {
            /*
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                panelLineChart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
            */
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadDeleteTab()
        {
            LoadDeleteSponsorCombo();
            LoadDeleteSponsorGrid();
        }

        private void LoadDeleteSponsorCombo()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_Email FROM dbo.SPONSOR", conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    deleteSponsors.Clear();
                    da.Fill(deleteSponsors);

                    // Add FullName column
                    if (!deleteSponsors.Columns.Contains("FullName"))
                        deleteSponsors.Columns.Add("FullName", typeof(string));

                    foreach (DataRow row in deleteSponsors.Rows)
                        row["FullName"] = row["Sponsor_FirstName"].ToString() + " " + row["Sponsor_LastName"].ToString();

                    cbxDeleteSponsor.DataSource = deleteSponsors;
                    cbxDeleteSponsor.DisplayMember = "FullName";
                    cbxDeleteSponsor.ValueMember = "Sponsor_ID";
                    cbxDeleteSponsor.SelectedIndex = -1;
                    cbxDeleteSponsor.Text = string.Empty;

                    AutoCompleteStringCollection auto = new AutoCompleteStringCollection();
                    foreach (DataRow row in deleteSponsors.Rows)
                        auto.Add(row["FullName"].ToString());

                    cbxDeleteSponsor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cbxDeleteSponsor.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    cbxDeleteSponsor.AutoCompleteCustomSource = auto;
                }
            }
        }

        private void LoadDeleteSponsorGrid()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_Email FROM dbo.SPONSOR", conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDeleteV.DataSource = dt;
                }
            }
        }



        private void pictureBox6_Click(object sender, EventArgs e)
        {
            
        }
        
            

        private void cbxDeleteSponsor_TextChanged(object sender, EventArgs e)
        {
            /*string filterText = cbxDeleteSponsor.Text.Trim();

            if (string.IsNullOrEmpty(filterText))
            {
                // Show all sponsors if text is empty
                dgvDeleteV.DataSource = deleteSponsors;
            }
            else
            {
                DataView dv = new DataView(deleteSponsors);
                dv.RowFilter = $"Sponsor_FirstName LIKE '%{filterText}%' OR Sponsor_LastName LIKE '%{filterText}%' OR FullName LIKE '%{filterText}%'";
                dgvDeleteV.DataSource = dv;
            }

            // Optional: clear textboxes if filter removes the previous selection
            txtDeleteFirstName.Clear();
            txtDeleteLastName.Clear();
            txtDeleteEmail.Clear();*/
        }

        private void LoadUpdateTab()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    string query = "SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_Email FROM SPONSOR";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Add FullName column for display
                    if (!dt.Columns.Contains("FullName"))
                        dt.Columns.Add("FullName", typeof(string));

                    foreach (DataRow row in dt.Rows)
                        row["FullName"] = row["Sponsor_FirstName"].ToString() + " " + row["Sponsor_LastName"].ToString();

                    // Bind DataGridView
                    dgvUpdateV.DataSource = dt;

                    // Bind ComboBox
                    cbxSelectUpdate.DataSource = dt;
                    cbxSelectUpdate.DisplayMember = "FullName";  // <-- use FullName
                    cbxSelectUpdate.ValueMember = "Sponsor_ID";
                    cbxSelectUpdate.SelectedIndex = -1;

                    // Setup autocomplete
                    AutoCompleteStringCollection auto = new AutoCompleteStringCollection();
                    foreach (DataRow row in dt.Rows)
                        auto.Add(row["FullName"].ToString());

                    cbxSelectUpdate.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cbxSelectUpdate.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    cbxSelectUpdate.AutoCompleteCustomSource = auto;

                }

                txtUpdateNameS.Clear();
                txtUpdateSurnameS.Clear();
                txtUpdateEmailS.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading update tab data:\n" + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUpdateGrid()
        {
            txtUpdateNameS.Clear();
            txtUpdateSurnameS.Clear();
            txtUpdateEmailS.Clear();
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_Email FROM SPONSOR";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvUpdateV.DataSource = dt;
            }
        }

        private void cbxSelectUpdate_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbxSelectUpdate.SelectedIndex != -1 && cbxSelectUpdate.SelectedValue != null)
            {
                int sponsorId;
                if (!int.TryParse(cbxSelectUpdate.SelectedValue.ToString(), out sponsorId))
                    return;

                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    string query = "SELECT Sponsor_FirstName, Sponsor_LastName, Sponsor_Email FROM SPONSOR WHERE Sponsor_ID = @SponsorID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@SponsorID", sponsorId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtUpdateNameS.Text = reader["Sponsor_FirstName"].ToString();
                        txtUpdateSurnameS.Text = reader["Sponsor_LastName"].ToString();
                        txtUpdateEmailS.Text = reader["Sponsor_Email"].ToString();
                    }
                }
            }
        }

        private void tabControl1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            LoadDeleteTab();
            LoadSponsorsAddTab();
            LoadUpdateGrid();
            LoadSponsors();
            txtUpdateNameS.Clear();
            txtUpdateSurnameS.Clear();
            txtUpdateEmailS.Clear();
        }

        private void dgvDeleteV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header clicks

            DataGridViewRow row = dgvDeleteV.Rows[e.RowIndex];

            // Populate textboxes
            txtDeleteFirstName.Text = row.Cells["Sponsor_FirstName"].Value.ToString();
            txtDeleteLastName.Text = row.Cells["Sponsor_LastName"].Value.ToString();
            txtDeleteEmail.Text = row.Cells["Sponsor_Email"].Value.ToString();

            // Select the corresponding item in the ComboBox
            int sponsorId = Convert.ToInt32(row.Cells["Sponsor_ID"].Value);
            cbxDeleteSponsor.SelectedValue = sponsorId;
        }

        private void cbxDeleteSponsor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxDeleteSponsor.SelectedIndex == -1 || cbxDeleteSponsor.SelectedItem == null)
            {
                txtDeleteFirstName.Clear();
                txtDeleteLastName.Clear();
                txtDeleteEmail.Clear();
                return;
            }

            // Cast SelectedItem to DataRowView
            DataRowView drv = cbxDeleteSponsor.SelectedItem as DataRowView;
            if (drv == null) return;

            txtDeleteFirstName.Text = drv["Sponsor_FirstName"].ToString();
            txtDeleteLastName.Text = drv["Sponsor_LastName"].ToString();
            txtDeleteEmail.Text = drv["Sponsor_Email"].ToString();
        }

        private void dgvUpdateV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header clicks

            DataGridViewRow row = dgvUpdateV.Rows[e.RowIndex];

            // Populate update textboxes
            txtUpdateNameS.Text = row.Cells["Sponsor_FirstName"].Value.ToString();
            txtUpdateSurnameS.Text = row.Cells["Sponsor_LastName"].Value.ToString();
            txtUpdateEmailS.Text = row.Cells["Sponsor_Email"].Value.ToString();

            // Optionally, select the corresponding sponsor in the ComboBox
            int sponsorId = Convert.ToInt32(row.Cells["Sponsor_ID"].Value);
            cbxSelectUpdate.SelectedValue = sponsorId;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNameAdd.Text) ||
                string.IsNullOrWhiteSpace(txtLastNameAdd.Text) ||
                string.IsNullOrWhiteSpace(txtEmailAdd.Text))
            {
                MessageBox.Show("Please fill in all fields before adding a sponsor.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(txtEmailAdd.Text))
            {
                MessageBox.Show("Please enter a valid email address.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SponsorExists(txtNameAdd.Text.Trim(), txtLastNameAdd.Text.Trim(), txtEmailAdd.Text.Trim()))
            {
                MessageBox.Show("This sponsor already exists!", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("AddSponsor", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@FirstName", txtNameAdd.Text.Trim());
                        cmd.Parameters.AddWithValue("@LastName", txtLastNameAdd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmailAdd.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Sponsor has been added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh grids
                            LoadSponsorsAddTab();
                            LoadSponsors(); // Update first tab as well
                            LoadUpdateTab();

                            // Clear textboxes
                            txtNameAdd.Clear();
                            txtLastNameAdd.Clear();
                            txtEmailAdd.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Failed to add sponsor. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (cbxSelectUpdate.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a sponsor to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUpdateNameS.Text) ||
                string.IsNullOrWhiteSpace(txtUpdateSurnameS.Text) ||
                string.IsNullOrWhiteSpace(txtUpdateEmailS.Text))
            {
                MessageBox.Show("Please fill in all fields before updating.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(txtUpdateEmailS.Text))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to update sponsor '{txtUpdateNameS.Text} {txtUpdateSurnameS.Text}'?",
                "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                int sponsorId = Convert.ToInt32(cbxSelectUpdate.SelectedValue);
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand("UpdateSponsor", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SponsorID", sponsorId);
                    cmd.Parameters.AddWithValue("@FirstName", txtUpdateNameS.Text.Trim());
                    cmd.Parameters.AddWithValue("@LastName", txtUpdateSurnameS.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtUpdateEmailS.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sponsor updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadUpdateTab();
                txtUpdateNameS.Clear();
                txtUpdateSurnameS.Clear();
                txtUpdateEmailS.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating sponsor:\n" + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblDeleteName_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Check if a valid sponsor is selected
            if (!(cbxDeleteSponsor.SelectedItem is DataRowView drv))
            {
                MessageBox.Show("Please select a valid sponsor to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get sponsor details
            int sponsorID = Convert.ToInt32(drv["Sponsor_ID"]);
            string sponsorName = drv["Sponsor_FirstName"] + " " + drv["Sponsor_LastName"];
            string sponsorEmail = drv["Sponsor_Email"].ToString();

            // Show details to the user in textboxes (optional)
            txtDeleteFirstName.Text = drv["Sponsor_FirstName"].ToString();
            txtDeleteLastName.Text = drv["Sponsor_LastName"].ToString();
            txtDeleteEmail.Text = sponsorEmail;

            // Confirm deletion
            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete the sponsor '{sponsorName}'?\n\n" +
                "This will also remove all related entries of donations they have made.",
                "Confirm Delete",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning);

            

            if (confirm != DialogResult.Yes)
                return;

            // Delete sponsor from database
            try
            {
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DeleteSponsor", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SponsorID", sponsorID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Sponsor deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh all relevant UI elements
                            LoadDeleteTab();
                            LoadSponsorsAddTab();
                            LoadSponsors();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete sponsor. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while deleting sponsor:\n" + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Clear selection and textboxes
            cbxDeleteSponsor.SelectedIndex = -1;
            cbxDeleteSponsor.Text = string.Empty;
            txtDeleteFirstName.Clear();
            txtDeleteLastName.Clear();
            txtDeleteEmail.Clear();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnANS_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnUS_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnDS_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
    

