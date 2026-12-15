using debra_project.Data;
using debra_project.Models;
using debra_project.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace debra_project.Controllers;

[AutoValidateAntiforgeryToken]
public class ProductsController(AppDbContext db) : Controller
{
    public IActionResult Index(int? editId)
    {
        ProductFormModel? form = null;
        if (editId.HasValue)
        {
            Product? product = db.Products.AsNoTracking()
                .Include(item => item.ProductCategories)
                .SingleOrDefault(item => item.ProductId == editId.Value);
            if (product is null)
            {
                return NotFound();
            }

            form = new ProductFormModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                Rating = product.Rating,
                ImageUrl = product.ImageUrl,
                IsActive = product.IsActive == true,
                SelectedCategoryIds = product.ProductCategories.Select(link => link.CategoryId).ToList()
            };
        }

        return View(ProductViewModel(form));
    }

    public IActionResult AddForm()
    {
        return PartialView("addForm", ProductViewModel());
    }

    [HttpPost]
    public IActionResult SaveProduct([Bind(Prefix = "Form")] ProductFormModel form)
    {
        string rawPrice = Request.Form["Form.Price"].ToString();
        if (decimal.TryParse(rawPrice, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal price)
            && price >= 0
            && price <= 99999999.99m)
        {
            form.Price = price;
        }
        else
        {
            ModelState.AddModelError("Form.Price", "Enter a valid price between 0 and 99,999,999.99.");
        }

        int[] categoryIds = form.SelectedCategoryIds.Distinct().ToArray();
        if (categoryIds.Length > 0 &&
            db.Categories.Count(category => categoryIds.Contains(category.CategoryId)) != categoryIds.Length)
        {
            ModelState.AddModelError("Form.SelectedCategoryIds", "One or more selected categories do not exist.");
        }

        if (!ModelState.IsValid)
        {
            ViewData["ShowEditor"] = true;
            return View("Index", ProductViewModel(form));
        }

        DateTime now = DateTime.UtcNow;

        bool isNew = form.ProductId == 0;

        Product? product = isNew
            ? new Product { CreatedAt = now }
            : db.Products.Include(item => item.ProductCategories)
                .SingleOrDefault(item => item.ProductId == form.ProductId);
        if (product is null)
        {
            return NotFound();
        }

        if (isNew)
        {
            db.Products.Add(product);
        }

        product.ProductName = form.ProductName;
        product.Description = form.Description;
        product.Price = form.Price;
        product.Rating = form.Rating;
        product.ImageUrl = form.ImageUrl;
        product.IsActive = form.IsActive;
        UpdateProductCategories(product, categoryIds);

        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult DeactivateProduct(int id)
    {
        Product? product = db.Products.Find(id);
        if (product is null)
        {
            return NotFound();
        }

        product.IsActive = false;
        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    private ProductAdminViewModel ProductViewModel(ProductFormModel? form = null)
    {
        return new ProductAdminViewModel
        {
            Products = db.Products
                .Include(product => product.ProductCategories)
                .ThenInclude(link => link.Category)
                .OrderBy(product => product.ProductName)
                .ToList(),
            Categories = db.Categories
                .OrderBy(category => category.CategoryName)
                .ToList(),
            Form = form ?? new()
        };
    }

    private void UpdateProductCategories(Product product, int[] categoryIds)
    {
        HashSet<int> currentIds = product.ProductCategories.Select(link => link.CategoryId).ToHashSet();
        foreach (ProductCategory link in product.ProductCategories.Where(link => !categoryIds.Contains(link.CategoryId)).ToArray())
        {
            db.ProductCategories.Remove(link);
            product.ProductCategories.Remove(link);
        }

        foreach (int id in categoryIds.Where(id => !currentIds.Contains(id)))
        {
            db.ProductCategories.Add(new ProductCategory
            {
                ProductId = product.ProductId,
                Product = product,
                CategoryId = id
            });
        }
    }
}
