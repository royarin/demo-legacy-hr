using System;

namespace LegacyHR.Web.Models
{
    [Serializable]
    public class Document
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public int FileSize { get; set; }
        public byte[] Data { get; set; }
        public DateTime UploadedAt { get; set; }
        public string UploadedBy { get; set; }
    }
}
