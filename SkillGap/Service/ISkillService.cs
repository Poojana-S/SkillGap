using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface ISkillService
    {
        int AddSkill(Skill skill);
        Skill GetSkillById(int skillId);
        List<Skill> GetAllSkills();
        bool UpdateSkill(Skill skill);
        bool DeleteSkill(int skillId);
    }
}
