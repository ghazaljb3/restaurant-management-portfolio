using System;
using System.Text.RegularExpressions;

namespace burgerKing
{
    internal static class InputValidation
    {
        public static void Account(string name, string id, int phone, string password, DateTime birthDate)
        {
            Text(name, "Name", 100);
            Id(id);
            if (phone <= 0) throw new ArgumentException("Enter a positive phone placeholder within the supported integer range.");
            if (password == null || password.Length < 8 || password.Length > 128)
                throw new ArgumentException("Use a demonstration password of 8 to 128 characters.");
            if (birthDate.Date > DateTime.Today || birthDate.Year < 1900)
                throw new ArgumentException("Choose a birth date between 1900 and today.");
        }

        public static void Id(string id)
        {
            if (id == null || !Regex.IsMatch(id, @"\A[A-Za-z0-9-]{1,32}\z"))
                throw new ArgumentException("Use an account or product ID of 1 to 32 letters, digits, or hyphens. Do not enter a real identity number.");
        }

        public static void Text(string text, string label, int max)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length > max)
                throw new ArgumentException(label + " is required and must be at most " + max + " characters.");
        }

        public static int Number(string text)
        {
            int value;
            if (!int.TryParse(text, out value) || value < 0)
                throw new ArgumentException("Enter whole, non-negative numbers within the supported integer range.");
            return value;
        }

        public static void UnchangedId(string original, string updated)
        {
            if (original != updated) throw new ArgumentException("Account IDs cannot be changed because they identify linked records.");
        }
    }
}
