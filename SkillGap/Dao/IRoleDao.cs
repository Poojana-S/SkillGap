using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IRoleDao
    {
        int AddRole(Role role);
        Role? GetRoleById(int roleId);
        List<Role> GetAllRoles();
        bool UpdateRole(Role role);
        bool DeleteRole(int roleId);
    }
}
