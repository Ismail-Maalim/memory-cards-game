using System;
using System.Windows.Forms;
using MemoryCards.Data;
using MemoryCards.Models;

namespace MemoryCards.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtUsername.Text = FileService.LoadLastUsername();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (username.Length == 0 || txtPassword.Text.Length == 0)
            {
                MessageBox.Show("Please enter your username and password.", "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user;
            try
            {
                user = UserRepository.ValidateLogin(username, txtPassword.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (user == null)
            {
                MessageBox.Show("Invalid username or password.", "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            FileService.SaveLastUsername(user.Username);
            var menu = new MainMenuForm(user);
            this.Hide();
            menu.FormClosed += (s, args) => this.Close();
            menu.Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var register = new RegisterForm())
            {
                if (register.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = register.CreatedUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}
