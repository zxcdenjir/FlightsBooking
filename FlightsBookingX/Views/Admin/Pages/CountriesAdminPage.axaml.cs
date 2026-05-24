using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Services;
using Ursa.Controls;

namespace FlightsBookingX.Views.Admin.Pages;

public partial class CountriesAdminPage : ContentPage
{
    public CountriesAdminPage()
    {
        InitializeComponent();
    }

    private async void Pagination_CurrentPageChanged(object? sender, ValueChangedEventArgs<int> e)
    {
        LoadingContainer.IsLoading = true;
        var dto = await CountryService.GetCountries(Pagination.CurrentPage ?? 1, Pagination.PageSize); 
        await Task.Delay(200);
        LoadingContainer.IsLoading = false;
        
        TotalCountriesBlock.Text = $"Всего стран: {dto?.TotalCount ?? 0}";
        
        Pagination.TotalCount = dto?.TotalCount ?? 0;
        CountriesControl.ItemsSource = dto?.CountriesForPage ?? [];
    }
}