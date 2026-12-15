using System;
using System.Collections.Generic;
using System.Data;

namespace burgerKing
{
    class branchesDB
    {
        public static branches Select(string id)
        {
            var rows = new Connector().Query("SELECT [ID], [id of admin], [name of branch] FROM [branches] WHERE [ID]=?", id).Rows;
            return rows.Count == 0 ? null : Read(rows[0]);
        }
        private static branches Read(DataRow row)
        {
            return new branches(Convert.ToString(row[0]), Convert.ToString(row[1]), Convert.ToString(row[2]));
        }
        public static List<branches> SelectAllBranches()
        {
            var list = new List<branches>();
            foreach (DataRow row in new Connector().Query("SELECT [ID], [id of admin], [name of branch] FROM [branches] ORDER BY [ID]").Rows)
                list.Add(Read(row));
            return list;
        }
    }
}
