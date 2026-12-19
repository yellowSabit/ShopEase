using System.Text.RegularExpressions;

namespace ShopEase.Utils
{
    public static class Validator
    {
        public static bool IsEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        public static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$");
        }

        public static bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone.Trim(), @"^01[3-9]\d{8}$");
        }
    }
}
