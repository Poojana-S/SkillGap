using Microsoft.Data.SqlClient;
using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IEnrolmentDao
    {
        #region Enrolment Database Operations
        int AddEnrolment(Enrolment enrolment);
        Enrolment? GetEnrolmentById(int enrolmentId);
        List<Enrolment> GetEnrolmentsByEmployeeId(int employeeId);
        List<Enrolment> GetEnrolmentsByCourseId(int courseId);
        List<Enrolment> GetEnrolmentsByCourseId(int courseId, SqlConnection conn, SqlTransaction transaction);
        List<Enrolment> GetAllEnrolments();
        bool UpdateEnrolmentStatus(int enrolmentId, string status, DateTime? completedDate);
        bool UpdateEnrolmentStatus(int enrolmentId, string status, DateTime? completedDate, SqlConnection conn, SqlTransaction transaction);
        int GetEnrolledCountByCourseId(int courseId);
        int GetEnrolledCountByCourseId(int courseId, SqlConnection conn, SqlTransaction transaction);
        Enrolment? GetActiveOrCompletedEnrolment(int employeeId, int courseId);
        #endregion
    }
}
