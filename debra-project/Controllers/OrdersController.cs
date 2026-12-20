using debra_project.Data;
using debra_project.ViewModels;
using debra_project.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace debra_project.Controllers;

[TypeFilter(typeof(AdminAuthorizationFilter))]
public class OrdersController(AppDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new OrderAdminViewModel
        {
            Orders = db.Orders.AsNoTracking()
                .Include(order => order.Address)
                .Include(order => order.OrderProducts)
                    .ThenInclude(item => item.ProductVariant)
                        .ThenInclude(variant => variant!.Product)
                .OrderByDescending(order => order.OrderedAt)
                .ToList()
        });
    }
}
