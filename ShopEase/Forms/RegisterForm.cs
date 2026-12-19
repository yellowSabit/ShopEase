using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Enable shop fields only when ShopOwner is selected
            grpShop.Enabled = (cmbRole.Text == "ShopOwner");
        }

        private bool ValidateInputs()
        {
            errorProvider.Clear();
            bool ok = true;

            if (Validator.IsEmpty(txtFullName.Text))
            {
                errorProvider.SetError(txtFullName, "Full name is required.");
                ok = false;
            }
            if (Validator.IsEmpty(txtUsername.Text) || txtUsername.Text.Trim().Length < 3)
            {
                errorProvider.SetError(txtUsername, "Username must be at least 3 characters.");
                ok = false;
            }
            if (Validator.IsEmpty(txtPassword.Text) || txtPassword.Text.Length < 4)
            {
                errorProvider.SetError(txtPassword, "Password must be at least 4 characters.");
                ok = false;
            }
            if (!Validator.IsValidEmail(txtEmail.Text))
            {
                errorProvider.SetError(txtEmail, "Enter a valid email address.");
                ok = false;
            }
            if (!Validator.IsValidPhone(txtPhone.Text))
            {
                errorProvider.SetError(txtPhone, "Enter a valid 11-digit BD mobile number.");
                ok = false;
            }
            if (cmbRole.SelectedIndex < 0)
            {
                errorProvider.SetError(cmbRole, "Please select a role.");
                ok = false;
            }
            if (cmbRole.Text == "ShopOwner")
            {
                if (Validator.IsEmpty(txtShopName.Text))
                {
                    errorProvider.SetError(txtShopName, "Shop name is required.");
                    ok = false;
                }
                if (cmbLocation.SelectedIndex < 0)
                {
                    errorProvider.SetError(cmbLocation, "Please select a shop location.");
                    ok = false;
                }
            }

            return ok;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                string username = txtUsername.Text.Trim();
                if (userRepository.UsernameExists(username))
                {
                    errorProvider.SetError(txtUsername, "This username is already taken.");
                    return;
                }
                if (userRepository.EmailExists(txtEmail.Text.Trim()))
                {
                    errorProvider.SetError(txtEmail, "This email is already registered.");
                    return;
                }

                bool isOwner = cmbRole.Text == "ShopOwner";
                userRepository.Register(txtFullName.Text.Trim(), username, txtPassword.Text,
                    txtEmail.Text.Trim(), txtPhone.Text.Trim(), cmbRole.Text,
                    isOwner ? txtShopName.Text.Trim() : null,
                    isOwner ? cmbLocation.Text : null);

                string message = isOwner
                    ? "Account created. The Super Admin must approve your shop before you can log in."
                    : "Account created. You can log in now.";

                MessageBox.Show(message, "Registration successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RegisteredUsername = username;
                this.DialogResult = DialogResult.OK; // closes the dialog
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
