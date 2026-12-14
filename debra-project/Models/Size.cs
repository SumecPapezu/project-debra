namespace debra_project.Models
{
    public class Size
    {
        public int SizeId { get; set; }
        public string SizeDesignation { get; set; } = string.Empty;
        public bool? IsActive { get; set; }

        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}
