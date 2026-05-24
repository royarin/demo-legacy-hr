using System;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.Web.Services;

namespace LegacyHR.Web
{
    public partial class Login : Page
    {
        private readonly AuthService _authService = new AuthService();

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

            DataRow userRow;
            if (_authService.ValidateUser(txtUser.Text, txtPassword.Text, out userRow))
            {
                FormsAuthentication.SetAuthCookie(txtUser.Text, false);
                _authService.InitializeSession(Session, userRow);
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (message != null)
            {
                message.Text = "Invalid username or password.";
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
