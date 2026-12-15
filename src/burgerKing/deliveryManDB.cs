using System;
using System.Collections.Generic;
using System.Data;

namespace burgerKing
{
    // Original repository class, maintained in 2026 for safe demonstration data access.
    class deliveryManDB
    {
        private const string Fields = "[Name], [ID], [Phone Number], [hourly pension], [Password], [Birth Date]";
        private static deliveryMen Read(DataRow r)
        {
            return new deliveryMen(Convert.ToString(r[0]), Convert.ToString(r[1]), Convert.ToInt32(r[2]), Convert.ToInt32(r[3]), Convert.ToString(r[4]), Convert.ToDateTime(r[5]));
        }

        public static deliveryMen Select(string id)
        {
            var rows = new Connector().Query("SELECT " + Fields + " FROM [DeliveryMen] WHERE [ID]=?", id).Rows;
            return rows.Count == 0 ? null : Read(rows[0]);
        }

        public static List<deliveryMen> SelectAllDeliveryMen()
        {
            var list = new List<deliveryMen>();
            foreach (DataRow row in new Connector().Query("SELECT " + Fields + " FROM [DeliveryMen] ORDER BY [ID]").Rows)
                list.Add(Read(row));
            return list;
        }

        public static bool Add(deliveryMen value)
        {
            SessionSecurity.Manager();
            InputValidation.Account(value.Name, value.Id, value.PhoneNumber, value.Password, value.BirthDate);
            if (value.HourlyPension < 0) throw new ArgumentException("Hourly pay cannot be negative.");
            string hash = PasswordSecurity.Hash(value.Password);
            bool added = new Connector().Execute("INSERT INTO [DeliveryMen] ([Name], [ID], [Phone Number], [hourly pension], [Password], [Birth Date]) VALUES (?, ?, ?, ?, ?, ?)", value.Name, value.Id, value.PhoneNumber, value.HourlyPension, hash, value.BirthDate.Date) == 1;
            if (added) value.Password = hash;
            return added;
        }

        public static bool Update(deliveryMen original, deliveryMen value)
        {
            SessionSecurity.Own(Program.currentDeliveryMan == null ? null : Program.currentDeliveryMan.Id, original.Id);
            InputValidation.UnchangedId(original.Id, value.Id);
            InputValidation.Account(value.Name, value.Id, value.PhoneNumber, value.Password, value.BirthDate);
            if (value.HourlyPension < 0) throw new ArgumentException("Hourly pay cannot be negative.");
            if (value.HourlyPension != original.HourlyPension) throw new InvalidOperationException("Employees cannot change their own hourly pay.");
            string hash = PasswordSecurity.Hash(value.Password);
            bool updated = new Connector().Execute("UPDATE [DeliveryMen] SET [Name]=?, [Phone Number]=?, [hourly pension]=?, [Password]=?, [Birth Date]=? WHERE [ID]=?", value.Name, value.PhoneNumber, value.HourlyPension, hash, value.BirthDate.Date, original.Id) == 1;
            if (updated) value.Password = hash;
            return updated;
        }

        public static bool Delete(string id)
        {
            SessionSecurity.Manager();
            return new Connector().Execute("DELETE FROM [DeliveryMen] WHERE [ID]=?", id) == 1;
        }
    }
}
