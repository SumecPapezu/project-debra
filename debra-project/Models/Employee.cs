namespace debra_project.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime HiredAt { get; set; }
        public string? Notes { get; set; }
        public bool? IsActive { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int? RoleId { get; set; }

        public Role? Role { get; set; }
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
