using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface IEmployeeSkillService
    {
        int AssignInitialSkill(EmployeeSkill employeeSkill);
        List<EmployeeSkill> GetEmployeeSkillsByEmployeeId(int employeeId);
        EmployeeSkill GetEmployeeSkill(int employeeId, int skillId);
        bool UpdateEmployeeSkill(EmployeeSkill employeeSkill, bool isFromCourseCompletion = false);
    }
}
