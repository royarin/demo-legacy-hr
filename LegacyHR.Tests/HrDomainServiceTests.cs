using System;
using LegacyHR.Web.Services;
using Xunit;

namespace LegacyHR.Tests
{
    public class HrDomainServiceTests
    {
        [Fact]
        public void CalculateInclusiveLeaveDays_ReturnsInclusiveSpan()
        {
            var days = HrDomainService.CalculateInclusiveLeaveDays(new DateTime(2026, 6, 1), new DateTime(2026, 6, 3));

            Assert.Equal(3, days);
        }

        [Fact]
        public void CalculateInclusiveLeaveDays_RejectsReversedDates()
        {
            var ex = Assert.Throws<ArgumentException>(() =>
                HrDomainService.CalculateInclusiveLeaveDays(new DateTime(2026, 6, 3), new DateTime(2026, 6, 1)));

            Assert.Equal("endDate", ex.ParamName);
        }

        [Theory]
        [InlineData(" it ", "IT")]
        [InlineData("hr-01", "HR-01")]
        [InlineData(null, "")]
        public void NormalizeDepartmentCode_TrimsAndUppercases(string input, string expected)
        {
            Assert.Equal(expected, HrDomainService.NormalizeDepartmentCode(input));
        }

        [Theory]
        [InlineData("Ada", "Lovelace", "Ada Lovelace")]
        [InlineData("Ada", null, "Ada")]
        [InlineData(null, "Lovelace", "Lovelace")]
        public void BuildDisplayName_CombinesProvidedParts(string firstName, string lastName, string expected)
        {
            Assert.Equal(expected, HrDomainService.BuildDisplayName(firstName, lastName));
        }

        [Theory]
        [InlineData("Admin", true)]
        [InlineData("HR", true)]
        [InlineData("Employee", false)]
        public void CanManageEmployees_UsesLegacyRoles(string roleName, bool expected)
        {
            Assert.Equal(expected, HrDomainService.CanManageEmployees(roleName));
        }
    }
}
