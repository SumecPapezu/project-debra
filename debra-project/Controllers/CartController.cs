using debra_project.Data;
using debra_project.Services;
using debra_project.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace debra_project.Controllers;

[AutoValidateAntiforgeryToken]
public class CartController(AppDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(StoreViewModelFactory.Cart(db, HttpContext.Session, TempData["CartError"] as string));
    }

    [HttpPost]
    public IActionResult Update(CartQuantitiesForm form)
    {
        List<CartEntry> cart = SessionStore.GetCart(HttpContext.Session);
        Dictionary<int, int> quantities = form.Items
            .GroupBy(item => item.ProductId)
            .ToDictionary(group => group.Key, group => group.Last().Quantity);
        Dictionary<int, int> stocks = StoreViewModelFactory.StockByProduct(db, cart.Select(item => item.ProductId));

        foreach (CartEntry entry in cart)
        {
            if (!quantities.TryGetValue(entry.ProductId, out int quantity) ||
                quantity < 1 ||
                !stocks.TryGetValue(entry.ProductId, out int stock) ||
                quantity > stock)
            {
                return View("Index", StoreViewModelFactory.Cart(db, HttpContext.Session,
                    "One or more quantities exceed the available stock. Review the cart and try again."));
            }
        }

        foreach (CartEntry entry in cart)
        {
            entry.Quantity = quantities[entry.ProductId];
        }

        SessionStore.SaveCart(HttpContext.Session, cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int id)
    {
        List<CartEntry> cart = SessionStore.GetCart(HttpContext.Session);
        cart.RemoveAll(item => item.ProductId == id);
        SessionStore.SaveCart(HttpContext.Session, cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Clear()
    {
        SessionStore.ClearCart(HttpContext.Session);
        return RedirectToAction(nameof(Index));
    }

}
