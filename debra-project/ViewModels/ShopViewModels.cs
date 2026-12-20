using System.ComponentModel.DataAnnotations;
using System.Globalization;
using debra_project.Models;

namespace debra_project.ViewModels;

public class ProductCardViewModel
{
    public Product Product { get; set; } = null!;
}

public class ShopIndexViewModel
{
    public IReadOnlyList<ProductCardViewModel> Products { get; set; } = [];
    public IReadOnlyList<Category> Categories { get; set; } = [];
    public int? SelectedCategoryId { get; set; }
    public string? Search { get; set; }
}

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public int StockQuantity { get; set; }
}

public class CartEntry
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CartQuantityInput
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CartQuantitiesForm
{
    public List<CartQuantityInput> Items { get; set; } = [];
}

public class CartItemViewModel
{
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }
    public decimal LineTotal => Product.Price * Quantity;
    public bool IsAvailable => StockQuantity > 0;
}

public class CartViewModel
{
    public IReadOnlyList<CartItemViewModel> Items { get; set; } = [];
    public decimal Subtotal => Items.Sum(item => item.LineTotal);
    public decimal ShippingCost { get; set; } = ShopControllerDefaults.ShippingCost;
    public decimal Total => Subtotal + ShippingCost;
    public string? ErrorMessage { get; set; }
    public bool CanCheckout => Items.Count > 0 && Items.All(item => item.IsAvailable && item.Quantity <= item.StockQuantity);
}

public static class ShopControllerDefaults
{
    public const decimal ShippingCost = 0.24m;
}

public static class StoreFormatting
{
    public static string Currency(decimal value) => value.ToString("$0.00", CultureInfo.InvariantCulture);
}

public class CheckoutCustomerForm
{
    [Required, EmailAddress, StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [StringLength(100)]
    public string? FirstName { get; set; }

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string Street { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Apartment { get; set; }

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; set; } = "Czechia";

    [Required, StringLength(30)]
    public string Zip { get; set; } = string.Empty;
}

public class CheckoutDraft
{
    public CheckoutCustomerForm Customer { get; set; } = new();
    public string ShippingMethod { get; set; } = "Standard";
}

public class CheckoutPageViewModel
{
    public CheckoutDraft Draft { get; set; } = new();
    public CartViewModel Cart { get; set; } = new();
}

public class OrderAdminViewModel
{
    public IReadOnlyList<Order> Orders { get; set; } = [];
}

public class ProductVariantFormModel
{
    public int ProductVariantId { get; set; }
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int ColourId { get; set; }

    [Range(1, int.MaxValue)]
    public int SizeId { get; set; }

    [Range(0, 10000000)]
    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;
}

public class ProductVariantAdminViewModel
{
    public Product Product { get; set; } = null!;
    public IReadOnlyList<ProductVariant> Variants { get; set; } = [];
    public IReadOnlyList<Colour> Colours { get; set; } = [];
    public IReadOnlyList<Size> Sizes { get; set; } = [];
    public ProductVariantFormModel Form { get; set; } = new();
    public string? StatusMessage { get; set; }
    public string? ErrorMessage { get; set; }
}
