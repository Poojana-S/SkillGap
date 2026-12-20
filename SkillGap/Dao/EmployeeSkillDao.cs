using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class EmployeeSkillDao : IEmployeeSkillDao
    {
        #region Employee-Skill Operations
        public int AddEmployeeSkill(EmployeeSkill employeeSkill)
        {
            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();
            return ExecuteAddEmployeeSkill(employeeSkill, conn, null);
        }

        internal int AddEmployeeSkill(EmployeeSkill employeeSkill, SqlConnection conn, SqlTransaction transaction)
        {
            return ExecuteAddEmployeeSkill(employeeSkill, conn, transaction);
        }

        private int ExecuteAddEmployeeSkill(EmployeeSkill employeeSkill, SqlConnection conn, SqlTransaction? transaction)
        {
            const string query = @"
                INSERT INTO EmployeeSkills (EmployeeId, SkillId, CurrentLevel, LastUpdated)
                OUTPUT INSERTED.EmployeeSkillId
                VALUES (@EmployeeId, @SkillId, @CurrentLevel, @LastUpdated);";

            try
            {
                using SqlCommand cmd = new SqlCommand(query, conn, transaction);
                cmd.Parameters.AddWithValue("@EmployeeId", employeeSkill.EmployeeId);
                cmd.Parameters.AddWithValue("@SkillId", employeeSkill.SkillId);
                cmd.Parameters.AddWithValue("@CurrentLevel", employeeSkill.CurrentLevel);
                cmd.Parameters.AddWithValue("@LastUpdated", employeeSkill.LastUpdated);

                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                employeeSkill.EmployeeSkillId = newId;
                return newId;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"Skill ID {employeeSkill.SkillId} is already assigned to Employee ID {employeeSkill.EmployeeId}.", ex);
            }
        }

        public List<EmployeeSkill> GetEmployeeSkillsByEmployeeId(int employeeId)
        {
            const string query = @"
                SELECT EmployeeSkillId, EmployeeId, SkillId, CurrentLevel, LastUpdated
                FROM EmployeeSkills
                WHERE EmployeeId = @EmployeeId
                ORDER BY SkillId;";

            List<EmployeeSkill> employeeSkills = new List<EmployeeSkill>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                employeeSkills.Add(MapReaderToEmployeeSkill(reader));
            }

            return employeeSkills;
        }

        public EmployeeSkill? GetEmployeeSkill(int employeeId, int skillId)
        {
            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();
            return ExecuteGetEmployeeSkill(employeeId, skillId, conn, null);
        }

        internal EmployeeSkill? GetEmployeeSkill(int employeeId, int skillId, SqlConnection conn, SqlTransaction transaction)
        {
            return ExecuteGetEmployeeSkill(employeeId, skillId, conn, transaction);
        }

        private EmployeeSkill? ExecuteGetEmployeeSkill(int employeeId, int skillId, SqlConnection conn, SqlTransaction? transaction)
        {
            const string query = @"
                SELECT EmployeeSkillId, EmployeeId, SkillId, CurrentLevel, LastUpdated
                FROM EmployeeSkills
                WHERE EmployeeId = @EmployeeId AND SkillId = @SkillId;";

            using SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapReaderToEmployeeSkill(reader);
            }

            return null;
        }

        public bool UpdateEmployeeSkill(EmployeeSkill employeeSkill)
        {
            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();
            return ExecuteUpdateEmployeeSkill(employeeSkill, conn, null);
        }

        internal bool UpdateEmployeeSkill(EmployeeSkill employeeSkill, SqlConnection conn, SqlTransaction transaction)
        {
            return ExecuteUpdateEmployeeSkill(employeeSkill, conn, transaction);
        }

        private bool ExecuteUpdateEmployeeSkill(EmployeeSkill employeeSkill, SqlConnection conn, SqlTransaction? transaction)
        {
            const string query = @"
                UPDATE EmployeeSkills
                SET CurrentLevel = @CurrentLevel,
                    LastUpdated = @LastUpdated
                WHERE EmployeeId = @EmployeeId AND SkillId = @SkillId;";

            using SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@CurrentLevel", employeeSkill.CurrentLevel);
            cmd.Parameters.AddWithValue("@LastUpdated", employeeSkill.LastUpdated);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeSkill.EmployeeId);
            cmd.Parameters.AddWithValue("@SkillId", employeeSkill.SkillId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool RemoveEmployeeSkill(int employeeId, int skillId)
        {
            const string query = @"
                DELETE FROM EmployeeSkills
                WHERE EmployeeId = @EmployeeId AND SkillId = @SkillId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        #endregion

        private static EmployeeSkill MapReaderToEmployeeSkill(SqlDataReader reader)
        {
            return new EmployeeSkill(
                reader.GetInt32(reader.GetOrdinal("EmployeeSkillId")),
                reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                reader.GetInt32(reader.GetOrdinal("SkillId")),
                reader.GetInt32(reader.GetOrdinal("CurrentLevel")),
                reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
            );
        }
    }
}
