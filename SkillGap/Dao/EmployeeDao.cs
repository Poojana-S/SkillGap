using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class EmployeeDao : IEmployeeDao
    {
        #region CRUD Operations
        public int AddEmployee(Employee employee)
        {
            const string query = @"
                INSERT INTO Employees (FullName, Email, Department, TargetRoleId)
                OUTPUT INSERTED.EmployeeId
                VALUES (@FullName, @Email, @Department, @TargetRoleId);";

            try
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", employee.FullName);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@TargetRoleId", (object?)employee.TargetRoleId ?? DBNull.Value);

                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                employee.EmployeeId = newId;
                return newId;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new RecordNotFoundException($"Target role ID {employee.TargetRoleId} does not exist.", ex);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException($"An employee with email '{employee.Email}' already exists.", ex);
            }
        }

        public Employee? GetEmployeeById(int employeeId)
        {
            const string query = @"
                SELECT EmployeeId, FullName, Email, Department, TargetRoleId
                FROM Employees
                WHERE EmployeeId = @EmployeeId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapReaderToEmployee(reader);
            }

            return null;
        }

        public List<Employee> GetAllEmployees()
        {
            const string query = @"
                SELECT EmployeeId, FullName, Email, Department, TargetRoleId
                FROM Employees
                ORDER BY EmployeeId;";

            List<Employee> employees = new List<Employee>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                employees.Add(MapReaderToEmployee(reader));
            }

            return employees;
        }

        public bool UpdateEmployee(Employee employee)
        {
            const string query = @"
                UPDATE Employees
                SET FullName = @FullName,
                    Email = @Email,
                    Department = @Department,
                    TargetRoleId = @TargetRoleId
                WHERE EmployeeId = @EmployeeId;";

            try
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", employee.FullName);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@TargetRoleId", (object?)employee.TargetRoleId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new RecordNotFoundException($"Target role ID {employee.TargetRoleId} does not exist.", ex);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException($"An employee with email '{employee.Email}' already exists.", ex);
            }
        }

        public bool DeleteEmployee(int employeeId)
        {
            const string query = @"
                DELETE FROM Employees
                WHERE EmployeeId = @EmployeeId;";

            try
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new BusinessRuleException(
                    $"Cannot delete employee ID {employeeId} because they have existing skill records or course enrolments.",
                    ex);
            }
        }
        #endregion

        private static Employee MapReaderToEmployee(SqlDataReader reader)
        {
            int targetRoleOrdinal = reader.GetOrdinal("TargetRoleId");
            int? targetRoleId = reader.IsDBNull(targetRoleOrdinal)
                ? null
                : reader.GetInt32(targetRoleOrdinal);

            return new Employee(
                reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                reader.GetString(reader.GetOrdinal("FullName")),
                reader.GetString(reader.GetOrdinal("Email")),
                reader.GetString(reader.GetOrdinal("Department")),
                targetRoleId
            );
        }
    }
}
