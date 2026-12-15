using Microsoft.Data.SqlClient;
using SkillGap.Entity;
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

        public bool DeleteEmployee(int employeeId)
        {
            const string query = @"
                DELETE FROM Employees
                WHERE EmployeeId = @EmployeeId;";

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        #endregion

        #region Mapping Helpers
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
        #endregion
    }
}
