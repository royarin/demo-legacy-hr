using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Services;
using LegacyHR.Web.Models;

namespace LegacyHR.Web.Services
{
    [WebService(Namespace = "http://legacyhr.local/services")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class DocumentManagementService : WebService
    {
        private readonly DocumentService _documentService = new DocumentService();

        [WebMethod]
        public List<Document> GetDocumentsForEmployee(int employeeId)
        {
            return _documentService.GetDocumentsForEmployee(employeeId);
        }

        [WebMethod]
        public Document GetDocument(int documentId)
        {
            return _documentService.GetDocument(documentId);
        }

        [WebMethod]
        public int CreateDocument(int employeeId, string fileName, string contentType, byte[] data, string uploadedBy)
        {
            return _documentService.SaveEmployeeDocument(employeeId, fileName, contentType, data, uploadedBy);
        }

        [WebMethod]
        public bool UpdateDocument(int documentId, int employeeId, string fileName, string contentType, byte[] data, string uploadedBy)
        {
            var existingDocument = _documentService.GetDocument(documentId);
            if (existingDocument == null)
            {
                return false;
            }

            existingDocument.EmployeeId = employeeId;
            existingDocument.FileName = fileName;
            existingDocument.ContentType = contentType;
            if (data != null)
            {
                existingDocument.Data = data;
            }

            existingDocument.UploadedBy = uploadedBy;
            existingDocument.UploadedAt = DateTime.Now;
            return _documentService.UpdateDocument(existingDocument);
        }

        [WebMethod]
        public bool DeleteDocument(int documentId)
        {
            return _documentService.DeleteDocument(documentId);
        }
    }
}
