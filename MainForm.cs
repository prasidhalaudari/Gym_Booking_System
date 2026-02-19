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
    public partial class MainForm : Form
    {
        private readonly string _role;
        private readonly string _user;
        private readonly DashboardService _dashboard = new DashboardService();
        public MainForm(string role, string user)
        {
            InitializeComponent();
            _role = role;
            _user = user;
            Text = $"BOX Training – Main ({role})";
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = $"BOX Training Management System - {_role}";
            lblStatusUser.Text = $"Logged in: {_user} [{_role}]";
            lblStatusDb.Text = "DB: Connected";   // later you can update on real check
            lblStatusTime.Text = DateTime.Now.ToString("hh:mm tt");

            ConfigureByRole();

            await LoadDashboardAsync();
        }

        private void ConfigureByRole()
        {
            // -------------------------
            // ADMIN (full access)
            // -------------------------
            if (_role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                _role.Equals("Staff", StringComparison.OrdinalIgnoreCase))
            {
                // All buttons/menu enabled
                btnAddMember.Enabled = true;
                btnManageMembers.Enabled = true;
                btnMyClasses.Visible = false;  // staff doesn't need this
                btnNewBooking.Enabled = true;
                btnViewBookings.Enabled = true;

                mnuMembers.Enabled = true;
                mnuReports.Enabled = true;
                mnuClasses.Enabled = true;
                mnuBookings.Enabled = true;
                return;
            }

            // -------------------------
            // INSTRUCTOR
            // -------------------------
            if (_role.Equals("Instructor", StringComparison.OrdinalIgnoreCase))
            {
                // Allowed:
                btnNewBooking.Enabled = true;
                btnViewBookings.Enabled = true;

                // Not Allowed:
                btnAddMember.Enabled = false;
                btnManageMembers.Enabled = false;
                mnuMembers.Enabled = false;

                mnuReports.Enabled = false;
                mnuClasses.Enabled = false;

                btnMyClasses.Visible = true;

                return;
            }

            // -------------------------
            // CUSTOMER (Member)
            // -------------------------
            if (_role.Equals("Customer", StringComparison.OrdinalIgnoreCase) ||
                _role.Equals("Member", StringComparison.OrdinalIgnoreCase))
            {
                // Allowed:
                btnNewBooking.Enabled = true;
                btnViewBookings.Enabled = true;

                // Not Allowed:
                btnAddMember.Enabled = false;
                btnManageMembers.Enabled = false;

                mnuMembers.Enabled = false;
                mnuReports.Enabled = false;
                mnuClasses.Enabled = false;

                btnMyClasses.Visible = false;

                return;
            }

            // -------------------------
            // UNKNOWN ROLE (fallback)
            // -------------------------
            MessageBox.Show("Unknown role. Limited access applied.");
        }

        private async Task LoadDashboardAsync()
        {
            try
            {
                // 1) Summary labels
                var summary = await _dashboard.GetSummaryAsync();
                lblTotalMembers.Text = summary.totalMembers.ToString();
                lblTodaysClasses.Text = summary.todaysClasses.ToString();
                lblPendingBookings.Text = summary.pendingBookings.ToString();

                // 2) Today’s classes grid
                dgvTodayClasses.DataSource = await _dashboard.GetTodaysClassesAsync();

                // 3) Bookings grid
                dgvBookings.DataSource = await _dashboard.GetRecentBookingsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard:\n" + ex.Message,
                    "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatusDb.Text = "DB: Error";
            }
        }

        private void panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            // Empty handler – just here so the designer is happy.
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void btnOpenSelected_Click(object sender, EventArgs e)
        {
            if (tabDashboard.SelectedTab == tabTodayClasses && dgvTodayClasses.CurrentRow != null)
            {
                string className = dgvTodayClasses.CurrentRow.Cells["Class"].Value?.ToString() ?? "";
                MessageBox.Show($"Open details for class: {className}", "Open Selected");
            }
            else if (tabDashboard.SelectedTab == tabBookings && dgvBookings.CurrentRow != null)
            {
                string memberName = dgvBookings.CurrentRow.Cells["Member"].Value?.ToString() ?? "";
                MessageBox.Show($"Open booking for: {memberName}", "Open Selected");
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadDashboardAsync();
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            using var f = new   MemberForm(_user, _role);
            f.ShowDialog();
            _ = LoadDashboardAsync(); // refresh counts
        }

        private void btnManageMembers_Click(object sender, EventArgs e)
        {
            using var f = new MemberForm(_user, _role);
            f.ShowDialog();
            _ = LoadDashboardAsync();
        }
        // MEMBERS(top-level menu)
        // Open the MemberForm (manage members)
        private void mnuMembers_Click(object sender, EventArgs e)
        {
            using (var f = new MemberForm(_user, _role))
            {
                f.ShowDialog(this);
            }

            // After closing MemberForm, refresh dashboard numbers
            _ = LoadDashboardAsync();
        }

        // ACCOUNT -> LOGOUT
        // Restart the app so the LoginForm appears again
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

        // ACCOUNT -> EXIT
        // Close the whole application
        private void mnuExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                    "Exit BOX Training Management System?",
                    "Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnNewBooking_Click(object sender, EventArgs e)
        {
            if (_role.Equals("Customer", StringComparison.OrdinalIgnoreCase) ||
       _role.Equals("Member", StringComparison.OrdinalIgnoreCase))
            {
                using var f = new CustomerBookingForm(_user);
                f.ShowDialog(this);
            }
            else
            {
                using var f = new BookingForm(_user, _role);   // Admin/Instructor
                f.ShowDialog(this);
            }

            _ = LoadDashboardAsync();

        }

        private void btnViewBookings_Click(object sender, EventArgs e)
        {
            if (_role.Equals("Customer", StringComparison.OrdinalIgnoreCase) ||
         _role.Equals("Member", StringComparison.OrdinalIgnoreCase))
            {
                using var f = new CustomerBookingForm(_user);
                f.ShowDialog(this);
            }
            else
            {
                using var f = new BookingForm(_user, _role);
                f.ShowDialog(this);
            }

            _ = LoadDashboardAsync();
        }

        // BOOKINGS (top-level menu)
        // Open BookingForm for managing bookings
        private void mnuBookings_Click(object sender, EventArgs e)
        {
            if(_role.Equals("Customer", StringComparison.OrdinalIgnoreCase) ||
        _role.Equals("Member", StringComparison.OrdinalIgnoreCase))
    {
                using var f = new CustomerBookingForm(_user);
                f.ShowDialog(this);
            }
    else
            {
                using var f = new BookingForm(_user, _role);
                f.ShowDialog(this);
            }

            _ = LoadDashboardAsync();
        }

        // CLASSES (top-level menu)
        // We don't have a dedicated Classes form, so show info.
        private void mnuClasses_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Class management will be handled from the Bookings screen.\n" +
        "You can see all scheduled classes under 'Available Bookings'.",
        "Classes",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void mnuReports_Click(object sender, EventArgs e)
        {
            using (var f = new ReportForm())
            {
                f.ShowDialog(this);
            }
        }

        

        
    }
}
