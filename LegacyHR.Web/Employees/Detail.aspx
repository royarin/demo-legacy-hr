<%@ Page Title="Employee Detail" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Detail.aspx.cs" Inherits="LegacyHR.Web.Employees.Detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Employee Detail</h1>
    <div class="field"><span class="label">First Name</span><asp:TextBox ID="txtFirstName" runat="server" /></div>
    <div class="field"><span class="label">Last Name</span><asp:TextBox ID="txtLastName" runat="server" /></div>
    <div class="field"><span class="label">Email</span><asp:TextBox ID="txtEmail" runat="server" /></div>
    <div class="field"><span class="label">Phone</span><asp:TextBox ID="txtPhone" runat="server" /></div>
    <div class="field"><span class="label">Department</span><asp:DropDownList ID="ddlDepartment" runat="server" /></div>
    <div class="field"><span class="label">Position</span><asp:TextBox ID="txtPosition" runat="server" /></div>
    <div class="field"><span class="label">Salary</span><asp:TextBox ID="txtSalary" runat="server" /></div>
    <div class="field"><span class="label">Active</span><asp:CheckBox ID="chkIsActive" runat="server" /></div>
    <div class="field"><asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" /></div>
    <asp:Label ID="lblMessage" runat="server" CssClass="status" />
</asp:Content>
