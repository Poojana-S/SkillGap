using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface ISkillGapService
    {
        #region Skill-Gap Analysis Operations
        SkillGapAnalysisResult AnalyzeSkillGap(int employeeId, int targetRoleId);
        List<RoleSkillDetail> GetRequiredSkillsForRole(int roleId);
        List<EmployeeSkillDetail> GetEmployeeCurrentSkills(int employeeId);
        List<SkillGapDetail> GetSkillsNeedingImprovement(int employeeId, int targetRoleId);
        #endregion
    }
}
