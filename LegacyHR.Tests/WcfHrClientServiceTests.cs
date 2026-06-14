using System.Collections.Generic;
using LegacyHR.WCF;
using LegacyHR.WCF.DataContracts;
using Xunit;

namespace LegacyHR.Tests
{
    public class WcfHrClientServiceTests
    {
        [Fact]
        public void CreateEmployee_ForwardsToEmployeeService()
        {
            var employeeService = new FakeEmployeeService { CreateEmployeeResult = 123 };
            var hrService = new FakeHrService();
            var client = new LegacyHR.Web.Services.WcfHrClientService(employeeService, hrService);

            var result = client.CreateEmployee(new EmployeeDto());

            Assert.Equal(123, result);
            Assert.True(employeeService.CreateEmployeeCalled);
        }

        [Fact]
        public void UpdateEmployee_ForwardsToEmployeeService()
        {
            var employeeService = new FakeEmployeeService { UpdateEmployeeResult = 1 };
            var hrService = new FakeHrService();
            var client = new LegacyHR.Web.Services.WcfHrClientService(employeeService, hrService);

            var result = client.UpdateEmployee(new EmployeeDto());

            Assert.Equal(1, result);
            Assert.True(employeeService.UpdateEmployeeCalled);
        }

        [Fact]
        public void CanEditDepartments_ForwardsToHrService()
        {
            var employeeService = new FakeEmployeeService();
            var hrService = new FakeHrService { CanEditDepartmentsResult = true };
            var client = new LegacyHR.Web.Services.WcfHrClientService(employeeService, hrService);

            var result = client.CanEditDepartments("HR");

            Assert.True(result);
            Assert.Equal("HR", hrService.LastRoleName);
        }

        [Fact]
        public void GetDepartment_ForwardsToHrService()
        {
            var employeeService = new FakeEmployeeService();
            var hrService = new FakeHrService { DepartmentResult = new DepartmentDto { Id = 5 } };
            var client = new LegacyHR.Web.Services.WcfHrClientService(employeeService, hrService);

            var result = client.GetDepartment(5);

            Assert.Equal(5, result.Id);
            Assert.Equal(5, hrService.LastDepartmentId);
        }

        [Fact]
        public void GetPendingLeaveRequestsForReview_ForwardsToHrService()
        {
            var employeeService = new FakeEmployeeService();
            var hrService = new FakeHrService { PendingLeaveRequestsResult = new List<LeaveRequestDto> { new LeaveRequestDto { Id = 9 } } };
            var client = new LegacyHR.Web.Services.WcfHrClientService(employeeService, hrService);

            var result = client.GetPendingLeaveRequestsForReview("Manager", 12);

            Assert.Single(result);
            Assert.Equal(12, hrService.LastDepartmentId);
        }

        [Fact]
        public void ApproveLeaveRequest_ForwardsToHrService()
        {
            var employeeService = new FakeEmployeeService();
            var hrService = new FakeHrService { LeaveStatusResult = 1 };
            var client = new LegacyHR.Web.Services.WcfHrClientService(employeeService, hrService);

            var result = client.ApproveLeaveRequest(44, "Manager", 12, 7);

            Assert.Equal(1, result);
            Assert.Equal(44, hrService.LastLeaveRequestId);
        }

        [Fact]
        public void GenerateSummaryReport_ForwardsToHrService()
        {
            var employeeService = new FakeEmployeeService();
            var hrService = new FakeHrService { SummaryResult = "ok" };
            var client = new LegacyHR.Web.Services.WcfHrClientService(employeeService, hrService);

            var result = client.GenerateSummaryReport();

            Assert.Equal("ok", result);
        }

        private sealed class FakeEmployeeService : IEmployeeWcfService
        {
            public bool CreateEmployeeCalled { get; set; }
            public bool UpdateEmployeeCalled { get; set; }
            public int CreateEmployeeResult { get; set; }
            public int UpdateEmployeeResult { get; set; }

            public EmployeeDto GetEmployee(int employeeId) => null;
            public List<EmployeeDto> GetAllEmployees() => new List<EmployeeDto>();
            public List<EmployeeDto> GetEmployeesByDepartment(int departmentId) => new List<EmployeeDto>();
            public int CreateEmployee(EmployeeDto employee) { CreateEmployeeCalled = true; return CreateEmployeeResult; }
            public int UpdateEmployee(EmployeeDto employee) { UpdateEmployeeCalled = true; return UpdateEmployeeResult; }
        }

        private sealed class FakeHrService : IHrWcfService
        {
            public string LastRoleName { get; private set; }
            public int LastDepartmentId { get; private set; }
            public int LastLeaveRequestId { get; private set; }
            public bool CanEditDepartmentsResult { get; set; }
            public DepartmentDto DepartmentResult { get; set; }
            public List<LeaveRequestDto> PendingLeaveRequestsResult { get; set; } = new List<LeaveRequestDto>();
            public int LeaveStatusResult { get; set; }
            public string SummaryResult { get; set; }

            public AuthResultDto Authenticate(string userName, string password) => null;
            public bool CanManageEmployees(string roleName) => false;
            public bool CanViewReports(string roleName) => false;
            public bool CanEditDepartments(string roleName) { LastRoleName = roleName; return CanEditDepartmentsResult; }
            public bool CanApproveLeave(string roleName, int? userDepartmentId, int employeeDepartmentId) => false;
            public bool CanAccessDepartmentScope(string roleName, int? userDepartmentId, int departmentId) => false;
            public DepartmentDto GetDepartment(int departmentId) { LastDepartmentId = departmentId; return DepartmentResult; }
            public List<DepartmentDto> GetDepartments() => new List<DepartmentDto>();
            public int SaveDepartment(DepartmentDto department) => department == null ? 0 : department.Id == 0 ? 27 : department.Id;
            public List<LeaveTypeDto> GetLeaveTypes() => new List<LeaveTypeDto>();
            public int CreateLeaveRequest(LeaveRequestDto request) => 0;
            public List<LeaveRequestDto> GetLeaveRequestsForEmployee(int employeeId) => new List<LeaveRequestDto>();
            public List<LeaveRequestDto> GetPendingLeaveRequestsForReview(string roleName, int? userDepartmentId) { LastRoleName = roleName; LastDepartmentId = userDepartmentId ?? 0; return PendingLeaveRequestsResult; }
            public int ApproveLeaveRequest(int leaveRequestId, string roleName, int? userDepartmentId, int approvedById) { LastLeaveRequestId = leaveRequestId; LastRoleName = roleName; LastDepartmentId = userDepartmentId ?? 0; return LeaveStatusResult; }
            public int RejectLeaveRequest(int leaveRequestId, string roleName, int? userDepartmentId, int approvedById) { LastLeaveRequestId = leaveRequestId; LastRoleName = roleName; LastDepartmentId = userDepartmentId ?? 0; return LeaveStatusResult; }
            public int GetLeaveBalance(int employeeId, int leaveTypeId) => 0;
            public int GetTotalEmployees(int? departmentId) => 0;
            public int GetPendingLeaveRequests() => 0;
            public string GenerateSummaryReport() => SummaryResult;
        }
    }
}
