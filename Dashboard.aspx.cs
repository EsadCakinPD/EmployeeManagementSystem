using System;

namespace EmployeeManagementSystem
{
    public partial class Dashboard : BasePage
    {
        // Read by EmployeeDetails.aspx after a cross-page postback
        public string QuickSearchId
        {
            get { return txtQuickId.Text.Trim(); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string department = CurrentDepartment(Session);
                lblDepartment.Text = department;

                // AC 2.2 - ADO.NET data binding
                gvEmployees.DataSource = Db.GetEmployeesByDepartment(department);
                gvEmployees.DataBind();
            }
        }
    }
}
