using BOXTraining.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace BOXTraining.UI
{
    public partial class ReportForm : Form
    {
        private readonly MemberRepository _memberRepo = new();
        private readonly ClassRepository _classRepo = new();
        private readonly BookingRepository _bookingRepo = new();


        public ReportForm()
        {
            InitializeComponent();



            // Add Export RTF and PDF buttons at runtime
            var btnExportRtf = new Button()
            {
                Name = "btnExportRtf",
                Text = "Export Word (RTF)",
                Width = 120,
                Height = 30,
                Left = btnExportCSV.Left + btnExportCSV.Width + 10,
                Top = btnExportCSV.Top
            };
            btnExportRtf.Click += BtnExportRtf_Click;
            this.Controls.Add(btnExportRtf);

            var btnExportPdf = new Button()
            {
                Name = "btnExportPdf",
                Text = "Export PDF",
                Width = 100,
                Height = 30,
                Left = btnExportRtf.Left + btnExportRtf.Width + 10,
                Top = btnExportRtf.Top
            };
            btnExportPdf.Click += BtnExportPdf_Click;
            this.Controls.Add(btnExportPdf);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void ReportForm_Load(object sender, EventArgs e)
        {
            lblTotalMembers.Text = (await _memberRepo.GetTotalMembersAsync()).ToString();
            lblTotalClasses.Text = (await _classRepo.GetTotalClassesAsync()).ToString();
            lblTotalBookings.Text = (await _bookingRepo.GetTotalBookingsAsync()).ToString();
            lblPendingBookings.Text = (await _bookingRepo.GetPendingBookingsAsync()).ToString();
            dgvTodayClasses.DataSource = await _bookingRepo.GetTodayClassesAsync();



        }


        private void btnExportTxt_Click(object sender, EventArgs e)
        {
            // Create Exports folder inside application directory
            string exportFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Exports");

            if (!Directory.Exists(exportFolder))
                Directory.CreateDirectory(exportFolder);

            // File path
            string filePath = Path.Combine(exportFolder, "Report.txt");

            // Build report text
            string report =
                $"REPORT - {DateTime.Now}\n\n" +
                $"Total Members: {lblTotalMembers.Text}\n" +
                $"Total Classes: {lblTotalClasses.Text}\n" +
                $"Total Bookings: {lblTotalBookings.Text}\n" +
                $"Pending Bookings: {lblPendingBookings.Text}\n";

            File.WriteAllText(filePath, report);

            MessageBox.Show($"Report exported to:\n{filePath}", "Success");
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            // 1) Make sure Exports folder exists
            string exportFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Exports");
            if (!Directory.Exists(exportFolder))
                Directory.CreateDirectory(exportFolder);

            // 2) Path for CSV file
            string filePath = Path.Combine(exportFolder, "Report.csv");

            // 3) Use a LIST to build CSV lines
            var lines = new List<string>();

            // Header row
            lines.Add("ClassName,ClassDateTime,InstructorName");

            // 4) Loop through grid rows and add each row as a CSV line
            foreach (DataGridViewRow row in dgvTodayClasses.Rows)
            {
                if (row.IsNewRow) continue;

                var className = row.Cells["ClassName"].Value?.ToString() ?? "";
                var dateTime = row.Cells["ClassDateTime"].Value?.ToString() ?? "";
                var instructor = row.Cells["InstructorName"].Value?.ToString() ?? "";

                // Escape commas if needed (simple version)
                string line = $"{className},{dateTime},{instructor}";
                lines.Add(line);
            }

            // 5) Write all lines to the file
            File.WriteAllLines(filePath, lines);

            MessageBox.Show($"CSV exported to:\n{filePath}", "Export CSV",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }



        private void BtnExportRtf_Click(object sender, EventArgs e)
        {

        }

        private void BtnExportPdf_Click(object sender, EventArgs e)
        {
            try
            {
                // Simple PDF export using PdfSharp - ensure package is installed
                string exportFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Exports");
                if (!Directory.Exists(exportFolder)) Directory.CreateDirectory(exportFolder);
                string filePath = Path.Combine(exportFolder, "MemberReport.pdf");

                var doc = new PdfSharpCore.Pdf.PdfDocument();
                var page = doc.AddPage();
                var gfx = PdfSharpCore.Drawing.XGraphics.FromPdfPage(page);
                var font = new PdfSharpCore.Drawing.XFont("Verdana", 12);
                int y = 40;
                gfx.DrawString("BOX Training Member Report", font, PdfSharpCore.Drawing.XBrushes.Black, new PdfSharpCore.Drawing.XRect(20, y, page.Width, page.Height));
                y += 30;
                gfx.DrawString($"Generated: {DateTime.Now}", font, PdfSharpCore.Drawing.XBrushes.Black, new PdfSharpCore.Drawing.XRect(20, y, page.Width, page.Height));
                y += 30;
                gfx.DrawString($"Total Members: {lblTotalMembers.Text}", font, PdfSharpCore.Drawing.XBrushes.Black, new PdfSharpCore.Drawing.XRect(20, y, page.Width, page.Height));
                doc.Save(filePath);
                MessageBox.Show("PDF exported to: " + filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF export failed: " + ex.Message);
            }
        }

        private void BtnExportRtf_Click_1(object sender, EventArgs e)
        {
            try
            {
                string exportFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Exports");
                if (!Directory.Exists(exportFolder)) Directory.CreateDirectory(exportFolder);
                string filePath = Path.Combine(exportFolder, "MemberReport.rtf");

                var sb = new StringBuilder();
                sb.AppendLine(@"{\rtf1\ansi");
                sb.AppendLine("\\b BOX Training Member Report \\b0\\line");
                sb.AppendLine($"Generated: {DateTime.Now}\\line\\line");

                sb.AppendLine($"Total Members: {lblTotalMembers.Text}\\line");
                sb.AppendLine($"Total Classes: {lblTotalClasses.Text}\\line");
                sb.AppendLine($"Total Bookings: {lblTotalBookings.Text}\\line");
                sb.AppendLine("}");

                File.WriteAllText(filePath, sb.ToString(), Encoding.Default);
                MessageBox.Show("RTF report exported to: " + filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message);
            }
        }
    }
}