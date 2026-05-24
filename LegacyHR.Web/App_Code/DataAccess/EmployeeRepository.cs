using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LegacyHR.Web.Models;

namespace LegacyHR.Web.DataAccess
{
    public class EmployeeRepository
    {
        public DataTable GetAllEmployees()
        {
            const string sql = @"
SELECT e.Id, e.FirstName, e.LastName, e.Email, e.Phone, e.HireDate, e.DepartmentId, d.Name AS DepartmentName,
       e.Position, e.Salary, e.IsActive, e.ManagerId, e.PhotoPath, e.CreatedBy, e.CreatedAt, e.ModifiedAt
FROM Employees e
INNER JOIN Departments d ON d.Id = e.DepartmentId
ORDER BY e.LastName, e.FirstName";
            return DatabaseHelper.ExecuteDataTable(sql);
        }

        public DataTable GetEmployeesByDepartment(int departmentId)
        {
            const string sql = @"
SELECT e.Id, e.FirstName, e.LastName, e.Email, e.Phone, e.HireDate, e.DepartmentId,
       e.Position, e.Salary, e.IsActive, e.ManagerId, e.PhotoPath, e.CreatedBy, e.CreatedAt, e.ModifiedAt
FROM Employees e
WHERE e.DepartmentId = @DepartmentId
ORDER BY e.LastName, e.FirstName";
            return DatabaseHelper.ExecuteDataTable(sql, new[]
            {
                new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = departmentId }
            });
        }

        public List<Employee> GetEmployeeListByDepartment(int departmentId)
        {
            var table = GetEmployeesByDepartment(departmentId);
            var employees = new List<Employee>();
            foreach (DataRow row in table.Rows)
            {
                employees.Add(MapEmployee(row));
            }

            return employees;
        }

        public Employee GetEmployeeById(int employeeId)
        {
            const string sql = @"
SELECT Id, FirstName, LastName, Email, Phone, HireDate, DepartmentId, Position, Salary, IsActive,
       ManagerId, PhotoPath, CreatedBy, CreatedAt, ModifiedAt
FROM Employees
WHERE Id = @EmployeeId";
            var table = DatabaseHelper.ExecuteDataTable(sql, new[]
            {
                new SqlParameter("@EmployeeId", SqlDbType.Int) { Value = employeeId }
            });

            return table.Rows.Count == 0 ? null : MapEmployee(table.Rows[0]);
        }

        public int UpdateEmployee(Employee employee)
        {
            const string sql = @"
UPDATE Employees
SET FirstName = @FirstName,
    LastName = @LastName,
    Email = @Email,
    Position = @Position,
    Salary = @Salary,
    IsActive = @IsActive,
    ModifiedAt = @ModifiedAt
WHERE Id = @Id";

            return DatabaseHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@FirstName", SqlDbType.NVarChar, 50) { Value = (object)employee.FirstName ?? DBNull.Value },
                new SqlParameter("@LastName", SqlDbType.NVarChar, 50) { Value = (object)employee.LastName ?? DBNull.Value },
                new SqlParameter("@Email", SqlDbType.NVarChar, 200) { Value = (object)employee.Email ?? DBNull.Value },
                new SqlParameter("@Position", SqlDbType.NVarChar, 100) { Value = (object)employee.Position ?? DBNull.Value },
                new SqlParameter("@Salary", SqlDbType.Decimal) { Value = employee.Salary, Precision = 18, Scale = 2 },
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = employee.IsActive },
                new SqlParameter("@ModifiedAt", SqlDbType.DateTime) { Value = employee.ModifiedAt },
                new SqlParameter("@Id", SqlDbType.Int) { Value = employee.Id }
            });
        }

        private static Employee MapEmployee(DataRow row)
        {
            return new Employee
            {
                Id = Convert.ToInt32(row["Id"]),
                FirstName = Convert.ToString(row["FirstName"]),
                LastName = Convert.ToString(row["LastName"]),
                Email = Convert.ToString(row["Email"]),
                Phone = row.Table.Columns.Contains("Phone") ? Convert.ToString(row["Phone"]) : string.Empty,
                HireDate = Convert.ToDateTime(row["HireDate"]),
                DepartmentId = Convert.ToInt32(row["DepartmentId"]),
                Position = Convert.ToString(row["Position"]),
                Salary = row["Salary"] == DBNull.Value ? 0M : Convert.ToDecimal(row["Salary"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                ManagerId = row["ManagerId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["ManagerId"]),
                PhotoPath = Convert.ToString(row["PhotoPath"]),
                CreatedBy = Convert.ToString(row["CreatedBy"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                ModifiedAt = Convert.ToDateTime(row["ModifiedAt"])
            };
        }
    }
}
