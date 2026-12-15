using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IReportDao
    {
        #region Report Queries
        List<EmployeeSkillGapReport> GetEmployeeSkillGapReport();
        List<CourseCompletionReport> GetCourseCompletionReport();
        List<MostRequiredSkillReport> GetMostRequiredSkillsReport();
        #endregion
    }
}
