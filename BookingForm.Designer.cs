namespace BOXTraining.UI
{
    partial class BookingForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookingForm));
            lblBkTitle = new Label();
            menuStrip1 = new MenuStrip();
            btnBkHome = new ToolStripMenuItem();
            btnBkClasses = new ToolStripMenuItem();
            btnBkBookings = new ToolStripMenuItem();
            btnBkMembers = new ToolStripMenuItem();
            btnBkLogout = new ToolStripMenuItem();
            panel1 = new Panel();
            btnSearchMember = new Button();
            txtSearchMember = new TextBox();
            lblSelectedMember = new Label();
            lblSearchMember = new Label();
            lblBkMemberTitle = new Label();
            panel2 = new Panel();
            dgvAvailableClasses = new DataGridView();
            lblAvailableClasses = new Label();
            panel3 = new Panel();
            btnRefreshBookings = new Button();
            btnMarkNoShow = new Button();
            btnDeleteBooking = new Button();
            btnMarkAttended = new Button();
            dgvMemberBookings = new DataGridView();
            lblMembersBooking = new Label();
            panel4 = new Panel();
            btnUpdateStatus = new Button();
            btnNewBooking = new Button();
            txtBookingId = new TextBox();
            txtBookingNotes = new TextBox();
            cmbBookingStatus = new ComboBox();
            lblBookingNotes = new Label();
            lblBookingClass = new Label();
            lblBookingMember = new Label();
            lblBookingId = new Label();
            lblBkDetailsTitle = new Label();
            statusMain = new StatusStrip();
            tslBkStatus = new ToolStripStatusLabel();
            tslBkUser = new ToolStripStatusLabel();
            tslBkTime = new ToolStripStatusLabel();
            tslBkDb = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            dtpBookingDate = new DateTimePicker();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableClasses).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMemberBookings).BeginInit();
            panel4.SuspendLayout();
            statusMain.SuspendLayout();
            SuspendLayout();
            // 
            // lblBkTitle
            // 
            lblBkTitle.AutoSize = true;
            lblBkTitle.Font = new Font("Impact", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBkTitle.Location = new Point(261, 9);
            lblBkTitle.Name = "lblBkTitle";
            lblBkTitle.Size = new Size(576, 48);
            lblBkTitle.TabIndex = 13;
            lblBkTitle.Text = "BOX Training Management System";
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { btnBkHome, btnBkClasses, btnBkBookings, btnBkMembers, btnBkLogout });
            menuStrip1.Location = new Point(299, 57);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(452, 33);
            menuStrip1.TabIndex = 14;
            menuStrip1.Text = "menuStrip1";
            // 
            // btnBkHome
            // 
            btnBkHome.Name = "btnBkHome";
            btnBkHome.Size = new Size(77, 29);
            btnBkHome.Text = "Home";
            btnBkHome.Click += btnBkHome_Click;
            // 
            // btnBkClasses
            // 
            btnBkClasses.Name = "btnBkClasses";
            btnBkClasses.Size = new Size(85, 29);
            btnBkClasses.Text = "Classes";
            btnBkClasses.Click += btnBkClasses_Click;
            // 
            // btnBkBookings
            // 
            btnBkBookings.Name = "btnBkBookings";
            btnBkBookings.Size = new Size(102, 29);
            btnBkBookings.Text = "Bookings";
            btnBkBookings.Click += btnBkBookings_Click;
            // 
            // btnBkMembers
            // 
            btnBkMembers.Name = "btnBkMembers";
            btnBkMembers.Size = new Size(95, 29);
            btnBkMembers.Text = "Member";
            btnBkMembers.Click += btnBkMembers_Click;
            // 
            // btnBkLogout
            // 
            btnBkLogout.Name = "btnBkLogout";
            btnBkLogout.Size = new Size(85, 29);
            btnBkLogout.Text = "Logout";
            btnBkLogout.Click += btnBkLogout_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSearchMember);
            panel1.Controls.Add(txtSearchMember);
            panel1.Controls.Add(lblSelectedMember);
            panel1.Controls.Add(lblSearchMember);
            panel1.Controls.Add(lblBkMemberTitle);
            panel1.Location = new Point(12, 104);
            panel1.Name = "panel1";
            panel1.Size = new Size(531, 135);
            panel1.TabIndex = 15;
            // 
            // btnSearchMember
            // 
            btnSearchMember.Location = new Point(249, 46);
            btnSearchMember.Name = "btnSearchMember";
            btnSearchMember.Size = new Size(112, 34);
            btnSearchMember.TabIndex = 2;
            btnSearchMember.Text = "Search";
            btnSearchMember.UseVisualStyleBackColor = true;
            btnSearchMember.Click += btnSearchMember_Click;
            // 
            // txtSearchMember
            // 
            txtSearchMember.Location = new Point(13, 77);
            txtSearchMember.Name = "txtSearchMember";
            txtSearchMember.Size = new Size(207, 29);
            txtSearchMember.TabIndex = 1;
            // 
            // lblSelectedMember
            // 
            lblSelectedMember.AutoSize = true;
            lblSelectedMember.Location = new Point(249, 96);
            lblSelectedMember.Name = "lblSelectedMember";
            lblSelectedMember.Size = new Size(129, 22);
            lblSelectedMember.TabIndex = 0;
            lblSelectedMember.Text = "Selected: (none)";
            // 
            // lblSearchMember
            // 
            lblSearchMember.AutoSize = true;
            lblSearchMember.Location = new Point(13, 52);
            lblSearchMember.Name = "lblSearchMember";
            lblSearchMember.Size = new Size(207, 22);
            lblSearchMember.TabIndex = 0;
            lblSearchMember.Text = "Search Member: ID or Name";
            // 
            // lblBkMemberTitle
            // 
            lblBkMemberTitle.AutoSize = true;
            lblBkMemberTitle.Location = new Point(13, 12);
            lblBkMemberTitle.Name = "lblBkMemberTitle";
            lblBkMemberTitle.Size = new Size(69, 22);
            lblBkMemberTitle.TabIndex = 0;
            lblBkMemberTitle.Text = "Member";
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvAvailableClasses);
            panel2.Controls.Add(lblAvailableClasses);
            panel2.Location = new Point(12, 245);
            panel2.Name = "panel2";
            panel2.Size = new Size(531, 217);
            panel2.TabIndex = 16;
            // 
            // dgvAvailableClasses
            // 
            dgvAvailableClasses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailableClasses.Location = new Point(13, 42);
            dgvAvailableClasses.Name = "dgvAvailableClasses";
            dgvAvailableClasses.RowHeadersWidth = 62;
            dgvAvailableClasses.Size = new Size(515, 164);
            dgvAvailableClasses.TabIndex = 1;
            dgvAvailableClasses.CellClick += dgvAvailableClasses_CellContentClick;
            dgvAvailableClasses.CellContentClick += dgvAvailableClasses_CellContentClick;
            // 
            // lblAvailableClasses
            // 
            lblAvailableClasses.AutoSize = true;
            lblAvailableClasses.Location = new Point(13, 17);
            lblAvailableClasses.Name = "lblAvailableClasses";
            lblAvailableClasses.Size = new Size(148, 22);
            lblAvailableClasses.TabIndex = 0;
            lblAvailableClasses.Text = "Available Bookings";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnRefreshBookings);
            panel3.Controls.Add(btnMarkNoShow);
            panel3.Controls.Add(btnDeleteBooking);
            panel3.Controls.Add(btnMarkAttended);
            panel3.Controls.Add(dgvMemberBookings);
            panel3.Controls.Add(lblMembersBooking);
            panel3.Location = new Point(549, 104);
            panel3.Name = "panel3";
            panel3.Size = new Size(607, 358);
            panel3.TabIndex = 16;
            // 
            // btnRefreshBookings
            // 
            btnRefreshBookings.Location = new Point(445, 313);
            btnRefreshBookings.Name = "btnRefreshBookings";
            btnRefreshBookings.Size = new Size(151, 34);
            btnRefreshBookings.TabIndex = 2;
            btnRefreshBookings.Text = "Refresh";
            btnRefreshBookings.UseVisualStyleBackColor = true;
            btnRefreshBookings.Click += btnRefreshBookings_Click;
            // 
            // btnMarkNoShow
            // 
            btnMarkNoShow.Location = new Point(445, 273);
            btnMarkNoShow.Name = "btnMarkNoShow";
            btnMarkNoShow.Size = new Size(151, 34);
            btnMarkNoShow.TabIndex = 2;
            btnMarkNoShow.Text = "Mark No Show";
            btnMarkNoShow.UseVisualStyleBackColor = true;
            btnMarkNoShow.Click += btnMarkNoShow_Click;
            // 
            // btnDeleteBooking
            // 
            btnDeleteBooking.Location = new Point(13, 313);
            btnDeleteBooking.Name = "btnDeleteBooking";
            btnDeleteBooking.Size = new Size(151, 34);
            btnDeleteBooking.TabIndex = 2;
            btnDeleteBooking.Text = "Delete Booking";
            btnDeleteBooking.UseVisualStyleBackColor = true;
            btnDeleteBooking.Click += btnDeleteBooking_Click;
            // 
            // btnMarkAttended
            // 
            btnMarkAttended.Location = new Point(13, 273);
            btnMarkAttended.Name = "btnMarkAttended";
            btnMarkAttended.Size = new Size(151, 34);
            btnMarkAttended.TabIndex = 2;
            btnMarkAttended.Text = "Mark Attended";
            btnMarkAttended.UseVisualStyleBackColor = true;
            btnMarkAttended.Click += btnMarkAttended_Click;
            // 
            // dgvMemberBookings
            // 
            dgvMemberBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMemberBookings.Location = new Point(13, 42);
            dgvMemberBookings.Name = "dgvMemberBookings";
            dgvMemberBookings.RowHeadersWidth = 62;
            dgvMemberBookings.Size = new Size(583, 225);
            dgvMemberBookings.TabIndex = 1;
            dgvMemberBookings.CellClick += dgvMemberBookings_CellContentClick;
            dgvMemberBookings.CellContentClick += dgvMemberBookings_CellContentClick;
            // 
            // lblMembersBooking
            // 
            lblMembersBooking.AutoSize = true;
            lblMembersBooking.Location = new Point(13, 17);
            lblMembersBooking.Name = "lblMembersBooking";
            lblMembersBooking.Size = new Size(151, 22);
            lblMembersBooking.TabIndex = 0;
            lblMembersBooking.Text = "Member's Bookings";
            // 
            // panel4
            // 
            panel4.Controls.Add(dtpBookingDate);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(btnUpdateStatus);
            panel4.Controls.Add(btnNewBooking);
            panel4.Controls.Add(txtBookingId);
            panel4.Controls.Add(txtBookingNotes);
            panel4.Controls.Add(cmbBookingStatus);
            panel4.Controls.Add(lblBookingNotes);
            panel4.Controls.Add(lblBookingClass);
            panel4.Controls.Add(lblBookingMember);
            panel4.Controls.Add(lblBookingId);
            panel4.Controls.Add(lblBkDetailsTitle);
            panel4.Location = new Point(12, 468);
            panel4.Name = "panel4";
            panel4.Size = new Size(1144, 247);
            panel4.TabIndex = 17;
            panel4.Paint += panel4_Paint;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(416, 104);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(129, 34);
            btnUpdateStatus.TabIndex = 3;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // btnNewBooking
            // 
            btnNewBooking.Location = new Point(416, 53);
            btnNewBooking.Name = "btnNewBooking";
            btnNewBooking.Size = new Size(129, 34);
            btnNewBooking.TabIndex = 3;
            btnNewBooking.Text = "New Booking";
            btnNewBooking.UseVisualStyleBackColor = true;
            btnNewBooking.Click += btnNewBooking_Click;
            // 
            // txtBookingId
            // 
            txtBookingId.Location = new Point(133, 50);
            txtBookingId.Name = "txtBookingId";
            txtBookingId.ReadOnly = true;
            txtBookingId.Size = new Size(182, 29);
            txtBookingId.TabIndex = 2;
            // 
            // txtBookingNotes
            // 
            txtBookingNotes.Location = new Point(133, 199);
            txtBookingNotes.Name = "txtBookingNotes";
            txtBookingNotes.Size = new Size(182, 29);
            txtBookingNotes.TabIndex = 2;
            // 
            // cmbBookingStatus
            // 
            cmbBookingStatus.FormattingEnabled = true;
            cmbBookingStatus.Location = new Point(133, 120);
            cmbBookingStatus.Name = "cmbBookingStatus";
            cmbBookingStatus.Size = new Size(182, 30);
            cmbBookingStatus.TabIndex = 1;
            // 
            // lblBookingNotes
            // 
            lblBookingNotes.AutoSize = true;
            lblBookingNotes.Location = new Point(12, 199);
            lblBookingNotes.Name = "lblBookingNotes";
            lblBookingNotes.Size = new Size(51, 22);
            lblBookingNotes.TabIndex = 0;
            lblBookingNotes.Text = "Notes";
            // 
            // lblBookingClass
            // 
            lblBookingClass.AutoSize = true;
            lblBookingClass.Location = new Point(13, 128);
            lblBookingClass.Name = "lblBookingClass";
            lblBookingClass.Size = new Size(50, 22);
            lblBookingClass.TabIndex = 0;
            lblBookingClass.Text = "Class";
            // 
            // lblBookingMember
            // 
            lblBookingMember.AutoSize = true;
            lblBookingMember.Location = new Point(13, 91);
            lblBookingMember.Name = "lblBookingMember";
            lblBookingMember.Size = new Size(124, 22);
            lblBookingMember.TabIndex = 0;
            lblBookingMember.Text = "Member: (none)";
            // 
            // lblBookingId
            // 
            lblBookingId.AutoSize = true;
            lblBookingId.Location = new Point(13, 53);
            lblBookingId.Name = "lblBookingId";
            lblBookingId.Size = new Size(88, 22);
            lblBookingId.TabIndex = 0;
            lblBookingId.Text = "Booking ID";
            // 
            // lblBkDetailsTitle
            // 
            lblBkDetailsTitle.AutoSize = true;
            lblBkDetailsTitle.Location = new Point(13, 18);
            lblBkDetailsTitle.Name = "lblBkDetailsTitle";
            lblBkDetailsTitle.Size = new Size(151, 22);
            lblBkDetailsTitle.TabIndex = 0;
            lblBkDetailsTitle.Text = " Available Bookings";
            // 
            // statusMain
            // 
            statusMain.Dock = DockStyle.None;
            statusMain.ImageScalingSize = new Size(24, 24);
            statusMain.Items.AddRange(new ToolStripItem[] { tslBkStatus, tslBkUser, tslBkTime, tslBkDb });
            statusMain.Location = new Point(345, 746);
            statusMain.Name = "statusMain";
            statusMain.Size = new Size(446, 32);
            statusMain.TabIndex = 18;
            statusMain.Text = "statusStrip1";
            // 
            // tslBkStatus
            // 
            tslBkStatus.Name = "tslBkStatus";
            tslBkStatus.Size = new Size(179, 25);
            tslBkStatus.Text = "toolStripStatusLabel1";
            // 
            // tslBkUser
            // 
            tslBkUser.Name = "tslBkUser";
            tslBkUser.Size = new Size(79, 25);
            tslBkUser.Text = "lblStatus";
            // 
            // tslBkTime
            // 
            tslBkTime.Name = "tslBkTime";
            tslBkTime.Size = new Size(68, 25);
            tslBkTime.Text = "tslTime";
            // 
            // tslBkDb
            // 
            tslBkDb.Name = "tslBkDb";
            tslBkDb.Size = new Size(103, 25);
            tslBkDb.Text = "lblStatusDb";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 167);
            label1.Name = "label1";
            label1.Size = new Size(43, 22);
            label1.TabIndex = 4;
            label1.Text = "Date";
            // 
            // dtpBookingDate
            // 
            dtpBookingDate.Location = new Point(133, 160);
            dtpBookingDate.Name = "dtpBookingDate";
            dtpBookingDate.Size = new Size(182, 29);
            dtpBookingDate.TabIndex = 5;
            // 
            // BookingForm
            // 
            AutoScaleDimensions = new SizeF(9F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1168, 777);
            Controls.Add(statusMain);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Controls.Add(lblBkTitle);
            Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "BookingForm";
            Text = "BookingForm";
            Load += BookingForm_Load;
            Click += BookingForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableClasses).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMemberBookings).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            statusMain.ResumeLayout(false);
            statusMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBkTitle;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem btnBkHome;
        private ToolStripMenuItem btnBkClasses;
        private ToolStripMenuItem btnBkBookings;
        private ToolStripMenuItem btnBkMembers;
        private ToolStripMenuItem btnBkLogout;
        private Panel panel1;
        private Button btnSearchMember;
        private TextBox txtSearchMember;
        private Label lblSelectedMember;
        private Label lblSearchMember;
        private Label lblBkMemberTitle;
        private Panel panel2;
        private DataGridView dgvAvailableClasses;
        private Label lblAvailableClasses;
        private Panel panel3;
        private DataGridView dgvMemberBookings;
        private Label lblMembersBooking;
        private Button btnRefreshBookings;
        private Button btnMarkNoShow;
        private Button btnDeleteBooking;
        private Button btnMarkAttended;
        private Panel panel4;
        private Label lblBookingNotes;
        private Label lblBookingClass;
        private Label lblBookingMember;
        private Label lblBookingId;
        private Label lblBkDetailsTitle;
        private TextBox txtBookingId;
        private TextBox txtBookingNotes;
        private ComboBox cmbBookingStatus;
        private Button btnUpdateStatus;
        private Button btnNewBooking;
        private StatusStrip statusMain;
        private ToolStripStatusLabel tslBkStatus;
        private ToolStripStatusLabel tslBkUser;
        private ToolStripStatusLabel tslBkTime;
        private ToolStripStatusLabel tslBkDb;
        private System.Windows.Forms.Timer timer1;
        private DateTimePicker dtpBookingDate;
        private Label label1;
    }
}