using System;
using System.Collections.Generic;
using System.Data;

namespace burgerKing
{
    // Original repository class, maintained in 2026 for safe demonstration data access.
    class customerDB
    {
        private const string Fields = "[Name], [ID], [Phone Number], [Password], [Birth Date]";
        private static customer Read(DataRow r)
        {
            return new customer(Convert.ToString(r[0]), Convert.ToString(r[1]), Convert.ToInt32(r[2]), Convert.ToString(r[3]), Convert.ToDateTime(r[4]));
        }

        public static customer Select(string id)
        {
            var rows = new Connector().Query("SELECT " + Fields + " FROM [Customers] WHERE [ID]=?", id).Rows;
            return rows.Count == 0 ? null : Read(rows[0]);
        }

        public static List<customer> SelectAllCustomers()
        {
            var list = new List<customer>();
            foreach (DataRow row in new Connector().Query("SELECT " + Fields + " FROM [Customers] ORDER BY [ID]").Rows)
                list.Add(Read(row));
            return list;
        }

        public static bool Add(customer value)
        {
            // Customer registration is available before login.
            InputValidation.Account(value.Name, value.Id, value.PhoneNumber, value.Password, value.BirthDate);

            string hash = PasswordSecurity.Hash(value.Password);
            bool added = new Connector().Execute("INSERT INTO [Customers] ([Name], [ID], [Phone Number], [Password], [Birth Date]) VALUES (?, ?, ?, ?, ?)", value.Name, value.Id, value.PhoneNumber, hash, value.BirthDate.Date) == 1;
            if (added) value.Password = hash;
            return added;
        }

        public static bool Update(customer original, customer value)
        {
            SessionSecurity.Own(Program.currentCustomer == null ? null : Program.currentCustomer.Id, original.Id);
            InputValidation.UnchangedId(original.Id, value.Id);
            InputValidation.Account(value.Name, value.Id, value.PhoneNumber, value.Password, value.BirthDate);


            string hash = PasswordSecurity.Hash(value.Password);
            bool updated = new Connector().Execute("UPDATE [Customers] SET [Name]=?, [Phone Number]=?, [Password]=?, [Birth Date]=? WHERE [ID]=?", value.Name, value.PhoneNumber, hash, value.BirthDate.Date, original.Id) == 1;
            if (updated) value.Password = hash;
            return updated;
        }

        public static bool Delete(string id)
        {
            SessionSecurity.Manager();
            return new Connector().Execute("DELETE FROM [Customers] WHERE [ID]=?", id) == 1;
        }
    }
}
