using System.Windows.Forms;
using ShopEase.Forms;

namespace ShopEase.Models
{
    /// <summary>
    /// Base class for every kind of user. It is abstract: nobody is "just a User",
    /// they are always a SuperAdmin, a ShopOwner or a Customer.
    /// </summary>
    public abstract class User
    {
        public int UserId { get; private set; }
        public string FullName { get; private set; }
        public string Username { get; private set; }
        public string Email { get; private set; }

        // Each child class says which role it is.
        public abstract string Role { get; }

        protected User(int userId, string fullName, string username, string email)
        {
            UserId = userId;
            FullName = fullName;
            Username = username;
            Email = email;
        }

        // Polymorphism: every role opens its own home screen (dashboard).
        public abstract Form CreateDashboard();

        public override string ToString()
        {
            return FullName + " (" + Role + ")";
        }
    }

    public class SuperAdmin : User
    {
        public SuperAdmin(int id, string name, string username, string email)
            : base(id, name, username, email) { }

        public override string Role { get { return "SuperAdmin"; } }

        public override Form CreateDashboard()
        {
            return new SuperAdminForm(this);
        }
    }

    public class ShopOwner : User
    {
        public int ShopId { get; private set; }
        public string ShopName { get; private set; }

        public ShopOwner(int id, string name, string username, string email, int shopId, string shopName)
            : base(id, name, username, email)
        {
            ShopId = shopId;
            ShopName = shopName;
        }

        public override string Role { get { return "ShopOwner"; } }

        public override Form CreateDashboard()
        {
            return new ShopOwnerForm(this);
        }
    }

    public class Customer : User
    {
        public Customer(int id, string name, string username, string email)
            : base(id, name, username, email) { }

        public override string Role { get { return "Customer"; } }

        public override Form CreateDashboard()
        {
            return new CustomerForm(this);
        }
    }
}
