using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.DataAccess;

namespace LegacyHR.Web.Employees
{
    public partial class List : Page
    {
        private readonly DepartmentRepository _departmentRepository = new DepartmentRepository();
        private readonly EmployeeRepository _employeeRepository = new EmployeeRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current != null && !HttpContext.Current.User.Identity.IsAuthenticated && Session["UserName"] == null)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                BindDepartments();
                BindEmployees();
            }
        }

        protected void ddlDepartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindEmployees();
        }

        private void BindDepartments()
        {
            var ddl = FindControlRecursive(this, "ddlDepartments") as DropDownList;
            if (ddl == null)
            {
                return;
            }

            DataTable departments = _departmentRepository.GetAllDepartments();
            ViewState["DeptList"] = departments;
            ddl.DataSource = departments;
            ddl.DataTextField = "Name";
            ddl.DataValueField = "Id";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("All Departments", string.Empty));

            if (Session["DeptId"] != null)
            {
                var deptId = Convert.ToString(Session["DeptId"]);
                var item = ddl.Items.FindByValue(deptId);
                if (item != null)
                {
                    ddl.ClearSelection();
                    item.Selected = true;
                }
            }
        }

        private void BindEmployees()
        {
            var ddl = FindControlRecursive(this, "ddlDepartments") as DropDownList;
            var grid = FindControlRecursive(this, "gridEmployees") as GridView;
            if (grid == null)
            {
                return;
            }

            DataTable employees = string.IsNullOrWhiteSpace(ddl == null ? string.Empty : ddl.SelectedValue)
                ? _employeeRepository.GetAllEmployees()
                : _employeeRepository.GetEmployeesByDepartment(Convert.ToInt32(ddl.SelectedValue));

            grid.DataSource = employees;
            grid.DataBind();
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
