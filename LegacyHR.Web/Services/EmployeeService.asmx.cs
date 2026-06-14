using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Services;
using LegacyHR.WCF.DataContracts;

namespace LegacyHR.Web.Services
{
    [WebService(Namespace = "http://legacyhr.local/services")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class EmployeeService : WebService
    {
        private readonly WcfHrClientService _hrClient = new WcfHrClientService();

        [WebMethod]
        public EmployeeDto GetEmployee(int id)
        {
            return _hrClient.GetEmployee(id);
        }

        [WebMethod]
        public List<EmployeeDto> GetAllEmployees()
        {
            return _hrClient.GetAllEmployees();
        }

        [WebMethod]
        public List<EmployeeDto> GetEmployeesByDepartment(int departmentId)
        {
            return _hrClient.GetEmployeesByDepartment(departmentId);
        }

        [WebMethod]
        public int CreateEmployee(EmployeeDto employee)
        {
            return _hrClient.CreateEmployee(employee);
        }

        [WebMethod]
        public int UpdateEmployee(EmployeeDto employee)
        {
            return _hrClient.UpdateEmployee(employee);
        }

        [WebMethod]
        public int GetLeaveBalance(int employeeId, int leaveTypeId)
        {
            return _hrClient.GetLeaveBalance(employeeId, leaveTypeId);
        }
    }
}
