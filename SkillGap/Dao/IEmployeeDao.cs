using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface IEmployeeDao
    {
        #region Employee CRUD Operations
        int AddEmployee(Employee employee);
        Employee? GetEmployeeById(int employeeId);
        List<Employee> GetAllEmployees();
        bool UpdateEmployee(Employee employee);
        bool DeleteEmployee(int employeeId);
        #endregion
    }
}
