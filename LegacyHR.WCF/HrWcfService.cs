using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using LegacyHR.WCF.Core;
using LegacyHR.WCF.DataContracts;

namespace LegacyHR.WCF
{
    public class HrWcfService : IHrWcfService
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["HRDatabase"] != null
            ? ConfigurationManager.ConnectionStrings["HRDatabase"].ConnectionString
            : "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=LegacyHRDb;Integrated Security=True";

        public AuthResultDto Authenticate(string userName, string password)
        {
            const string sql = @"
SELECT TOP 1 Id, UserName, DisplayName, PasswordHash, RoleName, DepartmentId
FROM Users
WHERE UserName = @UserName AND IsActive = 1";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@UserName", HrBusinessRules.NormalizeText(userName));
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return new AuthResultDto
                        {
                            IsAuthenticated = false,
                            ErrorMessage = "Invalid username or password."
                        };
                    }

                    var storedHash = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                    var incomingHash = HrBusinessRules.HashPassword(password);
                    if (!string.Equals(storedHash, incomingHash, StringComparison.OrdinalIgnoreCase))
                    {
                        return new AuthResultDto
                        {
                            IsAuthenticated = false,
                            ErrorMessage = "Invalid username or password."
                        };
                    }

                    return new AuthResultDto
                    {
                        IsAuthenticated = true,
                        UserId = reader.GetInt32(0),
                        DisplayName = reader.IsDBNull(2) ? reader.GetString(1) : reader.GetString(2),
                        RoleName = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                        DepartmentId = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                        Culture = "en-US"
                    };
                }
            }
        }

        public bool CanManageEmployees(string roleName)
        {
            return HrAccessRules.CanManageEmployees(roleName);
        }

        public bool CanViewReports(string roleName)
        {
            return HrAccessRules.CanViewReports(roleName);
        }

        public bool CanEditDepartments(string roleName)
        {
            return HrAccessRules.CanEditDepartments(roleName);
        }

        public bool CanApproveLeave(string roleName, int? userDepartmentId, int employeeDepartmentId)
        {
            return HrAccessRules.CanApproveLeave(roleName, userDepartmentId, employeeDepartmentId);
        }

        public bool CanAccessDepartmentScope(string roleName, int? userDepartmentId, int departmentId)
        {
            return HrAccessRules.CanAccessDepartmentScope(roleName, userDepartmentId, departmentId);
        }

        public DepartmentDto GetDepartment(int departmentId)
        {
            const string sql = @"
SELECT TOP 1 Id, Name, Code, Description, ManagerId, ParentDepartmentId, IsActive
FROM Departments
WHERE Id = @DepartmentId";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@DepartmentId", departmentId);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new DepartmentDto
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Code = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        Description = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        ManagerId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                        ParentDepartmentId = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                        IsActive = !reader.IsDBNull(6) && reader.GetBoolean(6)
                    };
                }
            }
        }

        public List<DepartmentDto> GetDepartments()
        {
            const string sql = @"
SELECT Id, Name, Code, Description, ManagerId, ParentDepartmentId, IsActive
FROM Departments
ORDER BY Name";

            var departments = new List<DepartmentDto>();
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        departments.Add(new DepartmentDto
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                            Code = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                            Description = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            ManagerId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                            ParentDepartmentId = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                            IsActive = !reader.IsDBNull(6) && reader.GetBoolean(6)
                        });
                    }
                }
            }

            return departments;
        }

        public int SaveDepartment(DepartmentDto department)
        {
            HrValidationRules.ValidateDepartment(department);

            department.Name = HrBusinessRules.NormalizeText(department.Name);
            department.Code = HrBusinessRules.NormalizeDepartmentCode(department.Code);
            department.Description = HrBusinessRules.NormalizeText(department.Description);

            var duplicateSql = "SELECT COUNT(*) FROM Departments WHERE Code = @Code AND Id <> @Id";
            var duplicateCount = Convert.ToInt32(ExecuteScalar(duplicateSql, new[]
            {
                new SqlParameter("@Code", SqlDbType.NVarChar, 20) { Value = department.Code },
                new SqlParameter("@Id", SqlDbType.Int) { Value = department.Id }
            }));
            if (duplicateCount > 0)
            {
                throw new InvalidOperationException("Department code already exists.");
            }

            if (department.Id > 0)
            {
                const string updateSql = @"
UPDATE Departments
SET Name = @Name,
    Code = @Code,
    Description = @Description,
    ManagerId = @ManagerId,
    ParentDepartmentId = @ParentDepartmentId,
    IsActive = @IsActive
WHERE Id = @Id";

                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(updateSql, connection))
                {
                    command.Parameters.AddWithValue("@Name", department.Name);
                    command.Parameters.AddWithValue("@Code", department.Code);
                    command.Parameters.AddWithValue("@Description", department.Description);
                    command.Parameters.AddWithValue("@ManagerId", department.ManagerId.HasValue ? (object)department.ManagerId.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@ParentDepartmentId", department.ParentDepartmentId.HasValue ? (object)department.ParentDepartmentId.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", department.IsActive);
                    command.Parameters.AddWithValue("@Id", department.Id);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return department.Id;
                }
            }

            const string insertSql = @"
