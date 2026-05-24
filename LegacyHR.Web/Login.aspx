<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LegacyHR.Web.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Login</h1>
    <div class="field"><span class="label">User Name</span><asp:TextBox ID="txtUserName" runat="server" /></div>
    <div class="field"><span class="label">Password</span><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /></div>
    <div class="field"><asp:Button ID="btnLogin" runat="server" Text="Sign In" OnClick="btnLogin_Click" /></div>
    <asp:Label ID="lblMessage" runat="server" CssClass="status" />
</asp:Content>
