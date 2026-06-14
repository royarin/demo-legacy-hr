using System;
using LegacyHR.WCF.Core;
using LegacyHR.WCF.DataContracts;
using Xunit;

namespace LegacyHR.Tests
{
    public class WcfValidationRulesTests
    {
        [Fact]
        public void ValidateDepartment_RequiresCode()
        {
            var ex = Assert.Throws<ArgumentException>(() => HrValidationRules.ValidateDepartment(new DepartmentDto { Name = "Finance" }));
            Assert.Equal("department", ex.ParamName);
        }

        [Fact]
        public void ValidateEmployee_RequiresDepartment()
        {
            var ex = Assert.Throws<ArgumentException>(() => HrValidationRules.ValidateEmployee(new EmployeeDto
            {
                FirstName = "Ada",
                LastName = "Lovelace",
                Email = "ada@legacyhr.local"
            }));
            Assert.Equal("employee", ex.ParamName);
        }

        [Fact]
        public void ValidateLeaveRequest_RequiresAscendingDates()
        {
            var ex = Assert.Throws<ArgumentException>(() => HrValidationRules.ValidateLeaveRequest(new LeaveRequestDto
            {
                EmployeeId = 1,
                LeaveTypeId = 2,
                StartDate = new DateTime(2026, 1, 5),
                EndDate = new DateTime(2026, 1, 1)
            }));
            Assert.Equal("request", ex.ParamName);
        }
    }
}
