namespace debra_project.Models
{
    public class ProductVariant
    {
        public int ProductVariantId { get; set; }
        public int ProductId { get; set; }
        public int ColourId { get; set; }
        public int SizeId { get; set; }
        public int StockQuantity { get; set; }
        public bool? IsActive { get; set; }

        public Product Product { get; set; } = null!;
        public Colour Colour { get; set; } = null!;
        public Size Size { get; set; } = null!;
        public ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
    }
}
