using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface IEmployeeService
    {
        #region Employee Business Operations
        int AddEmployee(Employee employee);
        Employee GetEmployeeById(int employeeId);
        List<Employee> GetAllEmployees();
        bool UpdateEmployee(Employee employee);
        bool DeleteEmployee(int employeeId);
        #endregion
    }
}
