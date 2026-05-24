<%@ Page Title="Leave Request" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LeaveRequest.aspx.cs" Inherits="LegacyHR.Web.Employees.LeaveRequestPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Leave Request</h1>
    <div class="field"><span class="label">Leave Type</span><asp:DropDownList ID="ddlLeaveTypes" runat="server" /></div>
    <div class="field"><span class="label">Start Date</span><asp:TextBox ID="txtStartDate" runat="server" /></div>
    <div class="field"><span class="label">End Date</span><asp:TextBox ID="txtEndDate" runat="server" /></div>
    <div class="field"><span class="label">Reason</span><asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Rows="4" Columns="50" /></div>
    <div class="field"><span class="label">Attachment</span><asp:FileUpload ID="fileAttachment" runat="server" /></div>
    <div class="field"><asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" /></div>
    <asp:Label ID="lblMessage" runat="server" CssClass="status" />
</asp:Content>
