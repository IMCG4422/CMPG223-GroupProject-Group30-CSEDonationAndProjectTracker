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
            }
        }

    }
}
