using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FlightsBookingX.ViewModels;
using Shared.Dtos;

namespace FlightsBookingX.Views.Menu;

public partial class EditProfileView : ContentPage
{
    public EditProfileView()
    {
        InitializeComponent();
        DataContext = new EditProfileViewModel(new UserDto
        {
            Id = 1,
            DateOfBirth = DateOnly.FromDateTime(DateTime.Now),
            Email = "test@mail.com",
            FirstName = "Имя",
            MiddleName =  "Отчество",
            PassportData = "1111 123456",
            Password = "12345678",
            PhoneNumber = "8 900 000 00 00",
            SecondName = "Фамилия"
        });
    }

    public EditProfileView(UserDto user)
    {
        InitializeComponent();
        DataContext = new EditProfileViewModel(user);
    }
}