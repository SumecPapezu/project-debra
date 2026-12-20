using debra_project.Data;
using debra_project.Models;
using debra_project.ViewModels;
using debra_project.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace debra_project.Controllers;

[AutoValidateAntiforgeryToken]
[TypeFilter(typeof(AdminAuthorizationFilter))]
public class CategoriesController(AppDbContext db) : Controller
{
    public IActionResult Index()
    {
        return View(CategoryViewModel());
    }

    public IActionResult AddForm(int? editId)
    {
            CategoryFormModel? formCategory = null;
        if (editId.HasValue)
        {
            Category? category = db.Categories.SingleOrDefault(item => item.CategoryId == editId.Value);
            if (category is null)
            {
                return NotFound();
            }

            formCategory = new CategoryFormModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive == true
            };
        }

        return View(CategoryViewModel(formCategory));
    }

    [HttpPost]
    public IActionResult DeleteCategory(int id)
    {
        Category? category = db.Categories.Find(id);
        if (category is null)
        {
            return NotFound();
        }

        List<ProductCategory> productCategories = db.ProductCategories
            .Where(link => link.CategoryId == id)
            .ToList();
        db.ProductCategories.RemoveRange(productCategories);
        db.Categories.Remove(category);
        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult SaveCategory([Bind(Prefix = "Form")] CategoryFormModel formCategory)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ShowEditor"] = true;
            return View("Index", CategoryViewModel(formCategory));
        }

        DateTime now = DateTime.UtcNow;
        bool isNew = formCategory.CategoryId == 0;
        Category category = isNew ? new Category { CreatedAt = now } : db.Categories.Find(formCategory.CategoryId);
        if (category is null)
        {
            return NotFound();
        }

        if (isNew)
        {
            db.Categories.Add(category);
        }
        category.CategoryName = formCategory.CategoryName;
        category.Description = formCategory.Description;
        category.IsActive = formCategory.IsActive;

        db.SaveChanges();
        TempData["StatusMessage"] = "Category saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult DeactivateCategory(int id)
    {
        Category? category = db.Categories.Find(id);
        if (category is null)
        {
            return NotFound();
        }

        category.IsActive = false;
        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    private CategoryAdminViewModel CategoryViewModel(CategoryFormModel? formCategory = null)
    {
        return new CategoryAdminViewModel
        {
            Categories = db.Categories.AsNoTracking()
                .OrderBy(category => category.CategoryName)
                .ToList(),
            Form = formCategory ?? new()
        };
    }
}
