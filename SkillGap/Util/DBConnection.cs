using System.Data;
using Microsoft.Data.SqlClient;

namespace SkillGap.Util
{
    public class DBConnection
    {
        private static SqlConnection? connection;

        public static SqlConnection GetConnection()
        {
            if (connection == null ||
                string.IsNullOrEmpty(connection.ConnectionString) ||
                connection.State != ConnectionState.Closed)
            {
                string connectionString = PropertyUtil.GetPropertyString();
                connection = new SqlConnection(connectionString);
            }

            return connection;
        }
    }
}
