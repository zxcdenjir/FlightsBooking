using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FlightsBookingX.ViewModels;

public partial class ChangePasswordViewModel : ObservableValidator
{
    
    [Required(ErrorMessage = "Заполните поле")]
    [MinLength(8, ErrorMessage = "Минимальная длина 8 символов")]
    [ObservableProperty]
    public partial string? Password { get; set; }
    
    [ObservableProperty]
    [Required(ErrorMessage = "Заполните поле")]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    public partial string? PasswordConfirm { get; set; }

    public bool ValidateAll()
    {
        ValidateAllProperties();
        return !HasErrors;
    }
}