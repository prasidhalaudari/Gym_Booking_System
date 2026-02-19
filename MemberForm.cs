using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BOXTraining.BLL;

namespace BOXTraining.UI
{
    public partial class MemberForm : Form
    {
        private readonly MemberService _service = new MemberService();
        private readonly string _user;
        private readonly string _role;

        public MemberForm(string user, string role)
        {
            InitializeComponent();
            _user = user;
            _role = role;

            // ROLE RESTRICTIONS
            if (_role.Equals("Instructor", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Instructors cannot manage members.", "Access Denied",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            if (_role.Equals("Customer", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Customers cannot manage members.", "Access Denied",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

 

            // Add Export RTF button at runtime
            var btnExportRtf = new Button()
            {
                Name = "btnExportMemberRtf",
                Text = "Export Member RTF",
                Width = 120,
                Height = 28,
                Left = btnSearchGo.Left + btnSearchGo.Width + 10,
                Top = btnSearchGo.Top
            };
            btnExportRtf.Click += BtnExportMemberRtf_Click;
            this.Controls.Add(btnExportRtf);
            //_user = "DemoUser";
            //_role = "Staff";

            this.Load += MemberForm_Load;
        }

        

        private void ClearForm()
        {
            txtMemberId.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            cmbMembershipType.SelectedIndex = 0;
            cmbRenewalStatus.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today.AddMonths(12);
            txtSearch.Clear();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full Name is required.");
                return;
            }

            await _service.AddAsync(
                txtFullName.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPhone.Text.Trim(),
                cmbMembershipType.Text,
                dtpStartDate.Value.Date,
                dtpEndDate.Value.Date,
                cmbRenewalStatus.Text);

            await LoadMembersAsync();
            ClearForm();
        }

        private async void MemberForm_Load(object sender, EventArgs e)
        {
            // Combo options
            if (cmbMembershipType.Items.Count == 0)
                cmbMembershipType.Items.AddRange(new object[] { "Basic", "Premium", "Family" });

            if (cmbRenewalStatus.Items.Count == 0)
                cmbRenewalStatus.Items.AddRange(new object[] { "Active", "Expired", "Suspended" });

            cmbMembershipType.SelectedIndex = 0;
            cmbRenewalStatus.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today.AddMonths(12);

            // Status strip
            tslUser.Text = $"Logged in: {_user} [{_role}]";
            tslDb.Text = "DB: Connected";
            tslTime.Text = DateTime.Now.ToString("hh:mm tt");
            tslStatus.Text = "Status: Ready";

            await LoadMembersAsync();
        }

        private async Task LoadMembersAsync()
        {
            DataTable dt = await _service.GetAllAsync();
            try
            {
                // Also store current result into a DataSet and save schema to xsd (for assignment dataset evidence)
                var ds = new DataSet("BOXTrainingDataSet");
                ds.Tables.Add(dt.Copy());
                string schemaPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BOXTrainingDataSet.xsd");
                ds.WriteXmlSchema(schemaPath);
            }
            catch (Exception exSchema)
            {
                // non-fatal, log or show minimal message
                Console.WriteLine("Schema write failed: " + exSchema.Message);
            }

            dgvMembers.DataSource = dt;
            tslUser.Text = $"Status: {dt.Rows.Count} members loaded.";
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMemberId.Text, out int memberId))
            {
                MessageBox.Show("Select a member from the table first.");
                return;
            }

            await _service.UpdateAsync(
                memberId,
                txtFullName.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPhone.Text.Trim(),
                cmbMembershipType.Text,
                dtpStartDate.Value.Date,
                dtpEndDate.Value.Date,
                cmbRenewalStatus.Text);

            await LoadMembersAsync();
        }



