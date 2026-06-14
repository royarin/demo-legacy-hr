using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.WCF.DataContracts;
using LegacyHR.Web.Services;

namespace LegacyHR.Web.Employees
{
    public partial class Detail : Page
    {
        private readonly WcfHrClientService _hrClient = new WcfHrClientService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDepartments();
                var roleName = Convert.ToString(Session["RoleName"]);
                if (!_hrClient.CanManageEmployees(roleName))
                {
                    var denied = FindControlRecursive(this, "lblMessage") as Label;
                    if (denied != null)
                    {
                        denied.Text = "Access denied.";
                    }

                    return;
                }

                int employeeId;
                if (int.TryParse(Request.QueryString["id"], out employeeId))
                {
                    ViewState["EmployeeId"] = employeeId;
                    LoadEmployee(employeeId);
                }
                else
                {
                    ViewState["EmployeeId"] = 0;
                    InitializeNewEmployee();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var employeeId = ViewState["EmployeeId"] == null ? 0 : Convert.ToInt32(ViewState["EmployeeId"]);
            var roleName = Convert.ToString(Session["RoleName"]);
            var userDeptId = Session["DeptId"] == null ? 0 : Convert.ToInt32(Session["DeptId"]);
            if (!_hrClient.CanManageEmployees(roleName))
            {
                var denied = FindControlRecursive(this, "lblMessage") as Label;
                if (denied != null)
                {
                    denied.Text = "Access denied.";
                }

                return;
            }

            var employee = employeeId > 0 ? _hrClient.GetEmployee(employeeId) : new EmployeeDto();
            if (employeeId > 0 && employee == null)
            {
                return;
            }

            employee.FirstName = (FindControlRecursive(this, "txtFirstName") as TextBox)?.Text;
            employee.LastName = (FindControlRecursive(this, "txtLastName") as TextBox)?.Text;
            employee.Email = (FindControlRecursive(this, "txtEmail") as TextBox)?.Text;
            employee.Phone = (FindControlRecursive(this, "txtPhone") as TextBox)?.Text;
            employee.Position = (FindControlRecursive(this, "txtPosition") as TextBox)?.Text;
            employee.Salary = Convert.ToDecimal((FindControlRecursive(this, "txtSalary") as TextBox)?.Text ?? "0");
            employee.IsActive = (FindControlRecursive(this, "chkIsActive") as CheckBox)?.Checked ?? false;
            employee.CreatedBy = HttpContext.Current == null ? "system" : Convert.ToString(HttpContext.Current.User.Identity.Name);
            employee.ModifiedAt = DateTime.Now;
            var departmentDropDown = FindControlRecursive(this, "ddlDepartment") as DropDownList;
            var selectedDepartmentValue = departmentDropDown == null ? string.Empty : departmentDropDown.SelectedValue;
            employee.DepartmentId = string.IsNullOrWhiteSpace(selectedDepartmentValue)
                ? (userDeptId > 0 ? userDeptId : 0)
                : Convert.ToInt32(selectedDepartmentValue);

            var message = FindControlRecursive(this, "lblMessage") as Label;
            try
            {
                if (employeeId > 0)
                {
                    _hrClient.UpdateEmployee(employee);
                }
                else
                {
                    employee.CreatedAt = DateTime.Now;
                    employee.HireDate = DateTime.Now;
                    employeeId = _hrClient.CreateEmployee(employee);
                    ViewState["EmployeeId"] = employeeId;
                }

                if (message != null)
                {
                    message.Text = employeeId > 0
                        ? "Employee record saved for " + employee.Email
                        : "Employee record created for " + employee.Email;
                }
            }
            catch (ArgumentException ex)
            {
                if (message != null)
                {
                    message.Text = ex.Message;
                }
            }
            catch (InvalidOperationException ex)
            {
                if (message != null)
                {
                    message.Text = ex.Message;
                }
            }
        }

        private void LoadEmployee(int employeeId)
        {
            EmployeeDto employee = _hrClient.GetEmployee(employeeId);
            if (employee == null)
            {
                return;
            }

            ((TextBox)FindControlRecursive(this, "txtFirstName")).Text = employee.FirstName;
            ((TextBox)FindControlRecursive(this, "txtLastName")).Text = employee.LastName;
            ((TextBox)FindControlRecursive(this, "txtEmail")).Text = employee.Email;
            ((TextBox)FindControlRecursive(this, "txtPhone")).Text = employee.Phone;
            var ddl = FindControlRecursive(this, "ddlDepartment") as DropDownList;
            if (ddl != null)
            {
                var item = ddl.Items.FindByValue(employee.DepartmentId.ToString());
                if (item != null)
                {
                    ddl.ClearSelection();
                    item.Selected = true;
                }
            }
            ((TextBox)FindControlRecursive(this, "txtPosition")).Text = employee.Position;
            ((TextBox)FindControlRecursive(this, "txtSalary")).Text = employee.Salary.ToString("F2");
            ((CheckBox)FindControlRecursive(this, "chkIsActive")).Checked = employee.IsActive;
        }

        private void BindDepartments()
        {
            var ddl = FindControlRecursive(this, "ddlDepartment") as DropDownList;
            if (ddl == null || ddl.Items.Count > 0)
            {
                return;
            }

            ddl.DataSource = _hrClient.GetDepartments();
            ddl.DataTextField = "Name";
            ddl.DataValueField = "Id";
            ddl.DataBind();
        }

        private void InitializeNewEmployee()
        {
            ((CheckBox)FindControlRecursive(this, "chkIsActive")).Checked = true;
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
