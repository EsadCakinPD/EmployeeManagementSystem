using System;

namespace EmployeeManagementSystem
{
    public partial class Login : BasePage
    {
        protected override bool RequiresLogin
        {
            get { return false; }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Server-side check, because client-side validation can be bypassed
            if (!IsValid) return;

            string username = txtUsername.Text.Trim();
            if (Db.CheckAdmin(username, txtPassword.Text))
            {
                Session["Admin"] = username;

                // AC 2.3 - client browser redirect: the server sends an HTTP 302
                // response and the browser requests Dashboard.aspx itself
                Response.Redirect("~/Dashboard.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }
    }
}
