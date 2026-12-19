using ShopEase.Models;

namespace ShopEase.Utils
{
    /// <summary>Remembers who is logged in, and their cart, while the program runs.</summary>
    public static class Session
    {
        public static User CurrentUser { get; set; }
        // public static Cart Cart { get; private set; } = new Cart();

        public static void Logout()
        {
            CurrentUser = null;
            // Cart = new Cart();
        }
    }
}
