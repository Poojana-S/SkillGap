using Microsoft.Data.SqlClient;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;

namespace SkillGap.Service
{
    public class EmployeeSkillService : IEmployeeSkillService
    {
        #region Fields & Constructors
        private readonly IEmployeeSkillDao _employeeSkillDao;
        private readonly IEmployeeDao _employeeDao;
        private readonly ISkillDao _skillDao;

        public EmployeeSkillService()
            : this(new EmployeeSkillDao(), new EmployeeDao(), new SkillDao())
        {
        }

        public EmployeeSkillService(
            IEmployeeSkillDao employeeSkillDao,
            IEmployeeDao employeeDao,
            ISkillDao skillDao)
        {
            _employeeSkillDao = employeeSkillDao ?? throw new ArgumentNullException(nameof(employeeSkillDao));
            _employeeDao = employeeDao ?? throw new ArgumentNullException(nameof(employeeDao));
            _skillDao = skillDao ?? throw new ArgumentNullException(nameof(skillDao));
        }
        #endregion

        #region Employee-Skill Business Operations
        public int AssignInitialSkill(EmployeeSkill employeeSkill)
        {
            if (employeeSkill == null)
            {
                throw new ValidationException("Employee skill details cannot be null.");
            }

            if (employeeSkill.EmployeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            if (employeeSkill.SkillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            if (employeeSkill.CurrentLevel < 1 || employeeSkill.CurrentLevel > 5)
            {
                throw new InvalidSkillLevelException(
                    "Skill level must be between 1 and 5.");
            }

            Employee? employee = _employeeDao.GetEmployeeById(employeeSkill.EmployeeId);
            if (employee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employeeSkill.EmployeeId} was not found.");
            }

            Skill? skill = _skillDao.GetSkillById(employeeSkill.SkillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {employeeSkill.SkillId} was not found.");
            }

            EmployeeSkill? existing = _employeeSkillDao.GetEmployeeSkill(
                employeeSkill.EmployeeId,
                employeeSkill.SkillId);
            if (existing != null)
            {
                throw new BusinessRuleException(
                    $"Skill ID {employeeSkill.SkillId} is already assigned to Employee ID {employeeSkill.EmployeeId}. " +
                    "Skill levels can only be increased by completing a related course.");
            }

            employeeSkill.LastUpdated = DateTime.Now;

            try
            {
                return _employeeSkillDao.AddEmployeeSkill(employeeSkill);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"Skill ID {employeeSkill.SkillId} is already assigned to Employee ID {employeeSkill.EmployeeId}.", ex);
            }
        }

        public List<EmployeeSkill> GetEmployeeSkillsByEmployeeId(int employeeId)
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

            return _employeeSkillDao.GetEmployeeSkillsByEmployeeId(employeeId);
        }

        public EmployeeSkill GetEmployeeSkill(int employeeId, int skillId)
        {
            if (employeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            if (skillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            Employee? employee = _employeeDao.GetEmployeeById(employeeId);
            if (employee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employeeId} was not found.");
            }

            Skill? skill = _skillDao.GetSkillById(skillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {skillId} was not found.");
            }

            EmployeeSkill? employeeSkill = _employeeSkillDao.GetEmployeeSkill(employeeId, skillId);
            if (employeeSkill == null)
            {
                throw new RecordNotFoundException(
                    $"Employee ID {employeeId} does not have a recorded level for Skill ID {skillId}.");
            }

            return employeeSkill;
        }

        public bool UpdateEmployeeSkill(EmployeeSkill employeeSkill, bool isFromCourseCompletion = false)
        {
            if (employeeSkill == null)
            {
                throw new ValidationException("Employee skill details cannot be null.");
            }

            if (employeeSkill.EmployeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            if (employeeSkill.SkillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            if (employeeSkill.CurrentLevel < 1 || employeeSkill.CurrentLevel > 5)
            {
                throw new InvalidSkillLevelException(
                    "Skill level must be between 1 and 5.");
            }

            Employee? employee = _employeeDao.GetEmployeeById(employeeSkill.EmployeeId);
            if (employee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employeeSkill.EmployeeId} was not found.");
            }

            Skill? skill = _skillDao.GetSkillById(employeeSkill.SkillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {employeeSkill.SkillId} was not found.");
            }

            EmployeeSkill? existing = _employeeSkillDao.GetEmployeeSkill(
                employeeSkill.EmployeeId,
                employeeSkill.SkillId);

            if (existing == null)
            {
                if (!isFromCourseCompletion)
                {
                    throw new RecordNotFoundException(
                        $"Employee ID {employeeSkill.EmployeeId} does not have Skill ID {employeeSkill.SkillId} recorded yet.");
                }

                employeeSkill.LastUpdated = DateTime.Now;
                _employeeSkillDao.AddEmployeeSkill(employeeSkill);
                return true;
            }

            // BR3: A skill level can only increase when a related course is completed
            if (employeeSkill.CurrentLevel > existing.CurrentLevel && !isFromCourseCompletion)
            {
                throw new SkillUpdateNotAllowedException(
                    $"Cannot manually increase Skill ID {employeeSkill.SkillId} from level {existing.CurrentLevel} to {employeeSkill.CurrentLevel}. " +
                    "A skill level can only increase when a related course is completed (BR3).");
            }

            // Do not downgrade an already higher skill level when completing a lower-level course
            if (isFromCourseCompletion && employeeSkill.CurrentLevel <= existing.CurrentLevel)
            {
                return false;
            }

            employeeSkill.LastUpdated = DateTime.Now;
            return _employeeSkillDao.UpdateEmployeeSkill(employeeSkill);
        }
        #endregion
    }
}
