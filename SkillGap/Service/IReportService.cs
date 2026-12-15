using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface IReportService
    {
        /// <summary>
        /// R1: Returns the skill-gap summary report across employees.
        /// </summary>
        List<EmployeeSkillGapReport> GetEmployeeSkillGapReport();
        List<CourseCompletionReport> GetCourseCompletionReport();
        List<MostRequiredSkillReport> GetMostRequiredSkillsReport();

        /// <summary>
        /// R2: Returns the course completion rate report across courses.
        /// </summary>
        List<CourseCompletionReport> GetCourseCompletionReport();

        /// <summary>
        /// R3: Returns the most required skills ranked across roles.
        /// </summary>
        List<MostRequiredSkillReport> GetMostRequiredSkillsReport();
    }
}
