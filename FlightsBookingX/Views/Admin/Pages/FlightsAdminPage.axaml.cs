using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Services;
using Ursa.Controls;

namespace FlightsBookingX.Views.Admin.Pages;

public partial class FlightsAdminPage : ContentPage
{
    public FlightsAdminPage()
    {
        InitializeComponent();
    }

    private async void Pagination_CurrentPageChanged(object? sender, ValueChangedEventArgs<int> e)
    {
        LoadingContainer.IsLoading = true;
        var dto = await MenuService.GetFlights(Pagination.CurrentPage ?? 1, Pagination.PageSize, 0); 
        await Task.Delay(200);
        LoadingContainer.IsLoading = false;
        
        TotalFlightsBlock.Text = $"Всего рейсов: {dto?.TotalCount ?? 0}";
        
        Pagination.TotalCount = dto?.TotalCount ?? 0;
        FlightsControl.ItemsSource = dto?.FlightsForPage ?? [];
    }
}