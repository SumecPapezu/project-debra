namespace debra_project.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public bool? IsActive { get; set; }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
