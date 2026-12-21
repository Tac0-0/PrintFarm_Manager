using System.ComponentModel.DataAnnotations;

namespace PrintFarm_Manager.ViewModels.User;

public class LoginViewModel
{
    [Required(ErrorMessage = "Въведете потребителско име.")]
    [Display(Name = "Потребителско име")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете парола.")]
    [DataType(DataType.Password)]
    [Display(Name = "Парола")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Запомни ме")]
    public bool RememberMe { get; set; }
}
