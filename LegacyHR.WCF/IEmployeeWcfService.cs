using System.Collections.Generic;
using System.ServiceModel;
using LegacyHR.WCF.DataContracts;

namespace LegacyHR.WCF
{
    [ServiceContract]
    public interface IEmployeeWcfService
    {
        [OperationContract]
        EmployeeDto GetEmployee(int employeeId);

        [OperationContract]
        List<EmployeeDto> GetAllEmployees();

        [OperationContract]
        List<EmployeeDto> GetEmployeesByDepartment(int departmentId);

        [OperationContract]
        int CreateEmployee(EmployeeDto employee);

        [OperationContract]
        int UpdateEmployee(EmployeeDto employee);
    }
}
