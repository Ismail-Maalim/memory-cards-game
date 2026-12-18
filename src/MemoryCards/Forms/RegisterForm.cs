using System;
using System.Windows.Forms;
using MemoryCards.Data;

namespace MemoryCards.Forms
{
    public partial class RegisterForm : Form
    {
        public string CreatedUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (username.Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters long.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }
            if (txtPassword.Text.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters long.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }

            try
            {
                if (UserRepository.UsernameExists(username))
                {
                    MessageBox.Show("This username is already taken.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }
                UserRepository.CreateUser(username, txtPassword.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CreatedUsername = username;
            MessageBox.Show("Account created successfully. You can sign in now.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
