using SkillGap.Dao;
using SkillGap.Entity;

namespace SkillGap.Service
{
    public class ReportService : IReportService
    {
        private readonly IReportDao _reportDao;

        public ReportService() : this(new ReportDao())
        {
        }

        public ReportService(IReportDao reportDao)
        {
            _reportDao = reportDao ?? throw new ArgumentNullException(nameof(reportDao));
        }

        public List<EmployeeSkillGapReport> GetEmployeeSkillGapReport()
        {
            return _reportDao.GetEmployeeSkillGapReport();
        }
    }
}
