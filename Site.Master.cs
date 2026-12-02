using System;
using System.Web.UI;

namespace EmployeeManagementSystem
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool loggedIn = Session["Admin"] != null;
            pnlUser.Visible = loggedIn;

            if (loggedIn)
            {
                lblAdmin.Text = "Admin: " + Server.HtmlEncode(Session["Admin"].ToString());
                if (!IsPostBack)
                {
                    ddlTheme.SelectedValue = BasePage.CurrentDepartment(Session);
                }
            }
        }

        // AC 2.1 - the selected department theme is stored in the session.
        // A theme is applied in PreInit, so the page is requested again.
        protected void ddlTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["Theme"] = ddlTheme.SelectedValue;
            Response.Redirect(Request.RawUrl);
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}
