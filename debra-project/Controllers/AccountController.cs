using debra_project.Authentication;
using debra_project.Data;
using debra_project.Models;
using debra_project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace debra_project.Controllers;

public class AccountController(AppDbContext db) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        int? employeeId = HttpContext.Session.GetInt32(AdminSession.EmployeeIdKey);
        if (employeeId.HasValue && AdminAccess.IsActiveAdmin(db, employeeId.Value))
        {
            return RedirectToReturnUrl(returnUrl);
        }
        if (employeeId.HasValue)
        {
            HttpContext.Session.Remove(AdminSession.EmployeeIdKey);
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        string login = form.Login.Trim();
        List<Employee> matches = db.Employees
            .Include(item => item.Role)
            .Where(item => item.Login == login || item.Email == login)
            .Take(2)
            .ToList();
        Employee? employee = matches.Count == 1 ? matches[0] : null;

        if (employee is null || !AdminAccess.IsActiveAdmin(employee) ||
            string.IsNullOrWhiteSpace(employee.PasswordHash))
        {
            return InvalidLogin(form);
        }

        PasswordHasher<Employee> passwordHasher = new();
        PasswordVerificationResult verification = passwordHasher.VerifyHashedPassword(
            employee, employee.PasswordHash, form.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return InvalidLogin(form);
        }
        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            employee.PasswordHash = passwordHasher.HashPassword(employee, form.Password);
            db.SaveChanges();
        }

        HttpContext.Session.SetInt32(AdminSession.EmployeeIdKey, employee.EmployeeId);
        return RedirectToReturnUrl(form.ReturnUrl);
    }

    [TypeFilter(typeof(AdminAuthorizationFilter))]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove(AdminSession.EmployeeIdKey);
        return RedirectToAction("Index", "HomePage");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectToReturnUrl(string? returnUrl)
    {
        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Products");
    }

    private IActionResult InvalidLogin(LoginViewModel form)
    {
        ModelState.AddModelError(string.Empty, "The login or password is incorrect.");
        return View(form);
    }
}
