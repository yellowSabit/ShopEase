using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Utils;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ShopEase.Data;     // DbHelper, 
using ShopEase.Models;   // User
using ShopEase.Utils;    // PasswordHasher

namespace ShopEase.Forms
{
    // Lab 09, Task 5 (part 2): SQL injection demo.
    // The UNSAFE button is deliberately wrong and exists ONLY in this form.
    // The SAFE button calls the real, parameterized login of the project.
    public class InjectionForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtSql;
        private Button btnUnsafe;
        private Button btnSafe;
        private Label lblResult;

        public InjectionForm()
        {
            BuildUi();
        }

        // ---------- UI (built in code, so no Designer file is needed) ----------
        private void BuildUi()
        {
            Text = "SQL Injection Demo (Lab 09)";
            ClientSize = new Size(560, 400);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label lblUser = new Label { Text = "Username", Location = new Point(20, 20), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(20, 42), Width = 300 };

            Label lblPass = new Label { Text = "Password", Location = new Point(20, 76), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(20, 98), Width = 300, UseSystemPasswordChar = true };

            btnUnsafe = new Button
            {
                Text = "Unsafe login (string concatenation)",
                Location = new Point(20, 140),
                Size = new Size(250, 32),
                BackColor = Color.IndianRed,
                ForeColor = Color.White
            };
            btnUnsafe.Click += btnUnsafe_Click;

            btnSafe = new Button
            {
                Text = "Safe login (parameters)",
                Location = new Point(285, 140),
                Size = new Size(250, 32),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White
            };
            btnSafe.Click += btnSafe_Click;

            Label lblSqlCaption = new Label { Text = "SQL text sent to the server:", Location = new Point(20, 190), AutoSize = true };
            txtSql = new TextBox
            {
                Location = new Point(20, 212),
                Size = new Size(515, 90),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9F)
            };

            lblResult = new Label
            {
                Location = new Point(20, 320),
                Size = new Size(515, 60),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Text = "Result will appear here."
            };

            Controls.AddRange(new Control[]
            {
                lblUser, txtUsername, lblPass, txtPassword,
                btnUnsafe, btnSafe, lblSqlCaption, txtSql, lblResult
            });

            AcceptButton = btnSafe;
        }

        
        private void btnUnsafe_Click(object sender, EventArgs e)
        {
            
            string sql = "SELECT FullName, Role FROM Users WHERE Username = '" + txtUsername.Text +
                         "' AND PasswordHash = '" + PasswordHasher.Hash(txtPassword.Text) + "'";
            txtSql.Text = sql;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    ShowResult(cmd);
                }
            }
            catch (SqlException ex)
            {
                lblResult.ForeColor = Color.DarkOrange;
                lblResult.Text = "SQL error: " + ex.Message;
            }
        }

        // ---------- (parameterized) ----------
        private void btnSafe_Click(object sender, EventArgs e)
        {
            txtSql.Text = "SELECT ... FROM Users WHERE Username = @username AND PasswordHash = @hash" +
                          Environment.NewLine + Environment.NewLine +
                          "@username = [" + txtUsername.Text + "]" + Environment.NewLine +
                          "@hash     = [hash of the typed password]";

            string error;
            User user = new UserRepository().Login(txtUsername.Text.Trim(), txtPassword.Text, out error);

            if (user != null)
            {
                lblResult.ForeColor = Color.SeaGreen;
                lblResult.Text = "Logged in as " + user.FullName + " (" + user.Role + ")";
            }
            else
            {
                lblResult.ForeColor = Color.Firebrick;
                lblResult.Text = "Login refused: " + (string.IsNullOrEmpty(error) ? "wrong username or password." : error);
            }
        }

        // Runs the query and shows the first row (if any).
        private void ShowResult(SqlCommand cmd)
        {
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    lblResult.ForeColor = Color.Firebrick;
                    lblResult.Text = "LOGIN SUCCESS: " + reader["FullName"] + " (" + reader["Role"] + ")";
                }
                else
                {
                    lblResult.ForeColor = Color.DarkSlateGray;
                    lblResult.Text = "Login failed: no matching user.";
                }
            }
        }
    }
}