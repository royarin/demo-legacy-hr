using System;
using System.Reflection;
using LegacyHR.Tests.TestHelpers;
using Xunit;

namespace LegacyHR.Tests
{
    public class LoginPageTests
    {
        [Fact]
        public void PageLoad_NoLogoutQueryLeavesSessionUntouched()
        {
            var context = HttpContextTestHelpers.CreateContext(url: "http://localhost/Login.aspx");
            context.Session["UserName"] = "Ada";

            var page = new LegacyHR.Web.Login();
            HttpContextTestHelpers.AttachContext(page, context);

            var method = typeof(LegacyHR.Web.Login).GetMethod("Page_Load", BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(page, new object[] { null, EventArgs.Empty });

            Assert.Equal("Ada", context.Session["UserName"]);
        }
    }
}
