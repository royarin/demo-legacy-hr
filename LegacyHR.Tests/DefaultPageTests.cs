using System;
using System.Reflection;
using LegacyHR.Tests.TestHelpers;
using System.Web.UI.WebControls;
using Xunit;

namespace LegacyHR.Tests
{
    public class DefaultPageTests
    {
        [Fact]
        public void BindLocalizedTitle_UsesFrenchResource()
        {
            var context = HttpContextTestHelpers.CreateContext();
            context.Session["Culture"] = "fr-FR";

            var page = new LegacyHR.Web._Default();
            HttpContextTestHelpers.AttachContext(page, context);
            var label = new Label { ID = "lblTitle" };
            page.Controls.Add(label);

            var method = typeof(LegacyHR.Web._Default).GetMethod("BindLocalizedTitle", BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(page, Array.Empty<object>());

            Assert.Equal("Tableau de bord LegacyHR", label.Text);
        }
    }
}
