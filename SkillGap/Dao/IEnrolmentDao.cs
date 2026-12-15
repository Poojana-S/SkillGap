using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IEnrolmentDao
    {
        int AddEnrolment(Enrolment enrolment);
        Enrolment? GetEnrolmentById(int enrolmentId);
        List<Enrolment> GetEnrolmentsByEmployeeId(int employeeId);
        List<Enrolment> GetEnrolmentsByCourseId(int courseId);
        List<Enrolment> GetAllEnrolments();
        bool UpdateEnrolmentStatus(int enrolmentId, string status, DateTime? completedDate);
        int GetEnrolledCountByCourseId(int courseId);
        Enrolment? GetActiveOrCompletedEnrolment(int employeeId, int courseId);
    }
}
