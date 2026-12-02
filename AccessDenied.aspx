<%@ Page Title="Access Denied" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AccessDenied.aspx.cs" Inherits="EmployeeManagementSystem.AccessDenied" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="card narrow">
        <h1>Access denied</h1>
        <p>You must be logged in as an administrator to view this page.</p>
        <p class="hint">This page was shown with <strong>Server.Transfer</strong>, so the address bar
            still shows the page you originally requested.</p>
        <a class="link-button" href="Login.aspx">Go to the login page</a>
    </section>
</asp:Content>