INSERT INTO Departments (Name, Code, Description, ManagerId, ParentDepartmentId, IsActive)
VALUES (@Name, @Code, @Description, @ManagerId, @ParentDepartmentId, @IsActive);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var insertConnection = new SqlConnection(_connectionString))
            using (var insertCommand = new SqlCommand(insertSql, insertConnection))
            {
                insertCommand.Parameters.AddWithValue("@Name", department.Name);
                insertCommand.Parameters.AddWithValue("@Code", department.Code);
                insertCommand.Parameters.AddWithValue("@Description", department.Description);
                insertCommand.Parameters.AddWithValue("@ManagerId", department.ManagerId.HasValue ? (object)department.ManagerId.Value : DBNull.Value);
                insertCommand.Parameters.AddWithValue("@ParentDepartmentId", department.ParentDepartmentId.HasValue ? (object)department.ParentDepartmentId.Value : DBNull.Value);
                insertCommand.Parameters.AddWithValue("@IsActive", department.IsActive);
                insertConnection.Open();
                return Convert.ToInt32(insertCommand.ExecuteScalar());
            }
        }

        public List<LeaveTypeDto> GetLeaveTypes()
        {
            const string sql = "SELECT Id, Name, MaxDaysPerYear, RequiresApproval FROM LeaveTypes ORDER BY Name";
            var leaveTypes = new List<LeaveTypeDto>();
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        leaveTypes.Add(new LeaveTypeDto
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                            MaxDaysPerYear = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                            RequiresApproval = !reader.IsDBNull(3) && reader.GetBoolean(3)
                        });
                    }
                }
            }

            return leaveTypes;
        }

        public int CreateLeaveRequest(LeaveRequestDto request)
        {
            HrValidationRules.ValidateLeaveRequest(request);

            var startDate = request.StartDate;
            var endDate = request.EndDate;
            var days = HrBusinessRules.CalculateInclusiveLeaveDays(startDate, endDate);
            var balance = GetLeaveBalance(request.EmployeeId, request.LeaveTypeId);
            if (days > balance)
            {
                throw new InvalidOperationException("Requested leave days exceed the available balance.");
            }

            const string sql = @"
INSERT INTO LeaveRequests (EmployeeId, LeaveTypeId, StartDate, EndDate, Days, Status, Reason, ApprovedById, ApprovedAt, CreatedAt, AttachmentData)
VALUES (@EmployeeId, @LeaveTypeId, @StartDate, @EndDate, @Days, @Status, @Reason, @ApprovedById, @ApprovedAt, @CreatedAt, @AttachmentData)";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@EmployeeId", request.EmployeeId);
                command.Parameters.AddWithValue("@LeaveTypeId", request.LeaveTypeId);
                command.Parameters.AddWithValue("@StartDate", startDate);
                command.Parameters.AddWithValue("@EndDate", endDate);
                command.Parameters.AddWithValue("@Days", days);
                command.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(request.Status) ? "Pending" : HrBusinessRules.NormalizeText(request.Status));
                command.Parameters.AddWithValue("@Reason", string.IsNullOrWhiteSpace(request.Reason) ? (object)DBNull.Value : HrBusinessRules.NormalizeText(request.Reason));
                command.Parameters.AddWithValue("@ApprovedById", request.ApprovedById.HasValue ? (object)request.ApprovedById.Value : DBNull.Value);
                command.Parameters.AddWithValue("@ApprovedAt", request.ApprovedAt.HasValue ? (object)request.ApprovedAt.Value : DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", request.CreatedAt == default(DateTime) ? DateTime.Now : request.CreatedAt);
                command.Parameters.AddWithValue("@AttachmentData", request.AttachmentData == null ? (object)DBNull.Value : request.AttachmentData);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public List<LeaveRequestDto> GetLeaveRequestsForEmployee(int employeeId)
        {
            const string sql = @"
SELECT lr.Id, lr.EmployeeId, lr.LeaveTypeId, lr.StartDate, lr.EndDate, lr.Days, lr.Status, lr.Reason,
       lr.ApprovedById, lr.ApprovedAt, lr.CreatedAt, lr.AttachmentData,
       e.FirstName, e.LastName, d.Name AS DepartmentName, lt.Name AS LeaveTypeName
FROM LeaveRequests lr
INNER JOIN Employees e ON e.Id = lr.EmployeeId
LEFT JOIN Departments d ON d.Id = e.DepartmentId
LEFT JOIN LeaveTypes lt ON lt.Id = lr.LeaveTypeId
WHERE lr.EmployeeId = @EmployeeId
ORDER BY lr.CreatedAt DESC";

            return ReadLeaveRequests(sql, new[] { new SqlParameter("@EmployeeId", SqlDbType.Int) { Value = employeeId } });
        }

        public List<LeaveRequestDto> GetPendingLeaveRequestsForReview(string roleName, int? userDepartmentId)
        {
            if (!HrAccessRules.CanManageEmployees(roleName) && (!userDepartmentId.HasValue || userDepartmentId.Value <= 0))
            {
                return new List<LeaveRequestDto>();
            }

            const string privilegedSql = @"
SELECT lr.Id, lr.EmployeeId, lr.LeaveTypeId, lr.StartDate, lr.EndDate, lr.Days, lr.Status, lr.Reason,
       lr.ApprovedById, lr.ApprovedAt, lr.CreatedAt, lr.AttachmentData,
       e.FirstName, e.LastName, d.Name AS DepartmentName, lt.Name AS LeaveTypeName
FROM LeaveRequests lr
INNER JOIN Employees e ON e.Id = lr.EmployeeId
LEFT JOIN Departments d ON d.Id = e.DepartmentId
LEFT JOIN LeaveTypes lt ON lt.Id = lr.LeaveTypeId
WHERE lr.Status = 'Pending'
ORDER BY lr.CreatedAt DESC";

            const string scopedSql = @"
SELECT lr.Id, lr.EmployeeId, lr.LeaveTypeId, lr.StartDate, lr.EndDate, lr.Days, lr.Status, lr.Reason,
       lr.ApprovedById, lr.ApprovedAt, lr.CreatedAt, lr.AttachmentData,
       e.FirstName, e.LastName, d.Name AS DepartmentName, lt.Name AS LeaveTypeName
FROM LeaveRequests lr
INNER JOIN Employees e ON e.Id = lr.EmployeeId
LEFT JOIN Departments d ON d.Id = e.DepartmentId
LEFT JOIN LeaveTypes lt ON lt.Id = lr.LeaveTypeId
WHERE lr.Status = 'Pending' AND e.DepartmentId = @DepartmentId
ORDER BY lr.CreatedAt DESC";

            if (HrAccessRules.CanManageEmployees(roleName))
            {
                return ReadLeaveRequests(privilegedSql, null);
            }

            return ReadLeaveRequests(scopedSql, new[] { new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = userDepartmentId.Value } });
        }

        public int ApproveLeaveRequest(int leaveRequestId, string roleName, int? userDepartmentId, int approvedById)
        {
            return UpdateLeaveRequestStatus(leaveRequestId, roleName, userDepartmentId, approvedById, "Approved");
        }

        public int RejectLeaveRequest(int leaveRequestId, string roleName, int? userDepartmentId, int approvedById)
        {
            return UpdateLeaveRequestStatus(leaveRequestId, roleName, userDepartmentId, approvedById, "Rejected");
        }

        public int GetLeaveBalance(int employeeId, int leaveTypeId)
        {
            const string allowanceSql = "SELECT MaxDaysPerYear FROM LeaveTypes WHERE Id = @LeaveTypeId";
            const string usedSql = "SELECT ISNULL(SUM(Days), 0) FROM LeaveRequests WHERE EmployeeId = @EmployeeId AND LeaveTypeId = @LeaveTypeId AND Status = 'Approved'";

            var allowance = Convert.ToInt32(ExecuteScalar(allowanceSql, new[]
            {
                new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = leaveTypeId }
            }));

            var used = Convert.ToInt32(ExecuteScalar(usedSql, new[]
            {
                new SqlParameter("@EmployeeId", SqlDbType.Int) { Value = employeeId },
                new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = leaveTypeId }
            }));

            return allowance - used;
        }

        public int GetTotalEmployees(int? departmentId)
        {
            const string allEmployeesSql = "SELECT COUNT(*) FROM Employees";
            const string scopedEmployeesSql = "SELECT COUNT(*) FROM Employees WHERE DepartmentId = @DepartmentId";
            if (!departmentId.HasValue || departmentId.Value <= 0)
            {
                return Convert.ToInt32(ExecuteScalar(allEmployeesSql));
            }

            return Convert.ToInt32(ExecuteScalar(scopedEmployeesSql, new[]
            {
                new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = departmentId.Value }
            }));
        }

        public int GetPendingLeaveRequests()
        {
            const string sql = "SELECT COUNT(*) FROM LeaveRequests WHERE Status = 'Pending'";
            return Convert.ToInt32(ExecuteScalar(sql));
        }

        public string GenerateSummaryReport()
        {
            var builder = new StringBuilder();
            const string departmentSummarySql = @"
SELECT d.Name, COUNT(e.Id) AS EmployeeCount
FROM Departments d
LEFT JOIN Employees e ON e.DepartmentId = d.Id
GROUP BY d.Name
ORDER BY d.Name";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(departmentSummarySql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var departmentName = reader.IsDBNull(0) ? "Unknown" : reader.GetString(0);
                        var employeeCount = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                        builder.AppendLine(departmentName + ": " + employeeCount + " employees");
                    }
                }
            }

            builder.AppendLine("Pending Requests: " + GetPendingLeaveRequests());
            return builder.ToString();
        }

        private object ExecuteScalar(string sql, IEnumerable<SqlParameter> parameters = null)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                if (parameters != null)
                {
                    foreach (var parameter in parameters)
                    {
                        command.Parameters.Add(parameter);
                    }
                }

                connection.Open();
                return command.ExecuteScalar();
            }
        }

        private int UpdateLeaveRequestStatus(int leaveRequestId, string roleName, int? userDepartmentId, int approvedById, string status)
        {
            const string lookupSql = @"
SELECT lr.Status, e.DepartmentId
FROM LeaveRequests lr
INNER JOIN Employees e ON e.Id = lr.EmployeeId
WHERE lr.Id = @LeaveRequestId";

            using (var lookupConnection = new SqlConnection(_connectionString))
            using (var lookupCommand = new SqlCommand(lookupSql, lookupConnection))
            {
                lookupCommand.Parameters.AddWithValue("@LeaveRequestId", leaveRequestId);
                lookupConnection.Open();
                using (var reader = lookupCommand.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return 0;
                    }

                    var currentStatus = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
                    var employeeDepartmentId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                    if (!string.Equals(currentStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        return 0;
                    }

                    if (!HrAccessRules.CanApproveLeave(roleName, userDepartmentId, employeeDepartmentId))
                    {
                        throw new InvalidOperationException("Access denied.");
                    }
                }
            }

            const string updateSql = @"
UPDATE LeaveRequests
SET Status = @Status,
    ApprovedById = @ApprovedById,
    ApprovedAt = @ApprovedAt
WHERE Id = @LeaveRequestId AND Status = 'Pending'";

            using (var updateConnection = new SqlConnection(_connectionString))
            using (var updateCommand = new SqlCommand(updateSql, updateConnection))
            {
                updateCommand.Parameters.AddWithValue("@Status", status);
                updateCommand.Parameters.AddWithValue("@ApprovedById", approvedById);
                updateCommand.Parameters.AddWithValue("@ApprovedAt", DateTime.Now);
                updateCommand.Parameters.AddWithValue("@LeaveRequestId", leaveRequestId);
                updateConnection.Open();
                return updateCommand.ExecuteNonQuery();
            }
        }

        private List<LeaveRequestDto> ReadLeaveRequests(string sql, IEnumerable<SqlParameter> parameters)
        {
            var leaveRequests = new List<LeaveRequestDto>();
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                if (parameters != null)
                {
                    foreach (var parameter in parameters)
                    {
                        command.Parameters.Add(parameter);
                    }
                }

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        leaveRequests.Add(new LeaveRequestDto
                        {
                            Id = reader.GetInt32(0),
                            EmployeeId = reader.GetInt32(1),
                            LeaveTypeId = reader.GetInt32(2),
                            StartDate = reader.GetDateTime(3),
                            EndDate = reader.GetDateTime(4),
                            Days = reader.GetInt32(5),
                            Status = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                            Reason = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                            ApprovedById = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8),
                            ApprovedAt = reader.IsDBNull(9) ? (DateTime?)null : reader.GetDateTime(9),
                            CreatedAt = reader.GetDateTime(10),
                            AttachmentData = reader.IsDBNull(11) ? null : (byte[])reader["AttachmentData"],
                            EmployeeName = BuildEmployeeName(reader),
                            DepartmentName = reader.IsDBNull(14) ? string.Empty : reader.GetString(14),
                            LeaveTypeName = reader.IsDBNull(15) ? string.Empty : reader.GetString(15)
                        });
                    }
                }
            }

            return leaveRequests;
        }

        private static string BuildEmployeeName(SqlDataReader reader)
        {
            var firstName = reader.IsDBNull(12) ? string.Empty : reader.GetString(12);
            var lastName = reader.IsDBNull(13) ? string.Empty : reader.GetString(13);
            return string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName)
                ? string.Empty
                : firstName + " " + lastName;
        }
    }
}
