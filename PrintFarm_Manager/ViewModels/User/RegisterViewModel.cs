using System.ComponentModel.DataAnnotations;

namespace PrintFarm_Manager.ViewModels.User;

public class RegisterViewModel
{
    [Required, StringLength(100), Display(Name = "Име")]
    public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(100), Display(Name = "Фамилия")]
    public string LastName { get; set; } = string.Empty;
    [Required, StringLength(256), Display(Name = "Потребителско име")]
    public string Username { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(256), Display(Name = "Имейл")]
    public string Email { get; set; } = string.Empty;
    [Phone, Display(Name = "Телефон")]
    public string? PhoneNumber { get; set; }
    [Required, DataType(DataType.Password), Display(Name = "Парола")]
    public string Password { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Повтори паролата")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
