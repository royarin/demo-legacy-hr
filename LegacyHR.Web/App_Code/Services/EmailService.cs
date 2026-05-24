using System;
using System.Configuration;
using System.Threading;
using System.Web.Mail;

namespace LegacyHR.Web.Services
{
    public class EmailService
    {
        public void SendEmployeeNotification(string toAddress, string subject, string body)
        {
            var smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
            var fromAddress = ConfigurationManager.AppSettings["FromEmail"];
            Exception lastError = null;

            for (var attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    var message = new MailMessage
                    {
                        From = fromAddress,
                        To = toAddress,
                        Subject = subject,
                        Body = body,
                        BodyFormat = MailFormat.Text
                    };

                    SmtpMail.SmtpServer = smtpServer;
                    SmtpMail.Send(message);
                    return;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    Thread.Sleep(1000);
                }
            }

            if (lastError != null)
            {
                throw lastError;
            }
        }
    }
}
