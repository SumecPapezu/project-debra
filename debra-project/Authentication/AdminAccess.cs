using debra_project.Data;
using debra_project.Models;
using Microsoft.EntityFrameworkCore;

namespace debra_project.Authentication;

public static class AdminAccess
{
    public static bool IsActiveAdmin(AppDbContext db, int employeeId) =>
        IsActiveAdmin(db.Employees.Include(employee => employee.Role)
            .SingleOrDefault(employee => employee.EmployeeId == employeeId));

    public static bool IsActiveAdmin(Employee? employee) =>
        employee?.IsActive == true
        && employee.Role?.IsActive == true
        && string.Equals(employee.Role.RoleName.Trim(), "admin", StringComparison.OrdinalIgnoreCase);
}
