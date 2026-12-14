using System.ComponentModel.DataAnnotations;

namespace debra_project.ViewModels
{
    public class ProductFormModel
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(255)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Range(0, 99999999.99)]
        public decimal Price { get; set; }

        [Range(0, 5)]
        public int Rating { get; set; }

        [StringLength(2048)]
        [Url]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
        public List<int> SelectedCategoryIds { get; set; } = [];
    }
}
