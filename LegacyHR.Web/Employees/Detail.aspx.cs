using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.DataAccess;
using LegacyHR.Web.Models;

namespace LegacyHR.Web.Employees
{
    public partial class Detail : Page
    {
        private readonly EmployeeRepository _employeeRepository = new EmployeeRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int employeeId;
                if (int.TryParse(Request.QueryString["id"], out employeeId))
                {
                    ViewState["EmployeeId"] = employeeId;
                    LoadEmployee(employeeId);
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var employeeId = ViewState["EmployeeId"] == null ? 0 : Convert.ToInt32(ViewState["EmployeeId"]);
            var employee = _employeeRepository.GetEmployeeById(employeeId);
            if (employee == null)
            {
                return;
            }

            employee.FirstName = (FindControlRecursive(this, "txtFirstName") as TextBox)?.Text;
            employee.LastName = (FindControlRecursive(this, "txtLastName") as TextBox)?.Text;
            employee.Email = (FindControlRecursive(this, "txtEmail") as TextBox)?.Text;
            employee.Position = (FindControlRecursive(this, "txtPosition") as TextBox)?.Text;
            employee.Salary = Convert.ToDecimal((FindControlRecursive(this, "txtSalary") as TextBox)?.Text ?? "0");
            employee.IsActive = (FindControlRecursive(this, "chkIsActive") as CheckBox)?.Checked ?? false;
            employee.CreatedBy = HttpContext.Current == null ? "system" : Convert.ToString(HttpContext.Current.User.Identity.Name);
            employee.ModifiedAt = DateTime.Now;
            _employeeRepository.UpdateEmployee(employee);

            var message = FindControlRecursive(this, "lblMessage") as Label;
            if (message != null)
            {
                var emailLookupSql = "SELECT Email FROM Employees WHERE Id = " + employeeId;
                var savedEmail = Convert.ToString(DatabaseHelper.ExecuteScalar(emailLookupSql));
                message.Text = "Employee record saved for " + savedEmail;
            }
        }

        private void LoadEmployee(int employeeId)
        {
            Employee employee = _employeeRepository.GetEmployeeById(employeeId);
            if (employee == null)
            {
                return;
            }

            ((TextBox)FindControlRecursive(this, "txtFirstName")).Text = employee.FirstName;
            ((TextBox)FindControlRecursive(this, "txtLastName")).Text = employee.LastName;
            ((TextBox)FindControlRecursive(this, "txtEmail")).Text = employee.Email;
            ((TextBox)FindControlRecursive(this, "txtPosition")).Text = employee.Position;
            ((TextBox)FindControlRecursive(this, "txtSalary")).Text = employee.Salary.ToString("F2");
            ((CheckBox)FindControlRecursive(this, "chkIsActive")).Checked = employee.IsActive;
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
