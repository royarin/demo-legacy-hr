using System;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.Services;

namespace LegacyHR.Web.Admin
{
    public partial class Reports : Page
    {
        private readonly WcfHrClientService _hrClient = new WcfHrClientService();

        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            var statusLabel = FindControlRecursive(this, "lblReportStatus") as Label;
            var reportLiteral = FindControlRecursive(this, "litReport") as Literal;
            var roleName = Convert.ToString(Session["RoleName"]);
            if (!_hrClient.CanViewReports(roleName))
            {
                if (statusLabel != null)
                {
                    statusLabel.Text = "Access denied.";
                }

                return;
            }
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
            return _hrClient.GenerateSummaryReport();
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
