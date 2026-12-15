using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace burgerKing
{
    class orderDB
    {
        private const string Fields = "[id of order], [id of worker], [id of customer], [id of delivery man], [price]";
        private static order Read(DataRow r)
        {
            return new order(Convert.ToInt32(r[0]), Convert.ToString(r[1]), Convert.ToString(r[2]), Convert.ToString(r[3]), Convert.ToInt32(r[4]));
        }
        public static order Select(string id)
        {
            int number = InputValidation.Number(id);
            DataTable table;
            if (Program.currentManager != null)
                table = new Connector().Query("SELECT " + Fields + " FROM [orders] WHERE [id of order]=?", number);
            else
            {
                if (Program.currentCustomer == null) throw new InvalidOperationException("Log in to view your orders.");
                table = new Connector().Query("SELECT " + Fields + " FROM [orders] WHERE [id of order]=? AND [id of customer]=?", number, Program.currentCustomer.Id);
            }
            return table.Rows.Count == 0 ? null : Read(table.Rows[0]);
        }
        public static List<order> SelectAllOrders()
        {
            SessionSecurity.Manager();
            return ReadAll(new Connector().Query("SELECT " + Fields + " FROM [orders] ORDER BY [id of order]"));
        }
        public static List<order> ForCustomer(string id)
        {
            SessionSecurity.Own(Program.currentCustomer == null ? null : Program.currentCustomer.Id, id);
            return ReadAll(new Connector().Query("SELECT " + Fields + " FROM [orders] WHERE [id of customer]=? ORDER BY [id of order]", id));
        }
        private static List<order> ReadAll(DataTable table)
        {
            var list = new List<order>();
            foreach (DataRow row in table.Rows) list.Add(Read(row));
            return list;
        }

        public static bool Place(order value, IList<string> productIds)
        {
            SessionSecurity.Own(Program.currentCustomer == null ? null : Program.currentCustomer.Id, value.IdOfCustomer);
            if (productIds == null || productIds.Count == 0 || productIds.Count > 100)
                throw new ArgumentException("Choose between 1 and 100 products before ordering.");
            try
            {
                using (var connection = new Connector().CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        int total = 0;
                        foreach (string id in productIds)
                        {
                            using (var price = Connector.Command(connection, "SELECT [Price] FROM [Products] WHERE [ID]=?", id))
                            {
                                price.Transaction = transaction;
                                object amount = price.ExecuteScalar();
                                if (amount == null || amount == DBNull.Value) throw new InvalidOperationException("A cart product is no longer available. Refresh the menu.");
                                total = checked(total + Convert.ToInt32(amount));
                            }
                        }
                        if (total != value.Price) throw new InvalidOperationException("Catalog prices changed. Clear the cart and choose your products again.");
                        using (var insert = Connector.Command(connection, "INSERT INTO [orders] ([id of worker], [id of customer], [id of delivery man], [price]) VALUES (?, ?, ?, ?)", value.IdOfWorker, value.IdOfCustomer, value.IdOfDeliveryMan, total))
                        {
                            insert.Transaction = transaction;
                            insert.ExecuteNonQuery();
                        }
                        int orderId;
                        using (var identity = Connector.Command(connection, "SELECT @@IDENTITY"))
                        {
                            identity.Transaction = transaction;
                            orderId = Convert.ToInt32(identity.ExecuteScalar());
                        }
                        foreach (string id in productIds)
                        {
                            using (var line = Connector.Command(connection, "INSERT INTO [median (orders - products)] ([id of product], [id of order]) VALUES (?, ?)", id, orderId))
                            {
                                line.Transaction = transaction;
                                line.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        value.Id = orderId;
                        return true;
                    }
                }
            }
            catch (OleDbException ex) { throw Connector.DatabaseError(ex); }
        }

        public static bool Delete(string id)
        {
            order value = Select(id); // Select scopes the lookup to the signed-in customer.
            if (value == null) return false;
            try
            {
                using (var connection = new Connector().CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var lines = Connector.Command(connection, "DELETE FROM [median (orders - products)] WHERE [id of order]=?", value.Id))
                        {
                            lines.Transaction = transaction;
                            lines.ExecuteNonQuery();
                        }
                        int count;
                        using (var header = Connector.Command(connection, "DELETE FROM [orders] WHERE [id of order]=? AND [id of customer]=?", value.Id, value.IdOfCustomer))
                        {
                            header.Transaction = transaction;
                            count = header.ExecuteNonQuery();
                        }
                        if (count != 1) throw new InvalidOperationException("The order changed. Refresh the order list.");
                        transaction.Commit();
                        return true;
                    }
                }
            }
            catch (OleDbException ex) { throw Connector.DatabaseError(ex); }
        }
    }
}
