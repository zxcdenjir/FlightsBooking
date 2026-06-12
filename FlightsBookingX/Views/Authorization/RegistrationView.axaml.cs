using System;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Interactivity;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using FlightsBookingX.ViewModels;
using Shared.Dtos;

namespace FlightsBookingX.Views.Authorization;

public partial class RegistrationView : ContentPage
{
    private readonly WelcomeView _welcomeView = null!;
    
    public RegistrationView()
    {
        InitializeComponent();
        DataContext = new RegistrationViewModel();
    }
    
    public RegistrationView(WelcomeView welcomeView)
    {
        InitializeComponent();
        _welcomeView = welcomeView;
        DataContext = new RegistrationViewModel();
    }

    private void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        _welcomeView.SwitchToLoginView();
    }

    private async void RegisterButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not RegistrationViewModel vm) return;

        if (!vm.ValidateAll())
        {
            AppState.MainView?.ShowToast("Заполните все поля корректно!", NotificationType.Warning);
            return; 
        }
        
        UserDto user = vm.ToDto();

        await NavigationPage.PushAsync(new SendCodeView(user));
        
    }
}