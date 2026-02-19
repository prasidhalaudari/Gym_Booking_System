namespace BOXTraining.UI
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtusername = new TextBox();
            txtpassword = new TextBox();
            cmbrole = new ComboBox();
            btnlogin = new Button();
            btnclear = new Button();
            btnexit = new Button();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 10F);
            label1.Location = new Point(163, 120);
            label1.Name = "label1";
            label1.Size = new Size(94, 25);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 10F);
            label2.Location = new Point(163, 160);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 10F);
            label3.Location = new Point(163, 201);
            label3.Name = "label3";
            label3.Size = new Size(48, 25);
            label3.TabIndex = 2;
            label3.Text = "Role";
            // 
            // txtusername
            // 
            txtusername.Location = new Point(280, 117);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(182, 32);
            txtusername.TabIndex = 3;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(280, 160);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(182, 32);
            txtpassword.TabIndex = 4;
            txtpassword.UseSystemPasswordChar = true;
            // 
            // cmbrole
            // 
            cmbrole.FormattingEnabled = true;
            cmbrole.Location = new Point(280, 198);
            cmbrole.Name = "cmbrole";
            cmbrole.Size = new Size(182, 33);
            cmbrole.TabIndex = 5;
            // 
            // btnlogin
            // 
            btnlogin.Font = new Font("Impact", 10F);
            btnlogin.Location = new Point(154, 276);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(112, 34);
            btnlogin.TabIndex = 6;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click;
            // 
            // btnclear
            // 
            btnclear.Font = new Font("Impact", 10F);
            btnclear.Location = new Point(308, 276);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(112, 34);
            btnclear.TabIndex = 7;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = true;
            btnclear.Click += btnclear_Click;
            // 
            // btnexit
            // 
            btnexit.Font = new Font("Impact", 10F);
            btnexit.Location = new Point(464, 276);
            btnexit.Name = "btnexit";
            btnexit.Size = new Size(112, 34);
            btnexit.TabIndex = 8;
            btnexit.Text = "Exit";
            btnexit.UseVisualStyleBackColor = true;
            btnexit.Click += btnexit_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(86, 25);
            label4.Name = "label4";
            label4.Size = new Size(576, 48);
            label4.TabIndex = 10;
            label4.Text = "BOX Training Management System";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Impact", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(86, 382);
            label5.Name = "label5";
            label5.Size = new Size(612, 48);
            label5.TabIndex = 10;
            label5.Text = "BOX Training - Auckland | Since 2004";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveBorder;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnexit);
            Controls.Add(btnclear);
            Controls.Add(btnlogin);
            Controls.Add(cmbrole);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Impact", 10F);
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtusername;
        private TextBox txtpassword;
        private ComboBox cmbrole;
        private Button btnlogin;
        private Button btnclear;
        private Button btnexit;
        private Label label4;
        private Label label5;
    }
}