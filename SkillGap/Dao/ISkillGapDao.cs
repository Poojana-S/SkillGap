using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface ISkillGapDao
    {
        List<RoleSkillDetail> GetRequiredSkillsForRole(int roleId);
        List<EmployeeSkillDetail> GetEmployeeCurrentSkills(int employeeId);
        List<SkillGapDetail> GetEmployeeVsRoleSkillData(int employeeId, int targetRoleId);
    }
}
