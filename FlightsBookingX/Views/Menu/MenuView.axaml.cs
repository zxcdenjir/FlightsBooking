using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Core;

namespace FlightsBookingX.Views.Menu;

public partial class MenuView : UserControl
{
    public MenuView()
    {
        InitializeComponent();
        PersonalCabinetBlock.Text = AppState.CurrentUser?.FirstName + " " + AppState.CurrentUser?.SecondName;
    }

    private void LogoutButton_OnClick(object? sender, RoutedEventArgs e)
    {
        AppState.CurrentUser = null!;
        AppState.MainView?.ShowWelcome();
    }

    private void ShowTickets_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }

    private void AdminPanelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }
}