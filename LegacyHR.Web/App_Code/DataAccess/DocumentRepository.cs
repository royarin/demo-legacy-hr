using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LegacyHR.Web.Models;

namespace LegacyHR.Web.DataAccess
{
    public class DocumentRepository
    {
        public DataTable GetDocumentsForEmployee(int employeeId)
        {
            const string sql = @"
SELECT Id, EmployeeId, FileName, ContentType, FileSize, UploadedAt, UploadedBy
FROM Documents
WHERE EmployeeId = @EmployeeId
ORDER BY UploadedAt DESC";
            return DatabaseHelper.ExecuteDataTable(sql, new[]
            {
                new SqlParameter("@EmployeeId", SqlDbType.Int) { Value = employeeId }
            });
        }

        public Document GetDocumentById(int documentId)
        {
            const string sql = @"
SELECT Id, EmployeeId, FileName, ContentType, FileSize, Data, UploadedAt, UploadedBy
FROM Documents
WHERE Id = @DocumentId";
            var table = DatabaseHelper.ExecuteDataTable(sql, new[]
            {
                new SqlParameter("@DocumentId", SqlDbType.Int) { Value = documentId }
            });

            return table.Rows.Count == 0 ? null : MapDocument(table.Rows[0], true);
        }

        public int CreateDocument(Document document)
        {
            const string sql = @"
INSERT INTO Documents (EmployeeId, FileName, ContentType, FileSize, Data, UploadedAt, UploadedBy)
VALUES (@EmployeeId, @FileName, @ContentType, @FileSize, @Data, @UploadedAt, @UploadedBy);
SELECT CAST(SCOPE_IDENTITY() AS INT)";

            var id = DatabaseHelper.ExecuteScalar(sql, BuildDocumentParameters(document, includeId: false));
            return id == null || id == DBNull.Value ? 0 : Convert.ToInt32(id);
        }

        public int UpdateDocument(Document document)
        {
            const string sql = @"
UPDATE Documents
SET EmployeeId = @EmployeeId,
    FileName = @FileName,
    ContentType = @ContentType,
    FileSize = @FileSize,
    Data = @Data,
    UploadedAt = @UploadedAt,
    UploadedBy = @UploadedBy
WHERE Id = @Id";

            return DatabaseHelper.ExecuteNonQuery(sql, BuildDocumentParameters(document, includeId: true));
        }

        public int DeleteDocument(int documentId)
        {
            const string sql = "DELETE FROM Documents WHERE Id = @DocumentId";
            return DatabaseHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@DocumentId", SqlDbType.Int) { Value = documentId }
            });
        }

        private static IEnumerable<SqlParameter> BuildDocumentParameters(Document document, bool includeId)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@EmployeeId", SqlDbType.Int) { Value = document.EmployeeId },
                new SqlParameter("@FileName", SqlDbType.NVarChar, 255) { Value = (object)document.FileName ?? DBNull.Value },
                new SqlParameter("@ContentType", SqlDbType.NVarChar, 100) { Value = (object)document.ContentType ?? DBNull.Value },
                new SqlParameter("@FileSize", SqlDbType.Int) { Value = document.FileSize },
                new SqlParameter("@Data", SqlDbType.VarBinary, -1) { Value = (object)document.Data ?? DBNull.Value },
                new SqlParameter("@UploadedAt", SqlDbType.DateTime) { Value = document.UploadedAt },
                new SqlParameter("@UploadedBy", SqlDbType.NVarChar, 100) { Value = (object)document.UploadedBy ?? DBNull.Value }
            };

            if (includeId)
            {
                parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = document.Id });
            }

            return parameters;
        }

        private static Document MapDocument(DataRow row, bool includeData)
        {
            return new Document
            {
                Id = Convert.ToInt32(row["Id"]),
                EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                FileName = Convert.ToString(row["FileName"]),
                ContentType = Convert.ToString(row["ContentType"]),
                FileSize = Convert.ToInt32(row["FileSize"]),
                Data = includeData && row.Table.Columns.Contains("Data") && row["Data"] != DBNull.Value ? (byte[])row["Data"] : null,
                UploadedAt = Convert.ToDateTime(row["UploadedAt"]),
                UploadedBy = Convert.ToString(row["UploadedBy"])
            };
        }
    }
}
