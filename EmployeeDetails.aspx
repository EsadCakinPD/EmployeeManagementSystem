<%@ Page Title="Employee Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EmployeeDetails.aspx.cs" Inherits="EmployeeManagementSystem.EmployeeDetails" %>
<%@ PreviousPageType VirtualPath="~/Dashboard.aspx" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Employee Details</h1>

    <%-- Step 1: enter an employee ID --%>
    <section class="card">
        <h2>Find an employee</h2>
        <div class="search-row">
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtSearchId" Text="Employee ID" />
                <asp:TextBox ID="txtSearchId" runat="server" MaxLength="4" />
            </div>
            <asp:Button ID="btnSearch" runat="server" Text="Search" ValidationGroup="search"
                OnClick="btnSearch_Click" />
        </div>
        <asp:RequiredFieldValidator ID="rfvSearchId" runat="server" ControlToValidate="txtSearchId"
            ValidationGroup="search" ErrorMessage="Please enter an employee ID."
            CssClass="error" Display="Dynamic" />
        <asp:RangeValidator ID="rvSearchId" runat="server" ControlToValidate="txtSearchId"
            ValidationGroup="search" Type="Integer" MinimumValue="1000" MaximumValue="9999"
            ErrorMessage="The ID must be a number between 1000 and 9999."
            CssClass="error" Display="Dynamic" />
        <p><asp:Label ID="lblMessage" runat="server" /></p>
    </section>

    <%-- Step 2: the details are shown on the same page, can be edited and saved --%>
    <asp:Panel ID="pnlEmployee" runat="server" CssClass="card" Visible="false">
        <h2>Employee <asp:Label ID="lblEmployeeId" runat="server" /></h2>

        <asp:ValidationSummary ID="vsEdit" runat="server" ValidationGroup="edit"
            CssClass="validation-summary" HeaderText="Please correct the following:" />

        <div class="form-grid">
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtFirstName" Text="First name" />
                <asp:TextBox ID="txtFirstName" runat="server" MaxLength="50" />
                <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName"
                    ValidationGroup="edit" ErrorMessage="First name is required." Text="*"
                    CssClass="error" Display="Dynamic" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtLastName" Text="Last name" />
                <asp:TextBox ID="txtLastName" runat="server" MaxLength="50" />
                <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName"
                    ValidationGroup="edit" ErrorMessage="Last name is required." Text="*"
                    CssClass="error" Display="Dynamic" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="ddlDepartment" Text="Department" />
                <asp:DropDownList ID="ddlDepartment" runat="server">
                    <asp:ListItem Value="IT">IT</asp:ListItem>
                    <asp:ListItem Value="HR">HR</asp:ListItem>
                    <asp:ListItem Value="Finance">Finance</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtJobTitle" Text="Job title" />
                <asp:TextBox ID="txtJobTitle" runat="server" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvJobTitle" runat="server" ControlToValidate="txtJobTitle"
                    ValidationGroup="edit" ErrorMessage="Job title is required." Text="*"
                    CssClass="error" Display="Dynamic" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" />
                <asp:TextBox ID="txtEmail" runat="server" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                    ValidationGroup="edit" ErrorMessage="Email is required." Text="*"
                    CssClass="error" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                    ValidationGroup="edit" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="Email format is not valid." Text="*"
                    CssClass="error" Display="Dynamic" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtSalary" Text="Annual salary (&pound;)" />
                <asp:TextBox ID="txtSalary" runat="server" MaxLength="10" />
                <asp:RequiredFieldValidator ID="rfvSalary" runat="server" ControlToValidate="txtSalary"
                    ValidationGroup="edit" ErrorMessage="Salary is required." Text="*"
                    CssClass="error" Display="Dynamic" />
                <asp:CompareValidator ID="cvSalary" runat="server" ControlToValidate="txtSalary"
                    ValidationGroup="edit" Operator="GreaterThan" ValueToCompare="0" Type="Double"
                    ErrorMessage="Salary must be a number greater than 0." Text="*"
                    CssClass="error" Display="Dynamic" />
            </div>
        </div>

        <asp:Button ID="btnSave" runat="server" Text="Save changes" ValidationGroup="edit"
            OnClick="btnSave_Click" />
    </asp:Panel>
</asp:Content>
