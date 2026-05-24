using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.DataAccess;
using LegacyHR.Web.Models;

namespace LegacyHR.Web.Admin
{
    public partial class Departments : Page
    {
        private readonly DepartmentRepository _departmentRepository = new DepartmentRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDepartments();
            }
        }

        protected void btnSaveDepartment_Click(object sender, EventArgs e)
        {
            var department = new Department
            {
                Name = ((TextBox)FindControlRecursive(this, "txtName")).Text,
                Code = ((TextBox)FindControlRecursive(this, "txtCode")).Text,
                Description = ((TextBox)FindControlRecursive(this, "txtDescription")).Text,
                IsActive = ((CheckBox)FindControlRecursive(this, "chkDeptActive")).Checked
            };

            _departmentRepository.SaveDepartment(department);
            BindDepartments();
            ((Label)FindControlRecursive(this, "lblDepartmentMessage")).Text = "Department saved at " + DateTime.Now;
        }

        private void BindDepartments()
        {
            DataTable departments = _departmentRepository.GetAllDepartments();
            ViewState["DeptList"] = departments;
            var grid = FindControlRecursive(this, "gridDepartments") as GridView;
            if (grid != null)
            {
                grid.DataSource = departments;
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
