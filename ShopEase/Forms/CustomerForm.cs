using System;
using System.Windows.Forms;
using ShopEase.Models;

namespace ShopEase.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly Customer customer;

        public CustomerForm(User user)
        {
            InitializeComponent();
            this.customer = (Customer)user;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + customer.FullName + " (Customer)";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
