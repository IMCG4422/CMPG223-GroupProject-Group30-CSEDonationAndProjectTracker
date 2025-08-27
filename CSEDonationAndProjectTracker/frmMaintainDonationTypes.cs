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
        //string conStr =//Connection string 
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
        }
        private void LoadGrid()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlDataAdapter da = new SqlDataAdapter("usp_GetProductTypes", con))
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand("usp_AddDonationType", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@typeName", cbxAddType.Text.Trim());
                //cmd.Parameters.AddWithValue("@Quantity", (int)nudAddQuantity.Value);
                cmd.Parameters.AddWithValue("@typeDescription", txtAddDescription.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
            }
           // ClearFields();
            LoadGrid();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("usp_UpdateProductType", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));
                cmd.Parameters.AddWithValue("@Type_name", cbxUpType.Text.Trim());
                cmd.Parameters.AddWithValue("@Quantity", (int)nudUpQuantity.Value);
                cmd.Parameters.AddWithValue("@type_description", txtUpDescription.Text.Trim());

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
                cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }
            //ClearFields();
            LoadGrid();

            
        }

        private void dgvDelete_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvDelete.Rows[e.RowIndex];

           // txtID.Text = r.Cells["ID"].Value.ToString();
            cbxDelType.Text = r.Cells["Type_name"].Value.ToString();
            nudDelQuantity.Value = Convert.ToInt32(r.Cells["Quantity"].Value);
            txtDelDescription.Text = r.Cells["type_description"].Value.ToString();
        }
    }
}
