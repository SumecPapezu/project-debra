using debra_project.Data;
using debra_project.Models;
using debra_project.Services;
using debra_project.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace debra_project.Controllers;

[AutoValidateAntiforgeryToken]
public class ShopController(AppDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Index(int? categoryId, string? search)
    {
        IQueryable<Product> query = db.Products.AsNoTracking()
            .Where(product => product.IsActive == true)
            .Include(product => product.ProductCategories)
            .ThenInclude(link => link.Category);

        if (categoryId.HasValue)
        {
            query = query.Where(product => product.ProductCategories
                .Any(link => link.CategoryId == categoryId.Value && link.Category.IsActive == true));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim();
            query = query.Where(product => product.Name.Contains(term) || product.Description.Contains(term));
        }

        List<Product> products = query.OrderBy(product => product.Name).ToList();
        return View(new ShopIndexViewModel
        {
            Products = products.Select(product => new ProductCardViewModel { Product = product }).ToList(),
            Categories = db.Categories.AsNoTracking()
                .Where(category => category.IsActive == true)
                .OrderBy(category => category.CategoryName)
                .ToList(),
            SelectedCategoryId = categoryId,
            Search = search
        });
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        Product? product = db.Products.AsNoTracking()
            .Include(item => item.ProductCategories)
            .ThenInclude(link => link.Category)
            .SingleOrDefault(item => item.ProductId == id && item.IsActive == true);
        if (product is null)
        {
            return NotFound();
        }

        int stock = StoreViewModelFactory.StockByProduct(db, [id]).GetValueOrDefault(id);

        return View(new ProductDetailsViewModel { Product = product, StockQuantity = stock });
    }

    [HttpPost]
    public IActionResult AddToCart(int id, int quantity = 1)
    {
        if (quantity < 1)
        {
            TempData["CartError"] = "Choose a quantity of at least one.";
            return RedirectToAction(nameof(Details), new { id });
        }

        Product? product = db.Products.AsNoTracking()
            .SingleOrDefault(item => item.ProductId == id && item.IsActive == true);
        if (product is null)
        {
            return NotFound();
        }

        int stock = StoreViewModelFactory.StockByProduct(db, [id]).GetValueOrDefault(id);
        List<CartEntry> cart = SessionStore.GetCart(HttpContext.Session);
        CartEntry? existing = cart.SingleOrDefault(item => item.ProductId == id);
        if (stock == 0 || quantity + (existing?.Quantity ?? 0) > stock)
        {
            TempData["CartError"] = stock == 0
                ? "This product is currently out of stock."
                : $"Only {stock} item(s) are currently available.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (existing is null)
        {
            cart.Add(new CartEntry { ProductId = id, Quantity = quantity });
        }
        else
        {
            existing.Quantity += quantity;
        }

        SessionStore.SaveCart(HttpContext.Session, cart);
        return RedirectToAction("Index", "Cart");
    }
}
