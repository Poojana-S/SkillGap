using Microsoft.Data.SqlClient;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;

namespace SkillGap.Service
{
    public class SkillService : ISkillService
    {
        #region Fields & Constructors
        private readonly ISkillDao _skillDao;

        public SkillService() : this(new SkillDao())
        {
        }

        public SkillService(ISkillDao skillDao)
        {
            _skillDao = skillDao ?? throw new ArgumentNullException(nameof(skillDao));
        }
        #endregion

        #region Skill Business Operations
        public int AddSkill(Skill skill)
        {
            if (skill == null)
            {
                throw new ValidationException("Skill details cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(skill.SkillName))
            {
                throw new ValidationException("Skill name is required.");
            }

            if (skill.SkillName.Trim().Length > 100)
            {
                throw new ValidationException("Skill name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(skill.Category))
            {
                throw new ValidationException("Skill category is required.");
            }

            if (skill.Category.Trim().Length > 80)
            {
                throw new ValidationException("Skill category cannot exceed 80 characters.");
            }

            skill.SkillName = skill.SkillName.Trim();
            skill.Category = skill.Category.Trim();

            List<Skill> existingSkills = _skillDao.GetAllSkills();
            foreach (Skill existing in existingSkills)
            {
                if (string.Equals(existing.SkillName, skill.SkillName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new BusinessRuleException(
                        $"A skill named '{skill.SkillName}' already exists.");
                }
            }

            try
            {
                return _skillDao.AddSkill(skill);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"A skill named '{skill.SkillName}' already exists.", ex);
            }
        }

        public Skill GetSkillById(int skillId)
        {
            if (skillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            Skill? skill = _skillDao.GetSkillById(skillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {skillId} was not found.");
            }

            return skill;
        }

        public List<Skill> GetAllSkills()
        {
            return _skillDao.GetAllSkills();
        }

        public bool UpdateSkill(Skill skill)
        {
            if (skill == null)
            {
                throw new ValidationException("Skill details cannot be null.");
            }

            if (skill.SkillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            if (string.IsNullOrWhiteSpace(skill.SkillName))
            {
                throw new ValidationException("Skill name is required.");
            }

            if (skill.SkillName.Trim().Length > 100)
            {
                throw new ValidationException("Skill name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(skill.Category))
            {
                throw new ValidationException("Skill category is required.");
            }

            if (skill.Category.Trim().Length > 80)
            {
                throw new ValidationException("Skill category cannot exceed 80 characters.");
            }

            skill.SkillName = skill.SkillName.Trim();
            skill.Category = skill.Category.Trim();

            Skill? existingSkill = _skillDao.GetSkillById(skill.SkillId);
            if (existingSkill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {skill.SkillId} was not found.");
            }

            List<Skill> allSkills = _skillDao.GetAllSkills();
            foreach (Skill other in allSkills)
            {
                if (other.SkillId != skill.SkillId &&
                    string.Equals(other.SkillName, skill.SkillName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new BusinessRuleException(
                        $"A skill named '{skill.SkillName}' already exists.");
                }
            }

            try
            {
                return _skillDao.UpdateSkill(skill);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"A skill named '{skill.SkillName}' already exists.", ex);
            }
        }

        public bool DeleteSkill(int skillId)
        {
            if (skillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            Skill? existingSkill = _skillDao.GetSkillById(skillId);
            if (existingSkill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {skillId} was not found.");
            }

            try
            {
                return _skillDao.DeleteSkill(skillId);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new BusinessRuleException(
                    $"Cannot delete skill ID {skillId} because it is referenced by role requirements, employee skills, or courses.",
                    ex);
            }
        }
        #endregion
    }
}
