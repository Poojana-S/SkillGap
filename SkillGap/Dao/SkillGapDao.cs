using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class SkillGapDao : ISkillGapDao
    {
        #region Skill-Gap Data Retrieval
        public List<RoleSkillDetail> GetRequiredSkillsForRole(int roleId)
        {
            const string query = @"
                SELECT
                    r.RoleId,
                    r.RoleName,
                    s.SkillId,
                    s.SkillName,
                    s.Category,
                    rs.RequiredLevel
                FROM RoleSkills rs
                INNER JOIN Roles r ON rs.RoleId = r.RoleId
                INNER JOIN Skills s ON rs.SkillId = s.SkillId
                WHERE rs.RoleId = @RoleId
                ORDER BY s.SkillName;";

            List<RoleSkillDetail> results = new List<RoleSkillDetail>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@RoleId", roleId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new RoleSkillDetail(
                    reader.GetInt32(reader.GetOrdinal("RoleId")),
                    reader.GetString(reader.GetOrdinal("RoleName")),
                    reader.GetInt32(reader.GetOrdinal("SkillId")),
                    reader.GetString(reader.GetOrdinal("SkillName")),
                    reader.GetString(reader.GetOrdinal("Category")),
                    reader.GetInt32(reader.GetOrdinal("RequiredLevel"))
                ));
            }

            return results;
        }

        public List<EmployeeSkillDetail> GetEmployeeCurrentSkills(int employeeId)
        {
            const string query = @"
                SELECT
                    e.EmployeeId,
                    e.FullName,
                    s.SkillId,
                    s.SkillName,
                    s.Category,
                    es.CurrentLevel,
                    es.LastUpdated
                FROM EmployeeSkills es
                INNER JOIN Employees e ON es.EmployeeId = e.EmployeeId
                INNER JOIN Skills s ON es.SkillId = s.SkillId
                WHERE es.EmployeeId = @EmployeeId
                ORDER BY s.SkillName;";

            List<EmployeeSkillDetail> results = new List<EmployeeSkillDetail>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new EmployeeSkillDetail(
                    reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                    reader.GetString(reader.GetOrdinal("FullName")),
                    reader.GetInt32(reader.GetOrdinal("SkillId")),
                    reader.GetString(reader.GetOrdinal("SkillName")),
                    reader.GetString(reader.GetOrdinal("Category")),
                    reader.GetInt32(reader.GetOrdinal("CurrentLevel")),
                    reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
                ));
            }

            return results;
        }

        public List<SkillGapDetail> GetEmployeeVsRoleSkillData(int employeeId, int targetRoleId)
        {
            const string query = @"
                SELECT
                    e.EmployeeId,
                    e.FullName,
                    r.RoleId,
                    r.RoleName,
                    s.SkillId,
                    s.SkillName,
                    s.Category,
                    rs.RequiredLevel,
                    ISNULL(es.CurrentLevel, 0) AS CurrentLevel
                FROM Employees e
                INNER JOIN Roles r ON r.RoleId = @TargetRoleId
                INNER JOIN RoleSkills rs ON rs.RoleId = r.RoleId
                INNER JOIN Skills s ON rs.SkillId = s.SkillId
                LEFT JOIN EmployeeSkills es
                    ON es.EmployeeId = e.EmployeeId AND es.SkillId = rs.SkillId
                WHERE e.EmployeeId = @EmployeeId
                ORDER BY s.SkillName;";

            List<SkillGapDetail> results = new List<SkillGapDetail>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
            cmd.Parameters.AddWithValue("@TargetRoleId", targetRoleId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new SkillGapDetail(
                    reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                    reader.GetString(reader.GetOrdinal("FullName")),
                    reader.GetInt32(reader.GetOrdinal("RoleId")),
                    reader.GetString(reader.GetOrdinal("RoleName")),
                    reader.GetInt32(reader.GetOrdinal("SkillId")),
                    reader.GetString(reader.GetOrdinal("SkillName")),
                    reader.GetString(reader.GetOrdinal("Category")),
                    reader.GetInt32(reader.GetOrdinal("RequiredLevel")),
                    reader.GetInt32(reader.GetOrdinal("CurrentLevel")),
                    0
                ));
            }

            return results;
        }
        #endregion
    }
}
