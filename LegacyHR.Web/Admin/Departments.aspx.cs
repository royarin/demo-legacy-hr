using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.WCF.Core;
using LegacyHR.WCF.DataContracts;
using LegacyHR.Web.Services;

namespace LegacyHR.Web.Admin
{
    public partial class Departments : Page
    {
        private readonly WcfHrClientService _hrClient = new WcfHrClientService();

        protected void Page_Load(object sender, EventArgs e)
        {
            var roleName = Convert.ToString(Session["RoleName"]);
            var message = FindControlRecursive(this, "lblDepartmentMessage") as Label;
            if (!_hrClient.CanEditDepartments(roleName))
            {
                if (message != null)
                {
                    message.Text = "Access denied.";
                }
                return;
            }

            if (!IsPostBack)
            {
                BindDepartments();
                InitializeForm();
            }
        }

        protected void btnSaveDepartment_Click(object sender, EventArgs e)
        {
            var roleName = Convert.ToString(Session["RoleName"]);
            if (!_hrClient.CanEditDepartments(roleName))
            {
                var denied = FindControlRecursive(this, "lblDepartmentMessage") as Label;
                if (denied != null)
                {
                    denied.Text = "Access denied.";
                }
                return;
            }

            var department = new DepartmentDto
            {
                Id = ViewState["DepartmentId"] == null ? 0 : Convert.ToInt32(ViewState["DepartmentId"]),
                Name = HrBusinessRules.NormalizeText(((TextBox)FindControlRecursive(this, "txtName")).Text),
                Code = HrBusinessRules.NormalizeDepartmentCode(((TextBox)FindControlRecursive(this, "txtCode")).Text),
                Description = HrBusinessRules.NormalizeText(((TextBox)FindControlRecursive(this, "txtDescription")).Text),
                IsActive = ((CheckBox)FindControlRecursive(this, "chkDeptActive")).Checked
            };

            try
            {
                var savedDepartmentId = _hrClient.SaveDepartment(department);
                ViewState["DepartmentId"] = savedDepartmentId;
                BindDepartments();
                ((Label)FindControlRecursive(this, "lblDepartmentMessage")).Text = "Department saved at " + DateTime.Now;
            }
            catch (ArgumentException ex)
            {
                ((Label)FindControlRecursive(this, "lblDepartmentMessage")).Text = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                ((Label)FindControlRecursive(this, "lblDepartmentMessage")).Text = ex.Message;
            }
        }

        protected void gridDepartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            var grid = FindControlRecursive(this, "gridDepartments") as GridView;
            if (grid == null || grid.SelectedDataKey == null)
            {
                return;
            }

            var departmentId = Convert.ToInt32(grid.SelectedDataKey.Value);
            var department = _hrClient.GetDepartment(departmentId);
            if (department == null)
            {
                return;
            }

            ViewState["DepartmentId"] = department.Id;
            ((TextBox)FindControlRecursive(this, "txtName")).Text = department.Name;
            ((TextBox)FindControlRecursive(this, "txtCode")).Text = department.Code;
            ((TextBox)FindControlRecursive(this, "txtDescription")).Text = department.Description;
            ((CheckBox)FindControlRecursive(this, "chkDeptActive")).Checked = department.IsActive;
        }

        private void BindDepartments()
        {
            var departments = _hrClient.GetDepartments();
            ViewState["DeptList"] = departments;
            var grid = FindControlRecursive(this, "gridDepartments") as GridView;
            if (grid != null)
            {
                grid.DataSource = departments;
                grid.DataBind();
            }
        }

        private void InitializeForm()
        {
            ViewState["DepartmentId"] = 0;
            ((CheckBox)FindControlRecursive(this, "chkDeptActive")).Checked = true;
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
