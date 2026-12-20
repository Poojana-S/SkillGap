using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IRoleSkillDao
    {
        int AddRoleSkill(RoleSkill roleSkill);
        List<RoleSkill> GetRoleSkillsByRoleId(int roleId);
        RoleSkill? GetRoleSkill(int roleId, int skillId);
        bool UpdateRoleSkill(RoleSkill roleSkill);
        bool RemoveRoleSkill(int roleId, int skillId);
    }
}
