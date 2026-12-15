using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;

namespace SkillGap.Service
{
    public class SkillGapService : ISkillGapService
    {
        #region Fields & Constructors
        private readonly ISkillGapDao _skillGapDao;
        private readonly IEmployeeDao _employeeDao;
        private readonly IRoleDao _roleDao;

        public SkillGapService()
            : this(new SkillGapDao(), new EmployeeDao(), new RoleDao())
        {
        }

        public SkillGapService(
            ISkillGapDao skillGapDao,
            IEmployeeDao employeeDao,
            IRoleDao roleDao)
        {
            _skillGapDao = skillGapDao ?? throw new ArgumentNullException(nameof(skillGapDao));
            _employeeDao = employeeDao ?? throw new ArgumentNullException(nameof(employeeDao));
            _roleDao = roleDao ?? throw new ArgumentNullException(nameof(roleDao));
        }
        #endregion

        #region Skill-Gap Analysis Operations
        public SkillGapAnalysisResult AnalyzeSkillGap(int employeeId, int targetRoleId)
        {
            if (employeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            if (targetRoleId <= 0)
            {
                throw new ValidationException("Target Role ID must be a positive number.");
            }

            Employee? employee = _employeeDao.GetEmployeeById(employeeId);
            if (employee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employeeId} was not found.");
            }

            Role? targetRole = _roleDao.GetRoleById(targetRoleId);
            if (targetRole == null)
            {
                throw new RecordNotFoundException(
                    $"Role with ID {targetRoleId} was not found.");
            }

            List<SkillGapDetail> skillDetails = _skillGapDao.GetEmployeeVsRoleSkillData(employeeId, targetRoleId);
            List<SkillGapDetail> skillsNeedingImprovement = new List<SkillGapDetail>();
            int totalGapScore = 0;

            foreach (SkillGapDetail detail in skillDetails)
            {
                // Unrecorded skills come in with CurrentLevel = 0; never let exceeding one skill cancel another gap
                int missingLevel = detail.RequiredLevel - detail.CurrentLevel;
                if (missingLevel < 0)
                {
                    missingLevel = 0;
                }

                detail.GapScore = missingLevel;
                totalGapScore += missingLevel;

                if (missingLevel > 0)
                {
                    skillsNeedingImprovement.Add(detail);
                }
            }

            return new SkillGapAnalysisResult(
                employee.EmployeeId,
                employee.FullName,
                targetRole.RoleId,
                targetRole.RoleName,
                skillDetails,
                skillsNeedingImprovement,
                totalGapScore);
        }

        public List<RoleSkillDetail> GetRequiredSkillsForRole(int roleId)
        {
            if (roleId <= 0)
            {
                throw new ValidationException("Role ID must be a positive number.");
            }

            Role? role = _roleDao.GetRoleById(roleId);
            if (role == null)
            {
                throw new RecordNotFoundException(
                    $"Role with ID {roleId} was not found.");
            }

            return _skillGapDao.GetRequiredSkillsForRole(roleId);
        }

        public List<EmployeeSkillDetail> GetEmployeeCurrentSkills(int employeeId)
        {
            if (employeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            Employee? employee = _employeeDao.GetEmployeeById(employeeId);
            if (employee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employeeId} was not found.");
            }

            return _skillGapDao.GetEmployeeCurrentSkills(employeeId);
        }

        public List<SkillGapDetail> GetSkillsNeedingImprovement(int employeeId, int targetRoleId)
        {
            SkillGapAnalysisResult analysis = AnalyzeSkillGap(employeeId, targetRoleId);
            return analysis.SkillsNeedingImprovement;
        }
        #endregion
    }
}
