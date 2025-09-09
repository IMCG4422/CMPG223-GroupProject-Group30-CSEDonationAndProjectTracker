using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.WPFonts;
using PdfSharp.Pdf;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.Design;


namespace CSEDonationAndProjectTracker
{
    public partial class frmRequestReports : Form
    {
        //private static readonly string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CSEDatabase;Integrated Security=True;Connect Timeout=30";
        //private static readonly string conStr = @"Data Source=DANIEL-LAPTOP;Initial Catalog=CSEDatabase;Integrated Security=True";
        private static readonly string conStr = @"Data Source=MADISON;Initial Catalog=CSEDatabase;Integrated Security=True";

        SqlConnection conn;
        SqlDataAdapter adapt;
        SqlCommand cmd;
        DataSet ds;

        private DataTable eventsTable;


        public frmRequestReports()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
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
                FilterByDateRange();
                UpdateSummary();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
            }

            rbnDesc.Checked = true; // Default to DESC
        }

        private void UpdateStatus()
        {
            if (eventsTable != null)
            {
                int visibleRows = eventsTable.DefaultView.Count;  // filtered rows
                int totalRows = eventsTable.Rows.Count;           // total rows in table

                string rowText = visibleRows == 0
                    ? "No events found"
                    : $"{visibleRows} out of {totalRows} events";

                //  sort order
                string sortOrder = "None";
                if (rbnAsc.Checked) 
                    sortOrder = "ASC";
                else if (rbnDesc.Checked) 
                    sortOrder = "DESC";

                lblOutput.Text = rowText;
                lblOrder.Text = $"Data is sorted in {sortOrder} order";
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

                FilterByDateRange();

                UpdateStatus();

                UpdateSummary();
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

                FilterByDateRange();
            }
        }


        private void rbnAsc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnAsc.Checked)
            {
                LoadTop10Events("ASC");
                UpdateStatus();
                UpdateSummary();
            }
        }

        private void rbnDesc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnDesc.Checked)
            {
                LoadTop10Events("DESC");
                UpdateStatus();
                UpdateSummary();
            }
        }

        public void ExportDataToReport(DataGridView dgv, string filePath)
        {
            //Text file export
            try
            {
                StringBuilder sb = new StringBuilder();

                // Define column widths
                int[] colWidths = { 10, 20, 12, 15, 50 };
                int[] colWidthsH = { 11, 24, 13, 17, 50 };

                // Heading
                string sortOrder = rbnAsc.Checked ? "ASC" : rbnDesc.Checked ? "DESC" : "None";
                sb.AppendLine($"Top Events Attendance sorted {sortOrder}");
                sb.AppendLine(); // blank line

                // Build header
                string[] headers = new string[dgv.Columns.Count];
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    headers[i] = dgv.Columns[i].HeaderText.PadRight(colWidthsH[i]);
                }
                sb.AppendLine(string.Join(" ", headers));

                // Separator line
                sb.AppendLine(new string('_', colWidths.Sum() + headers.Length));

                // Export rows
                int maxAttendance = -1;
                string maxEventName = "";

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string[] cells = new string[dgv.Columns.Count];
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            object value = row.Cells[i].Value;
                            string cellValue = "";

                            // Format Event_Date column 
                            if (dgv.Columns[i].Name == "Event_Date" && value is DateTime dt)
                            {
                                cellValue = dt.ToString("yyyy-MM-dd");
                            }
                            else
                            {
                                cellValue = value?.ToString() ?? "";
                            }

                            cells[i] = cellValue.PadRight(colWidths[i]);
                        }
                        sb.AppendLine(string.Join(" | ", cells));

                        // Track max attendance
                        if (int.TryParse(row.Cells["Event_Attendance"].Value?.ToString(), out int attendance))
                        {
                            if (attendance > maxAttendance)
                            {
                                maxAttendance = attendance;
                                maxEventName = row.Cells["Event_Name"].Value?.ToString();
                            }
                        }
                    }
                    
                }

                // Footer
                sb.AppendLine();
                if (maxAttendance >= 0)
                {
                    sb.AppendLine($"The event with the most attendance is: {maxEventName} ({maxAttendance} people)");
                }

                sb.AppendLine(); // newline

                if (eventsTable.Rows.Count > 0)
                {
                    var monthlyStats = eventsTable.AsEnumerable()
                        .GroupBy(r => new DateTime(((DateTime)r["Event_Date"]).Year, ((DateTime)r["Event_Date"]).Month, 1))
                        .Select(g => new
                        {
                            Month = g.Key.ToString("MMMM yyyy"), // Friendly format
                            EventCount = g.Count(),
                            TotalAttendance = g.Sum(r => r.Field<int>("Event_Attendance"))
                        })
                        .ToList();

                    var maxEvents = monthlyStats.OrderByDescending(x => x.EventCount).First();
                    var maxAttendanceMonth = monthlyStats.OrderByDescending(x => x.TotalAttendance).First();

                    sb.AppendLine();
                    sb.AppendLine($"- Monthly Summary:");
                    sb.AppendLine($"- Month with most events: {maxEvents.Month} ({maxEvents.EventCount} events)");
                    sb.AppendLine($"- Month with highest attendance: {maxAttendanceMonth.Month} ({maxAttendanceMonth.TotalAttendance} people)");
                }

                // Write to file
                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("Report exported successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting report: " + ex.Message);
            }
        }


        private void btnCSV_Click(object sender, EventArgs e)
        {            
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF files (*.pdf)|*.pdf";
            sfd.FileName = "EventsReport.pdf";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportToPdf(sfd.FileName);
            }
        }

        private void FilterByDateRange()
        {
            if (eventsTable != null)
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date;

                string filter = string.Format("[Event_Date] >= #{0}# AND [Event_Date] <= #{1}#",
                                             startDate.ToString("MM/dd/yyyy"),
                                             endDate.ToString("MM/dd/yyyy"));

                eventsTable.DefaultView.RowFilter = filter;
            }
        }

        private void UpdateSummary()
        {
            if (eventsTable == null || eventsTable.DefaultView.Count == 0)
            {
                lblTotalEvents.Text = "Total Events: 0";
                lblTotalAttendance.Text = "Total Attendance: 0";
                lblTopEvent.Text = "Top Event: None";
                lblBusiestMonth.Text = "Busiest Month: None";
                return;
            }

            // Work on filtered view
            var filteredRows = eventsTable.DefaultView.ToTable().AsEnumerable();

            // Total events
            int totalEvents = filteredRows.Count();
            lblTotalEvents.Text = $"Total Events: {totalEvents}";

            // Total attendance
            int totalAttendance = filteredRows.Sum(r => r.Field<int>("Event_Attendance"));
            lblTotalAttendance.Text = $"Total Attendance: {totalAttendance}";

            // Top event by attendance
            var topEvent = filteredRows
                .OrderByDescending(r => r.Field<int>("Event_Attendance"))
                .FirstOrDefault();

            if (topEvent != null)
            {
                string name = topEvent.Field<string>("Event_Name");
                int attendance = topEvent.Field<int>("Event_Attendance");
                lblTopEvent.Text = $"Top Event: {name} ({attendance} people)";
            }
            else
            {
                lblTopEvent.Text = "Top Event: None";
            }

            // Month with most events
            var busiestMonth = filteredRows
                .GroupBy(r => r.Field<DateTime>("Event_Date").ToString("MMMM yyyy"))
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            if (busiestMonth != null)
            {
                lblBusiestMonth.Text = $"Busiest Month: {busiestMonth.Key} ({busiestMonth.Count()} events)";
            }
            else
            {
                lblBusiestMonth.Text = "Busiest Month: None";
            }
        }

        private void chkFilterByDate_CheckedChanged(object sender, EventArgs e)
        {
            FilterByDateRange();

            UpdateStatus();
        }

        private void dtpStartDate_ValueChanged(object sender, EventArgs e)
        {        
            FilterByDateRange();
            UpdateStatus();
            UpdateSummary();
        }


        private void dtpEndDate_ValueChanged(object sender, EventArgs e)
        {
            FilterByDateRange();
            UpdateStatus();
            UpdateSummary();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            
            this.Close();
            
        }

        private void ExportToPdf(string filePath)
        {
            try
            {
                // Create new PDF document
                PdfDocument document = new PdfDocument();
                document.Info.Title = "Events Report";

                // Fonts
                XFont titleFont = new XFont("Verdana", 16, XFontStyleEx.Regular);
                XFont headerFont = new XFont("Verdana", 12, XFontStyleEx.Regular);
                XFont regularFont = new XFont("Verdana", 11, XFontStyleEx.Regular);

                double leftMargin = 40;
                double topMargin = 40;
                double lineHeight = 18;

                // Prepare filtered data
                var filteredRows = eventsTable.DefaultView.ToTable().AsEnumerable();
                if (!filteredRows.Any())
                {
                    MessageBox.Show("No events in the selected date range.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Get months in filtered range
                var months = filteredRows
                    .Select(r => new DateTime(r.Field<DateTime>("Event_Date").Year, r.Field<DateTime>("Event_Date").Month, 1))
                    .Distinct()
                    .OrderBy(d => d)
                    .ToList();

                // Table data per event
                var tableData = filteredRows
                    .GroupBy(r => new { Name = r.Field<string>("Event_Name"), ID = r.Field<int>("Event_ID") })
                    .Select(g => new
                    {
                        EventName = g.Key.Name,
                        EventID = g.Key.ID,
                        MonthlyCounts = months.Select(m => g.Where(r => r.Field<DateTime>("Event_Date").Year == m.Year &&
                                                                        r.Field<DateTime>("Event_Date").Month == m.Month)
                                                           .Sum(r => r.Field<int>("Event_Attendance"))).ToList(),
                        Total = g.Sum(r => r.Field<int>("Event_Attendance"))
                    })
                    .ToList();

                int grandTotal = tableData.Sum(t => t.Total);
                int totalEvents = tableData.Count;

                // Sort order text
                string sortOrder = rbnAsc.Checked ? "ASC" : rbnDesc.Checked ? "DESC" : "None";

                // Page and graphics
                PdfPage page = document.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(page);
                double y = topMargin;

                // Header
                string dateRange = $"Event Attendance from {dtpStartDate.Value:MM/dd/yyyy} to {dtpEndDate.Value:MM/dd/yyyy}";
                gfx.DrawString(dateRange, titleFont, XBrushes.Black,
                    new XRect(leftMargin, y, page.Width - 2 * leftMargin, lineHeight), XStringFormats.TopLeft);
                y += gfx.MeasureString(dateRange, titleFont).Height + 12;

                string orderByText = $"Ordered by Event_Attendance {sortOrder}";
                gfx.DrawString(orderByText, regularFont, XBrushes.Black, leftMargin, y);
                y += gfx.MeasureString(orderByText, regularFont).Height + 12;

                gfx.DrawString($"Total Events: {totalEvents}", regularFont, XBrushes.Black, leftMargin, y);
                y += lineHeight * 2;

                // Column widths (dynamic)
                double usableWidth = page.Width - (2 * leftMargin);
                double colWidthEvent = 140;
                double colWidthID = 60;
                double colWidthTotal = 70;

                double remainingWidth = usableWidth - (colWidthEvent + colWidthID + colWidthTotal);
                double colWidthMonth = Math.Max(60, remainingWidth / months.Count);

                // Adjust font for months if too tight
                XFont monthHeaderFont = headerFont;
                if (colWidthMonth < 60)
                {
                    monthHeaderFont = new XFont("Verdana", 8, 0);
                }

                // Table Header
                double x = leftMargin;
                gfx.DrawString("Event Name", headerFont, XBrushes.Black, x, y); x += colWidthEvent;
                gfx.DrawString("Event ID", headerFont, XBrushes.Black, x, y); x += colWidthID;
                foreach (var month in months)
                {
                    gfx.DrawString(month.ToString("MMM-yyyy"), monthHeaderFont, XBrushes.Black, x, y);
                    x += colWidthMonth;
                }
                gfx.DrawString("Total", headerFont, XBrushes.Black, x, y);
                y += lineHeight + 2;

                // Separator under header
                gfx.DrawLine(XPens.Black, leftMargin, y, page.Width - leftMargin, y);
                y += lineHeight / 2;

                // Page number
                int pageNumber = 1;
                gfx.DrawString($"Page {pageNumber}", regularFont, XBrushes.Black,
                    new XRect(0, 10, page.Width - 40, 20), XStringFormats.TopRight);

                // Table rows
                foreach (var row in tableData)
                {
                    x = leftMargin;
                    gfx.DrawString(row.EventName, regularFont, XBrushes.Black, x, y); x += colWidthEvent;
                    gfx.DrawString(row.EventID.ToString(), regularFont, XBrushes.Black, x, y); x += colWidthID;

                    foreach (var count in row.MonthlyCounts)
                    {
                        gfx.DrawString(count.ToString(), regularFont, XBrushes.Black, x, y);
                        x += colWidthMonth;
                    }
                    gfx.DrawString(row.Total.ToString(), regularFont, XBrushes.Black, x, y);
                    y += lineHeight;

                    // Page break
                    if (y > page.Height - 50)
                    {
                        pageNumber++;
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        y = topMargin;

                        // Page number
                        gfx.DrawString($"Page {pageNumber}", regularFont, XBrushes.Black,
                            new XRect(0, 10, page.Width - 40, 20), XStringFormats.TopRight);
                    }
                }

                // Grand total
                y += 10;
                gfx.DrawLine(XPens.Black, leftMargin, y, page.Width - leftMargin, y);
                y += lineHeight;
                gfx.DrawString($"Total Attendance: {grandTotal}", headerFont, XBrushes.Black, leftMargin, y);

                // Save PDF
                document.Save(filePath);
                MessageBox.Show("PDF exported successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnPdf_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text files (*.txt)|*.txt";
            sfd.FileName = "EventsReport.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportDataToReport(dgvReport, sfd.FileName);
            }

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1284, 861);

            // Bottom: dark color from your image
            Color bottomColor = ColorTranslator.FromHtml("#4682B4");

            // Top: lighter, prettier version of the same tone
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,      // light at top
                bottomColor,   // dark at bottom
                LinearGradientMode.Vertical)) // Top → Bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }



        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimise_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;

        }

        private void pbxHelp_Click(object sender, EventArgs e)
        {
            frmHelp helpForm = new frmHelp();
            helpForm.Show();
        }
    }
}
