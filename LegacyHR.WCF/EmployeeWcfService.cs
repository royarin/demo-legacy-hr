using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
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
SELECT TOP 1 Id, FirstName, LastName, Email, DepartmentId, Position, IsActive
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

                    return new EmployeeDto
                    {
                        Id = reader.GetInt32(0),
                        FirstName = reader.GetString(1),
                        LastName = reader.GetString(2),
                        Email = reader.GetString(3),
                        DepartmentId = reader.GetInt32(4),
                        Position = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                        IsActive = reader.GetBoolean(6)
                    };
                }
            }
        }

        public List<EmployeeDto> GetEmployeesByDepartment(int departmentId)
        {
            const string sql = @"
SELECT Id, FirstName, LastName, Email, DepartmentId, Position, IsActive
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
                        employees.Add(new EmployeeDto
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            Email = reader.GetString(3),
                            DepartmentId = reader.GetInt32(4),
                            Position = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                            IsActive = reader.GetBoolean(6)
                        });
                    }
                }
            }

            return employees;
        }
    }
}
