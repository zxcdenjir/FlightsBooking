using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Ursa.Common;
using Ursa.Controls;
using Ursa.Controls.Options;

namespace FlightsBookingX;

public partial class DrawerButton : UserControl
{
    private Views.Menu.DrawerView _drawerView = new();

    public DrawerButton()
    {
        InitializeComponent();
    }

    private async void OpenDrawerButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var options = new DrawerOptions()
        {
            Position = Position.Right,
            Buttons = DialogButton.None,
            CanLightDismiss = true,
            IsCloseButtonVisible = true,
            Title = "Меню",
            CanResize = false,
        };
        await OverlayDrawer.ShowStandardAsync(control: _drawerView, vm: null, options: options);
    }
}