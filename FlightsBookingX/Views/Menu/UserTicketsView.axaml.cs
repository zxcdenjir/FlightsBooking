using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using System.Threading.Tasks;

namespace FlightsBookingX;

public partial class UserTicketsView : ContentPage
{
    public UserTicketsView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var tickets = await UserService.GetMyTickets();
        TicketsControl.ItemsSource = tickets;
    }

    private void DeleteTicketButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}