using System;
using System.Reflection;
using System.Web.UI;
using LegacyHR.Tests.TestHelpers;
using Xunit;

namespace LegacyHR.Tests
{
    public class ControlLookupTests
    {
        [Theory]
        [InlineData(typeof(LegacyHR.Web.SiteMaster))]
        [InlineData(typeof(LegacyHR.Web._Default))]
        [InlineData(typeof(LegacyHR.Web.Login))]
        [InlineData(typeof(LegacyHR.Web.Employees.List))]
        [InlineData(typeof(LegacyHR.Web.Employees.Detail))]
        [InlineData(typeof(LegacyHR.Web.Employees.LeaveRequestPage))]
        [InlineData(typeof(LegacyHR.Web.Admin.Departments))]
        [InlineData(typeof(LegacyHR.Web.Admin.Reports))]
        public void FindControlRecursive_FindsNestedControl(Type pageType)
        {
            var root = ControlTreeTestHelpers.CreateNestedControlTree("lblTarget", out var target);
            var method = pageType.GetMethod("FindControlRecursive", BindingFlags.NonPublic | BindingFlags.Static);

            var result = (Control)method.Invoke(null, new object[] { root, "lblTarget" });

            Assert.Same(target, result);
        }
    }
}
