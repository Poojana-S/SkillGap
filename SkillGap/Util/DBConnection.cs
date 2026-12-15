using System.Data;
using Microsoft.Data.SqlClient;

namespace SkillGap.Util
{
    public class DBConnection
    {
        #region Connection Fields
        private static SqlConnection? connection;
        #endregion

        #region Connection Management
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
        #endregion
    }
}
