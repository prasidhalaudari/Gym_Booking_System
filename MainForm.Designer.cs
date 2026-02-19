namespace BOXTraining.UI
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            label4 = new Label();
            menuStrip1 = new MenuStrip();
            mnuMembers = new ToolStripMenuItem();
            mnuClasses = new ToolStripMenuItem();
            mnuBookings = new ToolStripMenuItem();
            mnuReports = new ToolStripMenuItem();
            mnuAccount = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            pnlQuick = new Panel();
            label1 = new Label();
            btnMyClasses = new Button();
            btnViewBookings = new Button();
            btnNewBooking = new Button();
            btnManageMembers = new Button();
            btnAddMember = new Button();
            pnldashboard = new Panel();
            tabDashboard = new TabControl();
            tabTodayClasses = new TabPage();
            dgvTodayClasses = new DataGridView();
            tabBookings = new TabPage();
            dgvBookings = new DataGridView();
            btnRefresh = new Button();
            btnOpenSelected = new Button();
            grpPendingBookings = new GroupBox();
            lblPendingBookings = new Label();
            grpTodaysClasses = new GroupBox();
            lblTodaysClasses = new Label();
            grpTotalMembers = new GroupBox();
            lblTotalMembers = new Label();
            lblDashboardTitle = new Label();
            lblStatusUser = new ToolStripStatusLabel();
            lblStatusTime = new ToolStripStatusLabel();
            lblStatusDb = new ToolStripStatusLabel();
            statusMain = new StatusStrip();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            pnlQuick.SuspendLayout();
            pnldashboard.SuspendLayout();
            tabDashboard.SuspendLayout();
            tabTodayClasses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTodayClasses).BeginInit();
            tabBookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            grpPendingBookings.SuspendLayout();
            grpTodaysClasses.SuspendLayout();
            grpTotalMembers.SuspendLayout();
            statusMain.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(266, 9);
            label4.Name = "label4";
            label4.Size = new Size(576, 48);
            label4.TabIndex = 11;
            label4.Text = "BOX Training Management System";
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.Font = new Font("Impact", 9F);
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuMembers, mnuClasses, mnuBookings, mnuReports, mnuAccount });
            menuStrip1.Location = new Point(310, 57);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(444, 30);
            menuStrip1.TabIndex = 13;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuMembers
            // 
            mnuMembers.Name = "mnuMembers";
            mnuMembers.Size = new Size(93, 26);
            mnuMembers.Text = "Members";
            mnuMembers.Click += mnuMembers_Click;
            // 
            // mnuClasses
            // 
            mnuClasses.Name = "mnuClasses";
            mnuClasses.Size = new Size(83, 26);
            mnuClasses.Text = "Classes";
            mnuClasses.Click += mnuClasses_Click;
            // 
            // mnuBookings
            // 
            mnuBookings.Name = "mnuBookings";
            mnuBookings.Size = new Size(94, 26);
            mnuBookings.Text = "Bookings";
            mnuBookings.Click += mnuBookings_Click;
            // 
            // mnuReports
            // 
            mnuReports.Name = "mnuReports";
            mnuReports.Size = new Size(82, 26);
            mnuReports.Text = "Reports";
            mnuReports.Click += mnuReports_Click;
            // 
            // mnuAccount
            // 
            mnuAccount.DropDownItems.AddRange(new ToolStripItem[] { mnuLogout, mnuExit });
            mnuAccount.Name = "mnuAccount";
            mnuAccount.Size = new Size(85, 26);
            mnuAccount.Text = "Account";
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(158, 34);
            mnuLogout.Text = "Logout";
            mnuLogout.Click += mnuLogout_Click;
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(158, 34);
            mnuExit.Text = "Exit";
            mnuExit.Click += mnuExit_Click;
            // 
            // pnlQuick
            // 
            pnlQuick.Controls.Add(label1);
            pnlQuick.Controls.Add(btnMyClasses);
            pnlQuick.Controls.Add(btnViewBookings);
            pnlQuick.Controls.Add(btnNewBooking);
            pnlQuick.Controls.Add(btnManageMembers);
            pnlQuick.Controls.Add(btnAddMember);
            pnlQuick.Location = new Point(11, 105);
            pnlQuick.Name = "pnlQuick";
            pnlQuick.Size = new Size(459, 460);
            pnlQuick.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 9F);
            label1.Location = new Point(15, 38);
            label1.Name = "label1";
            label1.Size = new Size(109, 22);
            label1.TabIndex = 1;
            label1.Text = "Quick Actions";
            // 
            // btnMyClasses
            // 
            btnMyClasses.Font = new Font("Impact", 9F);
            btnMyClasses.Location = new Point(15, 271);
            btnMyClasses.Name = "btnMyClasses";
            btnMyClasses.Size = new Size(253, 30);
            btnMyClasses.TabIndex = 0;
            btnMyClasses.Text = "My Classes (For Instructors Only)";
            btnMyClasses.UseVisualStyleBackColor = true;
            // 
            // btnViewBookings
            // 
            btnViewBookings.Font = new Font("Impact", 9F);
            btnViewBookings.Location = new Point(15, 225);
            btnViewBookings.Name = "btnViewBookings";
            btnViewBookings.Size = new Size(161, 30);
            btnViewBookings.TabIndex = 0;
            btnViewBookings.Text = "View Booking";
            btnViewBookings.UseVisualStyleBackColor = true;
            btnViewBookings.Click += btnViewBookings_Click;
            // 
            // btnNewBooking
            // 
            btnNewBooking.Font = new Font("Impact", 9F);
            btnNewBooking.Location = new Point(15, 174);
            btnNewBooking.Name = "btnNewBooking";
            btnNewBooking.Size = new Size(161, 30);
            btnNewBooking.TabIndex = 0;
            btnNewBooking.Text = "New Booking";
            btnNewBooking.UseVisualStyleBackColor = true;
            btnNewBooking.Click += btnNewBooking_Click;
            // 
            // btnManageMembers
            // 
            btnManageMembers.Font = new Font("Impact", 9F);
            btnManageMembers.Location = new Point(15, 126);
            btnManageMembers.Name = "btnManageMembers";
            btnManageMembers.Size = new Size(161, 30);
            btnManageMembers.TabIndex = 0;
            btnManageMembers.Text = "Manage Members";
            btnManageMembers.UseVisualStyleBackColor = true;
            btnManageMembers.Click += btnManageMembers_Click;
            // 
            // btnAddMember
            // 
            btnAddMember.Font = new Font("Impact", 9F);
            btnAddMember.Location = new Point(15, 79);
            btnAddMember.Name = "btnAddMember";
            btnAddMember.Size = new Size(161, 30);
            btnAddMember.TabIndex = 0;
            btnAddMember.Text = "Add Member";
            btnAddMember.UseVisualStyleBackColor = true;
            btnAddMember.Click += btnAddMember_Click;
            // 
            // pnldashboard
            // 
            pnldashboard.Controls.Add(tabDashboard);
            pnldashboard.Controls.Add(btnRefresh);
            pnldashboard.Controls.Add(btnOpenSelected);
            pnldashboard.Controls.Add(grpPendingBookings);
            pnldashboard.Controls.Add(grpTodaysClasses);
            pnldashboard.Controls.Add(grpTotalMembers);
            pnldashboard.Controls.Add(lblDashboardTitle);
            pnldashboard.Font = new Font("Impact", 9F);
            pnldashboard.Location = new Point(536, 105);
            pnldashboard.Name = "pnldashboard";
            pnldashboard.Size = new Size(557, 463);
            pnldashboard.TabIndex = 15;
            pnldashboard.Paint += panel1_Paint;
            // 
            // tabDashboard
            // 
            tabDashboard.Controls.Add(tabTodayClasses);
            tabDashboard.Controls.Add(tabBookings);
            tabDashboard.Location = new Point(20, 144);
            tabDashboard.Name = "tabDashboard";
            tabDashboard.SelectedIndex = 0;
            tabDashboard.Size = new Size(482, 276);
            tabDashboard.TabIndex = 5;
            // 
            // tabTodayClasses
            // 
            tabTodayClasses.Controls.Add(dgvTodayClasses);
            tabTodayClasses.Location = new Point(4, 31);
            tabTodayClasses.Name = "tabTodayClasses";
            tabTodayClasses.Padding = new Padding(3);
            tabTodayClasses.Size = new Size(474, 241);
            tabTodayClasses.TabIndex = 0;
            tabTodayClasses.Text = "Today's Classes";
            tabTodayClasses.UseVisualStyleBackColor = true;
            // 
            // dgvTodayClasses
            // 
            dgvTodayClasses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTodayClasses.Dock = DockStyle.Fill;
            dgvTodayClasses.Location = new Point(3, 3);
            dgvTodayClasses.Name = "dgvTodayClasses";
            dgvTodayClasses.RowHeadersWidth = 62;
            dgvTodayClasses.Size = new Size(468, 235);
            dgvTodayClasses.TabIndex = 0;
            // 
            // tabBookings
            // 
            tabBookings.Controls.Add(dgvBookings);
            tabBookings.Location = new Point(4, 31);
            tabBookings.Name = "tabBookings";
            tabBookings.Padding = new Padding(3);
            tabBookings.Size = new Size(474, 241);
            tabBookings.TabIndex = 1;
            tabBookings.Text = "Bookings";
            tabBookings.UseVisualStyleBackColor = true;
            // 
            // dgvBookings
            // 
            dgvBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBookings.Dock = DockStyle.Fill;
            dgvBookings.Location = new Point(3, 3);
            dgvBookings.Name = "dgvBookings";
            dgvBookings.RowHeadersWidth = 62;
            dgvBookings.Size = new Size(468, 235);
            dgvBookings.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(345, 426);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(112, 34);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnOpenSelected
            // 
            btnOpenSelected.Location = new Point(66, 426);
            btnOpenSelected.Name = "btnOpenSelected";
            btnOpenSelected.Size = new Size(136, 34);
            btnOpenSelected.TabIndex = 4;
            btnOpenSelected.Text = "Open Selected";
            btnOpenSelected.UseVisualStyleBackColor = true;
            btnOpenSelected.Click += btnOpenSelected_Click;
            // 
            // grpPendingBookings
            // 
            grpPendingBookings.Controls.Add(lblPendingBookings);
            grpPendingBookings.Location = new Point(345, 51);
            grpPendingBookings.Name = "grpPendingBookings";
            grpPendingBookings.Size = new Size(157, 87);
            grpPendingBookings.TabIndex = 2;
            grpPendingBookings.TabStop = false;
            grpPendingBookings.Text = "Pending Bookings";
            // 
            // lblPendingBookings
            // 
            lblPendingBookings.AutoSize = true;
            lblPendingBookings.Location = new Point(57, 36);
            lblPendingBookings.Name = "lblPendingBookings";
            lblPendingBookings.Size = new Size(20, 22);
            lblPendingBookings.TabIndex = 0;
            lblPendingBookings.Text = "3";
            // 
            // grpTodaysClasses
            // 
            grpTodaysClasses.Controls.Add(lblTodaysClasses);
            grpTodaysClasses.Location = new Point(174, 51);
            grpTodaysClasses.Name = "grpTodaysClasses";
            grpTodaysClasses.Size = new Size(141, 87);
            grpTodaysClasses.TabIndex = 2;
            grpTodaysClasses.TabStop = false;
            grpTodaysClasses.Text = "Today's Classes";
            grpTodaysClasses.Enter += groupBox1_Enter_1;
            // 
            // lblTodaysClasses
            // 
            lblTodaysClasses.AutoSize = true;
            lblTodaysClasses.Location = new Point(51, 36);
            lblTodaysClasses.Name = "lblTodaysClasses";
            lblTodaysClasses.Size = new Size(20, 22);
            lblTodaysClasses.TabIndex = 0;
            lblTodaysClasses.Text = "6";
            // 
            // grpTotalMembers
            // 
            grpTotalMembers.Controls.Add(lblTotalMembers);
            grpTotalMembers.Location = new Point(20, 51);
            grpTotalMembers.Name = "grpTotalMembers";
            grpTotalMembers.Size = new Size(131, 87);
            grpTotalMembers.TabIndex = 2;
            grpTotalMembers.TabStop = false;
            grpTotalMembers.Text = "Total Members";
            // 
            // lblTotalMembers
            // 
            lblTotalMembers.AutoSize = true;
            lblTotalMembers.Location = new Point(32, 36);
            lblTotalMembers.Name = "lblTotalMembers";
            lblTotalMembers.Size = new Size(36, 22);
            lblTotalMembers.TabIndex = 0;
            lblTotalMembers.Text = "125";
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Impact", 9F);
            lblDashboardTitle.Location = new Point(13, 20);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(155, 22);
            lblDashboardTitle.TabIndex = 1;
            lblDashboardTitle.Text = "Dashboard Overview";
            // 
            // lblStatusUser
            // 
            lblStatusUser.Name = "lblStatusUser";
            lblStatusUser.Size = new Size(179, 25);
            lblStatusUser.Text = "toolStripStatusLabel1";
            lblStatusUser.Click += toolStripStatusLabel1_Click;
            // 
            // lblStatusTime
            // 
            lblStatusTime.Name = "lblStatusTime";
            lblStatusTime.Size = new Size(117, 25);
            lblStatusTime.Text = "lblStatusTime";
            // 
            // lblStatusDb
            // 
            lblStatusDb.Name = "lblStatusDb";
            lblStatusDb.Size = new Size(103, 25);
            lblStatusDb.Text = "lblStatusDb";
            // 
            // statusMain
            // 
            statusMain.Dock = DockStyle.None;
            statusMain.ImageScalingSize = new Size(24, 24);
            statusMain.Items.AddRange(new ToolStripItem[] { lblStatusUser, lblStatusTime, lblStatusDb });
            statusMain.Location = new Point(319, 593);
            statusMain.Name = "statusMain";
            statusMain.Size = new Size(416, 32);
            statusMain.TabIndex = 16;
            statusMain.Text = "statusStrip1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1188, 634);
            Controls.Add(statusMain);
            Controls.Add(pnldashboard);
            Controls.Add(pnlQuick);
            Controls.Add(menuStrip1);
            Controls.Add(label4);
            Font = new Font("Impact", 9F);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlQuick.ResumeLayout(false);
            pnlQuick.PerformLayout();
            pnldashboard.ResumeLayout(false);
            pnldashboard.PerformLayout();
            tabDashboard.ResumeLayout(false);
            tabTodayClasses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTodayClasses).EndInit();
            tabBookings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            grpPendingBookings.ResumeLayout(false);
            grpPendingBookings.PerformLayout();
            grpTodaysClasses.ResumeLayout(false);
            grpTodaysClasses.PerformLayout();
            grpTotalMembers.ResumeLayout(false);
            grpTotalMembers.PerformLayout();
            statusMain.ResumeLayout(false);
            statusMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuMembers;
        private ToolStripMenuItem mnuClasses;
        private ToolStripMenuItem mnuBookings;
        private ToolStripMenuItem mnuReports;
        private ToolStripMenuItem mnuAccount;
        private ToolStripMenuItem mnuLogout;
        private ToolStripMenuItem mnuExit;
        private Panel pnlQuick;
        private Button btnMyClasses;
        private Button btnViewBookings;
        private Button btnNewBooking;
        private Button btnManageMembers;
        private Button btnAddMember;
        private Panel pnldashboard;
        private Label label1;
        private Label lblDashboardTitle;
        private GroupBox grpTotalMembers;
        private GroupBox grpPendingBookings;
        private Label lblPendingBookings;
        private GroupBox grpTodaysClasses;
        private Label lblTodaysClasses;
        private Label lblTotalMembers;
        private Button btnRefresh;
        private Button btnOpenSelected;
        private System.Windows.Forms.Timer timer1;
        private ToolStripStatusLabel lblStatusUser;
        private ToolStripStatusLabel lblStatusTime;
        private ToolStripStatusLabel lblStatusDb;
        private StatusStrip statusMain;
        private TabControl tabDashboard;
        private TabPage tabTodayClasses;
        private TabPage tabBookings;
        private DataGridView dgvTodayClasses;
        private DataGridView dgvBookings;
    }
}