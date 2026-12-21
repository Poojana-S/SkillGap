using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface IReportService
    {
        List<EmployeeSkillGapReport> GetEmployeeSkillGapReport();
        List<CourseCompletionReport> GetCourseCompletionReport();
        List<MostRequiredSkillReport> GetMostRequiredSkillsReport();
    }
}
