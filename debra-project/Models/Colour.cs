namespace debra_project.Models
{
    public class Colour
    {
        public int ColourId { get; set; }
        public string ColourName { get; set; } = string.Empty;
        public bool? IsActive { get; set; }

        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}
