using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IReportDao
    {
        /// <summary>
        /// R1: Retrieves aggregated skill-gap metrics per employee from vw_EmployeeSkillGap.
        /// </summary>
        List<EmployeeSkillGapReport> GetEmployeeSkillGapReport();
        List<CourseCompletionReport> GetCourseCompletionReport();
        List<MostRequiredSkillReport> GetMostRequiredSkillsReport();

        /// <summary>
        /// R2: Retrieves course completion rate metrics from vw_CourseCompletionSummary.
        /// </summary>
        List<CourseCompletionReport> GetCourseCompletionReport();

        /// <summary>
        /// R3: Retrieves skills ranked by how many roles require them.
        /// </summary>
        List<MostRequiredSkillReport> GetMostRequiredSkillsReport();
    }
}
