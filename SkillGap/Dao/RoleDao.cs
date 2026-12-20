using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class RoleDao : IRoleDao
    {
        #region CRUD Operations
        public int AddRole(Role role)
        {
            const string query = @"
                INSERT INTO Roles (RoleName, Description)
                OUTPUT INSERTED.RoleId
                VALUES (@RoleName, @Description);";

            try
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleName", role.RoleName);
                cmd.Parameters.AddWithValue("@Description", (object?)role.Description ?? DBNull.Value);

                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                role.RoleId = newId;
                return newId;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException($"A role named '{role.RoleName}' already exists.", ex);
            }
        }

        public Role? GetRoleById(int roleId)
        {
            const string query = @"
                SELECT RoleId, RoleName, Description
                FROM Roles
                WHERE RoleId = @RoleId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@RoleId", roleId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapReaderToRole(reader);
            }

            return null;
        }

        public List<Role> GetAllRoles()
        {
            const string query = @"
                SELECT RoleId, RoleName, Description
                FROM Roles
                ORDER BY RoleId;";

            List<Role> roles = new List<Role>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                roles.Add(MapReaderToRole(reader));
            }

            return roles;
        }

        public bool UpdateRole(Role role)
        {
            const string query = @"
                UPDATE Roles
                SET RoleName = @RoleName,
                    Description = @Description
                WHERE RoleId = @RoleId;";

            try
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleName", role.RoleName);
                cmd.Parameters.AddWithValue("@Description", (object?)role.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RoleId", role.RoleId);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException($"A role named '{role.RoleName}' already exists.", ex);
            }
        }

        public bool DeleteRole(int roleId)
        {
            const string query = @"
                DELETE FROM Roles
                WHERE RoleId = @RoleId;";

            try
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleId", roleId);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new BusinessRuleException(
                    $"Cannot delete role ID {roleId} because it is referenced by employees or role skill requirements.",
                    ex);
            }
        }
        #endregion

        private static Role MapReaderToRole(SqlDataReader reader)
        {
            int descriptionOrdinal = reader.GetOrdinal("Description");
            string? description = reader.IsDBNull(descriptionOrdinal)
                ? null
                : reader.GetString(descriptionOrdinal);

            return new Role(
                reader.GetInt32(reader.GetOrdinal("RoleId")),
                reader.GetString(reader.GetOrdinal("RoleName")),
                description
            );
        }
    }
}
