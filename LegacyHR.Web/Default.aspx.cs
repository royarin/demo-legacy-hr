using System;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.Services;

namespace LegacyHR.Web
{
    public partial class _Default : Page
    {
        private readonly WcfHrClientService _hrClient = new WcfHrClientService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLocalizedTitle();
                BindDashboard();
            }
        }

        private void BindLocalizedTitle()
        {
            var label = FindControlRecursive(this, "lblTitle") as Label;
            if (label == null)
            {
                return;
            }

            var culture = Convert.ToString(Session["Culture"]);
            if (string.IsNullOrWhiteSpace(culture))
            {
                culture = "en-US";
            }

            var manager = new ResourceManager("LegacyHR.Web.App_Code.Localization.Resources", Assembly.GetExecutingAssembly());
            label.Text = manager.GetString("DashboardTitle", new CultureInfo(culture)) ?? "LegacyHR Dashboard";
        }

        private void BindDashboard()
        {
            var welcome = FindControlRecursive(this, "lblWelcome") as Label;
            var counts = FindControlRecursive(this, "lblCounts") as Label;
            var grid = FindControlRecursive(this, "gridRecentEmployees") as GridView;
            var roleName = Convert.ToString(Session["RoleName"]);
            var deptId = Session["DeptId"] == null ? 0 : Convert.ToInt32(Session["DeptId"]);
            var userName = HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated
                ? HttpContext.Current.User.Identity.Name
                : Convert.ToString(Session["UserName"]);

            if (welcome != null)
            {
                welcome.Text = "Welcome, " + (string.IsNullOrWhiteSpace(userName) ? "HR User" : userName) + ".";
            }

            if (counts != null)
            {
                var totalEmployees = _hrClient.GetTotalEmployees(deptId > 0 ? (int?)deptId : null);
                var pendingRequests = _hrClient.GetPendingLeaveRequests();
                counts.Text = string.Format("Employees in scope: {0} | Pending leave requests: {1}", totalEmployees, pendingRequests);
            }

            if (grid != null)
            {
                grid.DataSource = _hrClient.CanManageEmployees(roleName) || deptId <= 0
                    ? _hrClient.GetAllEmployees()
                    : _hrClient.GetEmployeesByDepartment(deptId);
                grid.DataBind();
            }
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
