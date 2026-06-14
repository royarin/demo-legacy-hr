using System;
using LegacyHR.WCF.Core;
using Xunit;

namespace LegacyHR.Tests
{
    public class WcfBusinessRulesTests
    {
        [Fact]
        public void HashPassword_ReturnsStableLegacyHash()
        {
            Assert.Equal("31A3CF871604C945AF6592B46625DEF4C93F2AC79A32CE7BFD976BFA1F5A5C3D", HrBusinessRules.HashPassword("legacyhr"));
        }

        [Fact]
        public void CalculateInclusiveLeaveDays_ReturnsInclusiveCount()
        {
            Assert.Equal(5, HrBusinessRules.CalculateInclusiveLeaveDays(new DateTime(2026, 1, 1), new DateTime(2026, 1, 5)));
        }

        [Fact]
        public void CalculateInclusiveLeaveDays_ThrowsForInvalidRange()
        {
            Assert.Throws<ArgumentException>(() =>
                HrBusinessRules.CalculateInclusiveLeaveDays(new DateTime(2026, 1, 10), new DateTime(2026, 1, 5)));
        }

        [Theory]
        [InlineData(" it ", "IT")]
        [InlineData("hr-01", "HR-01")]
        [InlineData(null, "")]
        public void NormalizeDepartmentCode_NormalizesInput(string input, string expected)
        {
            Assert.Equal(expected, HrBusinessRules.NormalizeDepartmentCode(input));
        }
    }
}
