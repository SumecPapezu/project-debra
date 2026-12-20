using debra_project.Models;

namespace debra_project.ViewModels;

public class OrderConfirmationViewModel
{
    public Order Order { get; set; } = null!;
    public decimal Subtotal => Order.OrderProducts.Sum(item => item.Price * item.Quantity);
    public decimal ShippingCost => Order.TotalPrice - Subtotal;
}
