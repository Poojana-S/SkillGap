using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Exceptions;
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

            try
            {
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
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new DuplicateEnrolmentException(
                    $"Employee ID {enrolment.EmployeeId} is already enrolled or waitlisted in Course ID {enrolment.CourseId} (BR2).",
                    ex);
            }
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
            const string query = @"
                SELECT EnrolmentId, EmployeeId, CourseId, Status, EnrolledDate, CompletedDate
                FROM Enrolments
                WHERE CourseId = @CourseId
                ORDER BY EnrolmentId;";

            List<Enrolment> enrolments = new List<Enrolment>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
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

        public bool DropEnrolmentAndPromoteWaitlisted(int enrolmentId, int? waitlistedEnrolmentIdToPromote)
        {
            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();
            using SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                bool dropped = ExecuteUpdateEnrolmentStatus(enrolmentId, "Dropped", null, conn, transaction);
                if (!dropped)
                {
                    transaction.Rollback();
                    return false;
                }

                if (waitlistedEnrolmentIdToPromote.HasValue)
                {
                    ExecuteUpdateEnrolmentStatus(
                        waitlistedEnrolmentIdToPromote.Value,
                        "Enrolled",
                        null,
                        conn,
                        transaction);
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool CompleteEnrolmentAndUpgradeSkills(
            int enrolmentId,
            DateTime completionTime,
            List<EmployeeSkill> skillsToAdd,
            List<EmployeeSkill> skillsToUpdate)
        {
            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();
            using SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                bool statusUpdated = ExecuteUpdateEnrolmentStatus(
                    enrolmentId, "Completed", completionTime, conn, transaction);
                if (!statusUpdated)
                {
                    transaction.Rollback();
                    return false;
                }

                EmployeeSkillDao employeeSkillDao = new EmployeeSkillDao();

                foreach (EmployeeSkill newSkill in skillsToAdd)
                {
                    employeeSkillDao.AddEmployeeSkill(newSkill, conn, transaction);
                }

                foreach (EmployeeSkill skillToUpdate in skillsToUpdate)
                {
                    employeeSkillDao.UpdateEmployeeSkill(skillToUpdate, conn, transaction);
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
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
            const string query = @"
                SELECT COUNT(*)
                FROM Enrolments
                WHERE CourseId = @CourseId AND Status = 'Enrolled';";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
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
    }
}
