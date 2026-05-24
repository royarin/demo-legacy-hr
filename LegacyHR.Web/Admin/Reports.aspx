<%@ Page Title="Reports" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="LegacyHR.Web.Admin.Reports" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Reports</h1>
    <div class="field"><asp:Button ID="btnGenerateReport" runat="server" Text="Generate Summary Report" OnClick="btnGenerateReport_Click" /></div>
    <asp:Label ID="lblReportStatus" runat="server" CssClass="status" />
    <pre><asp:Literal ID="litReport" runat="server" /></pre>
</asp:Content>
