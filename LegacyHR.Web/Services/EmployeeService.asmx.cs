using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Services;
using LegacyHR.Web.DataAccess;
using LegacyHR.Web.Models;

namespace LegacyHR.Web.Services
{
    [WebService(Namespace = "http://legacyhr.local/services")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class EmployeeService : WebService
    {
        private readonly EmployeeRepository _employeeRepository = new EmployeeRepository();
        private readonly LeaveRepository _leaveRepository = new LeaveRepository();

        [WebMethod]
        public Employee GetEmployee(int id)
        {
            return _employeeRepository.GetEmployeeById(id);
        }

        [WebMethod]
        public List<Employee> GetEmployeesByDepartment(int departmentId)
        {
            return _employeeRepository.GetEmployeeListByDepartment(departmentId);
        }

        [WebMethod]
        public int GetLeaveBalance(int employeeId, int leaveTypeId)
        {
            return _leaveRepository.GetLeaveBalance(employeeId, leaveTypeId);
        }
    }
}
