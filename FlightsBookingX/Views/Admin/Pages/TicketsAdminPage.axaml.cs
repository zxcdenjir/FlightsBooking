using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Services;
using Ursa.Controls;

namespace FlightsBookingX.Views.Admin.Pages;

public partial class TicketsAdminPage : ContentPage
{
    public TicketsAdminPage()
    {
        InitializeComponent();
    }
    
    private void AddTicketButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }

    private void EditTicketButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }

    private void DeleteTicketButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }
    
    private async void Pagination_CurrentPageChanged(object? sender, ValueChangedEventArgs<int> e)
    {
        LoadingContainer.IsLoading = true;
        var dto = await TicketService.GetTickets(Pagination.CurrentPage ?? 1, Pagination.PageSize); 
        await Task.Delay(200);
        LoadingContainer.IsLoading = false;
        
        TotalTicketsBlock.Text = $"Всего билетов: {dto?.TotalCount ?? 0}";
        
        Pagination.TotalCount = dto?.TotalCount ?? 0;
        ItemsControl.ItemsSource = dto?.TicketsForPage ?? [];
    }
}