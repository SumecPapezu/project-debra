using System;

public class OrderItem
{
    public int product_id { get; set; }
    public int order_id { get; set; }
    public int quantity { get; set; }
    public decimal unit_price { get; set; }
    public decimal sale { get; set; }
    public decimal total_price { get; set; }
}
