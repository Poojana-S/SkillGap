using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class SkillDao : ISkillDao
    {
        #region CRUD Operations
        public int AddSkill(Skill skill)
        {
            const string query = @"
                INSERT INTO Skills (SkillName, Category)
                OUTPUT INSERTED.SkillId
                VALUES (@SkillName, @Category);";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SkillName", skill.SkillName);
            cmd.Parameters.AddWithValue("@Category", skill.Category);

            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            skill.SkillId = newId;
            return newId;
        }

        public Skill? GetSkillById(int skillId)
        {
            const string query = @"
                SELECT SkillId, SkillName, Category
                FROM Skills
                WHERE SkillId = @SkillId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapReaderToSkill(reader);
            }

            return null;
        }

        public List<Skill> GetAllSkills()
        {
            const string query = @"
                SELECT SkillId, SkillName, Category
                FROM Skills
                ORDER BY SkillId;";

            List<Skill> skills = new List<Skill>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                skills.Add(MapReaderToSkill(reader));
            }

            return skills;
        }

        public bool UpdateSkill(Skill skill)
        {
            const string query = @"
                UPDATE Skills
                SET SkillName = @SkillName,
                    Category = @Category
                WHERE SkillId = @SkillId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SkillName", skill.SkillName);
            cmd.Parameters.AddWithValue("@Category", skill.Category);
            cmd.Parameters.AddWithValue("@SkillId", skill.SkillId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool DeleteSkill(int skillId)
        {
            const string query = @"
                DELETE FROM Skills
                WHERE SkillId = @SkillId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        #endregion

        #region Mapping Helpers
        private static Skill MapReaderToSkill(SqlDataReader reader)
        {
            return new Skill(
                reader.GetInt32(reader.GetOrdinal("SkillId")),
                reader.GetString(reader.GetOrdinal("SkillName")),
                reader.GetString(reader.GetOrdinal("Category"))
            );
        }
        #endregion
    }
}
