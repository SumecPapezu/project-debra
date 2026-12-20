using debra_project.Data;
using debra_project.Models;
using debra_project.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace debra_project.Services;

public static class StoreViewModelFactory
{
    public static CartViewModel Cart(AppDbContext db, ISession session, string? errorMessage = null)
    {
        List<CartEntry> cart = SessionStore.GetCart(session);
        if (cart.Count == 0)
        {
            return new CartViewModel { ErrorMessage = errorMessage };
        }

        int[] productIds = cart.Select(item => item.ProductId).Distinct().ToArray();
        Dictionary<int, Product> products = db.Products.AsNoTracking()
            .Where(product => productIds.Contains(product.ProductId))
            .ToDictionary(product => product.ProductId);
        Dictionary<int, int> stock = StockByProduct(db, productIds);

        return new CartViewModel
        {
            ErrorMessage = errorMessage,
            Items = cart.Where(item => products.ContainsKey(item.ProductId))
                .Select(item => new CartItemViewModel
                {
                    Product = products[item.ProductId],
                    Quantity = item.Quantity,
                    StockQuantity = products[item.ProductId].IsActive == true
                        ? stock.GetValueOrDefault(item.ProductId)
                        : 0
                })
                .ToList()
        };
    }

    public static Dictionary<int, int> StockByProduct(AppDbContext db, IEnumerable<int> productIds)
    {
        int[] ids = productIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            return [];
        }

        return db.ProductVariants.AsNoTracking()
            .Where(variant => ids.Contains(variant.ProductId) && variant.IsActive == true)
            .GroupBy(variant => variant.ProductId)
            .Select(group => new { ProductId = group.Key, Stock = group.Sum(variant => variant.StockQuantity) })
            .ToDictionary(item => item.ProductId, item => item.Stock);
    }
}
