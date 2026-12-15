using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IEmployeeSkillDao
    {
        int AddEmployeeSkill(EmployeeSkill employeeSkill);
        List<EmployeeSkill> GetEmployeeSkillsByEmployeeId(int employeeId);
        EmployeeSkill? GetEmployeeSkill(int employeeId, int skillId);
        bool UpdateEmployeeSkill(EmployeeSkill employeeSkill);
        bool RemoveEmployeeSkill(int employeeId, int skillId);
    }
}
