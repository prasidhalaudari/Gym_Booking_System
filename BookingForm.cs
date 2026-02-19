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
    public partial class BookingForm : Form
    {
        // Array of booking statuses
        private readonly string[] _statuses =
        {
            "Booked",
            "Attended",
            "Cancelled",
            "No-Show"
};

        // Array of available class types
        private readonly string[] _classTypes =
        {
            "Yoga",
            "HIIT",
            "Boxing",
            "Strength Training",
            "Zumba"
};

        private readonly ClassService _classService = new ClassService();
        private readonly BookingService _bookingService = new BookingService();

        private readonly string _user;
        private readonly string _role;

        private int? _selectedMemberId = null;
        private string? _selectedMemberName = null;
        private int? _selectedClassId = null;

        public BookingForm()
        {
            InitializeComponent();
            _user = "DemoUser";
            _role = "Staff";
        }
        public BookingForm(string user, string role) : this()
        {
            _user = user;
            _role = role;
        }
        private async void BookingForm_Load(object sender, EventArgs e)
        {
            // Status strip
            tslBkUser.Text = $"Logged in: {_user} [{_role}]";
            tslBkDb.Text = "DB: Connected";
            tslBkTime.Text = DateTime.Now.ToString("hh:mm tt");
            tslBkStatus.Text = "Status: Ready";
            dtpBookingDate.Value = DateTime.Now;

            cmbBookingStatus.Items.Clear();
            cmbBookingStatus.Items.AddRange(new object[] { "Booked", "Attended", "Cancelled", "No-Show" });
            cmbBookingStatus.SelectedIndex = 0;
            cmbBookingStatus.Items.AddRange(_statuses);
            cmbBookingStatus.Items.AddRange(_classTypes);

            await LoadClassesAsync();
        }

        private async Task LoadClassesAsync()
        {
            DataTable dt = await _classService.GetUpcomingClassesAsync();
            dgvAvailableClasses.DataSource = dt;
            tslBkStatus.Text = $"Status: {dt.Rows.Count} classes loaded.";
        }

        //timer for clock in status strip
        private void timerBookingClock_Tick(object sender, EventArgs e)
        {
            tslBkTime.Text = DateTime.Now.ToString("hh:mm tt");
        }

        private async void btnSearchMember_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchMember.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Enter member ID or name.");
                return;
            }

            var row = await _bookingService.FindMemberAsync(keyword);
            if (row == null)
            {
                MessageBox.Show("Member not found.");
                _selectedMemberId = null;
                _selectedMemberName = null;
                lblSelectedMember.Text = "Selected: (none)";
                lblBookingMember.Text = "Member: (none)";
                dgvMemberBookings.DataSource = null;
                return;
            }

            _selectedMemberId = Convert.ToInt32(row["MemberId"]);
            _selectedMemberName = row["FullName"].ToString();

            lblSelectedMember.Text = $"Selected: {_selectedMemberName} (#{_selectedMemberId})";
            lblBookingMember.Text = $"Member: {_selectedMemberName} (#{_selectedMemberId})";

            await LoadBookingsForMemberAsync();
        }
        private async Task LoadBookingsForMemberAsync()
        {
            if (_selectedMemberId == null)
            {
                dgvMemberBookings.DataSource = null;
                return;
            }

            DataTable dt = await _bookingService.GetBookingsForMemberAsync(_selectedMemberId.Value);
            dgvMemberBookings.DataSource = dt;
            tslBkStatus.Text = $"Status: {dt.Rows.Count} booking(s) for member.";
        }

        private void dgvAvailableClasses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvAvailableClasses.Rows[e.RowIndex];
            if (row.Cells["ClassId"].Value == null) return;

            _selectedClassId = Convert.ToInt32(row.Cells["ClassId"].Value);
            string className = row.Cells["ClassName"].Value?.ToString() ?? "";
            tslBkStatus.Text = $"Status: Selected class {className}.";
        }

        private void dgvMemberBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMemberBookings.Rows[e.RowIndex];

            txtBookingId.Text = row.Cells["BookingId"].Value?.ToString();
            string status = row.Cells["Status"].Value?.ToString() ?? "Booked";
            cmbBookingStatus.SelectedItem = status;

            txtBookingNotes.Text = row.Cells["Notes"].Value?.ToString();

            tslBkStatus.Text = "Status: Booking selected.";
        }

        private async void btnNewBooking_Click(object sender, EventArgs e)
        {
            if (_selectedMemberId == null)
            {
                MessageBox.Show("Select a member first.");
                return;
            }
            if (_selectedClassId == null)
            {
                MessageBox.Show("Select a class from Available Bookings.");
                return;
            }

            string status = "Booked";
            string notes = txtBookingNotes.Text.Trim();
            // Read date from the DateTimePicker
            DateTime requestedDate = dtpBookingDate.Value.Date;

            // Append the requested date to notes so it is persisted without DB schema changes
            if (!string.IsNullOrEmpty(notes))
                notes += " | ";
            notes += $"RequestedDate:{requestedDate:yyyy-MM-dd}";

            await _bookingService.InsertBookingAsync(
                _selectedMemberId.Value,
                _selectedClassId.Value,
                status,
                notes);

    tslBkStatus.Text = $"Status: New booking created for {requestedDate:dd/MM/yyyy}.";
            await LoadBookingsForMemberAsync();
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookingId.Text, out int bookingId))
            {
                MessageBox.Show("Select a booking from the member's booking list.");
                return;
            }

            string status = cmbBookingStatus.SelectedItem?.ToString() ?? "Booked";
            string notes = txtBookingNotes.Text.Trim();

            await _bookingService.UpdateStatusAsync(bookingId, status, notes);
            tslBkStatus.Text = "Status: Booking updated.";
            await LoadBookingsForMemberAsync();
        }

        private async void btnMarkAttended_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookingId.Text, out int bookingId))
            {
                MessageBox.Show("Select a booking first.");
                return;
            }

            cmbBookingStatus.SelectedItem = "Attended";
            await _bookingService.UpdateStatusAsync(bookingId, "Attended", txtBookingNotes.Text.Trim());
            tslBkStatus.Text = "Status: Marked as Attended.";
            await LoadBookingsForMemberAsync();
        }

        private async void btnMarkNoShow_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookingId.Text, out int bookingId))
            {
                MessageBox.Show("Select a booking first.");
                return;
            }

            cmbBookingStatus.SelectedItem = "No-Show";
            await _bookingService.UpdateStatusAsync(bookingId, "No-Show", txtBookingNotes.Text.Trim());
            tslBkStatus.Text = "Status: Marked as No-Show.";
            await LoadBookingsForMemberAsync();
        }

        private async void btnDeleteBooking_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookingId.Text, out int bookingId))
            {
                MessageBox.Show("Select a booking to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this booking?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                await _bookingService.DeleteBookingAsync(bookingId);
                tslBkStatus.Text = "Status: Booking deleted.";
                txtBookingId.Clear();
                txtBookingNotes.Clear();
                await LoadBookingsForMemberAsync();
            }
        }

        private async void btnRefreshBookings_Click(object sender, EventArgs e)
        {
            await LoadClassesAsync();
            await LoadBookingsForMemberAsync();
        }
        // HOME – just go back to MainForm
        private void btnBkHome_Click(object sender, EventArgs e)
        {
            // BookingForm was opened from MainForm as a dialog
            // so just close it to return "home".
            this.Close();
        }
        // CLASSES – we don't have a separate Classes form yet,
        // so show a friendly message for the assignment.
        private void btnBkClasses_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
       "Class management screen will be implemented later.\n" +
       "For now, you can view all classes in the 'Available Bookings' list.",
       "Classes",
       MessageBoxButtons.OK,
       MessageBoxIcon.Information);
        }

        private void btnBkBookings_Click(object sender, EventArgs e)
        {
            tslBkStatus.Text = "Status: You are already on the Bookings screen.";
        }

        // MEMBERS – open the MemberForm so staff can manage member details.
        private void btnBkMembers_Click(object sender, EventArgs e)
        {
            using (var f = new MemberForm(_user, _role))
            {
                f.ShowDialog(this);
            }

            // After closing MemberForm, reload bookings for this member
            // in case anything changed.
            if (_selectedMemberId != null)
            {
                _ = LoadBookingsForMemberAsync();
            }
        }
        // LOGOUT – simple logout by restarting the application
        private void btnBkLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
        "Do you want to log out from the system?",
        "Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // restart app, will show LoginForm again
                Application.Restart();
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
