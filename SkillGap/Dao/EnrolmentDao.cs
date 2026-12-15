using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class EnrolmentDao : IEnrolmentDao
    {
        #region Enrolment Database Operations
        public int AddEnrolment(Enrolment enrolment)
        {
            const string query = @"
                INSERT INTO Enrolments (EmployeeId, CourseId, Status, EnrolledDate, CompletedDate)
                OUTPUT INSERTED.EnrolmentId
                VALUES (@EmployeeId, @CourseId, @Status, @EnrolledDate, @CompletedDate);";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", enrolment.EmployeeId);
            cmd.Parameters.AddWithValue("@CourseId", enrolment.CourseId);
            cmd.Parameters.AddWithValue("@Status", enrolment.Status);
            cmd.Parameters.AddWithValue("@EnrolledDate", enrolment.EnrolledDate);
            cmd.Parameters.AddWithValue("@CompletedDate", (object?)enrolment.CompletedDate ?? DBNull.Value);

            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            enrolment.EnrolmentId = newId;
            return newId;
        }

        public Enrolment? GetEnrolmentById(int enrolmentId)
        {
            const string query = @"
                SELECT EnrolmentId, EmployeeId, CourseId, Status, EnrolledDate, CompletedDate
                FROM Enrolments
                WHERE EnrolmentId = @EnrolmentId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EnrolmentId", enrolmentId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapReaderToEnrolment(reader);
            }

            return null;
        }

        public List<Enrolment> GetEnrolmentsByEmployeeId(int employeeId)
        {
            const string query = @"
                SELECT EnrolmentId, EmployeeId, CourseId, Status, EnrolledDate, CompletedDate
                FROM Enrolments
                WHERE EmployeeId = @EmployeeId
                ORDER BY EnrolmentId;";

            List<Enrolment> enrolments = new List<Enrolment>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                enrolments.Add(MapReaderToEnrolment(reader));
            }

            return enrolments;
        }

        public List<Enrolment> GetEnrolmentsByCourseId(int courseId)
        {
            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();
            return ExecuteGetEnrolmentsByCourseId(courseId, conn, null);
        }

        public List<Enrolment> GetEnrolmentsByCourseId(int courseId, SqlConnection conn, SqlTransaction transaction)
        {
            return ExecuteGetEnrolmentsByCourseId(courseId, conn, transaction);
        }

        private List<Enrolment> ExecuteGetEnrolmentsByCourseId(int courseId, SqlConnection conn, SqlTransaction? transaction)
        {
            const string query = @"
                SELECT EnrolmentId, EmployeeId, CourseId, Status, EnrolledDate, CompletedDate
                FROM Enrolments
                WHERE CourseId = @CourseId
                ORDER BY EnrolmentId;";

            List<Enrolment> enrolments = new List<Enrolment>();

            using SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@CourseId", courseId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                enrolments.Add(MapReaderToEnrolment(reader));
            }

            return enrolments;
        }

        public List<Enrolment> GetAllEnrolments()
        {
            const string query = @"
                SELECT EnrolmentId, EmployeeId, CourseId, Status, EnrolledDate, CompletedDate
                FROM Enrolments
                ORDER BY EnrolmentId;";

            List<Enrolment> enrolments = new List<Enrolment>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                enrolments.Add(MapReaderToEnrolment(reader));
            }

            return enrolments;
        }

        public bool UpdateEnrolmentStatus(int enrolmentId, string status, DateTime? completedDate)
        {
            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();
            return ExecuteUpdateEnrolmentStatus(enrolmentId, status, completedDate, conn, null);
        }

        public bool UpdateEnrolmentStatus(int enrolmentId, string status, DateTime? completedDate, SqlConnection conn, SqlTransaction transaction)
        {
            return ExecuteUpdateEnrolmentStatus(enrolmentId, status, completedDate, conn, transaction);
        }

        private bool ExecuteUpdateEnrolmentStatus(int enrolmentId, string status, DateTime? completedDate, SqlConnection conn, SqlTransaction? transaction)
        {
            const string query = @"
                UPDATE Enrolments
                SET Status = @Status,
                    CompletedDate = @CompletedDate
                WHERE EnrolmentId = @EnrolmentId;";

            using SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@CompletedDate", (object?)completedDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EnrolmentId", enrolmentId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public int GetEnrolledCountByCourseId(int courseId)
        {
            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();
            return ExecuteGetEnrolledCountByCourseId(courseId, conn, null);
        }

        public int GetEnrolledCountByCourseId(int courseId, SqlConnection conn, SqlTransaction transaction)
        {
            return ExecuteGetEnrolledCountByCourseId(courseId, conn, transaction);
        }

        private int ExecuteGetEnrolledCountByCourseId(int courseId, SqlConnection conn, SqlTransaction? transaction)
        {
            const string query = @"
                SELECT COUNT(*)
                FROM Enrolments
                WHERE CourseId = @CourseId AND Status = 'Enrolled';";

            using SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@CourseId", courseId);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public Enrolment? GetActiveOrCompletedEnrolment(int employeeId, int courseId)
        {
            const string query = @"
                SELECT TOP 1 EnrolmentId, EmployeeId, CourseId, Status, EnrolledDate, CompletedDate
                FROM Enrolments
                WHERE EmployeeId = @EmployeeId
                  AND CourseId = @CourseId
                  AND Status IN ('Waitlisted', 'Enrolled', 'Completed')
                ORDER BY EnrolmentId DESC;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
            cmd.Parameters.AddWithValue("@CourseId", courseId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapReaderToEnrolment(reader);
            }

            return null;
        }
        #endregion

        #region Mapping Helpers
        private static Enrolment MapReaderToEnrolment(SqlDataReader reader)
        {
            int completedDateOrdinal = reader.GetOrdinal("CompletedDate");
            DateTime? completedDate = reader.IsDBNull(completedDateOrdinal)
                ? null
                : reader.GetDateTime(completedDateOrdinal);

            return new Enrolment(
                reader.GetInt32(reader.GetOrdinal("EnrolmentId")),
                reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                reader.GetInt32(reader.GetOrdinal("CourseId")),
                reader.GetString(reader.GetOrdinal("Status")),
                reader.GetDateTime(reader.GetOrdinal("EnrolledDate")),
                completedDate
            );
        }
        #endregion
    }
}
