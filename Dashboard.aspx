<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="EmployeeManagementSystem.Dashboard" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Dashboard &ndash; <asp:Label ID="lblDepartment" runat="server" /> department</h1>

    <div class="grid-2">
        <%-- AC 2.3 - cross-page posting: the button posts this form to
             EmployeeDetails.aspx, which reads the ID through PreviousPage --%>
        <section class="card">
            <h2>Quick search</h2>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtQuickId" Text="Employee ID" />
                <asp:TextBox ID="txtQuickId" runat="server" MaxLength="4" />
                <asp:RequiredFieldValidator ID="rfvQuickId" runat="server" ControlToValidate="txtQuickId"
                    ValidationGroup="quick" ErrorMessage="Please enter an employee ID."
                    CssClass="error" Display="Dynamic" />
                <asp:RangeValidator ID="rvQuickId" runat="server" ControlToValidate="txtQuickId"
                    ValidationGroup="quick" Type="Integer" MinimumValue="1000" MaximumValue="9999"
                    ErrorMessage="The ID must be a number between 1000 and 9999."
                    CssClass="error" Display="Dynamic" />
            </div>
            <asp:Button ID="btnQuickView" runat="server" Text="View employee"
                ValidationGroup="quick" PostBackUrl="~/EmployeeDetails.aspx" />
        </section>

        <%-- AC 2.3 - client-side navigation with JavaScript (no postback) --%>
        <section class="card">
            <h2>Manage employees</h2>
            <p>Open the employee editor to find, update and save an employee record.</p>
            <button type="button" class="link-button"
                    onclick="window.location.href='EmployeeDetails.aspx'">Open employee editor</button>
        </section>
    </div>

    <%-- AC 2.2 - data binding: the GridView is bound to a DataTable filled with ADO.NET --%>
    <section class="card">
        <h2>Employees in this department</h2>
        <div class="table-wrap">
            <asp:GridView ID="gvEmployees" runat="server" AutoGenerateColumns="false"
                EmptyDataText="No employees found for this department.">
                <Columns>
                    <asp:BoundField DataField="EmployeeID" HeaderText="ID" />
                    <asp:BoundField DataField="FirstName" HeaderText="First name" />
                    <asp:BoundField DataField="LastName" HeaderText="Last name" />
                    <asp:BoundField DataField="JobTitle" HeaderText="Job title" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:HyperLinkField DataNavigateUrlFields="EmployeeID"
                        DataNavigateUrlFormatString="EmployeeDetails.aspx?id={0}" Text="View / edit" />
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
