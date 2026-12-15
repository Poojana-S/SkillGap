using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface ISkillGapDao
    {
        #region Skill-Gap Data Retrieval
        List<RoleSkillDetail> GetRequiredSkillsForRole(int roleId);
        List<EmployeeSkillDetail> GetEmployeeCurrentSkills(int employeeId);
        List<SkillGapDetail> GetEmployeeVsRoleSkillData(int employeeId, int targetRoleId);
        #endregion
    }
}
