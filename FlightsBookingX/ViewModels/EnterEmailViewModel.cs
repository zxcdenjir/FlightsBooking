using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FlightsBookingX.ViewModels;

public partial class EnterEmailViewModel : ObservableValidator
{
    [ObservableProperty]
    [Required(ErrorMessage = "Заполните поле")]
    [EmailAddress(ErrorMessage = "Неверный формат")]
    public partial string? Email { get; set; } = string.Empty;
    
    public bool ValidateAll()
    {
        ValidateAllProperties();
        return !HasErrors;
    }
}