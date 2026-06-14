using System;
using System.Reflection;
using Xunit;

namespace LegacyHR.Tests
{
    public class EmployeesListTests
    {
        [Fact]
        public void DepartmentSelectionChanged_ReturnsWhenGridIsMissing()
        {
            var page = new LegacyHR.Web.Employees.List();
            var method = typeof(LegacyHR.Web.Employees.List).GetMethod("ddlDepartments_SelectedIndexChanged", BindingFlags.Instance | BindingFlags.NonPublic);

            method.Invoke(page, new object[] { null, EventArgs.Empty });
        }
    }
}
