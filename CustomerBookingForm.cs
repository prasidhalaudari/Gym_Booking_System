using BOXTraining.BLL;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BOXTraining.UI

{
    
    public partial class CustomerBookingForm : Form
    {
        private readonly string _user;          // logged-in username (email)
        private readonly BookingService _service = new BookingService();

        public CustomerBookingForm(string user)
        {
            InitializeComponent();
            _user = user;
        }
        private async void CustomerBookingForm_Load(object sender, EventArgs e)
        {
            await LoadClassesAsync();
            await LoadMyBookingsAsync();
        }


        private async void btnAddBooking_Click(object sender, EventArgs e)
        {
            if (cmbClasses.SelectedValue == null)
            {
                MessageBox.Show("Please select a class.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int classId = Convert.ToInt32(cmbClasses.SelectedValue);
                DateTime bookingDate = dtpDate.Value.Date;

                // Call BookingService to create a new booking for this user
                bool ok = await _service.CreateBookingForCustomerAsync(_user, classId, bookingDate);

                if (ok)
                {
                    MessageBox.Show("Booking created successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadMyBookingsAsync();
                }
                else
                {
                    MessageBox.Show("Booking failed. Try again.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating booking: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void CustomerBookingForm_Load_1(object sender, EventArgs e)
        {
            await LoadClassesAsync();
            await LoadMyBookingsAsync();
        }
                private async Task LoadClassesAsync()
            {
                try
                {
                    // Assumes your BookingService has something like GetAvailableClassesAsync().
                    // If the name is different, adjust it accordingly.
                    DataTable dt = await _service.GetAvailableClassesAsync();
                    cmbClasses.DisplayMember = "ClassName";   // adjust column names
                    cmbClasses.ValueMember = "ClassId";
                    cmbClasses.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load classes: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


            private async Task LoadMyBookingsAsync()
            {
                try
                {
                    // You need a method in BookingService that returns bookings by customer.
                    // E.g. GetBookingsByCustomerAsync(email)
                    DataTable dt = await _service.GetBookingsByCustomerAsync(_user);
                    dgvMyBookings.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load your bookings: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } 
        

           
        
        private async void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dgvMyBookings.CurrentRow == null)
            {
                MessageBox.Show("Select a booking to cancel.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Cancel this booking?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var rowView = dgvMyBookings.CurrentRow.DataBoundItem as DataRowView;
                if (rowView == null) return;

                int bookingId = Convert.ToInt32(rowView.Row["BookingId"]);

                bool ok = await _service.CancelBookingAsync(bookingId, _user);
                if (ok)
                {
                    MessageBox.Show("Booking cancelled.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadMyBookingsAsync();
                }
                else
                {
                    MessageBox.Show("Cancel failed.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cancelling booking: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

