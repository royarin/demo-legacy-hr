using System;
using System.Reflection;
using Xunit;

namespace LegacyHR.Tests
{
    public class SiteMasterTests
    {
        [Fact]
        public void PageLoad_ReturnsWhenLabelIsMissing()
        {
            var master = new LegacyHR.Web.SiteMaster();
            var method = typeof(LegacyHR.Web.SiteMaster).GetMethod("Page_Load", BindingFlags.Instance | BindingFlags.NonPublic);

            method.Invoke(master, new object[] { null, EventArgs.Empty });
        }
    }
}
