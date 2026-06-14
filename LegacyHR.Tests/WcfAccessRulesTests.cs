using LegacyHR.WCF.Core;
using Xunit;

namespace LegacyHR.Tests
{
    public class WcfAccessRulesTests
    {
        [Theory]
        [InlineData("Admin", true)]
        [InlineData("HR", true)]
        [InlineData("Manager", false)]
        public void CanManageEmployees_UsesPrivilegedRoles(string roleName, bool expected)
        {
            Assert.Equal(expected, HrAccessRules.CanManageEmployees(roleName));
        }

        [Theory]
        [InlineData("Admin", null, 12, true)]
        [InlineData("Manager", 12, 12, true)]
        [InlineData("Manager", 8, 12, false)]
        [InlineData("Employee", 12, 12, true)]
        public void CanAccessDepartmentScope_UsesDepartmentAndRole(string roleName, int? userDepartmentId, int departmentId, bool expected)
        {
            Assert.Equal(expected, HrAccessRules.CanAccessDepartmentScope(roleName, userDepartmentId, departmentId));
        }

        [Theory]
        [InlineData("Admin", null, 12, true)]
        [InlineData("Manager", 12, 12, true)]
        [InlineData("Manager", 8, 12, false)]
        [InlineData("Employee", 12, 12, false)]
        public void CanApproveLeave_UsesManagerAndAdminRules(string roleName, int? userDepartmentId, int employeeDepartmentId, bool expected)
        {
            Assert.Equal(expected, HrAccessRules.CanApproveLeave(roleName, userDepartmentId, employeeDepartmentId));
        }

        [Theory]
        [InlineData("Admin", true)]
        [InlineData("HR", true)]
        [InlineData("Manager", false)]
        public void CanEditDepartments_UsesPrivilegedRoles(string roleName, bool expected)
        {
            Assert.Equal(expected, HrAccessRules.CanEditDepartments(roleName));
        }
    }
}
