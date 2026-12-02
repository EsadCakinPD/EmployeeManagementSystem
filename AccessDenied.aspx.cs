namespace EmployeeManagementSystem
{
    public partial class AccessDenied : BasePage
    {
        protected override bool RequiresLogin
        {
            get { return false; }
        }
    }
}
