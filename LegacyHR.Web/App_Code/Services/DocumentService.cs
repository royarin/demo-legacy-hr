using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using LegacyHR.Web.DataAccess;
using LegacyHR.Web.Models;

namespace LegacyHR.Web.Services
{
    public class DocumentService
    {
        private readonly DocumentRepository _documentRepository = new DocumentRepository();

        public byte[] SerializeAttachmentData(byte[] attachmentData)
        {
            using (var stream = new MemoryStream())
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(stream, attachmentData);
                return stream.ToArray();
            }
        }

        public byte[] DeserializeAttachmentData(byte[] payload)
        {
            using (var stream = new MemoryStream(payload))
            {
                var formatter = new BinaryFormatter();
                return (byte[])formatter.Deserialize(stream);
            }
        }

        public List<Document> GetDocumentsForEmployee(int employeeId)
        {
            var table = _documentRepository.GetDocumentsForEmployee(employeeId);
            var documents = new List<Document>();
            foreach (DataRow row in table.Rows)
            {
                documents.Add(new Document
                {
                    Id = Convert.ToInt32(row["Id"]),
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                    FileName = Convert.ToString(row["FileName"]),
                    ContentType = Convert.ToString(row["ContentType"]),
                    FileSize = Convert.ToInt32(row["FileSize"]),
                    UploadedAt = Convert.ToDateTime(row["UploadedAt"]),
                    UploadedBy = Convert.ToString(row["UploadedBy"])
                });
            }

            return documents;
        }

        public Document GetDocument(int documentId)
        {
            return _documentRepository.GetDocumentById(documentId);
        }

        public int SaveEmployeeDocument(int employeeId, string fileName, string contentType, byte[] rawData, string uploadedBy)
        {
            if (rawData == null || rawData.Length == 0)
            {
                return 0;
            }

            var document = new Document
            {
                EmployeeId = employeeId,
                FileName = string.IsNullOrWhiteSpace(fileName) ? "attachment.bin" : fileName,
                ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType,
                FileSize = rawData.Length,
                Data = rawData,
                UploadedAt = DateTime.Now,
                UploadedBy = string.IsNullOrWhiteSpace(uploadedBy) ? "system" : uploadedBy
            };

            return _documentRepository.CreateDocument(document);
        }

        public bool UpdateDocument(Document document)
        {
            if (document == null || document.Id <= 0)
            {
                return false;
            }

            document.FileName = string.IsNullOrWhiteSpace(document.FileName) ? "attachment.bin" : document.FileName;
            document.ContentType = string.IsNullOrWhiteSpace(document.ContentType) ? "application/octet-stream" : document.ContentType;
            document.UploadedBy = string.IsNullOrWhiteSpace(document.UploadedBy) ? "system" : document.UploadedBy;
            if (document.Data == null)
            {
                document.Data = new byte[0];
            }

            document.FileSize = document.Data.Length;
            if (document.UploadedAt == DateTime.MinValue)
            {
                document.UploadedAt = DateTime.Now;
            }

            return _documentRepository.UpdateDocument(document) > 0;
        }

        public bool DeleteDocument(int documentId)
        {
            return _documentRepository.DeleteDocument(documentId) > 0;
        }
    }
}
