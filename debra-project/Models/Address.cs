namespace debra_project.Models
{
    public class Address
    {
        public int AddressId { get; set; }
        public int? UserId { get; set; }
        public int? EmployeeId { get; set; }
        public string RecipientName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public User? User { get; set; }
        public Employee? Employee { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
