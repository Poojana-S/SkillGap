using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IReportDao
    {
        List<EmployeeSkillGapReport> GetEmployeeSkillGapReport();
        List<CourseCompletionReport> GetCourseCompletionReport();
        List<MostRequiredSkillReport> GetMostRequiredSkillsReport();
    }
}
