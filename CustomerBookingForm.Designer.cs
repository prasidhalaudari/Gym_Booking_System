namespace BOXTraining.UI
{
    partial class CustomerBookingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerBookingForm));
            label1 = new Label();
            cmbClasses = new ComboBox();
            label2 = new Label();
            dtpDate = new DateTimePicker();
            panel1 = new Panel();
            btnCancelBooking = new Button();
            btnAddBooking = new Button();
            label3 = new Label();
            panel2 = new Panel();
            dgvMyBookings = new DataGridView();
            label4 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyBookings).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 61);
            label1.Name = "label1";
            label1.Size = new Size(115, 25);
            label1.TabIndex = 0;
            label1.Text = "Select Class:";
            // 
            // cmbClasses
            // 
            cmbClasses.FormattingEnabled = true;
            cmbClasses.Location = new Point(156, 56);
            cmbClasses.Name = "cmbClasses";
            cmbClasses.Size = new Size(189, 30);
            cmbClasses.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(35, 102);
            label2.Name = "label2";
            label2.Size = new Size(53, 25);
            label2.TabIndex = 0;
            label2.Text = "Date:";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(156, 102);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(189, 29);
            dtpDate.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCancelBooking);
            panel1.Controls.Add(btnAddBooking);
            panel1.Controls.Add(dtpDate);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmbClasses);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(411, 200);
            panel1.TabIndex = 3;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.Location = new Point(186, 163);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(159, 34);
            btnCancelBooking.TabIndex = 3;
            btnCancelBooking.Text = "Cancel Booking";
            btnCancelBooking.UseVisualStyleBackColor = true;
            btnCancelBooking.Click += btnCancelBooking_Click;
            // 
            // btnAddBooking
            // 
            btnAddBooking.Location = new Point(35, 163);
            btnAddBooking.Name = "btnAddBooking";
            btnAddBooking.Size = new Size(112, 34);
            btnAddBooking.TabIndex = 3;
            btnAddBooking.Text = "Add Booking";
            btnAddBooking.UseVisualStyleBackColor = true;
            btnAddBooking.Click += btnAddBooking_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(129, 13);
            label3.Name = "label3";
            label3.Size = new Size(116, 25);
            label3.TabIndex = 0;
            label3.Text = "New Booking";
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvMyBookings);
            panel2.Location = new Point(12, 243);
            panel2.Name = "panel2";
            panel2.Size = new Size(411, 200);
            panel2.TabIndex = 3;
            // 
            // dgvMyBookings
            // 
            dgvMyBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyBookings.Dock = DockStyle.Fill;
            dgvMyBookings.Location = new Point(0, 0);
            dgvMyBookings.Name = "dgvMyBookings";
            dgvMyBookings.RowHeadersWidth = 62;
            dgvMyBookings.Size = new Size(411, 200);
            dgvMyBookings.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 215);
            label4.Name = "label4";
            label4.Size = new Size(105, 25);
            label4.TabIndex = 0;
            label4.Text = "My Booking";
            // 
            // CustomerBookingForm
            // 
            AutoScaleDimensions = new SizeF(9F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(439, 489);
            Controls.Add(panel2);
            Controls.Add(label4);
            Controls.Add(panel1);
            Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "CustomerBookingForm";
            Text = "CustomerBookingForm";
            Load += CustomerBookingForm_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMyBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbClasses;
        private Label label2;
        private DateTimePicker dtpDate;
        private Panel panel1;
        private Button btnAddBooking;
        private Label label3;
        private Panel panel2;
        private Label label4;
        private DataGridView dgvMyBookings;
        private Button btnCancelBooking;
    }
}