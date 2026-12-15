using Microsoft.Data.SqlClient;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;

namespace SkillGap.Service
{
    public class RoleService : IRoleService
    {
        #region Fields & Constructors
        private readonly IRoleDao _roleDao;
        private readonly IEmployeeDao? _employeeDao;

        public RoleService() : this(new RoleDao(), new EmployeeDao())
        {
        }

        public RoleService(IRoleDao roleDao, IEmployeeDao? employeeDao = null)
        {
            _roleDao = roleDao ?? throw new ArgumentNullException(nameof(roleDao));
            _employeeDao = employeeDao;
        }
        #endregion

        #region Role Business Operations
        public int AddRole(Role role)
        {
            if (role == null)
            {
                throw new ValidationException("Role details cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(role.RoleName))
            {
                throw new ValidationException("Role name is required.");
            }

            if (role.RoleName.Trim().Length > 100)
            {
                throw new ValidationException("Role name cannot exceed 100 characters.");
            }

            if (role.Description != null && role.Description.Trim().Length > 255)
            {
                throw new ValidationException("Role description cannot exceed 255 characters.");
            }

            role.RoleName = role.RoleName.Trim();
            role.Description = string.IsNullOrWhiteSpace(role.Description) ? null : role.Description.Trim();

            List<Role> existingRoles = _roleDao.GetAllRoles();
            foreach (Role existing in existingRoles)
            {
                if (string.Equals(existing.RoleName, role.RoleName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new BusinessRuleException(
                        $"A role named '{role.RoleName}' already exists.");
                }
            }

            try
            {
                return _roleDao.AddRole(role);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"A role named '{role.RoleName}' already exists.", ex);
            }
        }

        public Role GetRoleById(int roleId)
        {
            if (roleId <= 0)
            {
                throw new ValidationException("Role ID must be a positive number.");
            }

            Role? role = _roleDao.GetRoleById(roleId);
            if (role == null)
            {
                throw new RecordNotFoundException(
                    $"Role with ID {roleId} was not found.");
            }

            return role;
        }

        public List<Role> GetAllRoles()
        {
            return _roleDao.GetAllRoles();
        }

        public bool UpdateRole(Role role)
        {
            if (role == null)
            {
                throw new ValidationException("Role details cannot be null.");
            }

            if (role.RoleId <= 0)
            {
                throw new ValidationException("Role ID must be a positive number.");
            }

            if (string.IsNullOrWhiteSpace(role.RoleName))
            {
                throw new ValidationException("Role name is required.");
            }

            if (role.RoleName.Trim().Length > 100)
            {
                throw new ValidationException("Role name cannot exceed 100 characters.");
            }

            if (role.Description != null && role.Description.Trim().Length > 255)
            {
                throw new ValidationException("Role description cannot exceed 255 characters.");
            }

            role.RoleName = role.RoleName.Trim();
            role.Description = string.IsNullOrWhiteSpace(role.Description) ? null : role.Description.Trim();

            Role? existingRole = _roleDao.GetRoleById(role.RoleId);
            if (existingRole == null)
            {
                throw new RecordNotFoundException(
                    $"Role with ID {role.RoleId} was not found.");
            }

            List<Role> allRoles = _roleDao.GetAllRoles();
            foreach (Role other in allRoles)
            {
                if (other.RoleId != role.RoleId &&
                    string.Equals(other.RoleName, role.RoleName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new BusinessRuleException(
                        $"A role named '{role.RoleName}' already exists.");
                }
            }

            try
            {
                return _roleDao.UpdateRole(role);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"A role named '{role.RoleName}' already exists.", ex);
            }
        }

        public bool DeleteRole(int roleId)
        {
            if (roleId <= 0)
            {
                throw new ValidationException("Role ID must be a positive number.");
            }

            Role? existingRole = _roleDao.GetRoleById(roleId);
            if (existingRole == null)
            {
                throw new RecordNotFoundException(
                    $"Role with ID {roleId} was not found.");
            }

            if (_employeeDao != null)
            {
                List<Employee> employees = _employeeDao.GetAllEmployees();
                foreach (Employee employee in employees)
                {
                    if (employee.TargetRoleId == roleId)
                    {
                        throw new BusinessRuleException(
                            $"Cannot delete role ID {roleId} because it is assigned as a target role to one or more employees.");
                    }
                }
            }

            try
            {
                return _roleDao.DeleteRole(roleId);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new BusinessRuleException(
                    $"Cannot delete role ID {roleId} because it is referenced by employees or role skill requirements.",
                    ex);
            }
        }
        #endregion
    }
}
