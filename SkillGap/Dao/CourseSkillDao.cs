using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class CourseSkillDao : ICourseSkillDao
    {
        #region Course-Skill Mapping Operations
        public int AddCourseSkill(CourseSkill courseSkill)
        {
            const string query = @"
                INSERT INTO CourseSkills (CourseId, SkillId, TargetLevel)
                OUTPUT INSERTED.CourseSkillId
                VALUES (@CourseId, @SkillId, @TargetLevel);";

            try
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CourseId", courseSkill.CourseId);
                cmd.Parameters.AddWithValue("@SkillId", courseSkill.SkillId);
                cmd.Parameters.AddWithValue("@TargetLevel", courseSkill.TargetLevel);

                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                courseSkill.CourseSkillId = newId;
                return newId;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"Skill ID {courseSkill.SkillId} is already mapped to Course ID {courseSkill.CourseId}.", ex);
            }
        }

        public List<CourseSkill> GetCourseSkillsByCourseId(int courseId)
        {
            const string query = @"
                SELECT CourseSkillId, CourseId, SkillId, TargetLevel
                FROM CourseSkills
                WHERE CourseId = @CourseId
                ORDER BY SkillId;";

            List<CourseSkill> courseSkills = new List<CourseSkill>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CourseId", courseId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                courseSkills.Add(MapReaderToCourseSkill(reader));
            }

            return courseSkills;
        }

        public List<CourseSkill> GetCourseSkillsBySkillId(int skillId)
        {
            const string query = @"
                SELECT CourseSkillId, CourseId, SkillId, TargetLevel
                FROM CourseSkills
                WHERE SkillId = @SkillId
                ORDER BY CourseId;";

            List<CourseSkill> courseSkills = new List<CourseSkill>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                courseSkills.Add(MapReaderToCourseSkill(reader));
            }

            return courseSkills;
        }

        public CourseSkill? GetCourseSkill(int courseId, int skillId)
        {
            const string query = @"
                SELECT CourseSkillId, CourseId, SkillId, TargetLevel
                FROM CourseSkills
                WHERE CourseId = @CourseId AND SkillId = @SkillId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapReaderToCourseSkill(reader);
            }

            return null;
        }

        public bool RemoveCourseSkill(int courseId, int skillId)
        {
            const string query = @"
                DELETE FROM CourseSkills
                WHERE CourseId = @CourseId AND SkillId = @SkillId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        #endregion

        private static CourseSkill MapReaderToCourseSkill(SqlDataReader reader)
        {
            return new CourseSkill(
                reader.GetInt32(reader.GetOrdinal("CourseSkillId")),
                reader.GetInt32(reader.GetOrdinal("CourseId")),
                reader.GetInt32(reader.GetOrdinal("SkillId")),
                reader.GetInt32(reader.GetOrdinal("TargetLevel"))
            );
        }
    }
}
