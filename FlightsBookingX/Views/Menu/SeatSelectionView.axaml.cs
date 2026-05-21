// FlightsBookingX/SeatSelectionView.axaml.cs
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Interactivity;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using FlightsBookingX.ViewModels;
using Shared.Dtos;
using System.Collections.Generic;
using System.Linq;
using Ursa.Controls;

namespace FlightsBookingX;

public partial class SeatSelectionView : UserControl
{
    public SeatSelectionView()
    {
        InitializeComponent();
    }

    public SeatSelectionView(FlightDto flight)
    {
        InitializeComponent();
        DataContext = new SeatSelectionViewModel(flight);
    }

    private async void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (!(DataContext as SeatSelectionViewModel)!.AllSeats.Any(s => s.IsSelected && s.IsSelectable))
        {
            AppState.MainView?.ShowMenu();
            return;
        }

        var result = await OverlayMessageBox.ShowAsync(
            "Вы уверенты, что хотите покинуть эту страницу?", 
            "Внимание", 
            null,
            MessageBoxIcon.Warning,
            MessageBoxButton.YesNo);

        if (result == MessageBoxResult.Yes)
        {
            AppState.MainView?.ShowMenu();
        }
    }

    private async void BookTicketsButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var newTickets = (DataContext as SeatSelectionViewModel)!.GetSelectedTickets();

        if (newTickets != null && newTickets.Count > 0)
        {
            await SeatSelectionService.PostRangeTickets(newTickets);
            AppState.MainView?.ShowMenu();
        }            
        else
            AppState.MainView?.ShowToast("Выберите место", NotificationType.Information);
    }
}