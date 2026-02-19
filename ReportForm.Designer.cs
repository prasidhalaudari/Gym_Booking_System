namespace BOXTraining.UI
{
    partial class ReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) //Polymorphism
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportForm));
            lblTitle = new Label();
            panel1 = new Panel();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnClose = new Button();
            btnExportCSV = new Button();
            btnExportTxt = new Button();
            lblTotalBookings = new Label();
            lblPendingBookings = new Label();
            lblTotalClasses = new Label();
            lblTotalMembers = new Label();
            lbltodaysclassgrid = new Label();
            panel2 = new Panel();
            dgvTodayClasses = new DataGridView();
            BtnExportRtf = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTodayClasses).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Impact", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(203, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(576, 48);
            lblTitle.TabIndex = 13;
            lblTitle.Text = "BOX Training Management System";
            // 
            // panel1
            // 
            panel1.Controls.Add(BtnExportRtf);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(btnExportCSV);
            panel1.Controls.Add(btnExportTxt);
            panel1.Controls.Add(lblTotalBookings);
            panel1.Controls.Add(lblPendingBookings);
            panel1.Controls.Add(lblTotalClasses);
            panel1.Controls.Add(lblTotalMembers);
            panel1.Location = new Point(12, 83);
            panel1.Name = "panel1";
            panel1.Size = new Size(979, 161);
            panel1.TabIndex = 14;
            panel1.Paint += panel1_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(-2, 132);
            label4.Name = "label4";
            label4.Size = new Size(187, 29);
            label4.TabIndex = 2;
            label4.Text = "Pending Bookings";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, 89);
            label3.Name = "label3";
            label3.Size = new Size(155, 29);
            label3.TabIndex = 2;
            label3.Text = "Total Bookings";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 51);
            label2.Name = "label2";
            label2.Size = new Size(141, 29);
            label2.TabIndex = 2;
            label2.Text = "Total Classes";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 12);
            label1.Name = "label1";
            label1.Size = new Size(157, 29);
            label1.TabIndex = 2;
            label1.Text = "Total Members";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(837, 72);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(112, 34);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnExportCSV
            // 
            btnExportCSV.Location = new Point(511, 72);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(112, 34);
            btnExportCSV.TabIndex = 1;
            btnExportCSV.Text = "Export CSV";
            btnExportCSV.UseVisualStyleBackColor = true;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnExportTxt
            // 
            btnExportTxt.Location = new Point(341, 72);
            btnExportTxt.Name = "btnExportTxt";
            btnExportTxt.Size = new Size(112, 34);
            btnExportTxt.TabIndex = 1;
            btnExportTxt.Text = "Export Text";
            btnExportTxt.UseVisualStyleBackColor = true;
            btnExportTxt.Click += btnExportTxt_Click;
            // 
            // lblTotalBookings
            // 
            lblTotalBookings.AutoSize = true;
            lblTotalBookings.Font = new Font("Impact", 12F);
            lblTotalBookings.Location = new Point(191, 89);
            lblTotalBookings.Name = "lblTotalBookings";
            lblTotalBookings.Size = new Size(70, 29);
            lblTotalBookings.TabIndex = 0;
            lblTotalBookings.Text = "label1";
            // 
            // lblPendingBookings
            // 
            lblPendingBookings.AutoSize = true;
            lblPendingBookings.Font = new Font("Impact", 12F);
            lblPendingBookings.Location = new Point(191, 132);
            lblPendingBookings.Name = "lblPendingBookings";
            lblPendingBookings.Size = new Size(70, 29);
            lblPendingBookings.TabIndex = 0;
            lblPendingBookings.Text = "label1";
            // 
            // lblTotalClasses
            // 
            lblTotalClasses.AutoSize = true;
            lblTotalClasses.Font = new Font("Impact", 12F);
            lblTotalClasses.Location = new Point(191, 51);
            lblTotalClasses.Name = "lblTotalClasses";
            lblTotalClasses.Size = new Size(70, 29);
            lblTotalClasses.TabIndex = 0;
            lblTotalClasses.Text = "label1";
            // 
            // lblTotalMembers
            // 
            lblTotalMembers.AutoSize = true;
            lblTotalMembers.Font = new Font("Impact", 12F);
            lblTotalMembers.Location = new Point(191, 12);
            lblTotalMembers.Name = "lblTotalMembers";
            lblTotalMembers.Size = new Size(70, 29);
            lblTotalMembers.TabIndex = 0;
            lblTotalMembers.Text = "label1";
            // 
            // lbltodaysclassgrid
            // 
            lbltodaysclassgrid.AutoSize = true;
            lbltodaysclassgrid.Font = new Font("Impact", 12F);
            lbltodaysclassgrid.Location = new Point(12, 247);
            lbltodaysclassgrid.Name = "lbltodaysclassgrid";
            lbltodaysclassgrid.Size = new Size(226, 29);
            lbltodaysclassgrid.TabIndex = 0;
            lbltodaysclassgrid.Text = "Today's Classes (Grid)";
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvTodayClasses);
            panel2.Location = new Point(12, 279);
            panel2.Name = "panel2";
            panel2.Size = new Size(979, 285);
            panel2.TabIndex = 15;
            // 
            // dgvTodayClasses
            // 
            dgvTodayClasses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTodayClasses.Location = new Point(0, 0);
            dgvTodayClasses.Name = "dgvTodayClasses";
            dgvTodayClasses.RowHeadersWidth = 62;
            dgvTodayClasses.Size = new Size(979, 285);
            dgvTodayClasses.TabIndex = 0;
            // 
            // BtnExportRtf
            // 
            BtnExportRtf.Location = new Point(664, 72);
            BtnExportRtf.Name = "BtnExportRtf";
            BtnExportRtf.Size = new Size(112, 34);
            BtnExportRtf.TabIndex = 3;
            BtnExportRtf.Text = "Export RTF";
            BtnExportRtf.UseVisualStyleBackColor = true;
            BtnExportRtf.Click += BtnExportRtf_Click_1;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(9F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1003, 604);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblTitle);
            Controls.Add(lbltodaysclassgrid);
            Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "ReportForm";
            Text = "ReportForm";
            Load += ReportForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTodayClasses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Panel panel1;
        private Label lbltodaysclassgrid;
        private Label lblTotalBookings;
        private Label lblTotalClasses;
        private Label lblTotalMembers;
        private Panel panel2;
        private DataGridView dgvTodayClasses;
        private Button btnClose;
        private Button btnExportCSV;
        private Button btnExportTxt;
        private Label lblPendingBookings;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label3;
        private Button BtnExportRtf;
    }
}