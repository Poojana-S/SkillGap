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
        bool DropEnrolmentAndPromoteWaitlisted(int enrolmentId, int? waitlistedEnrolmentIdToPromote);
        bool CompleteEnrolmentAndUpgradeSkills(
            int enrolmentId,
            DateTime completionTime,
            List<EmployeeSkill> skillsToAdd,
            List<EmployeeSkill> skillsToUpdate);
        int GetEnrolledCountByCourseId(int courseId);
        Enrolment? GetActiveOrCompletedEnrolment(int employeeId, int courseId);
    }
}
