using System;
using System.Collections.Generic;
using LegacyHR.Tests.TestHelpers;
using LegacyHR.Web.Services;
using Xunit;

namespace LegacyHR.Tests
{
    public class AuthServiceTests
    {
        [Fact]
        public void HashPassword_ReturnsLegacyUppercaseSha256()
        {
            Assert.Equal("31A3CF871604C945AF6592B46625DEF4C93F2AC79A32CE7BFD976BFA1F5A5C3D", AuthService.HashPassword("legacyhr"));
        }

        [Fact]
        public void PasswordMatches_IsCaseInsensitiveOnStoredHash()
        {
            var hash = AuthService.HashPassword("legacyhr").ToLowerInvariant();

            Assert.True(AuthService.PasswordMatches("legacyhr", hash));
        }

        [Fact]
        public void InitializeSession_PopulatesLegacySessionKeys()
        {
            var context = HttpContextTestHelpers.CreateContext("adalovelace");
            var row = DataRowTestHelpers.CreateUserRow(42, "Ada Lovelace", 12, "HR", "ignored");

            var service = new AuthService();
            service.InitializeSession(context.Session, row);

            Assert.Equal(42, context.Session["UserId"]);
            Assert.Equal("Ada Lovelace", context.Session["UserName"]);
            Assert.Equal(12, context.Session["DeptId"]);
            Assert.Equal("HR", context.Session["RoleName"]);
            Assert.Equal("en-US", context.Session["Culture"]);
        }
    }
}
