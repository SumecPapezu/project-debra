using debra_project.Data;
using debra_project.Models;
using debra_project.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace debra_project.Controllers;

[AutoValidateAntiforgeryToken]
public class CategoriesController(AppDbContext db) : Controller
{
    public IActionResult Index(int? editId)
    {
        CategoryFormModel? form = null;
        if (editId.HasValue)
        {
            Category? category = db.Categories.AsNoTracking()
                .SingleOrDefault(item => item.CategoryId == editId.Value);
            if (category is null)
            {
                return NotFound();
            }

            form = new CategoryFormModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive == true
            };
        }

        return View(CategoryViewModel(form));
    }
    [HttpPost]
    public IActionResult DeleteCategory(int id)
    {
        var category = db.Categories.Find(id);
        if (category is null)
        {
            return NotFound();
        }

        var productCategories = db.ProductCategories
            .Where(link => link.CategoryId == id)
            .ToList();
        db.ProductCategories.RemoveRange(productCategories);
        db.Categories.Remove(category);
        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public IActionResult SaveCategory([Bind(Prefix = "Form")] CategoryFormModel form)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ShowEditor"] = true;
            return View("Index", CategoryViewModel(form));
        }

        var now = DateTime.UtcNow;
        var isNew = form.CategoryId == 0;
        var category = isNew ? new Category { CreatedAt = now } : db.Categories.Find(form.CategoryId);
        if (category is null)
        {
            return NotFound();
        }

        if (isNew)
        {
            db.Categories.Add(category);
        }
        category.CategoryName = form.CategoryName;
        category.Description = form.Description;
        category.IsActive = form.IsActive;

        db.SaveChanges();
        TempData["StatusMessage"] = "Category saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult DeactivateCategory(int id)
    {
        var category = db.Categories.Find(id);
        if (category is null)
        {
            return NotFound();
        }

        category.IsActive = false;
        db.SaveChanges();
        TempData["StatusMessage"] = "Category deactivated.";
        return RedirectToAction(nameof(Index));
    }

    private CategoryAdminViewModel CategoryViewModel(CategoryFormModel? form = null)
    {
        return new CategoryAdminViewModel
        {
            Categories = db.Categories.AsNoTracking()
                .OrderBy(category => category.CategoryName)
                .ToList(),
            Form = form ?? new()
        };
    }
}
