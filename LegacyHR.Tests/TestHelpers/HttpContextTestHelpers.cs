using System;
using System.IO;
using System.Security.Principal;
using System.Reflection;
using System.Web;
using System.Web.SessionState;

namespace LegacyHR.Tests.TestHelpers
{
    public static class HttpContextTestHelpers
    {
        public static HttpContext CreateContext(string userName = null, string url = "http://localhost/")
        {
            var request = new HttpRequest(string.Empty, url, string.Empty);
            var response = new HttpResponse(new StringWriter());
            var context = new HttpContext(request, response);

            var sessionContainer = new HttpSessionStateContainer(
                Guid.NewGuid().ToString("N"),
                new SessionStateItemCollection(),
                new HttpStaticObjectsCollection(),
                10,
                true,
                HttpCookieMode.AutoDetect,
                SessionStateMode.InProc,
                false);

            SessionStateUtility.AddHttpSessionStateToContext(context, sessionContainer);

            if (!string.IsNullOrWhiteSpace(userName))
            {
                context.User = new GenericPrincipal(new GenericIdentity(userName), new string[0]);
            }

            HttpContext.Current = context;
            return context;
        }

        public static void AttachContext(object target, HttpContext context)
        {
            var type = target.GetType();
            while (type != null)
            {
                var method = type.GetMethod("SetIntrinsics", BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(HttpContext) }, null);
                if (method != null)
                {
                    method.Invoke(target, new object[] { context });
                    return;
                }

                type = type.BaseType;
            }

            throw new InvalidOperationException("Could not find SetIntrinsics on target type.");
        }
    }
}
