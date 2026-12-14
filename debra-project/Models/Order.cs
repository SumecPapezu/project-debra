namespace debra_project.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int AddressId { get; set; }
        public int? UserId { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal Discount { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public DateTime OrderedAt { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? DeliveredAt { get; set; }

        public Address Address { get; set; } = null!;
        public User? User { get; set; }
        public ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
    }
}
