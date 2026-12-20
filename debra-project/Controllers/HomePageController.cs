using debra_project.Data;
using debra_project.Models;
using debra_project.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace debra_project.Controllers;

public class HomePageController(AppDbContext db) : Controller
{
    public IActionResult Index()
    {
        List<Product> products = db.Products.AsNoTracking()
            .Where(product => product.IsActive == true)
            .OrderByDescending(product => product.Rating)
            .ThenBy(product => product.Name)
            .Take(8)
            .ToList();
        return View(new HomePageViewModel
        {
            Products = products.Select(product => new ProductCardViewModel { Product = product }).ToList(),
            Categories = db.Categories.AsNoTracking()
                .Where(category => category.IsActive == true)
                .OrderBy(category => category.CategoryName)
                .ToList()
        });
    }
}
