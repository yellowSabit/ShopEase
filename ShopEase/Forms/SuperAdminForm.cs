using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;

namespace ShopEase.Forms
{
    public partial class SuperAdminForm : Form
    {
        private readonly User admin;
        private readonly UserRepository userRepository = new UserRepository();
        private bool loading = true;

        public SuperAdminForm(User user)
        {
            InitializeComponent();
            this.admin = user;
        }

        private void SuperAdminForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + admin.FullName;
            cmbRole.SelectedIndex = 0;   // "All"
            cmbStatus.SelectedIndex = 0; // "All"
            loading = false;
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (loading) return;

            DataTable dt = userRepository.GetUsers(txtSearch.Text.Trim(), cmbRole.Text, cmbStatus.Text);
            dgvUsers.DataSource = dt;

            int pendingCount = dt.Select("Status = 'Pending'").Length;
            lblStats.Text = "Users: " + dt.Rows.Count + "   Pending approvals: " + pendingCount;
        }

        // Highlight Pending rows in yellow (Figure 9.5)
        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            if (row.Cells["Status"].Value != null && row.Cells["Status"].Value.ToString() == "Pending")
            {
                e.CellStyle.BackColor = Color.LightYellow;
            }
        }

        private int SelectedUserId()
        {
            if (dgvUsers.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvUsers.CurrentRow.Cells["ID"].Value);
        }

        private void ChangeStatus(string newStatus)
        {
            int id = SelectedUserId();
            if (id < 0)
            {
                MessageBox.Show("Select a user first.", "No selection", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string name = dgvUsers.CurrentRow.Cells["FullName"].Value.ToString();
            DialogResult answer = MessageBox.Show("Set " + name + " to '" + newStatus + "'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            if (userRepository.ChangeStatus(id, newStatus))
                LoadUsers();
            else
                MessageBox.Show("The Super Admin account cannot be changed.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            ChangeStatus("Active");
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            ChangeStatus("Suspended");
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close(); // Triggers Dashboard_FormClosed in LoginForm
        }
    }
}
