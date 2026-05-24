using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.ComponentModel;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using FlightsBookingX.ViewModels;
using Semi.Avalonia.Tokens.Palette;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Ursa.Common;
using Ursa.Controls;
using Ursa.Controls.Options;

namespace FlightsBookingX.Views.Menu;

public partial class MenuView : ContentPage
{
    private List<FlightDto> _flightsOnPage = [];
    private bool _isSearching = false;
    private DrawerView _drawerView = new();

    public MenuView()
    {
        InitializeComponent();
        DataContext = new MenuViewModel();
        FlightsItemsControl.ItemsSource = _flightsOnPage;
        
        Loaded += async (_, _) => await LoadAsync();
    }
    
    private async Task LoadAsync()
    {
        var airports = await MenuService.GetAirports();

        FromBox.ItemsSource = airports;
        ToBox.ItemsSource = airports;
    }

    private async void LogoutButton_OnClick(object? sender, RoutedEventArgs e)
    {
        await AuthService.LogoutAsync();
        AppState.CurrentUser = null!;
        AppState.MainView?.ShowWelcome();
    }

    private async void ResetFiltersButton_OnClick(object? sender, RoutedEventArgs e)
    {
        _isSearching = false;
        ResetFiltersPanel.IsVisible = false;

        FlightsPagination.CurrentPage = 1;

        (DataContext as MenuViewModel)!.IsFlightsLoading = true;
        await LoadFlightsAsync();
        (DataContext as MenuViewModel)!.IsFlightsLoading = false;


        FromBox.Text = string.Empty;
        ToBox.Text = string.Empty;
    }

    private async Task LoadFlightsAsync()
    {
        FlightsForPageDto? allFlightsDto = await MenuService.GetFlights((int)FlightsPagination.CurrentPage!, FlightsPagination.PageSize, SortingBox.SelectedIndex);

        await Task.Delay(200);

        _flightsOnPage = allFlightsDto?.FlightsForPage ?? [];
        FlightsPagination.TotalCount = allFlightsDto?.TotalCount ?? 0;

        FlightsItemsControl.ItemsSource = allFlightsDto?.FlightsForPage;        

        if (allFlightsDto?.FlightsForPage.Count == 0)
        {
            ResetFiltersPanel.IsVisible = true;
        }
        else
        {
            ResetFiltersPanel.IsVisible = false;
        }

    }

    private async Task SearchFlightsAsync(int fromAirportId, int toAirportId)
    {
        _isSearching = true;

        var flights = await MenuService.SearchFlights(fromAirportId, toAirportId, (int)FlightsPagination.CurrentPage!, FlightsPagination.PageSize, SortingBox.SelectedIndex);

        await Task.Delay(200);

        FlightsItemsControl.ItemsSource = flights?.FlightsForPage ?? [];
        FlightsPagination.TotalCount = flights?.TotalCount ?? 0;

        if ((flights?.FlightsForPage ?? []).Count == 0)
        {
            ResetFiltersPanel.IsVisible = true;
        }
        else
        {
            ResetFiltersPanel.IsVisible = false;
        }
    }

    private async void SearchButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var fromAirport = FromBox.SelectedItem as AirportDto;
        var toAirport = ToBox.SelectedItem as AirportDto;

        if (fromAirport == null || toAirport == null)
        {
            AppState.MainView?.ShowToast("Необходимо указать место отправления и прибытия", NotificationType.Warning);
            return;
        }
        if (fromAirport.Id == toAirport.Id)
        {
            AppState.MainView?.ShowToast("Аэропорты отправления и прибытия не могут совпадать", NotificationType.Warning);
            return;
        }

        FlightsPagination.CurrentPage = 1;

        (DataContext as MenuViewModel)!.IsFlightsLoading = true;
        await SearchFlightsAsync(fromAirport.Id, toAirport.Id);
        (DataContext as MenuViewModel)!.IsFlightsLoading = false;
    }

    private void BuyButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var flight = ((sender as Button)!.DataContext as FlightDto)!;
        AppState.MainView?.ShowSeatSelection(flight);
    }

    private async void FlightsPagination_CurrentPageChanged(object? sender, Ursa.Controls.ValueChangedEventArgs<int> e)
    {
        FlightsScrollViewer.ScrollToHome();
        if (_isSearching)
        {
            var fromAirport = FromBox.SelectedItem as AirportDto;
            var toAirport = ToBox.SelectedItem as AirportDto;

            if (fromAirport == null || toAirport == null)
            {
                return;
            }
            if (fromAirport.Id == toAirport.Id)
            {
                return;
            }

            (DataContext as MenuViewModel)!.IsFlightsLoading = true;
            await SearchFlightsAsync(fromAirport.Id, toAirport.Id);
            (DataContext as MenuViewModel)!.IsFlightsLoading = false;
        }
        else
        {
            (DataContext as MenuViewModel)!.IsFlightsLoading = true;
            await LoadFlightsAsync();
            (DataContext as MenuViewModel)!.IsFlightsLoading = false;
        }
    }

    private async void SortingBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded)
        {
            return;
        }
        if (_isSearching)
        {
            var fromAirport = FromBox.SelectedItem as AirportDto;
            var toAirport = ToBox.SelectedItem as AirportDto;

            if (fromAirport == null || toAirport == null)
            {
                return;
            }
            if (fromAirport.Id == toAirport.Id)
            {
                return;
            }

            (DataContext as MenuViewModel)!.IsFlightsLoading = true;
            await SearchFlightsAsync(fromAirport.Id, toAirport.Id);
            (DataContext as MenuViewModel)!.IsFlightsLoading = false;
        }
        else
        {
            (DataContext as MenuViewModel)!.IsFlightsLoading = true;
            await LoadFlightsAsync();
            (DataContext as MenuViewModel)!.IsFlightsLoading = false;
        }
    }

    private async void OpenDrawerButton_Click(object? sender, RoutedEventArgs e)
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
        await OverlayDrawer.ShowStandardAsync(control: _drawerView, vm:null, options:options);
        
    }
}