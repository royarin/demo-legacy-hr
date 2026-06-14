using LegacyHR.Web.Models;
using LegacyHR.Web.Services;
using Xunit;

namespace LegacyHR.Tests
{
    public class SmokeTests
    {
        [Fact]
        public void EmployeeFullName_CombinesFirstAndLastName()
        {
            var employee = new Employee
            {
                FirstName = "Ada",
                LastName = "Lovelace"
            };

            Assert.Equal("Ada Lovelace", employee.FullName);
        }

        [Fact]
        public void DocumentService_RoundTripsAttachmentBytes()
        {
            var service = new DocumentService();
            var original = new byte[] { 1, 2, 3, 4 };

            var payload = service.SerializeAttachmentData(original);
            var restored = service.DeserializeAttachmentData(payload);

            Assert.Equal(original, restored);
        }
    }
}
