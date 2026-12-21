using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface IRoleSkillService
    {
        int AddRoleSkill(RoleSkill roleSkill);
        List<RoleSkill> GetRoleSkillsByRoleId(int roleId);
        bool UpdateRoleSkill(RoleSkill roleSkill);
        bool RemoveRoleSkill(int roleId, int skillId);
    }
}
