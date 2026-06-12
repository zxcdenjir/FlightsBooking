using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls.Notifications;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using FlightsBookingX.Views.Authorization;
using Shared.Dtos;
using Ursa.Controls;

namespace FlightsBookingX.ViewModels;

public partial class EditProfileViewModel(UserDto user) : ObservableValidator
{
    private int Id { get; set; } = user.Id;

    private int RoleId { get; set; } = user.RoleId;

    private UserRoleDto? Role { get; set; } = user.Role;

    [Required(ErrorMessage = "Заполните имя!")]
    [ObservableProperty]
    public partial string FirstName { get; set; } = user.FirstName;

    [Required(ErrorMessage = "Заполните фамилию!")]
    [ObservableProperty]
    public partial string SecondName { get; set; } = user.SecondName;

    [ObservableProperty] public partial string MiddleName { get; set; } = user.MiddleName;

    [Required(ErrorMessage = "Заполните номер телефона!")]
    [Phone(ErrorMessage = "Неверный формат телефона!")]
    [ObservableProperty]
    public partial string PhoneNumber { get; set; } = user.PhoneNumber;

    [Required(ErrorMessage = "Заполните паспортные данные!")]
    [ObservableProperty]
    public partial string PassportData { get; set; } = user.PassportData;

    [Required(ErrorMessage = "Выберите дату рождения!")]
    [ObservableProperty]
    public partial DateOnly DateOfBirth { get; set; } = user.DateOfBirth;

    [Required(ErrorMessage = "Заполните почту!")]
    [EmailAddress(ErrorMessage = "Неверный формат почты!")]
    [ObservableProperty]
    public partial string Email { get; set; } = user.Email;
    
    private string Password { get; set; } = user.Password;

    public string AvatarClasses
    {
        get
        {
            string[] classes =
            [
                "Red",
                "Pink",
                "Violet",
                "Indigo",
                "Blue",
                "LightBlue",
                "Cyan",
                "Teal",
                "Green",
                "LightGreen",
                "Lime",
                "Yellow",
                "Amber",
                "Orange"
            ];
            return classes[(Id - 1) % classes.Length];
        }
    }

    public string AvatarContent => FirstName.ToUpper().First().ToString() + SecondName.ToUpper().First().ToString();

    public bool ValidateAll()
    {
        ValidateAllProperties();
        return !HasErrors;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!ValidateAll())
        {
            AppState.MainView?.ShowToast($"{string.Join("\n", GetErrors())}",
                NotificationType.Warning);

            return;
        }

        var editedUser = new UserDto
        {
            FirstName = FirstName,
            SecondName = SecondName,
            MiddleName = MiddleName,
            PhoneNumber = PhoneNumber,
            PassportData = PassportData,
            DateOfBirth = DateOfBirth,
            Email = Email,
            Password = Password,
            Id = Id,
            Role = Role,
            RoleId = RoleId,
        };

        try
        {
            AppState.MainView?.StartLoading();
            await UserService.UpdateUser(editedUser);
            AppState.MainView?.StopLoading();
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast(ex.Message, NotificationType.Error);
        }
    }

    [RelayCommand]
    private async Task ResetPasswordAsync()
    {
        await AppState.MainView?.Nav.PushAsync(new EnterEmailView())!;
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await AppState.MainView?.Nav.PopAsync()!;
    }
}