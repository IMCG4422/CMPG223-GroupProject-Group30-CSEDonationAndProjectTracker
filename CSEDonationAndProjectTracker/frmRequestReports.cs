using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace CSEDonationAndProjectTracker
{
    public partial class frmRequestReports : Form
    {
        //private static readonly string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;Connect Timeout=30";
        private static readonly string conStr = @"Data Source=DANIEL-LAPTOP;Initial Catalog=CSEDatabase;Integrated Security=True";
        SqlConnection conn;
        SqlDataAdapter adapt;
        SqlCommand cmd;
        DataSet ds;

        private DataTable eventsTable;


        public frmRequestReports()
        {
            InitializeComponent();
        }



        private void frmRequestReports_Load(object sender, EventArgs e)
        {
            try
            {
                // Set default dates for pickers
                dtpStartDate.Value = DateTime.Now.AddMonths(-1);
                dtpEndDate.Value = DateTime.Now;

                //Deselect radio buttons 
                rbnAsc.Checked = false;
                rbnDesc.Checked = false;

                LoadAllEvents();
                UpdateStatus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
            }
        }

        private void UpdateStatus()
        {
            if (eventsTable != null)
            {
                int visibleRows = eventsTable.DefaultView.Count;

                // Show "No events found" if 0 rows
                string rowText = visibleRows == 0 ? "No events found" : $"Events shown: {visibleRows}";

                // Determine sort order
                string sortOrder = "None";
                if (rbnAsc.Checked) sortOrder = "ASC";
                else if (rbnDesc.Checked) sortOrder = "DESC";

                lblOutput.Text = $"{rowText} | Sort: {sortOrder}";
            }
        }



        private void LoadAllEvents()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT * FROM EVENT";
                SqlDataAdapter adapt = new SqlDataAdapter(query, conn);

                eventsTable = new DataTable();
                adapt.Fill(eventsTable);

                dgvReport.DataSource = eventsTable;

                // Apply initial filter
                FilterByDateRange();

                UpdateStatus();
            }
        }


        private void LoadTop10Events(string order)
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = $@"
                    SELECT *
                    FROM EVENT 
                    ORDER BY Event_Attendance {order}";

                SqlDataAdapter adapt = new SqlDataAdapter(query, conn);
                eventsTable = new DataTable();
                adapt.Fill(eventsTable);

                dgvReport.DataSource = eventsTable;

                // Apply filter if checkbox is checked
                FilterByDateRange();
            }
        }


        private void rbnAsc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnAsc.Checked)
            {
                LoadTop10Events("ASC");
                UpdateStatus();
            }
        }

        private void rbnDesc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnDesc.Checked)
            {
                LoadTop10Events("DESC");
                UpdateStatus();
            }
        }

        public void ExportDataToCSV(DataGridView dgv, string filePath)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                // Export column headers
                string[] columnNames = new string[dgv.Columns.Count];
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    columnNames[i] = dgv.Columns[i].HeaderText;
                }
                sb.AppendLine(string.Join(",", columnNames));

                // Export rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow) // Skip the empty row at the bottom
                    {
                        string[] cells = new string[dgv.Columns.Count];
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            // Handle commas and quotes in cell text
                            string cellValue = row.Cells[i].Value?.ToString() ?? "";
                            if (cellValue.Contains(",") || cellValue.Contains("\""))
                            {
                                cellValue = $"\"{cellValue.Replace("\"", "\"\"")}\"";
                            }
                            cells[i] = cellValue;
                        }
                        sb.AppendLine(string.Join(",", cells));
                    }
                }

                // Write to file
                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("Data exported successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting data: " + ex.Message);
            }
        }

        private void btnCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            sfd.FileName = "Report.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportDataToCSV(dgvReport, sfd.FileName);
            }
        }

        private void FilterByDateRange()
        {
            if (eventsTable != null)
            {
                if (chkFilterByDate.Checked)
                {
                    DateTime startDate = dtpStartDate.Value.Date;
                    DateTime endDate = dtpEndDate.Value.Date;

                    string filter = string.Format("[Event_Date] >= #{0}# AND [Event_Date] <= #{1}#",
                                                 startDate.ToString("MM/dd/yyyy"),
                                                 endDate.ToString("MM/dd/yyyy"));

                    eventsTable.DefaultView.RowFilter = filter;
                }
                else
                {
                    // Show all events when checkbox is unchecked
                    eventsTable.DefaultView.RowFilter = string.Empty;
                }
            }
        }

        private void chkFilterByDate_CheckedChanged(object sender, EventArgs e)
        {
            FilterByDateRange();

            UpdateStatus();
        }

        private void dtpStartDate_ValueChanged(object sender, EventArgs e)
        {
            if (chkFilterByDate.Checked)
            {
                FilterByDateRange();
                UpdateStatus();
            }
                
        }

        private void dtpEndDate_ValueChanged(object sender, EventArgs e)
        {
            if (chkFilterByDate.Checked)
            {
                FilterByDateRange();
                UpdateStatus();
            }
               
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
