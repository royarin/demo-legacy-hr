<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LegacyHR.Web._Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1><asp:Label ID="lblTitle" runat="server" Text="LegacyHR Dashboard" /></h1>
    <p class="status"><asp:Label ID="lblWelcome" runat="server" /></p>
    <p class="status"><asp:Label ID="lblCounts" runat="server" /></p>
    <asp:GridView ID="gridRecentEmployees" runat="server" AutoGenerateColumns="true" />
</asp:Content>
