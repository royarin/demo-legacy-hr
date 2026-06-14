using System.Data;
using System.Reflection;
using LegacyHR.Tests.TestHelpers;
using LegacyHR.Web.DataAccess;
using LegacyHR.Web.Models;
using Xunit;

namespace LegacyHR.Tests
{
    public class EmployeeRepositoryTests
    {
        [Fact]
        public void MapEmployee_MapsExpectedColumns()
        {
            var row = DataRowTestHelpers.CreateEmployeeRow();
            var method = typeof(EmployeeRepository).GetMethod("MapEmployee", BindingFlags.NonPublic | BindingFlags.Static);

            var employee = (Employee)method.Invoke(null, new object[] { row });

            Assert.Equal(7, employee.Id);
            Assert.Equal("Ada", employee.FirstName);
            Assert.Equal("Lovelace", employee.LastName);
            Assert.Equal("ada@legacyhr.local", employee.Email);
            Assert.Equal("Analyst", employee.Position);
            Assert.Equal(12345.67m, employee.Salary);
            Assert.True(employee.IsActive);
            Assert.Null(employee.ManagerId);
            Assert.Equal("admin", employee.CreatedBy);
        }
    }
}
