using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface IRoleService
    {
        #region Role Business Operations
        int AddRole(Role role);
        Role GetRoleById(int roleId);
        List<Role> GetAllRoles();
        bool UpdateRole(Role role);
        bool DeleteRole(int roleId);
        #endregion
    }
}
