using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using FlightsBookingX.Views.Menu;
using System.Linq;
using Ursa.Controls;

namespace FlightsBookingX;

public partial class DrawerView : UserControl
{
    private static readonly string[] AvatarClasses =
    [
        "Red",
        "Pink",
        "Purple",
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

    public DrawerView()
    {
        InitializeComponent();

        if (AppState.CurrentUser?.RoleId == 2) AdminButton.IsVisible = true;

        Avatar.Content = AppState.CurrentUser?.FirstName.ToUpper().First().ToString() +
            AppState.CurrentUser?.SecondName.ToUpper().First().ToString();

        Avatar.Classes.Clear();
        Avatar.Classes.Add(GetAvatarClass(AppState.CurrentUser?.Id ?? 5));

        FullNameBlock.Text = AppState.CurrentUser?.FirstName + " " + AppState.CurrentUser?.SecondName;
        EmailBlock.Text = AppState.CurrentUser?.Email;
    }

    public static string GetAvatarClass(int userId)
    {
        return AvatarClasses[(userId - 1) % AvatarClasses.Length];
    }

    private async void LogoutButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await AuthService.LogoutAsync();
        AppState.CurrentUser = null!;
        var drawer = this.FindAncestorOfType<StandardDrawerControl>();
        drawer?.Close();
        AppState.MainView?.ShowWelcome();
    }

    private void ProfileButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }

    private void MyTicketsButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }

    private void EditProfileButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }

    private void AdminButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }

    private void AboutButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}