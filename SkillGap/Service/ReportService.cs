using SkillGap.Dao;
using SkillGap.Entity;

namespace SkillGap.Service
{
    public class ReportService : IReportService
    {
        #region Fields & Constructors
        private readonly IReportDao _reportDao;

        public ReportService() : this(new ReportDao())
        {
        }

        public ReportService(IReportDao reportDao)
        {
            _reportDao = reportDao ?? throw new ArgumentNullException(nameof(reportDao));
        }
        #endregion

        #region Report Operations
        public List<EmployeeSkillGapReport> GetEmployeeSkillGapReport()
        {
            return _reportDao.GetEmployeeSkillGapReport();
        }

        public List<CourseCompletionReport> GetCourseCompletionReport()
        {
            return _reportDao.GetCourseCompletionReport();
        }

        public List<MostRequiredSkillReport> GetMostRequiredSkillsReport()
        {
            return _reportDao.GetMostRequiredSkillsReport();
        }
        #endregion
    }
}
