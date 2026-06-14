using System;
using System.Data;

namespace LegacyHR.Tests.TestHelpers
{
    public static class DataRowTestHelpers
    {
        public static DataRow CreateUserRow(int id, string displayName, int? departmentId, string roleName, string passwordHash)
        {
            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("DisplayName", typeof(string));
            table.Columns.Add("DepartmentId", typeof(int));
            table.Columns.Add("RoleName", typeof(string));
            table.Columns.Add("PasswordHash", typeof(string));

            var row = table.NewRow();
            row["Id"] = id;
            row["DisplayName"] = displayName;
            row["DepartmentId"] = departmentId.HasValue ? (object)departmentId.Value : DBNull.Value;
            row["RoleName"] = roleName;
            row["PasswordHash"] = passwordHash;
            table.Rows.Add(row);
            return row;
        }

        public static DataRow CreateEmployeeRow()
        {
            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("FirstName", typeof(string));
            table.Columns.Add("LastName", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Phone", typeof(string));
            table.Columns.Add("HireDate", typeof(DateTime));
            table.Columns.Add("DepartmentId", typeof(int));
            table.Columns.Add("Position", typeof(string));
            table.Columns.Add("Salary", typeof(decimal));
            table.Columns.Add("IsActive", typeof(bool));
            table.Columns.Add("ManagerId", typeof(int));
            table.Columns.Add("PhotoPath", typeof(string));
            table.Columns.Add("CreatedBy", typeof(string));
            table.Columns.Add("CreatedAt", typeof(DateTime));
            table.Columns.Add("ModifiedAt", typeof(DateTime));

            var row = table.NewRow();
            row["Id"] = 7;
            row["FirstName"] = "Ada";
            row["LastName"] = "Lovelace";
            row["Email"] = "ada@legacyhr.local";
            row["Phone"] = DBNull.Value;
            row["HireDate"] = new DateTime(2020, 1, 2);
            row["DepartmentId"] = 12;
            row["Position"] = "Analyst";
            row["Salary"] = 12345.67m;
            row["IsActive"] = true;
            row["ManagerId"] = DBNull.Value;
            row["PhotoPath"] = "photos/ada.jpg";
            row["CreatedBy"] = "admin";
            row["CreatedAt"] = new DateTime(2020, 1, 3);
            row["ModifiedAt"] = new DateTime(2020, 2, 1);
            table.Rows.Add(row);
            return row;
        }
    }
}
