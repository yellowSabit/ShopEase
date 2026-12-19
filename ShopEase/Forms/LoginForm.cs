using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private int failedAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            // 1) Validate the input BEFORE touching the database
            if (Validator.IsEmpty(txtUsername.Text) || Validator.IsEmpty(txtPassword.Text))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                // 2) Ask the database (parameterized query inside UserRepository)
                string error;
                User user = userRepository.Login(txtUsername.Text.Trim(), txtPassword.Text, out error);

                if (user == null)
                {
                    failedAttempts++;
                    lblMessage.Text = error + " (attempt " + failedAttempts + " of 3)";
                    txtPassword.Clear();
                    txtPassword.Focus();

                    if (failedAttempts >= 3)
                    {
                        btnLogin.Enabled = false;
                        lblMessage.Text = "Too many failed attempts. Please restart the application.";
                    }
                    return;
                }

                // 3) Success: remember the user and open HIS dashboard
                failedAttempts = 0;
                Session.CurrentUser = user;

                Form dashboard = user.CreateDashboard(); // polymorphism decides which form
                dashboard.FormClosed += Dashboard_FormClosed; // come back here after logout
                dashboard.Show();
                this.Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot reach the database.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Runs when the dashboard is closed (Logout button or the X button)
        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Session.Logout();
            txtUsername.Clear();
            txtPassword.Clear();
            lblMessage.Text = "";
            this.Show();
            txtUsername.Focus();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisterForm reg = new RegisterForm())
            {
                if (reg.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = reg.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void lnkTestConnection_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string msg;
            bool ok = DbHelper.TestConnection(out msg);
            MessageBox.Show(msg, "Database Connection", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
    }
}
