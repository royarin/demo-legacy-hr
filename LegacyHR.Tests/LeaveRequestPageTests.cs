using System;
using System.Reflection;
using Xunit;

namespace LegacyHR.Tests
{
    public class LeaveRequestPageTests
    {
        [Fact]
        public void Submit_ReturnsWhenRequiredControlsAreMissing()
        {
            var page = new LegacyHR.Web.Employees.LeaveRequestPage();
            var method = typeof(LegacyHR.Web.Employees.LeaveRequestPage).GetMethod("btnSubmit_Click", BindingFlags.Instance | BindingFlags.NonPublic);

            method.Invoke(page, new object[] { null, EventArgs.Empty });
        }
    }
}
