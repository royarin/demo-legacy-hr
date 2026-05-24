using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LegacyHR.Web
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var userLabel = FindControlRecursive(this, "lblUserName") as Label;
            if (userLabel == null)
            {
                return;
            }

            var currentUser = HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated
                ? HttpContext.Current.User.Identity.Name
                : Convert.ToString(Session["UserName"]);

            userLabel.Text = string.IsNullOrWhiteSpace(currentUser) ? "Guest" : "Signed in as " + currentUser;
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
