using LegacyHR.Web.Services;
using LegacyHR.Web.Models;
using Xunit;

namespace LegacyHR.WCF.Tests
{
    public class DocumentServiceTests
    {
        [Fact]
        public void SerializeAndDeserializeAttachmentData_RoundTripsBytes()
        {
            var sut = new DocumentService();
            var payload = new byte[] { 10, 20, 30, 40 };

            var serialized = sut.SerializeAttachmentData(payload);
            var deserialized = sut.DeserializeAttachmentData(serialized);

            Assert.Equal(payload, deserialized);
        }

        [Fact]
        public void SaveEmployeeDocument_WithNullData_ReturnsZero()
        {
            var sut = new DocumentService();

            var result = sut.SaveEmployeeDocument(5, "doc.txt", "text/plain", null, "tester");

            Assert.Equal(0, result);
        }

        [Fact]
        public void SaveEmployeeDocument_WithEmptyData_ReturnsZero()
        {
            var sut = new DocumentService();

            var result = sut.SaveEmployeeDocument(5, "doc.txt", "text/plain", new byte[0], "tester");

            Assert.Equal(0, result);
        }

        [Fact]
        public void UpdateDocument_WithNullDocument_ReturnsFalse()
        {
            var sut = new DocumentService();

            var result = sut.UpdateDocument(null);

            Assert.False(result);
        }

        [Fact]
        public void UpdateDocument_WithNonPositiveId_ReturnsFalse()
        {
            var sut = new DocumentService();
            var document = new LegacyHR.Web.Models.Document { Id = 0 };

            var result = sut.UpdateDocument(document);

            Assert.False(result);
        }

        public class EmployeeModelTests
        {
            [Fact]
            public void Id_RoundTripsAssignedValue()
            {
                var employee = new Employee();
                employee.Id = 42;

                Assert.Equal(42, employee.Id);
            }
        }
    }
}
