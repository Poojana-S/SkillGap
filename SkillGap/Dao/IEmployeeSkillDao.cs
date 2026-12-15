using Microsoft.Data.SqlClient;
using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IEmployeeSkillDao
    {
        #region Employee-Skill Operations
        int AddEmployeeSkill(EmployeeSkill employeeSkill);
        int AddEmployeeSkill(EmployeeSkill employeeSkill, SqlConnection conn, SqlTransaction transaction);
        List<EmployeeSkill> GetEmployeeSkillsByEmployeeId(int employeeId);
        EmployeeSkill? GetEmployeeSkill(int employeeId, int skillId);
        EmployeeSkill? GetEmployeeSkill(int employeeId, int skillId, SqlConnection conn, SqlTransaction transaction);
        bool UpdateEmployeeSkill(EmployeeSkill employeeSkill);
        bool UpdateEmployeeSkill(EmployeeSkill employeeSkill, SqlConnection conn, SqlTransaction transaction);
        bool RemoveEmployeeSkill(int employeeId, int skillId);
        #endregion
    }
}
