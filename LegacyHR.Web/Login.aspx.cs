using System;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.Services;

namespace LegacyHR.Web
{
    public partial class Login : Page
    {
        private readonly WcfHrClientService _hrClient = new WcfHrClientService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.Equals(Request.QueryString["logout"], "1", StringComparison.OrdinalIgnoreCase))
            {
                FormsAuthentication.SignOut();
                Session.Clear();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            var message = FindControlRecursive(this, "lblMessage") as Label;
            var txtUser = FindControlRecursive(this, "txtUserName") as TextBox;
            var txtPassword = FindControlRecursive(this, "txtPassword") as TextBox;

            if (txtUser == null || txtPassword == null)
            {
                return;
            }

            var authResult = _hrClient.Authenticate(txtUser.Text, txtPassword.Text);
            if (authResult.IsAuthenticated)
            {
                FormsAuthentication.SetAuthCookie(txtUser.Text, false);
                Session["UserId"] = authResult.UserId;
                Session["UserName"] = authResult.DisplayName;
                Session["DeptId"] = authResult.DepartmentId.HasValue ? (object)authResult.DepartmentId.Value : null;
                Session["RoleName"] = authResult.RoleName;
                Session["Culture"] = string.IsNullOrWhiteSpace(authResult.Culture) ? "en-US" : authResult.Culture;
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (message != null)
            {
                message.Text = string.IsNullOrWhiteSpace(authResult.ErrorMessage) ? "Invalid username or password." : authResult.ErrorMessage;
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
