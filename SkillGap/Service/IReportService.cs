using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface IReportService
    {
        #region Report Operations
        List<EmployeeSkillGapReport> GetEmployeeSkillGapReport();
        List<CourseCompletionReport> GetCourseCompletionReport();
        List<MostRequiredSkillReport> GetMostRequiredSkillsReport();
        #endregion
    }
}
