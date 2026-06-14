<%@ Page Title="Leave Approvals" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LeaveApprovals.aspx.cs" Inherits="LegacyHR.Web.Admin.LeaveApprovals" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Leave Approvals</h1>
    <asp:GridView ID="gridLeaveRequests" runat="server" AutoGenerateColumns="false" DataKeyNames="Id" OnRowCommand="gridLeaveRequests_RowCommand">
        <Columns>
            <BoundField DataField="EmployeeName" HeaderText="Employee" />
            <BoundField DataField="DepartmentName" HeaderText="Department" />
            <BoundField DataField="LeaveTypeName" HeaderText="Leave Type" />
            <BoundField DataField="StartDate" HeaderText="Start" DataFormatString="{0:d}" />
            <BoundField DataField="EndDate" HeaderText="End" DataFormatString="{0:d}" />
            <BoundField DataField="Days" HeaderText="Days" />
            <BoundField DataField="Reason" HeaderText="Reason" />
            <ButtonField CommandName="ApproveLeave" Text="Approve" />
            <ButtonField CommandName="RejectLeave" Text="Reject" />
        </Columns>
    </asp:GridView>
    <asp:Label ID="lblMessage" runat="server" CssClass="status" />
</asp:Content>
