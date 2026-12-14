namespace debra_project.Models
{
    public class OrderProduct
    {
        public int OrderProductId { get; set; }
        public int? OrderId { get; set; }
        public int? ProductVariantId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }

        public Order? Order { get; set; }
        public ProductVariant? ProductVariant { get; set; }
    }
}
