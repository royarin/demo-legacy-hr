using System;
using LegacyHR.WCF.DataContracts;

namespace LegacyHR.WCF.Core
{
    public static class HrValidationRules
    {
        public static void ValidateEmployee(EmployeeDto employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException("employee");
            }

            if (string.IsNullOrWhiteSpace(employee.FirstName))
            {
                throw new ArgumentException("First name is required.", "employee");
            }

            if (string.IsNullOrWhiteSpace(employee.LastName))
            {
                throw new ArgumentException("Last name is required.", "employee");
            }

            if (string.IsNullOrWhiteSpace(employee.Email))
            {
                throw new ArgumentException("Email is required.", "employee");
            }

            if (employee.DepartmentId <= 0)
            {
                throw new ArgumentException("Department is required.", "employee");
            }
        }

        public static void ValidateDepartment(DepartmentDto department)
        {
            if (department == null)
            {
                throw new ArgumentNullException("department");
            }

            if (string.IsNullOrWhiteSpace(department.Code))
            {
                throw new ArgumentException("Department code is required.", "department");
            }

            if (string.IsNullOrWhiteSpace(department.Name))
            {
                throw new ArgumentException("Department name is required.", "department");
            }
        }

        public static void ValidateLeaveRequest(LeaveRequestDto request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            if (request.EmployeeId <= 0)
            {
                throw new ArgumentException("Employee is required.", "request");
            }

            if (request.LeaveTypeId <= 0)
            {
                throw new ArgumentException("Leave type is required.", "request");
            }

            if (request.EndDate.Date < request.StartDate.Date)
            {
                throw new ArgumentException("End date must be on or after start date.", "request");
            }
        }
    }
}
