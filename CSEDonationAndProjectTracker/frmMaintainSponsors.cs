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

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainSponsors : Form
    {
        //private static readonly string conStr = @"Data Source=DESKTOP-T6A3DV8\SQLSERVER;Initial Catalog=CSEDatabase;Integrated Security=True;TrustServerCertificate=True";
        private static readonly string conStr = @"Data Source=DESKTOP-T6A3DV8\SQLSERVER;Initial Catalog=CSEDatabase;Integrated Security=True;TrustServerCertificate=True";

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
            cbxDeleteSponsor.TextChanged += cbxDeleteSponsor_TextChanged;


            LoadSponsors();
            LoadDeleteTab();
            LoadUpdateTab();
        }
        private void LoadSponsors()
        {

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("GetSponsor", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    allSponsors.Clear();
                    da.Fill(allSponsors);

                    if (!allSponsors.Columns.Contains("FullName"))
                    {
                        allSponsors.Columns.Add("FullName", typeof(string));
                    }

                    foreach (DataRow row in allSponsors.Rows)
                    {
                        row["FullName"] = row["Sponsor_FirstName"].ToString() + " " + row["Sponsor_LastName"].ToString();
                    }

                    // Fill ComboBox
                    cbxSearchS.DataSource = allSponsors;
                    cbxSearchS.DisplayMember = "Sponsor_FirstName";
                    cbxSearchS.ValueMember = "Sponsor_ID";

                    cbxSearchS.SelectedIndex = -1;
                    cbxSearchS.Text = string.Empty;

                    // Fill DataGridView with all sponsors initially
                    dgvSponsors1.DataSource = allSponsors;
                }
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
                dgvSponsors1.DataSource = allSponsors;  // show all if empty
            }
            else
            {
                DataView dv = new DataView(allSponsors);
                //dv.RowFilter = $"Sponsor_FirstName LIKE '%{filterText}%'";
                //dv.RowFilter = $"Sponsor_FirstName LIKE '%{filterText}%' OR Sponsor_LastName LIKE '%{filterText}%'";
                dv.RowFilter = $"Sponsor_FirstName LIKE '%{filterText}%' OR FullName LIKE '%{filterText}%'";
                dgvSponsors1.DataSource = dv;
            }


        }

        private void btnAdd_Click(object sender, EventArgs e)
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

        private void LoadSponsorsAddTab()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName, Sponsor_Email FROM dbo.SPONSOR", conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAddSponsors.DataSource = dt;
                }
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
                using (SqlCommand cmd = new SqlCommand("SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName FROM dbo.SPONSOR", conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    deleteSponsors.Clear();
                    da.Fill(deleteSponsors);

                    // Add FullName column if it doesn't exist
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Check if a sponsor is selected
            if (cbxSelectUpdate.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a sponsor to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if all text fields are filled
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

            // Confirmation before updating
            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to update sponsor '{txtUpdateNameS.Text} {txtUpdateSurnameS.Text}'?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            // Proceed with database update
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

            // Refresh the ComboBox and grid, clear textboxes
            LoadUpdateTab();
            txtUpdateNameS.Clear();
            txtUpdateSurnameS.Clear();
            txtUpdateEmailS.Clear();
        }


        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (cbxDeleteSponsor.SelectedIndex == -1 || cbxDeleteSponsor.SelectedValue == null)
            {
                MessageBox.Show("Please select a sponsor to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sponsorID = Convert.ToInt32(cbxDeleteSponsor.SelectedValue);
            string sponsorName = cbxDeleteSponsor.Text;

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete sponsor '{sponsorName}'?",
                                                   "Confirm Delete",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DeleteSponsor", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SponsorID", sponsorID); // match SP parameter name
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Sponsor deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDeleteTab();

                            // Also refresh Add and Maintain tabs
                            LoadSponsorsAddTab();
                            LoadSponsors();
                        }
                        else
                            MessageBox.Show("Failed to delete sponsor. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            cbxDeleteSponsor.SelectedIndex = -1;
            cbxDeleteSponsor.Text = string.Empty;

        }
        
            

        private void cbxDeleteSponsor_TextChanged(object sender, EventArgs e)
        {
           /* string filterText = cbxDeleteSponsor.Text.Trim();

            if (string.IsNullOrEmpty(filterText))
            {
                // show all sponsors
                dgvDeleteV.DataSource = deleteSponsors;
            }
            else
            {
                // filter using DataView
                DataView dv = new DataView(deleteSponsors);
                dv.RowFilter = $"Sponsor_FirstName LIKE '%{filterText}%' " +
                               $"OR Sponsor_LastName LIKE '%{filterText}%' " +
                               $"OR FullName LIKE '%{filterText}%'";

                dgvDeleteV.DataSource = dv;
            }*/
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDeleteTab();
            LoadSponsorsAddTab();
            LoadUpdateTab();
        }

        private void LoadUpdateTab()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT Sponsor_ID, Sponsor_FirstName, Sponsor_LastName FROM SPONSOR";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                updateSponsors.Clear(); // clear old data
                da.Fill(updateSponsors);

                // Add FullName column if it doesn't exist
                if (!updateSponsors.Columns.Contains("FullName"))
                    updateSponsors.Columns.Add("FullName", typeof(string));

                foreach (DataRow row in updateSponsors.Rows)
                    row["FullName"] = row["Sponsor_FirstName"].ToString() + " " + row["Sponsor_LastName"].ToString();

                // Bind to ComboBox
                cbxSelectUpdate.DataSource = updateSponsors;
                cbxSelectUpdate.DisplayMember = "FullName";
                cbxSelectUpdate.ValueMember = "Sponsor_ID";
                cbxSelectUpdate.SelectedIndex = -1;
                cbxSelectUpdate.Text = string.Empty;

                // Setup autocomplete
                AutoCompleteStringCollection auto = new AutoCompleteStringCollection();
                foreach (DataRow row in updateSponsors.Rows)
                    auto.Add(row["FullName"].ToString());

                cbxSelectUpdate.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cbxSelectUpdate.AutoCompleteSource = AutoCompleteSource.CustomSource;
                cbxSelectUpdate.AutoCompleteCustomSource = auto;
            }

            // Load DataGridView
            LoadUpdateGrid();
        }

        private void LoadUpdateGrid()
        {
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
        }

        private void dgvDeleteV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDeleteV.Rows[e.RowIndex];

            int sponsorID = Convert.ToInt32(row.Cells["Sponsor_ID"].Value);
            string sponsorName = row.Cells["Sponsor_FirstName"].Value + " " + row.Cells["Sponsor_LastName"].Value;

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete sponsor '{sponsorName}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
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

                            // Refresh all tabs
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
        }


    }
}
    

