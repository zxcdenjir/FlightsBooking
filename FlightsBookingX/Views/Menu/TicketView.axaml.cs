using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using Shared.Dtos;

namespace FlightsBookingX.Views.Menu;

public partial class TicketView : UserControl
{
    public TicketView()
    {
        InitializeComponent();
    }

    public TicketView(TicketDto ticket)
    {
        InitializeComponent();
        DataContext = ticket;
    }

    private async void DeleteTicketButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if ((sender as Button)!.DataContext is not TicketDto ticket) return;

        await TicketService.DeleteTicket(ticket.Id);

        await AppState.MainView?.Nav.ReplaceAsync(new UserTicketsView())!;
    }
}