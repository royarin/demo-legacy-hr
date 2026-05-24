<%@ Page Title="Employees" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="List.aspx.cs" Inherits="LegacyHR.Web.Employees.List" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Employees</h1>
    <div class="field">
        <span class="label">Department</span>
        <asp:DropDownList ID="ddlDepartments" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartments_SelectedIndexChanged" />
    </div>
    <asp:GridView ID="gridEmployees" runat="server" AutoGenerateColumns="true" />
</asp:Content>
