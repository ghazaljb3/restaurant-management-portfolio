using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.IO;

// Portfolio maintenance (2026): short-lived connections and positional parameters.
public class Connector
{
    private readonly string databasePath;
    public Connector() : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BurgerKing.mdb")) { }
    public Connector(string dbName) { databasePath = Path.GetFullPath(dbName); }

    public OleDbConnection CreateConnection()
    {
        string provider = ConfigurationManager.AppSettings["DatabaseProvider"] ?? "Microsoft.ACE.OLEDB.12.0";
        if (provider != "Microsoft.ACE.OLEDB.12.0" && provider != "Microsoft.ACE.OLEDB.16.0" && provider != "Microsoft.Jet.OLEDB.4.0")
            throw new InvalidOperationException("Choose a supported Access provider in the application configuration.");
        if (!File.Exists(databasePath))
            throw new DataException("The demonstration database is missing. Follow the README setup instructions.");
        var builder = new OleDbConnectionStringBuilder { Provider = provider, DataSource = databasePath };
        return new OleDbConnection(builder.ConnectionString);
    }

    // OleDb binds ? placeholders in order, irrespective of parameter names.
    public static OleDbCommand Command(OleDbConnection connection, string sql, params object[] values)
    {
        var command = new OleDbCommand(sql, connection);
        for (int i = 0; i < values.Length; i++)
        {
            object value = values[i] ?? DBNull.Value;
            OleDbType type = value is int ? OleDbType.Integer : value is DateTime ? OleDbType.Date : OleDbType.VarWChar;
            var parameter = command.Parameters.Add("p" + i, type);
            if (type == OleDbType.VarWChar) parameter.Size = Math.Max(1, Convert.ToString(value).Length);
            parameter.Value = value;
        }
        return command;
    }

    public DataTable Query(string sql, params object[] values)
    {
        try
        {
            using (var connection = CreateConnection())
            using (var command = Command(connection, sql, values))
            using (var adapter = new OleDbDataAdapter(command))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
        catch (OleDbException ex) { throw DatabaseError(ex); }
    }

    public int Execute(string sql, params object[] values)
    {
        try
        {
            using (var connection = CreateConnection())
            using (var command = Command(connection, sql, values))
            {
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
        catch (OleDbException ex) { throw DatabaseError(ex); }
    }

    internal static DataException DatabaseError(Exception inner)
    {
        return new DataException("The database operation failed. Check the Access provider and its bitness, duplicate IDs, or records used by existing orders. No success has been recorded.", inner);
    }
}
