using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.WCF.DataContracts;
using LegacyHR.Web.Services;

namespace LegacyHR.Web.Employees
{
    public partial class List : Page
    {
        private readonly WcfHrClientService _hrClient = new WcfHrClientService();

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

            var roleName = Convert.ToString(Session["RoleName"]);
            var userDeptId = Session["DeptId"] == null ? 0 : Convert.ToInt32(Session["DeptId"]);
            var departments = _hrClient.GetDepartments();
            if (!_hrClient.CanManageEmployees(roleName) && userDeptId > 0)
            {
                var limited = new List<DepartmentDto>();
                foreach (var department in departments)
                {
                    if (department.Id == userDeptId)
                    {
                        limited.Add(department);
                        break;
                    }
                }

                departments = limited;
            }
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

            var roleName = Convert.ToString(Session["RoleName"]);
            var userDeptId = Session["DeptId"] == null ? 0 : Convert.ToInt32(Session["DeptId"]);
            var selectedDeptId = ddl == null || string.IsNullOrWhiteSpace(ddl.SelectedValue) ? 0 : Convert.ToInt32(ddl.SelectedValue);
            if (!_hrClient.CanManageEmployees(roleName))
            {
                if (userDeptId > 0 && !_hrClient.CanAccessDepartmentScope(roleName, userDeptId, selectedDeptId > 0 ? selectedDeptId : userDeptId))
                {
                    selectedDeptId = userDeptId;
                }
                else if (userDeptId > 0 && selectedDeptId == 0)
                {
                    selectedDeptId = userDeptId;
                }
            }

            var employees = selectedDeptId <= 0
                ? _hrClient.GetAllEmployees()
                : _hrClient.GetEmployeesByDepartment(selectedDeptId);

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
