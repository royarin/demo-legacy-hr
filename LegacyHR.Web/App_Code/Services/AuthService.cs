using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;
using System.Web.SessionState;
using LegacyHR.Web.DataAccess;

namespace LegacyHR.Web.Services
{
    public class AuthService
    {
        public bool ValidateUser(string userName, string password, out DataRow userRow)
        {
            const string sql = @"
SELECT TOP 1 Id, UserName, DisplayName, PasswordHash, RoleName, DepartmentId
FROM Users
WHERE UserName = @UserName AND IsActive = 1";

            var table = DatabaseHelper.ExecuteDataTable(sql, new[]
            {
                new SqlParameter("@UserName", SqlDbType.NVarChar, 50) { Value = userName }
            });

            userRow = table.Rows.Count == 0 ? null : table.Rows[0];
            if (userRow == null)
            {
                return false;
            }

            var incomingHash = HashPassword(password);
            var storedHash = Convert.ToString(userRow["PasswordHash"]);
            return string.Equals(incomingHash, storedHash, StringComparison.OrdinalIgnoreCase);
        }

        public void InitializeSession(HttpSessionState session, DataRow userRow)
        {
            session["UserId"] = Convert.ToInt32(userRow["Id"]);
            session["UserName"] = Convert.ToString(userRow["DisplayName"]);
            session["DeptId"] = userRow["DepartmentId"] == DBNull.Value ? null : (object)Convert.ToInt32(userRow["DepartmentId"]);
            session["RoleName"] = Convert.ToString(userRow["RoleName"]);
            session["Culture"] = "en-US";
        }

        public void SignOut()
        {
            FormsAuthentication.SignOut();
        }

        public static string HashPassword(string value)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty));
                var builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("X2"));
                }

                return builder.ToString();
            }
        }

        public static bool PasswordMatches(string password, string storedHash)
        {
            return string.Equals(HashPassword(password), storedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
