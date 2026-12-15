using Microsoft.Data.SqlClient;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;

namespace SkillGap.Service
{
    public class RoleSkillService : IRoleSkillService
    {
        #region Fields & Constructors
        private readonly IRoleSkillDao _roleSkillDao;
        private readonly IRoleDao _roleDao;
        private readonly ISkillDao _skillDao;

        public RoleSkillService() : this(new RoleSkillDao(), new RoleDao(), new SkillDao())
        {
        }

        public RoleSkillService(IRoleSkillDao roleSkillDao, IRoleDao roleDao, ISkillDao skillDao)
        {
            _roleSkillDao = roleSkillDao ?? throw new ArgumentNullException(nameof(roleSkillDao));
            _roleDao = roleDao ?? throw new ArgumentNullException(nameof(roleDao));
            _skillDao = skillDao ?? throw new ArgumentNullException(nameof(skillDao));
        }
        #endregion

        #region Role-Skill Business Operations
        public int AddRoleSkill(RoleSkill roleSkill)
        {
            if (roleSkill == null)
            {
                throw new ValidationException("Role-skill details cannot be null.");
            }

            if (roleSkill.RoleId <= 0)
            {
                throw new ValidationException("Role ID must be a positive number.");
            }

            if (roleSkill.SkillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            if (roleSkill.RequiredLevel < 1 || roleSkill.RequiredLevel > 5)
            {
                throw new InvalidSkillLevelException(
                    "Required skill level must be between 1 and 5.");
            }

            Role? role = _roleDao.GetRoleById(roleSkill.RoleId);
            if (role == null)
            {
                throw new RecordNotFoundException(
                    $"Role with ID {roleSkill.RoleId} was not found.");
            }

            Skill? skill = _skillDao.GetSkillById(roleSkill.SkillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {roleSkill.SkillId} was not found.");
            }

            RoleSkill? existingMapping = _roleSkillDao.GetRoleSkill(roleSkill.RoleId, roleSkill.SkillId);
            if (existingMapping != null)
            {
                throw new BusinessRuleException(
                    $"Skill ID {roleSkill.SkillId} is already mapped to Role ID {roleSkill.RoleId}.");
            }

            try
            {
                return _roleSkillDao.AddRoleSkill(roleSkill);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"Skill ID {roleSkill.SkillId} is already mapped to Role ID {roleSkill.RoleId}.", ex);
            }
        }

        public List<RoleSkill> GetRoleSkillsByRoleId(int roleId)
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

            return _roleSkillDao.GetRoleSkillsByRoleId(roleId);
        }

        public bool UpdateRoleSkill(RoleSkill roleSkill)
        {
            if (roleSkill == null)
            {
                throw new ValidationException("Role-skill details cannot be null.");
            }

            if (roleSkill.RoleId <= 0)
            {
                throw new ValidationException("Role ID must be a positive number.");
            }

            if (roleSkill.SkillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            if (roleSkill.RequiredLevel < 1 || roleSkill.RequiredLevel > 5)
            {
                throw new InvalidSkillLevelException(
                    "Required skill level must be between 1 and 5.");
            }

            Role? role = _roleDao.GetRoleById(roleSkill.RoleId);
            if (role == null)
            {
                throw new RecordNotFoundException(
                    $"Role with ID {roleSkill.RoleId} was not found.");
            }

            Skill? skill = _skillDao.GetSkillById(roleSkill.SkillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {roleSkill.SkillId} was not found.");
            }

            RoleSkill? existingMapping = _roleSkillDao.GetRoleSkill(roleSkill.RoleId, roleSkill.SkillId);
            if (existingMapping == null)
            {
                throw new RecordNotFoundException(
                    $"No skill requirement mapping exists for Role ID {roleSkill.RoleId} and Skill ID {roleSkill.SkillId}.");
            }

            return _roleSkillDao.UpdateRoleSkill(roleSkill);
        }

        public bool RemoveRoleSkill(int roleId, int skillId)
        {
            if (roleId <= 0)
            {
                throw new ValidationException("Role ID must be a positive number.");
            }

            if (skillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            Role? role = _roleDao.GetRoleById(roleId);
            if (role == null)
            {
                throw new RecordNotFoundException(
                    $"Role with ID {roleId} was not found.");
            }

            Skill? skill = _skillDao.GetSkillById(skillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {skillId} was not found.");
            }

            RoleSkill? existingMapping = _roleSkillDao.GetRoleSkill(roleId, skillId);
            if (existingMapping == null)
            {
                throw new RecordNotFoundException(
                    $"No skill requirement mapping exists for Role ID {roleId} and Skill ID {skillId}.");
            }

            return _roleSkillDao.RemoveRoleSkill(roleId, skillId);
        }
        #endregion
    }
}
