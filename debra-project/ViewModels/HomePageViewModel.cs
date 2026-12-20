namespace debra_project.ViewModels;

public class HomePageViewModel
{
    public IReadOnlyList<ProductCardViewModel> Products { get; set; } = [];
    public IReadOnlyList<Models.Category> Categories { get; set; } = [];
}
