using System.Collections.Generic;
using LegacyHR.WCF;
using LegacyHR.WCF.DataContracts;

namespace LegacyHR.Web.Services
{
    public class WcfHrClientService
    {
        private readonly IEmployeeWcfService _employeeService;
        private readonly IHrWcfService _hrService;

        public WcfHrClientService()
            : this(new EmployeeWcfService(), new HrWcfService())
        {
        }

        public WcfHrClientService(IEmployeeWcfService employeeService, IHrWcfService hrService)
        {
            _employeeService = employeeService;
            _hrService = hrService;
        }

        public AuthResultDto Authenticate(string userName, string password)
        {
            return _hrService.Authenticate(userName, password);
        }

        public bool CanManageEmployees(string roleName)
        {
            return _hrService.CanManageEmployees(roleName);
        }

        public bool CanViewReports(string roleName)
        {
            return _hrService.CanViewReports(roleName);
        }

        public bool CanEditDepartments(string roleName)
        {
            return _hrService.CanEditDepartments(roleName);
        }

        public bool CanApproveLeave(string roleName, int? userDepartmentId, int employeeDepartmentId)
        {
            return _hrService.CanApproveLeave(roleName, userDepartmentId, employeeDepartmentId);
        }

        public bool CanAccessDepartmentScope(string roleName, int? userDepartmentId, int departmentId)
        {
            return _hrService.CanAccessDepartmentScope(roleName, userDepartmentId, departmentId);
        }

        public List<EmployeeDto> GetAllEmployees()
        {
            return _employeeService.GetAllEmployees();
        }

        public EmployeeDto GetEmployee(int employeeId)
        {
            return _employeeService.GetEmployee(employeeId);
        }

        public List<EmployeeDto> GetEmployeesByDepartment(int departmentId)
        {
            return _employeeService.GetEmployeesByDepartment(departmentId);
        }

        public int UpdateEmployee(EmployeeDto employee)
        {
            return _employeeService.UpdateEmployee(employee);
        }

        public int CreateEmployee(EmployeeDto employee)
        {
            return _employeeService.CreateEmployee(employee);
        }

        public List<DepartmentDto> GetDepartments()
        {
            return _hrService.GetDepartments();
        }

        public DepartmentDto GetDepartment(int departmentId)
        {
            return _hrService.GetDepartment(departmentId);
        }

        public int SaveDepartment(DepartmentDto department)
        {
            return _hrService.SaveDepartment(department);
        }

        public List<LeaveTypeDto> GetLeaveTypes()
        {
            return _hrService.GetLeaveTypes();
        }

        public int CreateLeaveRequest(LeaveRequestDto request)
        {
            return _hrService.CreateLeaveRequest(request);
        }

        public List<LeaveRequestDto> GetLeaveRequestsForEmployee(int employeeId)
        {
            return _hrService.GetLeaveRequestsForEmployee(employeeId);
        }

        public List<LeaveRequestDto> GetPendingLeaveRequestsForReview(string roleName, int? userDepartmentId)
        {
            return _hrService.GetPendingLeaveRequestsForReview(roleName, userDepartmentId);
        }

        public int ApproveLeaveRequest(int leaveRequestId, string roleName, int? userDepartmentId, int approvedById)
        {
            return _hrService.ApproveLeaveRequest(leaveRequestId, roleName, userDepartmentId, approvedById);
        }

        public int RejectLeaveRequest(int leaveRequestId, string roleName, int? userDepartmentId, int approvedById)
        {
            return _hrService.RejectLeaveRequest(leaveRequestId, roleName, userDepartmentId, approvedById);
        }

        public int GetLeaveBalance(int employeeId, int leaveTypeId)
        {
            return _hrService.GetLeaveBalance(employeeId, leaveTypeId);
        }

        public int GetTotalEmployees(int? departmentId)
        {
            return _hrService.GetTotalEmployees(departmentId);
        }

        public int GetPendingLeaveRequests()
        {
            return _hrService.GetPendingLeaveRequests();
        }

        public string GenerateSummaryReport()
        {
            return _hrService.GenerateSummaryReport();
        }
    }
}
