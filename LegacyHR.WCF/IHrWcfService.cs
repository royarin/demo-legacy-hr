using System.Collections.Generic;
using System.ServiceModel;
using LegacyHR.WCF.DataContracts;

namespace LegacyHR.WCF
{
    [ServiceContract]
    public interface IHrWcfService
    {
        [OperationContract]
        AuthResultDto Authenticate(string userName, string password);

        [OperationContract]
        bool CanManageEmployees(string roleName);

        [OperationContract]
        bool CanViewReports(string roleName);

        [OperationContract]
        bool CanEditDepartments(string roleName);

        [OperationContract]
        bool CanApproveLeave(string roleName, int? userDepartmentId, int employeeDepartmentId);

        [OperationContract]
        bool CanAccessDepartmentScope(string roleName, int? userDepartmentId, int departmentId);

        [OperationContract]
        DepartmentDto GetDepartment(int departmentId);

        [OperationContract]
        List<DepartmentDto> GetDepartments();

        [OperationContract]
        int SaveDepartment(DepartmentDto department);

        [OperationContract]
        List<LeaveTypeDto> GetLeaveTypes();

        [OperationContract]
        int CreateLeaveRequest(LeaveRequestDto request);

        [OperationContract]
        List<LeaveRequestDto> GetLeaveRequestsForEmployee(int employeeId);

        [OperationContract]
        List<LeaveRequestDto> GetPendingLeaveRequestsForReview(string roleName, int? userDepartmentId);

        [OperationContract]
        int ApproveLeaveRequest(int leaveRequestId, string roleName, int? userDepartmentId, int approvedById);

        [OperationContract]
        int RejectLeaveRequest(int leaveRequestId, string roleName, int? userDepartmentId, int approvedById);

        [OperationContract]
        int GetLeaveBalance(int employeeId, int leaveTypeId);

        [OperationContract]
        int GetTotalEmployees(int? departmentId);

        [OperationContract]
        int GetPendingLeaveRequests();

        [OperationContract]
        string GenerateSummaryReport();
    }
}
