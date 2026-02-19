namespace BOXTraining.UI
{
    partial class MemberForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MemberForm));
            lblTitle = new Label();
            menuStrip1 = new MenuStrip();
            mnuHome = new ToolStripMenuItem();
            mnuClasses = new ToolStripMenuItem();
            mnuBookings = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();
            pnlMemberDetails = new Panel();
            dtpEndDate = new DateTimePicker();
            dtpStartDate = new DateTimePicker();
            cmbRenewalStatus = new ComboBox();
            cmbMembershipType = new ComboBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtFullName = new TextBox();
            txtMemberId = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pnlMemberRecords = new Panel();
            dgvMembers = new DataGridView();
            lblMembersRecords = new Label();
            statusMain = new StatusStrip();
            tslStatus = new ToolStripStatusLabel();
            tslUser = new ToolStripStatusLabel();
            tslTime = new ToolStripStatusLabel();
            tslDb = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            label10 = new Label();
            txtSearch = new TextBox();
            btnSearchGo = new Button();
            menuStrip1.SuspendLayout();
            pnlMemberDetails.SuspendLayout();
            pnlMemberRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            statusMain.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Impact", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(292, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(576, 48);
            lblTitle.TabIndex = 12;
            lblTitle.Text = "BOX Training Management System";
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHome, mnuClasses, mnuBookings, mnuLogout });
            menuStrip1.Location = new Point(384, 67);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(537, 33);
            menuStrip1.TabIndex = 13;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHome
            // 
            mnuHome.Name = "mnuHome";
            mnuHome.Size = new Size(77, 29);
            mnuHome.Text = "Home";
            mnuHome.Click += mnuHome_Click;
            // 
            // mnuClasses
            // 
            mnuClasses.Name = "mnuClasses";
            mnuClasses.Size = new Size(85, 29);
            mnuClasses.Text = "Classes";
            mnuClasses.Click += mnuClasses_Click;
            // 
            // mnuBookings
            // 
            mnuBookings.Name = "mnuBookings";
            mnuBookings.Size = new Size(102, 29);
            mnuBookings.Text = "Bookings";
            mnuBookings.Click += mnuBookings_Click;
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(85, 29);
            mnuLogout.Text = "Logout";
            mnuLogout.Click += mnuLogout_Click;
            // 
            // pnlMemberDetails
            // 
            pnlMemberDetails.Controls.Add(dtpEndDate);
            pnlMemberDetails.Controls.Add(dtpStartDate);
            pnlMemberDetails.Controls.Add(cmbRenewalStatus);
            pnlMemberDetails.Controls.Add(cmbMembershipType);
            pnlMemberDetails.Controls.Add(txtPhone);
            pnlMemberDetails.Controls.Add(txtEmail);
            pnlMemberDetails.Controls.Add(txtFullName);
            pnlMemberDetails.Controls.Add(txtMemberId);
            pnlMemberDetails.Controls.Add(label9);
            pnlMemberDetails.Controls.Add(label8);
            pnlMemberDetails.Controls.Add(label7);
            pnlMemberDetails.Controls.Add(label6);
            pnlMemberDetails.Controls.Add(label5);
            pnlMemberDetails.Controls.Add(label4);
            pnlMemberDetails.Controls.Add(label3);
            pnlMemberDetails.Controls.Add(label2);
            pnlMemberDetails.Controls.Add(label1);
            pnlMemberDetails.Location = new Point(12, 115);
            pnlMemberDetails.Name = "pnlMemberDetails";
            pnlMemberDetails.Size = new Size(524, 375);
            pnlMemberDetails.TabIndex = 14;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Font = new Font("Impact", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpEndDate.Location = new Point(156, 274);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(181, 27);
            dtpEndDate.TabIndex = 3;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Font = new Font("Impact", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpStartDate.Location = new Point(156, 235);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(181, 27);
            dtpStartDate.TabIndex = 3;
            // 
            // cmbRenewalStatus
            // 
            cmbRenewalStatus.FormattingEnabled = true;
            cmbRenewalStatus.Location = new Point(156, 314);
            cmbRenewalStatus.Name = "cmbRenewalStatus";
            cmbRenewalStatus.Size = new Size(182, 30);
            cmbRenewalStatus.TabIndex = 2;
            // 
            // cmbMembershipType
            // 
            cmbMembershipType.FormattingEnabled = true;
            cmbMembershipType.Location = new Point(156, 193);
            cmbMembershipType.Name = "cmbMembershipType";
            cmbMembershipType.Size = new Size(182, 30);
            cmbMembershipType.TabIndex = 2;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(156, 151);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(181, 29);
            txtPhone.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(156, 115);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(181, 29);
            txtEmail.TabIndex = 1;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(156, 78);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(181, 29);
            txtFullName.TabIndex = 1;
            // 
            // txtMemberId
            // 
            txtMemberId.Location = new Point(156, 41);
            txtMemberId.Name = "txtMemberId";
            txtMemberId.Size = new Size(181, 29);
            txtMemberId.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 317);
            label9.Name = "label9";
            label9.Size = new Size(120, 22);
            label9.TabIndex = 0;
            label9.Text = "Renewal Status";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 278);
            label8.Name = "label8";
            label8.Size = new Size(71, 22);
            label8.TabIndex = 0;
            label8.Text = "End Date";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 239);
            label7.Name = "label7";
            label7.Size = new Size(80, 22);
            label7.TabIndex = 0;
            label7.Text = "Start Date";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 196);
            label6.Name = "label6";
            label6.Size = new Size(137, 22);
            label6.TabIndex = 0;
            label6.Text = "Membership Type";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 154);
            label5.Name = "label5";
            label5.Size = new Size(55, 22);
            label5.TabIndex = 0;
            label5.Text = "Phone";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 118);
            label4.Name = "label4";
            label4.Size = new Size(49, 22);
            label4.TabIndex = 0;
            label4.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 81);
            label3.Name = "label3";
            label3.Size = new Size(80, 22);
            label3.TabIndex = 0;
            label3.Text = "Full Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 44);
            label2.Name = "label2";
            label2.Size = new Size(87, 22);
            label2.TabIndex = 0;
            label2.Text = "Member ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(165, 29);
            label1.TabIndex = 0;
            label1.Text = "Member Details";
            // 
            // pnlMemberRecords
            // 
            pnlMemberRecords.Controls.Add(dgvMembers);
            pnlMemberRecords.Controls.Add(lblMembersRecords);
            pnlMemberRecords.Location = new Point(614, 115);
            pnlMemberRecords.Name = "pnlMemberRecords";
            pnlMemberRecords.Size = new Size(505, 375);
            pnlMemberRecords.TabIndex = 14;
            // 
            // dgvMembers
            // 
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembers.Location = new Point(18, 44);
            dgvMembers.Name = "dgvMembers";
            dgvMembers.RowHeadersWidth = 62;
            dgvMembers.Size = new Size(469, 225);
            dgvMembers.TabIndex = 0;
            dgvMembers.CellContentClick += dgvMembers_CellContentClick;
            // 
            // lblMembersRecords
            // 
            lblMembersRecords.AutoSize = true;
            lblMembersRecords.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMembersRecords.Location = new Point(18, 9);
            lblMembersRecords.Name = "lblMembersRecords";
            lblMembersRecords.Size = new Size(179, 29);
            lblMembersRecords.TabIndex = 0;
            lblMembersRecords.Text = "Member Records";
            // 
            // statusMain
            // 
            statusMain.Dock = DockStyle.None;
            statusMain.ImageScalingSize = new Size(24, 24);
            statusMain.Items.AddRange(new ToolStripItem[] { tslStatus, tslUser, tslTime, tslDb });
            statusMain.Location = new Point(331, 580);
            statusMain.Name = "statusMain";
            statusMain.Size = new Size(446, 32);
            statusMain.TabIndex = 17;
            statusMain.Text = "statusStrip1";
            // 
            // tslStatus
            // 
            tslStatus.Name = "tslStatus";
            tslStatus.Size = new Size(179, 25);
            tslStatus.Text = "toolStripStatusLabel1";
            // 
            // tslUser
            // 
            tslUser.Name = "tslUser";
            tslUser.Size = new Size(79, 25);
            tslUser.Text = "lblStatus";
            // 
            // tslTime
            // 
            tslTime.Name = "tslTime";
            tslTime.Size = new Size(68, 25);
            tslTime.Text = "tslTime";
            // 
            // tslDb
            // 
            tslDb.Name = "tslDb";
            tslDb.Size = new Size(103, 25);
            tslDb.Text = "lblStatusDb";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(18, 526);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 18;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(154, 526);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 18;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(292, 526);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(424, 526);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 18;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(553, 531);
            label10.Name = "label10";
            label10.Size = new Size(83, 29);
            label10.TabIndex = 19;
            label10.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(642, 529);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(181, 29);
            txtSearch.TabIndex = 1;
            // 
            // btnSearchGo
            // 
            btnSearchGo.Location = new Point(841, 529);
            btnSearchGo.Name = "btnSearchGo";
            btnSearchGo.Size = new Size(112, 34);
            btnSearchGo.TabIndex = 20;
            btnSearchGo.Text = "Go";
            btnSearchGo.UseVisualStyleBackColor = true;
            btnSearchGo.Click += btnSearchGo_Click;
            // 
            // MemberForm
            // 
            AutoScaleDimensions = new SizeF(9F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1142, 621);
            Controls.Add(btnSearchGo);
            Controls.Add(label10);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(txtSearch);
            Controls.Add(btnAdd);
            Controls.Add(statusMain);
            Controls.Add(pnlMemberRecords);
            Controls.Add(pnlMemberDetails);
            Controls.Add(lblTitle);
            Controls.Add(menuStrip1);
            Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MainMenuStrip = menuStrip1;
            Name = "MemberForm";
            Text = "MemberForm";
            Load += MemberForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlMemberDetails.ResumeLayout(false);
            pnlMemberDetails.PerformLayout();
            pnlMemberRecords.ResumeLayout(false);
            pnlMemberRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            statusMain.ResumeLayout(false);
            statusMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHome;
        private ToolStripMenuItem mnuClasses;
        private ToolStripMenuItem mnuBookings;
        private ToolStripMenuItem mnuLogout;
        private Panel pnlMemberDetails;
        private Panel pnlMemberRecords;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpEndDate;
        private DateTimePicker dtpStartDate;
        private ComboBox cmbRenewalStatus;
        private ComboBox cmbMembershipType;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtFullName;
        private TextBox txtMemberId;
        private DataGridView dgvMembers;
        private Label lblMembersRecords;
        private StatusStrip statusMain;
        private ToolStripStatusLabel tslUser;
        private ToolStripStatusLabel tslTime;
        private ToolStripStatusLabel tslDb;
        private System.Windows.Forms.Timer timer1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label label10;
        private TextBox txtSearch;
        private Button btnSearchGo;
        private ToolStripStatusLabel tslStatus;
    }
}