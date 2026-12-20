using debra_project.Data;
using debra_project.Models;
using debra_project.ViewModels;
using debra_project.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace debra_project.Controllers;

[AutoValidateAntiforgeryToken]
[TypeFilter(typeof(AdminAuthorizationFilter))]
public class ProductsController(AppDbContext db) : Controller
{
    public IActionResult Index()
    {
        return View(ProductViewModel());
    }

    public IActionResult AddForm(int? editId)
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
                ProductName = product.Name,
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

    [HttpGet]
    public IActionResult ManageVariants(int id)
    {
        Product? product = ProductWithVariants(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(ProductVariantViewModel(product));
    }

    [HttpPost]
    public IActionResult SaveVariant([Bind(Prefix = "Form")] ProductVariantFormModel form)
    {
        Product? product = ProductWithVariants(form.ProductId);
        if (product is null)
        {
            return NotFound();
        }

        if (!db.Colours.Any(colour => colour.ColourId == form.ColourId && colour.IsActive == true))
        {
            ModelState.AddModelError("Form.ColourId", "Choose an active colour.");
        }
        if (!db.Sizes.Any(size => size.SizeId == form.SizeId && size.IsActive == true))
        {
            ModelState.AddModelError("Form.SizeId", "Choose an active size.");
        }
        if (!ModelState.IsValid)
        {
            return View("ManageVariants", ProductVariantViewModel(product, form));
        }

        ProductVariant? variant = form.ProductVariantId == 0
            ? new ProductVariant()
            : db.ProductVariants.SingleOrDefault(item =>
                item.ProductVariantId == form.ProductVariantId && item.ProductId == form.ProductId);
        if (variant is null)
        {
            return NotFound();
        }

        variant.ProductId = form.ProductId;
        variant.ColourId = form.ColourId;
        variant.SizeId = form.SizeId;
        variant.StockQuantity = form.StockQuantity;
        variant.IsActive = form.IsActive;
        if (form.ProductVariantId == 0)
        {
            db.ProductVariants.Add(variant);
        }

        db.SaveChanges();
        TempData["VariantStatusMessage"] = "Inventory variant saved.";
        return RedirectToAction(nameof(ManageVariants), new { id = form.ProductId });
    }

    [HttpPost]
    public IActionResult AddColour(int productId, string? colourName)
    {
        if (!db.Products.Any(product => product.ProductId == productId))
        {
            return NotFound();
        }

        string name = colourName?.Trim() ?? string.Empty;
        if (name.Length == 0 || name.Length > 100)
        {
            TempData["VariantErrorMessage"] = "Enter a colour name (up to 100 characters).";
            return RedirectToAction(nameof(ManageVariants), new { id = productId });
        }
        if (db.Colours.Any(colour => colour.ColourName == name))
        {
            TempData["VariantErrorMessage"] = "That colour already exists.";
            return RedirectToAction(nameof(ManageVariants), new { id = productId });
        }

        db.Colours.Add(new Colour { ColourName = name, IsActive = true });
        db.SaveChanges();
        TempData["VariantStatusMessage"] = "Colour added.";
        return RedirectToAction(nameof(ManageVariants), new { id = productId });
    }

    [HttpPost]
    public IActionResult AddSize(int productId, string? sizeDesignation)
    {
        if (!db.Products.Any(product => product.ProductId == productId))
        {
            return NotFound();
        }

        string designation = sizeDesignation?.Trim() ?? string.Empty;
        if (designation.Length == 0 || designation.Length > 100)
        {
            TempData["VariantErrorMessage"] = "Enter a size (up to 100 characters).";
            return RedirectToAction(nameof(ManageVariants), new { id = productId });
        }
        if (db.Sizes.Any(size => size.SizeDesignation == designation))
        {
            TempData["VariantErrorMessage"] = "That size already exists.";
            return RedirectToAction(nameof(ManageVariants), new { id = productId });
        }

        db.Sizes.Add(new Size { SizeDesignation = designation, IsActive = true });
        db.SaveChanges();
        TempData["VariantStatusMessage"] = "Size added.";
        return RedirectToAction(nameof(ManageVariants), new { id = productId });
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

        product.Name = form.ProductName;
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
                .Include(product => product.Variants)
                .OrderBy(product => product.Name)
                .ToList(),
            Categories = db.Categories
                .OrderBy(category => category.CategoryName)
                .ToList(),
            Form = form ?? new()
        };
    }

    private ProductVariantAdminViewModel ProductVariantViewModel(
        Product product,
        ProductVariantFormModel? form = null)
    {
        return new ProductVariantAdminViewModel
        {
            Product = product,
            Variants = product.Variants.OrderBy(variant => variant.Colour.ColourName)
                .ThenBy(variant => variant.Size.SizeDesignation)
                .ToList(),
            Colours = db.Colours.AsNoTracking()
                .Where(colour => colour.IsActive == true)
                .OrderBy(colour => colour.ColourName)
                .ToList(),
            Sizes = db.Sizes.AsNoTracking()
                .Where(size => size.IsActive == true)
                .OrderBy(size => size.SizeDesignation)
                .ToList(),
            Form = form ?? new ProductVariantFormModel { ProductId = product.ProductId },
            StatusMessage = TempData["VariantStatusMessage"] as string,
            ErrorMessage = TempData["VariantErrorMessage"] as string
        };
    }

    private Product? ProductWithVariants(int id) =>
        db.Products.AsNoTracking()
            .Include(product => product.Variants)
                .ThenInclude(variant => variant.Colour)
            .Include(product => product.Variants)
                .ThenInclude(variant => variant.Size)
            .SingleOrDefault(product => product.ProductId == id);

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
