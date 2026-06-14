<%@ Page Title="Departments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Departments.aspx.cs" Inherits="LegacyHR.Web.Admin.Departments" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Departments</h1>
    <asp:GridView ID="gridDepartments" runat="server" AutoGenerateColumns="true" AutoGenerateSelectButton="true" DataKeyNames="Id" OnSelectedIndexChanged="gridDepartments_SelectedIndexChanged" />
    <h2>Add / Update Department</h2>
    <div class="field"><span class="label">Name</span><asp:TextBox ID="txtName" runat="server" /></div>
    <div class="field"><span class="label">Code</span><asp:TextBox ID="txtCode" runat="server" /></div>
    <div class="field"><span class="label">Description</span><asp:TextBox ID="txtDescription" runat="server" /></div>
    <div class="field"><span class="label">Active</span><asp:CheckBox ID="chkDeptActive" runat="server" Checked="true" /></div>
    <div class="field"><asp:Button ID="btnSaveDepartment" runat="server" Text="Save Department" OnClick="btnSaveDepartment_Click" /></div>
    <asp:Label ID="lblDepartmentMessage" runat="server" CssClass="status" />
</asp:Content>
