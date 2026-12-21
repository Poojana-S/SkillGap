using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface IEnrolmentService
    {
        Enrolment EnrolEmployee(int employeeId, int courseId);
        Enrolment GetEnrolmentById(int enrolmentId);
        List<Enrolment> GetEnrolmentsByEmployeeId(int employeeId);
        List<Enrolment> GetEnrolmentsByCourseId(int courseId);
        List<Enrolment> GetWaitlistedEnrolmentsByCourseId(int courseId);
        List<Enrolment> GetAllEnrolments();
        bool DropEnrolment(int enrolmentId);
        Enrolment? PromoteNextWaitlisted(int courseId);
        bool MarkCourseCompleted(int enrolmentId);
    }
}
