using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.Services;

namespace LegacyHR.Web.Admin
{
    public partial class LeaveApprovals : Page
    {
        private readonly WcfHrClientService _hrClient = new WcfHrClientService();

        protected void Page_Load(object sender, EventArgs e)
        {
            var roleName = Convert.ToString(Session["RoleName"]);
            var deptId = Session["DeptId"] == null ? 0 : Convert.ToInt32(Session["DeptId"]);
            if (!_hrClient.CanManageEmployees(roleName) && !string.Equals(roleName, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                var message = FindControlRecursive(this, "lblMessage") as Label;
                if (message != null)
                {
                    message.Text = "Access denied.";
                }
                return;
            }

            if (!IsPostBack)
            {
                BindRequests(roleName, deptId);
            }
        }

        protected void gridLeaveRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var roleName = Convert.ToString(Session["RoleName"]);
            var deptId = Session["DeptId"] == null ? 0 : Convert.ToInt32(Session["DeptId"]);
            var message = FindControlRecursive(this, "lblMessage") as Label;
            var grid = FindControlRecursive(this, "gridLeaveRequests") as GridView;
            if (grid == null || e.CommandSource == null)
            {
                return;
            }

            var button = e.CommandSource as Control;
            var row = button == null ? null : button.NamingContainer as GridViewRow;
            if (row == null)
            {
                return;
            }

            var leaveRequestId = Convert.ToInt32(grid.DataKeys[row.RowIndex].Value);
            try
            {
                if (string.Equals(e.CommandName, "ApproveLeave", StringComparison.OrdinalIgnoreCase))
                {
                    _hrClient.ApproveLeaveRequest(leaveRequestId, roleName, deptId > 0 ? (int?)deptId : null, Convert.ToInt32(Session["UserId"]));
                    if (message != null)
                    {
                        message.Text = "Leave request approved.";
                    }
                }
                else if (string.Equals(e.CommandName, "RejectLeave", StringComparison.OrdinalIgnoreCase))
                {
                    _hrClient.RejectLeaveRequest(leaveRequestId, roleName, deptId > 0 ? (int?)deptId : null, Convert.ToInt32(Session["UserId"]));
                    if (message != null)
                    {
                        message.Text = "Leave request rejected.";
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                if (message != null)
                {
                    message.Text = ex.Message;
                }
            }

            BindRequests(roleName, deptId);
        }

        private void BindRequests(string roleName, int deptId)
        {
            var grid = FindControlRecursive(this, "gridLeaveRequests") as GridView;
            if (grid == null)
            {
                return;
            }

            grid.DataSource = _hrClient.GetPendingLeaveRequestsForReview(roleName, deptId > 0 ? (int?)deptId : null);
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
