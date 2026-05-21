using System;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using Shared.Dtos;

namespace FlightsBookingX.ViewModels;

public partial class RegistrationViewModel : ObservableValidator
{
    [NotifyDataErrorInfo]
    [ObservableProperty]
    [Required(ErrorMessage = "Заполните имя!")]
    private string _firstName = string.Empty;

    [NotifyDataErrorInfo]
    [ObservableProperty]
    [Required(ErrorMessage = "Заполните фамилию!")]
    private string _secondName = string.Empty;

    [ObservableProperty]
    private string _middleName = string.Empty;

    [NotifyDataErrorInfo]
    [ObservableProperty]
    [Required(ErrorMessage = "Заполните номер телефона!")]
    [Phone(ErrorMessage = "Неверный формат телефона!")]
    private string _phoneNumber = string.Empty;

    [NotifyDataErrorInfo]
    [ObservableProperty]
    [Required(ErrorMessage = "Заполните паспортные данные!")]
    private string _passportData = string.Empty;

    [NotifyDataErrorInfo]
    [ObservableProperty]
    [Required(ErrorMessage = "Выберите дату рождения!")]
    private DateOnly _dateOfBirth = DateOnly.FromDateTime(DateTime.Today);

    [NotifyDataErrorInfo]
    [ObservableProperty]
    [Required(ErrorMessage = "Заполните почту!")]
    [EmailAddress(ErrorMessage = "Неверный формат почты!")]
    private string _email = string.Empty;
    
    [NotifyDataErrorInfo]
    [ObservableProperty]
    [Required(ErrorMessage = "Заполните пароль!")]
    [MinLength(8, ErrorMessage = "Пароль должен быть не менее 8 символов!")]
    private string _password = string.Empty;

    public bool ValidateAll()
    {
        ValidateAllProperties();
        return !HasErrors;
    }

    public UserDto ToDto()
    {
        return new UserDto
        {
            FirstName = FirstName,
            SecondName = SecondName,
            MiddleName = MiddleName,
            PhoneNumber = PhoneNumber,
            PassportData = PassportData,
            DateOfBirth = DateOfBirth,
            Email = Email,
            Password = Password,
            RoleId = 1
        };
    }
}