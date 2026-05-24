using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Services;
using Ursa.Controls;

namespace FlightsBookingX.Views.Admin.Pages;

public partial class CitiesAdminPage : ContentPage
{
    public CitiesAdminPage()
    {
        InitializeComponent();
    }

    private async void Pagination_CurrentPageChanged(object? sender, ValueChangedEventArgs<int> e)
    {
        LoadingContainer.IsLoading = true;
        var dto = await CityService.GetCities(Pagination.CurrentPage ?? 1, Pagination.PageSize);
        await Task.Delay(200);
        LoadingContainer.IsLoading = false;

        TotalCitiesBlock.Text = $"Всего стран: {dto?.TotalCount ?? 0}";

        Pagination.TotalCount = dto?.TotalCount ?? 0;
        CitiesControl.ItemsSource = dto?.CitiesForPage ?? [];
    }
}