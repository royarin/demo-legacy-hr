using System;
using System.Net;
using System.Web;

namespace LegacyHR.Web
{
    public class GlobalApplication : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            Application["ApplicationStartedAt"] = DateTime.Now;
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Session["LastSeenAt"] = DateTime.Now;
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var exception = Server.GetLastError();
            Application["LastError"] = exception == null ? string.Empty : exception.ToString();
        }
    }
}
