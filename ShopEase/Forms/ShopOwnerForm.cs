using System;
using System.Windows.Forms;
using ShopEase.Models;

namespace ShopEase.Forms
{
    public partial class ShopOwnerForm : Form
    {
        private readonly ShopOwner owner;

        public ShopOwnerForm(User user)
        {
            InitializeComponent();
            this.owner = (ShopOwner)user;
        }

        private void ShopOwnerForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + owner.FullName + " (" + owner.ShopName + ")";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
