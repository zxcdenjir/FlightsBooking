using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Services;
using Ursa.Controls;

namespace FlightsBookingX.Views.Admin.Pages;

public partial class AirportsAdminPage : ContentPage
{
    public AirportsAdminPage()
    {
        InitializeComponent();
    }

    private void DeleteAirportButton_OnClick(object? sender, RoutedEventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void EditAirportButton_OnClick(object? sender, RoutedEventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void AddAirportButton_OnClick(object? sender, RoutedEventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private async void Pagination_CurrentPageChanged(object? sender, ValueChangedEventArgs<int> e)
    {
        LoadingContainer.IsLoading = true;
        var dto = await AirportService.GetAirports(Pagination.CurrentPage ?? 1, Pagination.PageSize); 
        await Task.Delay(200);
        LoadingContainer.IsLoading = false;
        
        TotalAirportsBlock.Text = $"Всего аэропортов: {dto?.TotalCount ?? 0}";
        
        Pagination.TotalCount = dto?.TotalCount ?? 0;
        AirportsControl.ItemsSource = dto?.AirportsForPage ?? [];
    }
}