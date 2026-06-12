using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Core;
using FlightsBookingX.ViewModels;

namespace FlightsBookingX.Views.Authorization;

public partial class EnterEmailView : ContentPage
{
    public EnterEmailView()
    {
        InitializeComponent();
        DataContext = new EnterEmailViewModel();
    }

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Navigation!.PopAsync();
    }

    private void ContinueButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not EnterEmailViewModel vm) return;

        if (!vm.ValidateAll())
        {
            AppState.MainView?.ShowToast("Заполните поле корректно!", NotificationType.Warning);
            return;
        }

        Navigation!.ReplaceAsync(new SendCodeView(vm.Email!));
    }
}