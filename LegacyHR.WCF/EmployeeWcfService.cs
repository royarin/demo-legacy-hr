using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LegacyHR.WCF.Core;
using LegacyHR.WCF.DataContracts;

namespace LegacyHR.WCF
{
    public class EmployeeWcfService : IEmployeeWcfService
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["HRDatabase"] != null
            ? ConfigurationManager.ConnectionStrings["HRDatabase"].ConnectionString
            : "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=LegacyHRDb;Integrated Security=True";

        public EmployeeDto GetEmployee(int employeeId)
        {
            const string sql = @"
SELECT TOP 1 Id, FirstName, LastName, Email, DepartmentId, Position, IsActive, Phone, HireDate, Salary, ManagerId, PhotoPath, CreatedBy, CreatedAt, ModifiedAt
FROM Employees
WHERE Id = @EmployeeId";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@EmployeeId", employeeId);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapEmployee(reader);
                }
            }
        }

        public List<EmployeeDto> GetAllEmployees()
        {
            const string sql = @"
SELECT Id, FirstName, LastName, Email, DepartmentId, Position, IsActive, Phone, HireDate, Salary, ManagerId, PhotoPath, CreatedBy, CreatedAt, ModifiedAt
FROM Employees
ORDER BY LastName, FirstName";

            var employees = new List<EmployeeDto>();
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(MapEmployee(reader));
                    }
                }
            }

            return employees;
        }

        public List<EmployeeDto> GetEmployeesByDepartment(int departmentId)
        {
            const string sql = @"
SELECT Id, FirstName, LastName, Email, DepartmentId, Position, IsActive, Phone, HireDate, Salary, ManagerId, PhotoPath, CreatedBy, CreatedAt, ModifiedAt
FROM Employees
WHERE DepartmentId = @DepartmentId
ORDER BY LastName, FirstName";

            var employees = new List<EmployeeDto>();
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@DepartmentId", departmentId);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(MapEmployee(reader));
                    }
                }
            }

            return employees;
        }

        public int UpdateEmployee(EmployeeDto employee)
        {
            HrValidationRules.ValidateEmployee(employee);

            const string sql = @"
UPDATE Employees
SET FirstName = @FirstName,
    LastName = @LastName,
    Email = @Email,
    Phone = @Phone,
    DepartmentId = @DepartmentId,
    Position = @Position,
    Salary = @Salary,
    IsActive = @IsActive,
    ModifiedAt = @ModifiedAt
WHERE Id = @Id";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 50) { Value = (object)employee.FirstName ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 50) { Value = (object)employee.LastName ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 200) { Value = (object)employee.Email ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = (object)employee.Phone ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = employee.DepartmentId });
                command.Parameters.Add(new SqlParameter("@Position", SqlDbType.NVarChar, 100) { Value = (object)employee.Position ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@Salary", SqlDbType.Decimal) { Value = employee.Salary, Precision = 18, Scale = 2 });
                command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = employee.IsActive });
                command.Parameters.Add(new SqlParameter("@ModifiedAt", SqlDbType.DateTime) { Value = employee.ModifiedAt == default(DateTime) ? DateTime.Now : employee.ModifiedAt });
                command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = employee.Id });
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public int CreateEmployee(EmployeeDto employee)
        {
            HrValidationRules.ValidateEmployee(employee);

            const string sql = @"
INSERT INTO Employees (FirstName, LastName, Email, Phone, HireDate, DepartmentId, Position, Salary, IsActive, ManagerId, PhotoPath, CreatedBy, CreatedAt, ModifiedAt)
VALUES (@FirstName, @LastName, @Email, @Phone, @HireDate, @DepartmentId, @Position, @Salary, @IsActive, @ManagerId, @PhotoPath, @CreatedBy, @CreatedAt, @ModifiedAt);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 50) { Value = (object)employee.FirstName ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 50) { Value = (object)employee.LastName ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 200) { Value = (object)employee.Email ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = (object)employee.Phone ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@HireDate", SqlDbType.DateTime) { Value = employee.HireDate == default(DateTime) ? DateTime.Now : employee.HireDate });
                command.Parameters.Add(new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = employee.DepartmentId });
                command.Parameters.Add(new SqlParameter("@Position", SqlDbType.NVarChar, 100) { Value = (object)employee.Position ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@Salary", SqlDbType.Decimal) { Value = employee.Salary, Precision = 18, Scale = 2 });
                command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = employee.IsActive });
                command.Parameters.Add(new SqlParameter("@ManagerId", SqlDbType.Int) { Value = employee.ManagerId.HasValue ? (object)employee.ManagerId.Value : DBNull.Value });
                command.Parameters.Add(new SqlParameter("@PhotoPath", SqlDbType.NVarChar, 250) { Value = (object)employee.PhotoPath ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 100) { Value = (object)employee.CreatedBy ?? DBNull.Value });
                command.Parameters.Add(new SqlParameter("@CreatedAt", SqlDbType.DateTime) { Value = employee.CreatedAt == default(DateTime) ? DateTime.Now : employee.CreatedAt });
                command.Parameters.Add(new SqlParameter("@ModifiedAt", SqlDbType.DateTime) { Value = employee.ModifiedAt == default(DateTime) ? DateTime.Now : employee.ModifiedAt });
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static EmployeeDto MapEmployee(SqlDataReader reader)
        {
            return new EmployeeDto
            {
                Id = reader.GetInt32(0),
                FirstName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                LastName = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Email = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                DepartmentId = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                Position = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                IsActive = !reader.IsDBNull(6) && reader.GetBoolean(6),
                Phone = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                HireDate = reader.IsDBNull(8) ? DateTime.MinValue : reader.GetDateTime(8),
                Salary = reader.IsDBNull(9) ? 0M : reader.GetDecimal(9),
                ManagerId = reader.IsDBNull(10) ? (int?)null : reader.GetInt32(10),
                PhotoPath = reader.IsDBNull(11) ? string.Empty : reader.GetString(11),
                CreatedBy = reader.IsDBNull(12) ? string.Empty : reader.GetString(12),
                CreatedAt = reader.IsDBNull(13) ? DateTime.MinValue : reader.GetDateTime(13),
                ModifiedAt = reader.IsDBNull(14) ? DateTime.MinValue : reader.GetDateTime(14)
            };
        }
    }
}
