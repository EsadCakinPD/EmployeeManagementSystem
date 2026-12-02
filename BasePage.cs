using System;
using System.Web.SessionState;
using System.Web.UI;

namespace EmployeeManagementSystem
{
    /// <summary>
    /// All pages inherit from this class. It applies the department theme
    /// and protects the pages that require an admin login.
    /// </summary>
    public class BasePage : Page
    {
        public static readonly string[] Departments = { "IT", "HR", "Finance" };

        // Pages such as Login.aspx override this and return false
        protected virtual bool RequiresLogin
        {
            get { return true; }
        }

        public static string CurrentDepartment(HttpSessionState session)
        {
            string selected = session["Theme"] as string;
            return Array.IndexOf(Departments, selected) >= 0 ? selected : "IT";
        }

        protected override void OnPreInit(EventArgs e)
        {
            // AC 2.3 - server-side transfer: if nobody is logged in, the server
            // executes AccessDenied.aspx instead, while the browser URL stays the same.
            if (RequiresLogin && Session["Admin"] == null)
            {
                Server.Transfer("~/AccessDenied.aspx");
                return;
            }

            // AC 2.1 - themes can only be changed in PreInit
            Theme = CurrentDepartment(Session);
            base.OnPreInit(e);
        }
    }
}
