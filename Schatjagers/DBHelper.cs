// Core database access. Every screen talks to MySQL through this: getScalar,
// getdataTable, RunSql, with a parameterised overload for each. The whole app
// depends on it, so it is usually the FIRST helper to add to a new project.
//
// SETUP
//   - Set ConnectionString to your MySQL server/database.
//   - Needs the MySqlConnector package (referenced in Schatjagers.csproj).
//   - loggedinuserid holds the signed-in user's ID (set it on login).
//   - Create the tables with Database/schatjagers.sql.
//
// USAGE
//   object? n   = DBHelper.getScalar("SELECT COUNT(*) FROM find");
//   DataTable t = DBHelper.getdataTable("SELECT * FROM find WHERE id = @id",
//                   new Dictionary<string, object> { { "@id", id } });
//   DBHelper.RunSql("UPDATE `user` SET status = 0 WHERE id = " + id);
//
// NOTE: each call opens its OWN connection, so LAST_INSERT_ID() does not survive
// between calls. Use RunInsertReturnId to get a new row's ID.

using System.Data;
using System.Data.Common;
using MySqlConnector;

namespace Schatjagers
{
    internal class DBHelper
    {
        public static int loggedinuserid = 0;
        public static string ConnectionString = "Server=localhost;Port=3306;Database=schatjagers;Uid=root;Pwd=;SslMode=None;AllowPublicKeyRetrieval=True;";

        public static int RunSql(string sql)
        {
            return RunSql(sql, null);
        }

        public static int RunSql(string sql, IDictionary<string, object>? parameters)
        {
            using (var connection = createConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                addParams(command, parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public static DataTable getdataTable(string sql)
        {
            return getdataTable(sql, null);
        }

        public static DataTable getdataTable(string sql, IDictionary<string, object>? parameters)
        {
            using (var connection = createConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                addParams(command, parameters);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);
                    return table;
                }
            }
        }

        public static object? getScalar(string sql)
        {
            return getScalar(sql, null);
        }

        public static object? getScalar(string sql, IDictionary<string, object>? parameters)
        {
            using (var connection = createConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                addParams(command, parameters);
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        // Runs an INSERT and returns the new auto-increment ID, on the SAME
        // connection (so LAST_INSERT_ID() is valid).
        public static int RunInsertReturnId(string sql)
        {
            return RunInsertReturnId(sql, null);
        }

        public static int RunInsertReturnId(string sql, IDictionary<string, object>? parameters)
        {
            using (var connection = createConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql + "; SELECT LAST_INSERT_ID();";
                addParams(command, parameters);
                connection.Open();
                object? result = command.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
            }
        }

        private static void addParams(DbCommand command, IDictionary<string, object>? parameters)
        {
            if (parameters == null) return;
            foreach (var pair in parameters)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = pair.Key;
                parameter.Value = pair.Value ?? DBNull.Value;
                command.Parameters.Add(parameter);
            }
        }

        private static DbConnection createConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
