using debra_project.Models;

namespace debra_project.ViewModels
{
    public class CategoryAdminViewModel
    {
        public IReadOnlyList<Category> Categories { get; set; } = [];
        public CategoryFormModel Form { get; set; } = new();
    }
}
