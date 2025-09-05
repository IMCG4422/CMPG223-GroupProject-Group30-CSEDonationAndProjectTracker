using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
        private readonly string conStr = @"Data Source=DANIEL-LAPTOP;Initial Catalog=CSEDatabase;Integrated Security=True";

        public frmMaintainDonationTypes()
        {
            InitializeComponent();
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
                dgvDelete.DataSource = dt;
                dgvUpdate.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)//Adds new donation type
        {
            string newName = cbxAddType.Text.Trim();
            if (cbxAddType.Text == "" || txtAddDescription.Text == "")//Ensures box fields are filled
            {
                MessageBox.Show("Please enter a new donation type and description");
                return;
            }

            if (TypeAlreadyExists(newName))
            {
                MessageBox.Show("This type already exists.");
                return;
            }
         
            else
            {
                //Inserts new donation type into db
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("usp_AddDonationType", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@typeName", cbxAddType.Text.Trim());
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
                lblConfirmation.Text = "New Donation Type: " + cbxAddType.Text + " Added";
                lblConfirmation.Visible = true;

                LoadGrid();//Ensures other grids have new type
            }
            
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)//Updates selected donation type
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("usp_UpdateDonationType", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@typeName", cbxUpType.Text.Trim());
                cmd.Parameters.AddWithValue("@quantity", (int)nudUpQuantity.Value);
                cmd.Parameters.AddWithValue("@typeDescription", txtUpDescription.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
            }
           
            LoadGrid();//Ensures other grids have new type
            
        }

        private void btnDelete_Click(object sender, EventArgs e)//Deletes selected donation type
        {
            var result = MessageBox.Show("Are you sure you want to delete " + cbxDelType.Text + " donation type?", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (result == DialogResult.OK)//Message box that confirms delete action
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(conStr))
                    using (SqlCommand cmd = new SqlCommand("usp_DeleteDonationType", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        // Fix: Use the selected type name from the ComboBox, not the CellClick event
                        cmd.Parameters.AddWithValue("@typeName", cbxDelType.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    LoadGrid();//Ensures other grids have new type

                    cbxDelType.Text = "";
                    cbxDelType.Focus();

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
            cbxUpType.DisplayMember = "Type_Name";  // Text shown in ComboBox
            cbxUpType.ValueMember = "Type_ID";      // Actual value behind each item
            cbxUpType.DataSource = dt;

            cbxDelType.DisplayMember = "Type_Name";  // Text shown in ComboBox
            cbxDelType.ValueMember = "Type_ID";      // Actual value behind each item
            cbxDelType.DataSource = dt;
        }
        private void LoadDonationDetails(string typeName)//Fills controls with details form records
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT Qty_Stored, Type_Description FROM DONATION_TYPE WHERE Type_Name = @typeName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@typeName", typeName);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtUpDescription.Text = reader["Type_Description"].ToString();
                    txtDelDescription.Text = reader["Type_Description"].ToString();

                    int qty;
                    if (int.TryParse(reader["Qty_Stored"].ToString(), out qty))
                        nudUpQuantity.Value = qty;//Code for dynamic max value

                    if (int.TryParse(reader["Qty_Stored"].ToString(), out qty))
                        nudDelQuantity.Value = qty;//Code for dynamic max value
          

                }
                reader.Close();
            }
        }

        private void cbxUpType_SelectedIndexChanged(object sender, EventArgs e)//Code for when selecting type and populating other controls for update 
        {
            if (cbxUpType.SelectedValue == null)
            {
                MessageBox.Show("No specific donation type selected for update. Please select donation type");
                return;
            }
            string typeName = cbxUpType.Text;
            LoadDonationDetails(typeName);
        }

        private void cbxDelType_SelectedIndexChanged(object sender, EventArgs e)//Code for when selecting type and populating other controls for Delete
        {
            if (cbxDelType.SelectedValue == null)
            {
                MessageBox.Show("No specific donation type selected for delete. Please select donation type");
                return;
            }
            string typeName = cbxDelType.Text;
            LoadDonationDetails(typeName);
        }

        private void tpgUpdate_Click(object sender, EventArgs e)
        {
            LoadGrid();//Ensures other grids have new type
            LoadDonationsIntoComboBox();//Ensures other comboboxes have new type     
        }

        private void tpgDelete_Click(object sender, EventArgs e)
        {
            LoadGrid();//Ensures other grids have new type
            LoadDonationsIntoComboBox();//Ensures other comboboxes have new type
        }

        private void tpgAdd_Click(object sender, EventArgs e)
        {
            LoadGrid();//Ensures other grids have new type
            LoadDonationsIntoComboBox();//Ensures other comboboxes have new type
        }

        private void nudUpQuantity_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtRecord_TextChanged(object sender, EventArgs e)
        {
            //Filter as you type functionality
            string sql = "SELECT * FROM DONATION_TYPE WHERE Type_Name LIKE '%" + txtRecord.Text + "%' OR Type_Description LIKE '%" + txtRecord.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, conStr);
            DataSet ds = new DataSet();
            da.Fill(ds, "DONATION_TYPE");
            dgvView.DataSource = ds.Tables["DONATION_TYPE"];

        }

        private void dgvUpdate_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;               // header row
            DataGridViewRow row = dgvUpdate.Rows[e.RowIndex];

            int id = Convert.ToInt32(row.Cells["Type_ID"].Value);
            string type = row.Cells["Type_Name"].Value.ToString();
            // Fix: Convert the cell value to int, not DateTime
            object qtyValue = row.Cells["Qty_Stored"].Value;
            int qty = qtyValue == DBNull.Value || qtyValue == null ? 0 : Convert.ToInt32(qtyValue);
            string desc = row.Cells["Type_Description"].Value.ToString();

            cbxUpType.Text = type;
            nudUpQuantity.Value = qty;
            txtUpDescription.Text = desc;
        }

        private void dgvDelete_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;               // header row
            DataGridViewRow row = dgvUpdate.Rows[e.RowIndex];

            int id = Convert.ToInt32(row.Cells["Type_ID"].Value);
            string type = row.Cells["Type_Name"].Value.ToString();
            // Fix: Convert the cell value to int, not DateTime
            object qtyValue = row.Cells["Qty_Stored"].Value;
            int qty = qtyValue == DBNull.Value || qtyValue == null ? 0 : Convert.ToInt32(qtyValue);
            string desc = row.Cells["Type_Description"].Value.ToString();

            cbxDelType.Text = type;
            nudDelQuantity.Value = qty;
            txtDelDescription.Text = desc;
        }

        private bool TypeAlreadyExists(string name)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM DONATION_TYPE WHERE Type_Name = '@Type_Name'", con))
            {
                cmd.Parameters.AddWithValue("@Type_name", name.Trim());
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cbxAddType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panelCurrentDonationTypes_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: pink
            Color bottomColor = ColorTranslator.FromHtml("#FF69B4");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelAddNewDonationTypes_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: pink
            Color bottomColor = ColorTranslator.FromHtml("#FF69B4");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelUpdateDonationType_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: pink
            Color bottomColor = ColorTranslator.FromHtml("#FF69B4");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // top → bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelDeleteDonationType_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: pink
            Color bottomColor = ColorTranslator.FromHtml("#FF69B4");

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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
