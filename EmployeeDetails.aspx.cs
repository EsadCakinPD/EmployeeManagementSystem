using System;
using System.Data;
using System.Globalization;

namespace EmployeeManagementSystem
{
    public partial class EmployeeDetails : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (PreviousPage != null && PreviousPage.IsCrossPagePostBack)
            {
                // AC 2.3 - cross-page posting: the ID typed on Dashboard.aspx
                // is read from the previous page through a public property
                LoadEmployee(PreviousPage.QuickSearchId);
            }
            else if (!string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                // Link from the GridView on the dashboard (query string)
                LoadEmployee(Request.QueryString["id"]);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (IsValid)
            {
                LoadEmployee(txtSearchId.Text.Trim());
            }
        }

        // AC 2.2 - reads one employee with ADO.NET and shows the data on the same page
        private void LoadEmployee(string idText)
        {
            txtSearchId.Text = idText;
            pnlEmployee.Visible = false;

            int id;
            if (!int.TryParse(idText, out id))
            {
                ShowMessage("Please enter a valid numeric employee ID.", false);
                return;
            }

            DataRow row = Db.GetEmployee(id);
            if (row == null)
            {
                ShowMessage("No employee was found with ID " + id + ".", false);
                return;
            }

            ViewState["EmployeeID"] = id;
            lblEmployeeId.Text = id.ToString();
            txtFirstName.Text = row["FirstName"].ToString();
            txtLastName.Text = row["LastName"].ToString();
            ddlDepartment.SelectedValue = row["Department"].ToString();
            txtJobTitle.Text = row["JobTitle"].ToString();
            txtEmail.Text = row["Email"].ToString();
            txtSalary.Text = Convert.ToDecimal(row["Salary"]).ToString("0.00", CultureInfo.InvariantCulture);

            pnlEmployee.Visible = true;
            ShowMessage("", true);
        }

        // Updates the employee in the database (ADO.NET UPDATE with parameters)
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!IsValid || ViewState["EmployeeID"] == null) return;

            decimal salary;
            if (!decimal.TryParse(txtSalary.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out salary))
            {
                ShowMessage("Salary must be a number, for example 35000.00.", false);
                return;
            }

            int id = (int)ViewState["EmployeeID"];
            int rows = Db.UpdateEmployee(id,
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                ddlDepartment.SelectedValue,
                txtJobTitle.Text.Trim(),
                txtEmail.Text.Trim(),
                salary);

            ShowMessage(rows == 1 ? "Employee " + id + " was saved successfully."
                                  : "The employee could not be saved.", rows == 1);
        }

        private void ShowMessage(string text, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(text);
            lblMessage.CssClass = success ? "success" : "error";
        }
    }
}
