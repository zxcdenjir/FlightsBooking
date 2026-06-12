using System.Linq;
using Avalonia.Controls;
using Avalonia.VisualTree;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using FlightsBookingX.Views.Admin;
using Ursa.Controls;

namespace FlightsBookingX.Views.Menu;

public partial class DrawerView : UserControl
{
    private StandardDrawerControl? _drawer;

    public DrawerView()
    {
        InitializeComponent();

        if (AppState.CurrentUser?.RoleId == 2) AdminButton.IsVisible = true;

        Avatar.Content = AppState.CurrentUser?.FirstName.ToUpper().First().ToString() +
            AppState.CurrentUser?.SecondName.ToUpper().First().ToString();

        FullNameBlock.Text = AppState.CurrentUser?.FirstName + " " + AppState.CurrentUser?.SecondName;
        EmailBlock.Text = AppState.CurrentUser?.Email;

        Loaded += (_, _) => _drawer = this.FindAncestorOfType<StandardDrawerControl>();
    }

    private async void LogoutButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await AuthService.LogoutAsync();
        AppState.CurrentUser = null!;
        _drawer?.Close();
        AppState.MainView?.ShowWelcome();
    }

    private void ProfileButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        
    }

    private async void MyTicketsButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _drawer?.Close();
        await AppState.MainView?.Nav.PushAsync(new UserTicketsView())!;
    }

    private async void EditProfileButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _drawer?.Close();
        await AppState.MainView?.Nav.PushAsync(new EditProfileView(AppState.CurrentUser!))!;
    }

    private async void AdminButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _drawer?.Close();
        await AppState.MainView?.Nav.PushAsync(new AdminView())!;
    }

    private async void AboutButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _drawer?.Close();
        await AppState.MainView?.Nav.PushAsync(new AboutAppView())!;
    }
}