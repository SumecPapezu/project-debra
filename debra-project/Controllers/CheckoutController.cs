using debra_project.Data;
using debra_project.Models;
using debra_project.Services;
using debra_project.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace debra_project.Controllers;

[AutoValidateAntiforgeryToken]
public class CheckoutController(AppDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Customer()
    {
        if (EnsureCart() is IActionResult redirect)
        {
            return redirect;
        }

        return View(CheckoutPageViewModel());
    }

    [HttpPost]
    public IActionResult Customer([Bind(Prefix = "Draft.Customer")] CheckoutCustomerForm form)
    {
        if (EnsureCart() is IActionResult redirect)
        {
            return redirect;
        }

        CheckoutDraft draft = SessionStore.GetCheckout(HttpContext.Session) ?? new();
        draft.Customer = form;
        if (!ModelState.IsValid)
        {
            return View(CheckoutPageViewModel(draft));
        }

        SessionStore.SaveCheckout(HttpContext.Session, draft);
        return RedirectToAction(nameof(Shipping));
    }

    [HttpGet]
    public IActionResult Shipping()
    {
        if (EnsureCheckout() is IActionResult redirect)
        {
            return redirect;
        }

        return View(CheckoutPageViewModel());
    }

    [HttpPost]
    public IActionResult Shipping(string? shippingMethod)
    {
        if (EnsureCheckout() is IActionResult redirect)
        {
            return redirect;
        }

        if (shippingMethod != "Standard")
        {
            ModelState.AddModelError(nameof(shippingMethod), "Choose a valid shipping method.");
            return View(CheckoutPageViewModel());
        }

        CheckoutDraft draft = SessionStore.GetCheckout(HttpContext.Session)!;
        draft.ShippingMethod = shippingMethod;
        SessionStore.SaveCheckout(HttpContext.Session, draft);
        return RedirectToAction(nameof(Payment));
    }

    [HttpGet]
    public IActionResult Payment()
    {
        if (EnsureCheckout() is IActionResult redirect)
        {
            return redirect;
        }

        return View(CheckoutPageViewModel());
    }

    [HttpPost]
    public IActionResult PlaceOrder()
    {
        CheckoutDraft? checkout = SessionStore.GetCheckout(HttpContext.Session);
        List<CartEntry> cart = SessionStore.GetCart(HttpContext.Session);
        if (checkout is null || cart.Count == 0)
        {
            return RedirectToAction(nameof(Customer));
        }

        try
        {
            int orderId = CreateOrder(checkout, cart);
            SessionStore.ClearCart(HttpContext.Session);
            SessionStore.ClearCheckout(HttpContext.Session);
            return RedirectToAction(nameof(Complete), new { id = orderId });
        }
        catch (InsufficientStockException)
        {
            TempData["CartError"] = "Stock changed while you were checking out. Review your cart and try again.";
            return RedirectToAction("Index", "Cart");
        }
    }

    [HttpGet]
    public IActionResult Complete(int id)
    {
        Order? order = db.Orders.AsNoTracking()
            .Include(item => item.Address)
            .Include(item => item.OrderProducts)
                .ThenInclude(item => item.ProductVariant)
                    .ThenInclude(item => item!.Product)
            .SingleOrDefault(item => item.OrderId == id);
        return order is null
            ? NotFound()
            : View(new OrderConfirmationViewModel { Order = order });
    }

    private IActionResult? EnsureCart()
    {
        return SessionStore.GetCart(HttpContext.Session).Count == 0
            ? RedirectToAction("Index", "Cart")
            : null;
    }

    private IActionResult? EnsureCheckout()
    {
        IActionResult? cartRedirect = EnsureCart();
        if (cartRedirect is not null)
        {
            return cartRedirect;
        }

        return SessionStore.GetCheckout(HttpContext.Session) is null
            ? RedirectToAction(nameof(Customer))
            : null;
    }

    private CheckoutPageViewModel CheckoutPageViewModel(CheckoutDraft? draft = null)
    {
        return new CheckoutPageViewModel
        {
            Draft = draft ?? SessionStore.GetCheckout(HttpContext.Session) ?? new(),
            Cart = StoreViewModelFactory.Cart(db, HttpContext.Session)
        };
    }

    private int CreateOrder(CheckoutDraft checkout, List<CartEntry> cart)
    {
        using var transaction = db.Database.BeginTransaction();
        DateTime now = DateTime.UtcNow;
        CheckoutCustomerForm customer = checkout.Customer;
        string recipient = string.Join(" ", new[] { customer.FirstName, customer.LastName }
            .Where(part => !string.IsNullOrWhiteSpace(part))).Trim();
        string street = string.IsNullOrWhiteSpace(customer.Apartment)
            ? customer.Street
            : $"{customer.Street}, {customer.Apartment}";
        Address address = new()
        {
            RecipientName = recipient,
            Street = street,
            City = customer.City,
            Country = customer.Country,
            Zip = customer.Zip,
            IsActive = true,
            CreatedAt = now
        };
        db.Addresses.Add(address);
        db.SaveChanges();

        int[] productIds = cart.Select(item => item.ProductId).Distinct().ToArray();
        Dictionary<int, Product> products = db.Products.AsNoTracking()
            .Where(product => productIds.Contains(product.ProductId) && product.IsActive == true)
            .ToDictionary(product => product.ProductId);
        if (products.Count != productIds.Length)
        {
            throw new InsufficientStockException();
        }

        decimal subtotal = cart.Sum(item => products[item.ProductId].Price * item.Quantity);
        Order order = new()
        {
            AddressId = address.AddressId,
            ContactEmail = customer.Email,
            TotalPrice = subtotal + ShopControllerDefaults.ShippingCost,
            Discount = 0,
            OrderedAt = now,
            CreatedAt = now,
            Status = "Pending - Cash on delivery"
        };
        db.Orders.Add(order);
        db.SaveChanges();

        foreach (CartEntry item in cart)
        {
            int remaining = item.Quantity;
            var variants = db.ProductVariants.AsNoTracking()
                .Where(variant => variant.ProductId == item.ProductId &&
                    variant.IsActive == true &&
                    variant.StockQuantity > 0)
                .OrderBy(variant => variant.ProductVariantId)
                .Select(variant => new { variant.ProductVariantId, variant.StockQuantity })
                .ToList();

            foreach (var variant in variants)
            {
                int quantity = Math.Min(remaining, variant.StockQuantity);
                if (quantity == 0)
                {
                    continue;
                }

                int updated = db.ProductVariants
                    .Where(current => current.ProductVariantId == variant.ProductVariantId &&
                        current.IsActive == true &&
                        current.StockQuantity >= quantity)
                    .ExecuteUpdate(setters => setters
                        .SetProperty(current => current.StockQuantity, current => current.StockQuantity - quantity));
                if (updated != 1)
                {
                    throw new InsufficientStockException();
                }

                order.OrderProducts.Add(new OrderProduct
                {
                    ProductVariantId = variant.ProductVariantId,
                    Quantity = quantity,
                    Price = products[item.ProductId].Price,
                    Discount = 0
                });
                remaining -= quantity;
                if (remaining == 0)
                {
                    break;
                }
            }

            if (remaining > 0)
            {
                throw new InsufficientStockException();
            }
        }

        db.SaveChanges();
        transaction.Commit();
        return order.OrderId;
    }

    private sealed class InsufficientStockException : Exception
    {
    }
}
