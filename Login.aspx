<%@ Page Title="Admin Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EmployeeManagementSystem.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="card narrow">
        <h1>Admin Login</h1>
        <p>Please log in to manage employee records.</p>

        <asp:ValidationSummary ID="vsLogin" runat="server" CssClass="validation-summary"
            HeaderText="Please correct the following:" />

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtUsername" Text="Username" />
            <asp:TextBox ID="txtUsername" runat="server" MaxLength="50" />
            <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                ErrorMessage="Username is required." Text="*" CssClass="error" Display="Dynamic" />
        </div>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password" />
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100" />
            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                ErrorMessage="Password is required." Text="*" CssClass="error" Display="Dynamic" />
        </div>

        <asp:Button ID="btnLogin" runat="server" Text="Log in" OnClick="btnLogin_Click" />
        <p><asp:Label ID="lblMessage" runat="server" CssClass="error" /></p>
        <p class="hint">Test account: <strong>admin</strong> / <strong>Admin123!</strong></p>
    </section>
</asp:Content>
