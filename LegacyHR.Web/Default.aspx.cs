using System;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.DataAccess;

namespace LegacyHR.Web
{
    public partial class _Default : Page
    {
        private readonly EmployeeRepository _employeeRepository = new EmployeeRepository();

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
            var userName = HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated
                ? HttpContext.Current.User.Identity.Name
                : Convert.ToString(Session["UserName"]);

            if (welcome != null)
            {
                welcome.Text = "Welcome, " + (string.IsNullOrWhiteSpace(userName) ? "HR User" : userName) + ".";
            }

            if (counts != null)
            {
                var deptId = Session["DeptId"] == null ? 0 : Convert.ToInt32(Session["DeptId"]);
                var totalEmployees = deptId > 0
                    ? Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Employees WHERE DepartmentId = " + deptId))
                    : Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Employees"));
                var pendingRequests = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM LeaveRequests WHERE Status = 'Pending'"));
                counts.Text = string.Format("Employees in scope: {0} | Pending leave requests: {1}", totalEmployees, pendingRequests);
            }

            if (grid != null)
            {
                DataTable table = _employeeRepository.GetAllEmployees();
                grid.DataSource = table;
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
