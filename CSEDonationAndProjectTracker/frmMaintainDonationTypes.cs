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
using System.Data.SqlClient;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainDonationTypes : Form
    {
        string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog = CSEDatabase1; Integrated Security = True";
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
            LoadGrid();
            LoadDonationsIntoComboBox();
        }
        private void LoadGrid()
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("usp_AddDonationType", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@typeName", cbxAddType.Text.Trim());
                cmd.Parameters.AddWithValue("@typeDescription", txtAddDescription.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
            }
            // ClearFields();
            //Displays db focusing on entered data
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT Type_ID, Type_Name, Type_Description FROM DONATION_TYPE", con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvAdd.DataSource = dt;
            }

            lblConfirmation.Visible = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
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
            // ClearFields();
            LoadGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("usp_DeleteDonationType", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@typeName", cbxDelType.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            //ClearFields();
            LoadGrid();


        }

        private void dgvDelete_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            /*   if (e.RowIndex < 0) return;
               DataGridViewRow r = dgvDelete.Rows[e.RowIndex];

              // txtID.Text = r.Cells["ID"].Value.ToString();
               cbxDelType.Text = r.Cells["Type_name"].Value.ToString();
               nudDelQuantity.Value = Convert.ToInt32(r.Cells["Quantity"].Value);
               txtDelDescription.Text = r.Cells["type_description"].Value.ToString();
            */
        }

        private void dgvUpdate_SelectionChanged(object sender, EventArgs e)
        {
            /*
            if (dgvUpdate.CurrentRow != null)
            {
                // Example: Adjust column names/indexes as needed
                cbxUpType.Text = dgvUpdate.CurrentRow.Cells["Type_Name"].Value?.ToString();
                nudUpQuantity.Value = Convert.ToDecimal(dgvUpdate.CurrentRow.Cells["Qty_Stored"].Value ?? 0);
                txtUpDescription.Text = dgvUpdate.CurrentRow.Cells["Type_Description"].Value?.ToString();
            }
         */
        }

        private void dgvUpdate_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // You can add your logic here if needed, or leave it empty if not used
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void LoadDonationsIntoComboBox()
        {
            //Loads data into the combobox for Delete and Update ;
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
        private void LoadDonationDetails(string typeName)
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
                    /*else
                        nudUpQuantity.Value = 0;//Fix;*/

                }
                reader.Close();
            }
        }

        private void cbxUpType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxUpType.SelectedValue == null)
            {
                MessageBox.Show("No specific donation type selected for update. Please select donation type");
                return;
            }
            string typeName = cbxUpType.Text;
            LoadDonationDetails(typeName);
        }

        private void cbxDelType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxDelType.SelectedValue == null)
            {
                MessageBox.Show("No specific donation type selected for delete. Please select donation type");
                return;
            }
            string typeName = cbxDelType.Text;
            LoadDonationDetails(typeName);
        }
    }
}
