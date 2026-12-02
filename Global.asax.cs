using System;
using System.Web;

namespace EmployeeManagementSystem
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Creates the LocalDB database, tables and sample data on first run
            Db.Initialise();
        }
    }
}
