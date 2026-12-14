using System.ComponentModel.DataAnnotations;

namespace debra_project.ViewModels
{
    public class CategoryFormModel
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(255)]
        public string CategoryName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