        private async void btnDelete_Click_1(object sender, EventArgs e)
        {
            // make sure a member is selected
            if (!int.TryParse(txtMemberId.Text, out var memberId))
            {
                MessageBox.Show("Please select a member first.",
                                "Delete Member",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // confirm delete
            if (MessageBox.Show("Are you sure you want to delete this member?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // call your service (which uses the repository internally)
                var deleted = await _service.DeleteAsync(memberId); // or DeleteMemberAsync if that's your name

                if (deleted > 0)
                {
                    MessageBox.Show("Member deleted successfully.",
                                    "Delete Member",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    await LoadMembersAsync();   // refresh grid
                    ClearForm();                // or ClearMemberInputs(), whatever method you already have
                }
            }
            catch (InvalidOperationException ex)
            {
                // this is thrown from MemberRepository when FK constraint is hit
                MessageBox.Show(ex.Message,
                                "Cannot Delete Member",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }


        private async void btnSearchGo_Click(object sender, EventArgs e)
        {
            try
            {
                if (_role?.ToLower() == "member")
                {
                    // Members can only view their own record; assume username equals email
                    var dt = await _service.GetByEmailAsync(_user);
                    dgvMembers.DataSource = dt;
                    tslUser.Text = $"Status: {dt.Rows.Count} result(s) found.";
                }
                else
                {
                    DataTable dt = await _service.SearchAsync(txtSearch.Text.Trim());
                    dgvMembers.DataSource = dt;
                    tslUser.Text = $"Status: {dt.Rows.Count} result(s) found.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        
        private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMembers.Rows[e.RowIndex];

            txtMemberId.Text = row.Cells["MemberId"].Value?.ToString();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtPhone.Text = row.Cells["Phone"].Value?.ToString();
            cmbMembershipType.Text = row.Cells["MembershipType"].Value?.ToString();
            cmbRenewalStatus.Text = row.Cells["RenewalStatus"].Value?.ToString();

            if (DateTime.TryParse(row.Cells["StartDate"].Value?.ToString(), out var s))
                dtpStartDate.Value = s;
            if (DateTime.TryParse(row.Cells["EndDate"].Value?.ToString(), out var eDate))
                dtpEndDate.Value = eDate;
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
        "Are you sure you want to log out?",
        "Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        // HOME – close MemberForm and return to MainForm
        private void mnuHome_Click(object sender, EventArgs e)
        {
            this.Close(); // since MemberForm is opened from MainForm
        }

        // CLASSES – not a separate form, show info for assignment
        private void mnuClasses_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
       "Class management view is handled in the Bookings screen.\n" +
       "You can browse available classes from there.",
       "Classes",
       MessageBoxButtons.OK,
       MessageBoxIcon.Information);
        }

        // BOOKINGS – open BookingForm
        private void mnuBookings_Click(object sender, EventArgs e)
        {
            using (var f = new BookingForm(_user, _role))
            {
                f.ShowDialog(this);
            }
        }
    

        private void BtnExportMemberRtf_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMembers.CurrentRow == null)
                {
                    MessageBox.Show("Please select a member first.");
                    return;
                }
                var row = (DataRowView)dgvMembers.CurrentRow.DataBoundItem;
                string fullName = row["FullName"].ToString();
                string email = row["Email"].ToString();
                string phone = row["Phone"].ToString();
                string membership = row["MembershipType"].ToString();
                string start = row["StartDate"].ToString();
                string end = row["EndDate"].ToString();

                string exportFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Exports");
                if (!System.IO.Directory.Exists(exportFolder)) System.IO.Directory.CreateDirectory(exportFolder);
                string filePath = System.IO.Path.Combine(exportFolder, fullName + "_Report.rtf");

                var sb = new System.Text.StringBuilder();
                sb.AppendLine(@"{\rtf1\ansi");
                sb.AppendLine("\\b Member Report \\b0\\line");
                sb.AppendLine($"Name: {fullName}\\line");
                sb.AppendLine($"Email: {email}\\line");
                sb.AppendLine($"Phone: {phone}\\line");
                sb.AppendLine($"Membership: {membership}\\line");
                sb.AppendLine($"Start: {start}\\line");
                sb.AppendLine($"End: {end}\\line");
                sb.AppendLine("}");
                System.IO.File.WriteAllText(filePath, sb.ToString(), System.Text.Encoding.Default);
                MessageBox.Show("Exported member report to: " + filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message);
            }
        }
    } 
}
