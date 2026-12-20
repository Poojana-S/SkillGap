using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class RoleSkillDao : IRoleSkillDao
    {
        #region Role-Skill Mapping Operations
        public int AddRoleSkill(RoleSkill roleSkill)
        {
            const string query = @"
                INSERT INTO RoleSkills (RoleId, SkillId, RequiredLevel)
                OUTPUT INSERTED.RoleSkillId
                VALUES (@RoleId, @SkillId, @RequiredLevel);";

            try
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleId", roleSkill.RoleId);
                cmd.Parameters.AddWithValue("@SkillId", roleSkill.SkillId);
                cmd.Parameters.AddWithValue("@RequiredLevel", roleSkill.RequiredLevel);

                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                roleSkill.RoleSkillId = newId;
                return newId;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"Skill ID {roleSkill.SkillId} is already mapped to Role ID {roleSkill.RoleId}.", ex);
            }
        }

        public List<RoleSkill> GetRoleSkillsByRoleId(int roleId)
        {
            const string query = @"
                SELECT RoleSkillId, RoleId, SkillId, RequiredLevel
                FROM RoleSkills
                WHERE RoleId = @RoleId
                ORDER BY SkillId;";

            List<RoleSkill> roleSkills = new List<RoleSkill>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@RoleId", roleId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                roleSkills.Add(MapReaderToRoleSkill(reader));
            }

            return roleSkills;
        }

        public RoleSkill? GetRoleSkill(int roleId, int skillId)
        {
            const string query = @"
                SELECT RoleSkillId, RoleId, SkillId, RequiredLevel
                FROM RoleSkills
                WHERE RoleId = @RoleId AND SkillId = @SkillId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@RoleId", roleId);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapReaderToRoleSkill(reader);
            }

            return null;
        }

        public bool UpdateRoleSkill(RoleSkill roleSkill)
        {
            const string query = @"
                UPDATE RoleSkills
                SET RequiredLevel = @RequiredLevel
                WHERE RoleId = @RoleId AND SkillId = @SkillId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@RequiredLevel", roleSkill.RequiredLevel);
            cmd.Parameters.AddWithValue("@RoleId", roleSkill.RoleId);
            cmd.Parameters.AddWithValue("@SkillId", roleSkill.SkillId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool RemoveRoleSkill(int roleId, int skillId)
        {
            const string query = @"
                DELETE FROM RoleSkills
                WHERE RoleId = @RoleId AND SkillId = @SkillId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@RoleId", roleId);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        #endregion

        private static RoleSkill MapReaderToRoleSkill(SqlDataReader reader)
        {
            return new RoleSkill(
                reader.GetInt32(reader.GetOrdinal("RoleSkillId")),
                reader.GetInt32(reader.GetOrdinal("RoleId")),
                reader.GetInt32(reader.GetOrdinal("SkillId")),
                reader.GetInt32(reader.GetOrdinal("RequiredLevel"))
            );
        }
    }
}
