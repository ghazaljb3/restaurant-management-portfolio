using System;
using System.Collections.Generic;
using System.Data;

namespace burgerKing
{
    class ProductDB
    {
        private static Pproduct Read(DataRow r)
        {
            return new Pproduct(Convert.ToString(r[0]), Convert.ToString(r[1]), Convert.ToString(r[2]), Convert.ToInt32(r[3]));
        }
        public static Pproduct Select(string id)
        {
            var rows = new Connector().Query("SELECT [Name], [ID], [Calories], [Price] FROM [Products] WHERE [ID]=?", id).Rows;
            return rows.Count == 0 ? null : Read(rows[0]);
        }
        public static List<Pproduct> AllProducts()
        {
            var list = new List<Pproduct>();
            foreach (DataRow row in new Connector().Query("SELECT [Name], [ID], [Calories], [Price] FROM [Products] ORDER BY [ID]").Rows)
                list.Add(Read(row));
            return list;
        }
        public static bool Delete(string id)
        {
            SessionSecurity.Manager();
            return new Connector().Execute("DELETE FROM [Products] WHERE [ID]=?", id) == 1;
        }
        public static bool Add(Pproduct value)
        {
            SessionSecurity.Manager();
            InputValidation.Text(value.Name, "Name", 100);
            InputValidation.Id(value.Id);
            InputValidation.Number(value.Calories);
            if (value.Price < 0) throw new ArgumentException("Price cannot be negative.");
            return new Connector().Execute("INSERT INTO [Products] ([Name], [ID], [Calories], [Price]) VALUES (?, ?, ?, ?)", value.Name, value.Id, value.Calories, value.Price) == 1;
        }
    }
}
