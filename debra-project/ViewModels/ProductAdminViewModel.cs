using debra_project.Models;

namespace debra_project.ViewModels
{
    public class ProductAdminViewModel
    {
        public IReadOnlyList<Product> Products { get; set; } = [];
        public IReadOnlyList<Category> Categories { get; set; } = [];
        public ProductFormModel Form { get; set; } = new();
    }
}
