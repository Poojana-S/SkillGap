using System.Net.Mail;
using Microsoft.Data.SqlClient;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;

namespace SkillGap.Service
{
    public class EmployeeService : IEmployeeService
    {
        #region Fields & Constructors
        private readonly IEmployeeDao _employeeDao;

        public EmployeeService() : this(new EmployeeDao())
        {
        }

        public EmployeeService(IEmployeeDao employeeDao)
        {
            _employeeDao = employeeDao ?? throw new ArgumentNullException(nameof(employeeDao));
        }
        #endregion

        #region Employee Business Operations
        public int AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ValidationException("Employee details cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(employee.FullName))
            {
                throw new ValidationException("Employee full name is required.");
            }

            if (employee.FullName.Trim().Length > 100)
            {
                throw new ValidationException("Employee full name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(employee.Email))
            {
                throw new ValidationException("Employee email is required.");
            }

            string trimmedEmail = employee.Email.Trim();
            if (!MailAddress.TryCreate(trimmedEmail, out _) || !trimmedEmail.Contains('.'))
            {
                throw new ValidationException("A valid employee email address is required.");
            }

            if (string.IsNullOrWhiteSpace(employee.Department))
            {
                throw new ValidationException("Employee department is required.");
            }

            if (employee.TargetRoleId.HasValue && employee.TargetRoleId.Value <= 0)
            {
                throw new ValidationException("Target Role ID must be a positive number when specified.");
            }

            employee.FullName = employee.FullName.Trim();
            employee.Email = trimmedEmail;
            employee.Department = employee.Department.Trim();

            List<Employee> existingEmployees = _employeeDao.GetAllEmployees();
            foreach (Employee existing in existingEmployees)
            {
                if (string.Equals(existing.Email, employee.Email, StringComparison.OrdinalIgnoreCase))
                {
                    throw new BusinessRuleException(
                        $"An employee with email '{employee.Email}' already exists.");
                }
            }

            try
            {
                return _employeeDao.AddEmployee(employee);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new RecordNotFoundException(
                    $"Target role ID {employee.TargetRoleId} does not exist.", ex);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"An employee with email '{employee.Email}' already exists.", ex);
            }
        }

        public Employee GetEmployeeById(int employeeId)
        {
            if (employeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            Employee? employee = _employeeDao.GetEmployeeById(employeeId);
            if (employee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employeeId} was not found.");
            }

            return employee;
        }

        public List<Employee> GetAllEmployees()
        {
            return _employeeDao.GetAllEmployees();
        }

        public bool UpdateEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ValidationException("Employee details cannot be null.");
            }

            if (employee.EmployeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            if (string.IsNullOrWhiteSpace(employee.FullName))
            {
                throw new ValidationException("Employee full name is required.");
            }

            if (employee.FullName.Trim().Length > 100)
            {
                throw new ValidationException("Employee full name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(employee.Email))
            {
                throw new ValidationException("Employee email is required.");
            }

            string trimmedEmail = employee.Email.Trim();
            if (!MailAddress.TryCreate(trimmedEmail, out _) || !trimmedEmail.Contains('.'))
            {
                throw new ValidationException("A valid employee email address is required.");
            }

            if (string.IsNullOrWhiteSpace(employee.Department))
            {
                throw new ValidationException("Employee department is required.");
            }

            if (employee.TargetRoleId.HasValue && employee.TargetRoleId.Value <= 0)
            {
                throw new ValidationException("Target Role ID must be a positive number when specified.");
            }

            employee.FullName = employee.FullName.Trim();
            employee.Email = trimmedEmail;
            employee.Department = employee.Department.Trim();

            Employee? existingEmployee = _employeeDao.GetEmployeeById(employee.EmployeeId);
            if (existingEmployee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employee.EmployeeId} was not found.");
            }

            List<Employee> allEmployees = _employeeDao.GetAllEmployees();
            foreach (Employee other in allEmployees)
            {
                if (other.EmployeeId != employee.EmployeeId &&
                    string.Equals(other.Email, employee.Email, StringComparison.OrdinalIgnoreCase))
                {
                    throw new BusinessRuleException(
                        $"An employee with email '{employee.Email}' already exists.");
                }
            }

            try
            {
                return _employeeDao.UpdateEmployee(employee);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new RecordNotFoundException(
                    $"Target role ID {employee.TargetRoleId} does not exist.", ex);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"An employee with email '{employee.Email}' already exists.", ex);
            }
        }

        public bool DeleteEmployee(int employeeId)
        {
            if (employeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            Employee? existingEmployee = _employeeDao.GetEmployeeById(employeeId);
            if (existingEmployee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employeeId} was not found.");
            }

            try
            {
                return _employeeDao.DeleteEmployee(employeeId);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new BusinessRuleException(
                    $"Cannot delete employee ID {employeeId} because they have existing skill records or course enrolments.",
                    ex);
            }
        }
        #endregion
    }
}