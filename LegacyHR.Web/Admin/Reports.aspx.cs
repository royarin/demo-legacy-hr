using System;
using System.Data.SqlClient;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.DataAccess;

namespace LegacyHR.Web.Admin
{
    public partial class Reports : Page
    {
        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            var statusLabel = FindControlRecursive(this, "lblReportStatus") as Label;
            var reportLiteral = FindControlRecursive(this, "litReport") as Literal;
            string reportOutput = string.Empty;
            Exception reportError = null;

            var thread = new Thread(() =>
            {
                try
                {
                    reportOutput = GenerateReport();
                }
                catch (Exception ex)
                {
                    reportError = ex;
                }
            });

            thread.Start();
            if (!thread.Join(TimeSpan.FromSeconds(30)))
            {
                thread.Abort();
                if (statusLabel != null)
                {
                    statusLabel.Text = "Report generation timed out and the worker thread was aborted.";
                }
                return;
            }

            if (reportError != null)
            {
                if (statusLabel != null)
                {
                    statusLabel.Text = "Report failed: " + reportError.Message;
                }
                return;
            }

            if (statusLabel != null)
            {
                statusLabel.Text = "Report completed at " + DateTime.Now;
            }

            if (reportLiteral != null)
            {
                reportLiteral.Text = Server.HtmlEncode(reportOutput);
            }
        }

        private string GenerateReport()
        {
            Thread.Sleep(1500);
            var builder = new StringBuilder();
            using (var connection = new SqlConnection(DatabaseHelper.ConnectionString))
            using (var command = connection.CreateCommand())
            {
                connection.Open();
                command.CommandText = "SELECT d.Name, COUNT(e.Id) AS EmployeeCount FROM Departments d LEFT JOIN Employees e ON e.DepartmentId = d.Id GROUP BY d.Name ORDER BY d.Name";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        builder.AppendLine(reader.GetString(0) + ": " + reader.GetInt32(1) + " employees");
                    }
                }
            }

            var pendingSql = "SELECT COUNT(*) FROM LeaveRequests WHERE Status = 'Pending'";
            builder.AppendLine("Pending Requests: " + Convert.ToString(DatabaseHelper.ExecuteScalar(pendingSql)));
            return builder.ToString();
        }

        private static Control FindControlRecursive(Control root, string id)
        {
            if (root == null)
            {
                return null;
            }

            if (root.ID == id)
            {
                return root;
            }

            foreach (Control child in root.Controls)
            {
                var found = FindControlRecursive(child, id);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }
}
