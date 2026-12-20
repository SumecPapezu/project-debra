using System.ComponentModel.DataAnnotations;

namespace debra_project.ViewModels;

public class LoginViewModel
{
    [Required, StringLength(255)]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
