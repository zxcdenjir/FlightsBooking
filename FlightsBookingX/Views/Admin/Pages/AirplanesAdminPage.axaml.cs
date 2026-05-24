using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Services;
using Ursa.Controls;

namespace FlightsBookingX.Views.Admin.Pages;

public partial class AirplanesAdminPage : ContentPage
{
    public AirplanesAdminPage()
    {
        InitializeComponent();
    }

    private void DeleteAircraftButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }

    private void EditAircraftButton_OnClick(object? sender, RoutedEventArgs e)
    {
         
    }

    private void AddAircraftButton_OnClick(object? sender, RoutedEventArgs e)
    {
      
    }
    
    private async void Pagination_CurrentPageChanged(object? sender, ValueChangedEventArgs<int> e)
    {
        LoadingContainer.IsLoading = true;
        var dto = await AircraftService.GetAircrafts(Pagination.CurrentPage ?? 1, Pagination.PageSize); 
        await Task.Delay(200);
        LoadingContainer.IsLoading = false;
        
        TotalAircraftsBlock.Text = $"Всего самолетов: {dto?.TotalCount ?? 0}";
        
        Pagination.TotalCount = dto?.TotalCount ?? 0;
        AircraftsControl.ItemsSource = dto?.AircraftsForPage ?? [];
    }
}