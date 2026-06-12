using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using FlightsBookingX.ViewModels;

namespace FlightsBookingX.Views.Authorization;

public partial class ChangePasswordView : ContentPage
{
    private int _userId;

    public ChangePasswordView()
    {
        InitializeComponent();
        DataContext = new ChangePasswordViewModel();
    }

    public ChangePasswordView(int userId)
    {
        InitializeComponent();
        DataContext = new ChangePasswordViewModel();
        _userId = userId;
    }

    private async void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        await Navigation!.PopAsync();
    }

    private async void ConfirmButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not ChangePasswordViewModel model) return;

        if (!model.ValidateAll()) return;

        AppState.MainView?.StartLoading();
        var success = await UserService.ChangePassword(_userId, model.Password!);
        AppState.MainView?.StopLoading();

        if (success) await Navigation!.PopAsync();
    }
}