using System;
using System.Collections.Generic;
using System.Data;

namespace burgerKing
{
    class medianDB
    {
        public static List<median> SelectAllMedian()
        {
            SessionSecurity.Manager();
            var list = new List<median>();
            foreach (DataRow row in new Connector().Query("SELECT [id of product], [id of order] FROM [median (orders - products)] ORDER BY [id of order]").Rows)
                list.Add(new median(Convert.ToString(row[0]), Convert.ToInt32(row[1])));
            return list;
        }
        // Checkout writes these rows inside orderDB.Place's transaction.
        public static bool Insert(median value)
        {
            SessionSecurity.Manager();
            return new Connector().Execute("INSERT INTO [median (orders - products)] ([id of product], [id of order]) VALUES (?, ?)", value.IdOfProduct, value.IdOfOrder) == 1;
        }
    }
}
