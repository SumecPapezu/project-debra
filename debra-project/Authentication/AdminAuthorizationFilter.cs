using debra_project.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace debra_project.Authentication;

public sealed class AdminAuthorizationFilter(AppDbContext db) : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        int? employeeId = context.HttpContext.Session.GetInt32(AdminSession.EmployeeIdKey);
        if (employeeId.HasValue && AdminAccess.IsActiveAdmin(db, employeeId.Value))
        {
            return;
        }

        if (employeeId.HasValue)
        {
            context.HttpContext.Session.Remove(AdminSession.EmployeeIdKey);
        }

        string returnUrl = $"{context.HttpContext.Request.Path}{context.HttpContext.Request.QueryString}";
        context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
    }
}
