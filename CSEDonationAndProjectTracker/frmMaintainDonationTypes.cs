using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainDonationTypes : Form
    {
        //string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog = CSEDatabase1; Integrated Security = True";
        //private static readonly string conStr = @"Data Source=DANIEL-LAPTOP;Initial Catalog=CSEDatabase;Integrated Security=True";
        //private readonly string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase1;Integrated Security=True";
        private static readonly string conStr = @"Data Source=MADISON;Initial Catalog=CSEDatabase;Integrated Security=True";

        private ToolTip toolTip = new ToolTip();

        public frmMaintainDonationTypes()
        {
            InitializeComponent();
            implementToolTips();

            //Code for the loading of the designs
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;

            // Enable tooltips for DataGridViews
            dgvView.CellToolTipTextNeeded += dgv_CellToolTipTextNeeded;
            dgvUpdate.CellToolTipTextNeeded += dgv_CellToolTipTextNeeded;
            dgvDelete.CellToolTipTextNeeded += dgv_CellToolTipTextNeeded;

            // Set the property to enable custom tooltips
            dgvView.ShowCellToolTips = true;
            dgvUpdate.ShowCellToolTips = true;
            dgvDelete.ShowCellToolTips = true;

            /*ClearAddEntryControls();
            ClearUpdateEntryControls(); 
            ClearDeleteEntryControls();*/

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void dgvView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmMaintainDonationTypes_Load(object sender, EventArgs e)
        {
            //Loads all grids and comboboxes on form load
            LoadGrid();
            LoadDonationsIntoComboBox();
            ClearAddEntryControls();
            ClearDeleteEntryControls();
            ClearUpdateEntryControls();
        }
        private void LoadGrid()//Loads all donation types into the update, delete and view grids
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlDataAdapter da = new SqlDataAdapter("usp_DisplayDonationsType", con))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvView.DataSource = dt;
                dgvAdd.DataSource = dt;
                dgvDelete.DataSource = dt;
                dgvUpdate.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)//Adds new donation type
        {
            string newName = txtAddType.Text.Trim();
            if (txtAddType.Text == "" || txtAddDescription.Text == "")//Ensures box fields are filled
            { 
                // With this corrected line:
                MessageBox.Show("Please enter a new donation type and description", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (TypeAlreadyExists(newName))//Implements check for existing type
            {
                MessageBox.Show("This type already exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
         
            else
            {
                //Inserts new donation type into db
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("usp_AddDonationType", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@typeName", txtAddType.Text.Trim());
                    cmd.Parameters.AddWithValue("@typeDescription", txtAddDescription.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                //Displays db focusing on entered data
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT Type_ID, Type_Name, Type_Description FROM DONATION_TYPE", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAdd.DataSource = dt;
                }
                MessageBox.Show("Donation Type has been added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //MessageBoxIcon.Exclamation;

                LoadGrid();//Ensures other grids have new type
                LoadDonationsIntoComboBox();//Ensures other comboboxes have new type
                ClearAddEntryControls();
            }
            
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)//Updates selected donation type
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("usp_UpdateDonationType", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@typeName", txtUpType.Text.Trim());
                cmd.Parameters.AddWithValue("@quantity", (int)nudUpQuantity.Value);
                cmd.Parameters.AddWithValue("@typeDescription", txtUpDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@typeID", (int)cbxUpSearch.SelectedValue);


                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Donation Type has been updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadGrid();//Ensures other grids have new type
            LoadDonationsIntoComboBox();//Ensures other comboboxes have new type
            ClearUpdateEntryControls();
        }

        private void btnDelete_Click(object sender, EventArgs e)//Deletes selected donation type
        {
            var result = MessageBox.Show($"Are you sure you want to delete the donation type '{cbxDelType}'?\n\n" +
                "This will also remove all related donations.",
                "Confirm Delete",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning);
      
            if (result == DialogResult.OK)//Message box that confirms delete action
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(conStr))
                    using (SqlCommand cmd = new SqlCommand("usp_DeleteDonationType", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        // Fix: Use the selected type name from the ComboBox, not the CellClick event
                        //cmd.Parameters.AddWithValue("@typeName", cbxDelType.Text.Trim());
                        cmd.Parameters.AddWithValue("@typeID", (int)cbxDelType.SelectedValue);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    LoadGrid();//Ensures other grids have new type

                }
                catch (SqlException ex)
                {
                    // Check for foreign key violation (error number 547)
                    if (ex.Number == 547)
                    {
                        MessageBox.Show(
                            "Cannot delete this donation type because it is currently in use by one or more donations.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                    else
                    {
                        MessageBox.Show(
                            "An error occurred while deleting the donation type:\n" + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }

            }
            else
            {
                return;
            }
            LoadDonationsIntoComboBox();//Ensures other comboboxes don't have deleted type
            LoadGrid();//Ensures grids dont have deleted type
            ClearDeleteEntryControls(); 
        }

        private void dgvDelete_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvUpdate_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        private void dgvUpdate_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
         
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void LoadDonationsIntoComboBox()
        //Loads type names into the combobox for Delete and Update ;
        {
            string query = "SELECT Type_ID, Type_Name FROM DONATION_TYPE";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            //Update and Delete ComboBoxes
            cbxUpSearch.DisplayMember = "Type_Name";  // Text shown in ComboBox
            cbxUpSearch.ValueMember = "Type_ID";      // Actual value behind each item
            cbxUpSearch.DataSource = dt;

            cbxDelType.DisplayMember = "Type_Name";  // Text shown in ComboBox
            cbxDelType.ValueMember = "Type_ID";      // Actual value behind each item
            cbxDelType.DataSource = dt;

            cbxSearchCurrent.DisplayMember = "Type_Name";  // Text shown in ComboBox
            cbxSearchCurrent.ValueMember = "Type_ID";      // Actual value behind each item
            cbxSearchCurrent.DataSource = dt;

            // Reset selection
            cbxDelType.SelectedIndex = -1;
            cbxUpSearch.SelectedIndex = -1;
            cbxSearchCurrent.SelectedIndex = -1;
        }
        private void LoadDonationDetails(string typeName)//Fills controls with details form records
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT Type_Name, Qty_Stored, Type_Description FROM DONATION_TYPE WHERE Type_Name = @typeName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@typeName", typeName);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    

                    if (cbxDelType.Focused)
                    {
                        int qty;
                        if (int.TryParse(reader["Qty_Stored"].ToString(), out qty))
                            nudDelQuantity.Value = qty; // Code for dynamic max value
                        txtDelDescription.Text = reader["Type_Description"].ToString();
                        cbxDelType.Text = reader["Type_Name"].ToString();
                        txtDelType.Text = reader["Type_Name"].ToString();
                    }
                    else if (cbxUpSearch.Focused)
                    {
                        cbxUpSearch.Text = reader["Type_Name"].ToString();
                        txtUpDescription.Text = reader["Type_Description"].ToString();
                        txtUpType.Text = reader["Type_Name"].ToString();
                        int qty;
                        if (int.TryParse(reader["Qty_Stored"].ToString(), out qty))
                            nudUpQuantity.Value = qty; // Code for dynamic max value
                    }


                }
                reader.Close();
            }
        }

        private void cbxUpType_SelectedIndexChanged(object sender, EventArgs e)//Code for when selecting type and populating other controls for update 
        {
            
        }

        private void cbxDelType_SelectedIndexChanged(object sender, EventArgs e)//Code for when selecting type and populating other controls for Delete
        {
            
        }

        private void tpgUpdate_Click(object sender, EventArgs e)
        {
            LoadGrid();//Ensures other grids have new type
            LoadDonationsIntoComboBox();//Ensures other comboboxes have new type     
            ClearUpdateEntryControls();
        }

        private void tpgDelete_Click(object sender, EventArgs e)
        {
            LoadGrid();//Ensures other grids have new type
            LoadDonationsIntoComboBox();//Ensures other comboboxes have new type
            ClearDeleteEntryControls();
        }

        private void tpgAdd_Click(object sender, EventArgs e)
        {
            LoadGrid();//Ensures other grids have new type
            LoadDonationsIntoComboBox();//Ensures other comboboxes have new type
            ClearAddEntryControls();
        }

        private void nudUpQuantity_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtRecord_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void dgvUpdate_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // header row

            // Only populate controls if the Update tab is currently selected
            if (tabControl1.SelectedTab == tpgUpdate)
            {
                DataGridViewRow row = dgvUpdate.Rows[e.RowIndex];

                int id = Convert.ToInt32(row.Cells["Type_ID"].Value);
                string type = row.Cells["Type_Name"].Value.ToString();
                object qtyValue = row.Cells["Qty_Stored"].Value;
                int qty = qtyValue == DBNull.Value || qtyValue == null ? 0 : Convert.ToInt32(qtyValue);
                string desc = row.Cells["Type_Description"].Value.ToString();

                cbxUpSearch.Text = type;
                txtUpType.Text = type;
                nudUpQuantity.Value = qty;
                txtUpDescription.Text = desc;
            }
        }

        private void dgvDelete_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // header row

            // Only populate controls if the Delete tab is currently selected
            if (tabControl1.SelectedTab == tpgDelete)
            {
                DataGridViewRow row = dgvDelete.Rows[e.RowIndex];

                int id = Convert.ToInt32(row.Cells["Type_ID"].Value);
                string type = row.Cells["Type_Name"].Value.ToString();
                object qtyValue = row.Cells["Qty_Stored"].Value;
                int qty = qtyValue == DBNull.Value || qtyValue == null ? 0 : Convert.ToInt32(qtyValue);
                string desc = row.Cells["Type_Description"].Value.ToString();

                cbxDelType.Text = type;
                txtDelType.Text = type;
                nudDelQuantity.Value = qty;
                txtDelDescription.Text = desc;


            }
        }

        private bool TypeAlreadyExists(string name)//Checks if donation type already exists in db
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM DONATION_TYPE WHERE Type_Name = @Type_Name", con))
            {
                cmd.Parameters.AddWithValue("@Type_Name", name.Trim());
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }


        private void implementToolTips()
        {
            // Set up ToolTip properties (optional)
            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 500;
            toolTip.ReshowDelay = 200;
            toolTip.ShowAlways = true;

            // Add tooltips for controls
            toolTip.SetToolTip(txtAddType, "Enter or select the donation type to add.");
            toolTip.SetToolTip(txtAddDescription, "Enter a description for the new donation type.");
            toolTip.SetToolTip(btnAdd, "Add a new donation type to the database.");

            toolTip.SetToolTip(txtUpType, "Select a donation type to update.");
            toolTip.SetToolTip(nudUpQuantity, "Set the quantity for the selected donation type.");
            toolTip.SetToolTip(txtUpDescription, "Edit the description for the selected donation type.");
            toolTip.SetToolTip(btnUpdate, "Update the selected donation type.");

            toolTip.SetToolTip(cbxDelType, "Select a donation type to delete.");
            toolTip.SetToolTip(nudDelQuantity, "View the quantity of the selected donation type.");
            toolTip.SetToolTip(txtDelDescription, "View the description of the selected donation type.");
            toolTip.SetToolTip(btnDelete, "Delete the selected donation type.");

            toolTip.SetToolTip(cbxSearchCurrent, "Type to filter donation types by name or description.");
            toolTip.SetToolTip(txtDelType, "Type to search donation types for deletion.");
            toolTip.SetToolTip(cbxUpSearch, "Type to search donation types for updating.");
            toolTip.SetToolTip(dgvUpdate, "Click a row to select a donation type for update.");
            toolTip.SetToolTip(dgvDelete, "Click a row to select a donation type for deletion.");
            toolTip.SetToolTip(dgvView, "View all donation types.");
        }

        // Add this event handler to your form:
        private void dgv_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];
                // Example: show the cell's value as tooltip
                e.ToolTipText = cell.Value?.ToString();
            }
            else
            {
                e.ToolTipText = "";
            }
        }

        private void txtAddType_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDelSearch_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void cbxUpSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cbxSearchCurrent_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            //Application.Exit();
        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnReturnCDT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnANDT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnU_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnD_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbxUpSearch_TextChanged(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM DONATION_TYPE WHERE Type_Name LIKE '%" + cbxUpSearch.Text + "%' OR Type_Description LIKE '%" + cbxUpSearch.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, conStr);
            DataSet ds = new DataSet();
            da.Fill(ds, "DONATION_TYPE");
            dgvUpdate.DataSource = ds.Tables["DONATION_TYPE"];
            if (cbxUpSearch.Text == null)
            {
                MessageBox.Show("No specific donation type selected for update. Please select donation type");
                return;
            }
            string typeName = cbxUpSearch.Text;
            LoadDonationDetails(typeName);
        }

        private void cbxDelType_TextChanged(object sender, EventArgs e)
        {
            //Filter as you type functionality
            string sql = "SELECT * FROM DONATION_TYPE WHERE Type_Name LIKE '%" + cbxDelType.Text + "%' OR Type_Description LIKE '%" + cbxDelType.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, conStr);
            DataSet ds = new DataSet();
            da.Fill(ds, "DONATION_TYPE");
            dgvDelete.DataSource = ds.Tables["DONATION_TYPE"];

            if (cbxDelType.Text == null)
            {
                MessageBox.Show("No specific donation type selected for delete. Please select donation type");
                return;
            }
            string typeName = cbxDelType.Text;
            LoadDonationDetails(typeName);
        }

        private void cbxSearchCurrent_TextChanged(object sender, EventArgs e)
        {
            //Filter as you type functionality
            string sql = "SELECT * FROM DONATION_TYPE WHERE Type_Name LIKE '%" + cbxSearchCurrent.Text + "%' OR Type_Description LIKE '%" + cbxSearchCurrent.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, conStr);
            DataSet ds = new DataSet();
            da.Fill(ds, "DONATION_TYPE");
            dgvView.DataSource = ds.Tables["DONATION_TYPE"];
        }

        // Clears all entry controls for Add Donation Type
        private void ClearAddEntryControls()
        {
            txtAddType.Text = "";
            txtAddDescription.Text = "";
        }

        // Clears all entry controls for Update Donation Type
        private void ClearUpdateEntryControls()
        {
            cbxUpSearch.SelectedIndex = -1;
            txtUpDescription.Text = "";
            nudUpQuantity.Value = 0;
            txtUpType.Text = "";
        }

        // Clears all entry controls for Delete Donation Type
        private void ClearDeleteEntryControls()
        {
            cbxDelType.SelectedIndex = -1;
            txtDelDescription.Text = "";
            nudDelQuantity.Value = 0;
            txtDelType.Text = "";
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_TabIndexChanged(object sender, EventArgs e)
        {
           /* ClearAddEntryControls();
            ClearDeleteEntryControls();
            ClearUpdateEntryControls();
           */
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void panelUpdateDonationType_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1168, 671);

            // Top: dark blue (matches taskbar)
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: deep red
            Color bottomColor = ColorTranslator.FromHtml("#B22222"); // firebrick red

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,       // top = blue
                bottomColor,    // bottom = red
                LinearGradientMode.Vertical)) // Top → Bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelAddNewDonationTypes_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1168, 671);

            // Top: dark blue (matches taskbar)
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: deep red
            Color bottomColor = ColorTranslator.FromHtml("#B22222"); // firebrick red

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,       // top = blue
                bottomColor,    // bottom = red
                LinearGradientMode.Vertical)) // Top → Bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelDeleteDonationType_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1168, 671);

            // Top: dark blue (matches taskbar)
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: deep red
            Color bottomColor = ColorTranslator.FromHtml("#B22222"); // firebrick red

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,       // top = blue
                bottomColor,    // bottom = red
                LinearGradientMode.Vertical)) // Top → Bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelCurrentDonationTypes_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1168, 671);

            // Top: dark blue (matches taskbar)
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: deep red
            Color bottomColor = ColorTranslator.FromHtml("#B22222"); // firebrick red

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,       // top = blue
                bottomColor,    // bottom = red
                LinearGradientMode.Vertical)) // Top → Bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }
    }
}
