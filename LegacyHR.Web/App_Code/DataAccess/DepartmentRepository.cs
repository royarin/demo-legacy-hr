using System;
using System.Data;
using System.Data.SqlClient;
using LegacyHR.Web.Models;

namespace LegacyHR.Web.DataAccess
{
    public class DepartmentRepository
    {
        public DataTable GetAllDepartments()
        {
            const string sql = @"
SELECT Id, Name, Code, Description, ManagerId, ParentDepartmentId, IsActive
FROM Departments
ORDER BY Name";
            return DatabaseHelper.ExecuteDataTable(sql);
        }

        public Department GetDepartmentById(int departmentId)
        {
            const string sql = @"
SELECT Id, Name, Code, Description, ManagerId, ParentDepartmentId, IsActive
FROM Departments
WHERE Id = @DepartmentId";
            var table = DatabaseHelper.ExecuteDataTable(sql, new[]
            {
                new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = departmentId }
            });

            if (table.Rows.Count == 0)
            {
                return null;
            }

            var row = table.Rows[0];
            return new Department
            {
                Id = Convert.ToInt32(row["Id"]),
                Name = Convert.ToString(row["Name"]),
                Code = Convert.ToString(row["Code"]),
                Description = Convert.ToString(row["Description"]),
                ManagerId = row["ManagerId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["ManagerId"]),
                ParentDepartmentId = row["ParentDepartmentId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["ParentDepartmentId"]),
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }

        public int SaveDepartment(Department department)
        {
            const string sql = @"
INSERT INTO Departments (Name, Code, Description, ManagerId, ParentDepartmentId, IsActive)
VALUES (@Name, @Code, @Description, @ManagerId, @ParentDepartmentId, @IsActive)";
            return DatabaseHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = (object)department.Name ?? DBNull.Value },
                new SqlParameter("@Code", SqlDbType.NVarChar, 20) { Value = (object)department.Code ?? DBNull.Value },
                new SqlParameter("@Description", SqlDbType.NVarChar, 500) { Value = (object)department.Description ?? DBNull.Value },
                new SqlParameter("@ManagerId", SqlDbType.Int) { Value = (object)department.ManagerId ?? DBNull.Value },
                new SqlParameter("@ParentDepartmentId", SqlDbType.Int) { Value = (object)department.ParentDepartmentId ?? DBNull.Value },
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = department.IsActive }
            });
        }
    }
}
