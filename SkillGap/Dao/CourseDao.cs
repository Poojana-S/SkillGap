using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class CourseDao : ICourseDao
    {
        #region Course CRUD Operations
        public int AddCourse(Course course)
        {
            const string query = @"
                INSERT INTO Courses (CourseTitle, SeatLimit, DurationHours, CourseFee)
                OUTPUT INSERTED.CourseId
                VALUES (@CourseTitle, @SeatLimit, @DurationHours, @CourseFee);";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CourseTitle", course.CourseTitle);
            cmd.Parameters.AddWithValue("@SeatLimit", course.SeatLimit);
            cmd.Parameters.AddWithValue("@DurationHours", course.DurationHours);
            cmd.Parameters.AddWithValue("@CourseFee", course.CourseFee);

            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            course.CourseId = newId;
            return newId;
        }

        public Course? GetCourseById(int courseId)
        {
            const string query = @"
                SELECT CourseId, CourseTitle, SeatLimit, DurationHours, CourseFee
                FROM Courses
                WHERE CourseId = @CourseId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CourseId", courseId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapReaderToCourse(reader);
            }

            return null;
        }

        public List<Course> GetAllCourses()
        {
            const string query = @"
                SELECT CourseId, CourseTitle, SeatLimit, DurationHours, CourseFee
                FROM Courses
                ORDER BY CourseId;";

            List<Course> courses = new List<Course>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                courses.Add(MapReaderToCourse(reader));
            }

            return courses;
        }

        public bool UpdateCourse(Course course)
        {
            const string query = @"
                UPDATE Courses
                SET CourseTitle = @CourseTitle,
                    SeatLimit = @SeatLimit,
                    DurationHours = @DurationHours,
                    CourseFee = @CourseFee
                WHERE CourseId = @CourseId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CourseTitle", course.CourseTitle);
            cmd.Parameters.AddWithValue("@SeatLimit", course.SeatLimit);
            cmd.Parameters.AddWithValue("@DurationHours", course.DurationHours);
            cmd.Parameters.AddWithValue("@CourseFee", course.CourseFee);
            cmd.Parameters.AddWithValue("@CourseId", course.CourseId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool DeleteCourse(int courseId)
        {
            const string query = @"
                DELETE FROM Courses
                WHERE CourseId = @CourseId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CourseId", courseId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public List<Course> GetAvailableCourses()
        {
            const string query = @"
                SELECT c.CourseId, c.CourseTitle, c.SeatLimit, c.DurationHours, c.CourseFee
                FROM Courses c
                LEFT JOIN Enrolments en
                    ON c.CourseId = en.CourseId AND en.Status = 'Enrolled'
                GROUP BY c.CourseId, c.CourseTitle, c.SeatLimit, c.DurationHours, c.CourseFee
                HAVING COUNT(en.EnrolmentId) < c.SeatLimit
                ORDER BY c.CourseId;";

            List<Course> availableCourses = new List<Course>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                availableCourses.Add(MapReaderToCourse(reader));
            }

            return availableCourses;
        }
        #endregion

        #region Mapping Helpers
        private static Course MapReaderToCourse(SqlDataReader reader)
        {
            return new Course(
                reader.GetInt32(reader.GetOrdinal("CourseId")),
                reader.GetString(reader.GetOrdinal("CourseTitle")),
                reader.GetInt32(reader.GetOrdinal("SeatLimit")),
                reader.GetInt32(reader.GetOrdinal("DurationHours")),
                reader.GetDecimal(reader.GetOrdinal("CourseFee"))
            );
        }
        #endregion
    }
}
