using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyHR.WCF.DataContracts;
using LegacyHR.Web.Services;

namespace LegacyHR.Web.Employees
{
    public partial class LeaveRequestPage : Page
    {
        private readonly WcfHrClientService _hrClient = new WcfHrClientService();
        private readonly DocumentService _documentService = new DocumentService();
        private readonly EmailService _emailService = new EmailService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLeaveTypes();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            var ddlLeaveTypes = FindControlRecursive(this, "ddlLeaveTypes") as DropDownList;
            var txtStartDate = FindControlRecursive(this, "txtStartDate") as TextBox;
            var txtEndDate = FindControlRecursive(this, "txtEndDate") as TextBox;
            var txtReason = FindControlRecursive(this, "txtReason") as TextBox;
            var attachment = FindControlRecursive(this, "fileAttachment") as FileUpload;
            var message = FindControlRecursive(this, "lblMessage") as Label;

            if (ddlLeaveTypes == null || txtStartDate == null || txtEndDate == null || txtReason == null)
            {
                return;
            }

            byte[] rawAttachment = new byte[0];
            string attachmentFileName = string.Empty;
            string attachmentContentType = string.Empty;
            if (attachment != null && attachment.HasFile)
            {
                attachmentFileName = attachment.FileName;
                attachmentContentType = attachment.PostedFile == null ? string.Empty : attachment.PostedFile.ContentType;
                using (var memoryStream = new MemoryStream())
                {
                    attachment.FileContent.CopyTo(memoryStream);
                    rawAttachment = memoryStream.ToArray();
                }
            }

            var request = new LeaveRequestDto
            {
                EmployeeId = Session["UserId"] == null ? 1 : Convert.ToInt32(Session["UserId"]),
                LeaveTypeId = Convert.ToInt32(ddlLeaveTypes.SelectedValue),
                StartDate = Convert.ToDateTime(txtStartDate.Text),
                EndDate = Convert.ToDateTime(txtEndDate.Text),
                Status = "Pending",
                Reason = txtReason.Text,
                CreatedAt = DateTime.Now,
                AttachmentData = _documentService.SerializeAttachmentData(rawAttachment)
            };

            try
            {
                _hrClient.CreateLeaveRequest(request);
            }
            catch (ArgumentException ex)
            {
                if (message != null)
                {
                    message.Text = ex.Message;
                }

                return;
            }
            catch (InvalidOperationException ex)
            {
                if (message != null)
                {
                    message.Text = ex.Message;
                }

                return;
            }

            if (rawAttachment.Length > 0)
            {
                var uploadedBy = Convert.ToString(Session["UserName"]);
                if (string.IsNullOrWhiteSpace(uploadedBy) && HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null)
                {
                    uploadedBy = HttpContext.Current.User.Identity.Name;
                }

                _documentService.SaveEmployeeDocument(request.EmployeeId, attachmentFileName, attachmentContentType, rawAttachment, uploadedBy);
            }

            try
            {
                _emailService.SendEmployeeNotification("manager@legacyhr.local", "New leave request", "A new leave request was created by " + Convert.ToString(Session["UserName"]));
            }
            catch
            {
                // legacy application swallows email errors after retrying
            }

            if (message != null)
            {
                var requestedDays = (request.EndDate.Date - request.StartDate.Date).Days + 1;
                message.Text = "Leave request submitted for " + requestedDays + " day(s). Current user: " + (HttpContext.Current == null ? "unknown" : HttpContext.Current.User.Identity.Name);
            }
        }

        private void BindLeaveTypes()
        {
            var ddlLeaveTypes = FindControlRecursive(this, "ddlLeaveTypes") as DropDownList;
            if (ddlLeaveTypes == null)
            {
                return;
            }

            ddlLeaveTypes.DataSource = _hrClient.GetLeaveTypes();
            ddlLeaveTypes.DataTextField = "Name";
            ddlLeaveTypes.DataValueField = "Id";
            ddlLeaveTypes.DataBind();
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
