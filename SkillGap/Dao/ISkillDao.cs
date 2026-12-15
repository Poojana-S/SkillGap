using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface ISkillDao
    {
        #region Skill CRUD Operations
        int AddSkill(Skill skill);
        Skill? GetSkillById(int skillId);
        List<Skill> GetAllSkills();
        bool UpdateSkill(Skill skill);
        bool DeleteSkill(int skillId);
        #endregion
    }
}
