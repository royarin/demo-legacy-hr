using System;
using System.Data;
using System.Data.SqlClient;
using LegacyHR.Web.Models;

namespace LegacyHR.Web.DataAccess
{
    public class LeaveRepository
    {
        public DataTable GetLeaveTypes()
        {
            const string sql = "SELECT Id, Name, MaxDaysPerYear, RequiresApproval FROM LeaveTypes ORDER BY Name";
            return DatabaseHelper.ExecuteDataTable(sql);
        }

        public DataTable GetRequestsForEmployee(int employeeId)
        {
            const string sql = @"
SELECT Id, EmployeeId, LeaveTypeId, StartDate, EndDate, Days, Status, Reason, ApprovedById, ApprovedAt, CreatedAt, AttachmentData
FROM LeaveRequests
WHERE EmployeeId = @EmployeeId
ORDER BY CreatedAt DESC";
            return DatabaseHelper.ExecuteDataTable(sql, new[]
            {
                new SqlParameter("@EmployeeId", SqlDbType.Int) { Value = employeeId }
            });
        }

        public int CreateRequest(LeaveRequest request)
        {
            const string sql = @"
INSERT INTO LeaveRequests (EmployeeId, LeaveTypeId, StartDate, EndDate, Days, Status, Reason, ApprovedById, ApprovedAt, CreatedAt, AttachmentData)
VALUES (@EmployeeId, @LeaveTypeId, @StartDate, @EndDate, @Days, @Status, @Reason, @ApprovedById, @ApprovedAt, @CreatedAt, @AttachmentData)";
            return DatabaseHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@EmployeeId", SqlDbType.Int) { Value = request.EmployeeId },
                new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = request.LeaveTypeId },
                new SqlParameter("@StartDate", SqlDbType.DateTime) { Value = request.StartDate },
                new SqlParameter("@EndDate", SqlDbType.DateTime) { Value = request.EndDate },
                new SqlParameter("@Days", SqlDbType.Int) { Value = request.Days },
                new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = request.Status },
                new SqlParameter("@Reason", SqlDbType.NVarChar, 1000) { Value = (object)request.Reason ?? DBNull.Value },
                new SqlParameter("@ApprovedById", SqlDbType.Int) { Value = (object)request.ApprovedById ?? DBNull.Value },
                new SqlParameter("@ApprovedAt", SqlDbType.DateTime) { Value = (object)request.ApprovedAt ?? DBNull.Value },
                new SqlParameter("@CreatedAt", SqlDbType.DateTime) { Value = request.CreatedAt },
                new SqlParameter("@AttachmentData", SqlDbType.VarBinary, -1) { Value = (object)request.AttachmentData ?? DBNull.Value }
            });
        }

        public int GetLeaveBalance(int employeeId, int leaveTypeId)
        {
            const string allowanceSql = "SELECT MaxDaysPerYear FROM LeaveTypes WHERE Id = @LeaveTypeId";
            const string usedSql = "SELECT ISNULL(SUM(Days), 0) FROM LeaveRequests WHERE EmployeeId = @EmployeeId AND LeaveTypeId = @LeaveTypeId AND Status = 'Approved'";

            var allowance = Convert.ToInt32(DatabaseHelper.ExecuteScalar(allowanceSql, new[]
            {
                new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = leaveTypeId }
            }));

            var used = Convert.ToInt32(DatabaseHelper.ExecuteScalar(usedSql, new[]
            {
                new SqlParameter("@EmployeeId", SqlDbType.Int) { Value = employeeId },
                new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = leaveTypeId }
            }));

            return allowance - used;
        }
    }
}
