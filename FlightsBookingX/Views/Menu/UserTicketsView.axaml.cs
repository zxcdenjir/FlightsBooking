using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using FlightsBookingX.Services;

namespace FlightsBookingX.Views.Menu;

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
        //TicketsControl.ItemsSource = tickets;
        
        if (tickets == null ) return;

        List<TicketView> ticketViews = [];
        
        foreach (var ticket in tickets)
        {
            ticketViews.Add(new TicketView(ticket));
        }
        
        Carousel.ItemsSource = ticketViews;
    }

    private void DeleteTicketButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}