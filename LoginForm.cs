using BOXTraining.BLL;
using BOXTraining.DAL;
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
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
            if (cmbrole.Items.Count == 0)
                cmbrole.Items.AddRange(new object[] { "Staff", "Instructor", "Customer" });
        }

        private async void btnlogin_Click(object sender, EventArgs e)
        {
            try
            {
                bool ok = await _auth.LoginAsync(
                    txtusername.Text.Trim(),
                    txtpassword.Text.Trim(),
                    cmbrole.Text);

                if (ok)
                {
                    MessageBox.Show("Login successful.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    new MainForm(cmbrole.Text, txtusername.Text.Trim()).Show();
                }
                else
                {
                    MessageBox.Show("Invalid username, password, or role.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtpassword.Clear();
            cmbrole.SelectedIndex = -1;
            txtusername.Focus();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
    }
}
