using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Interactivity;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using FlightsBookingX.ViewModels;
using Shared.Dtos;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Threading;
using Ursa.Controls;

namespace FlightsBookingX;

public partial class SeatSelectionView : ContentPage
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

    /*protected override async void OnNavigatingFrom(NavigatingFromEventArgs e)
    {
        base.OnNavigatingFrom(e);

        var vm = DataContext as SeatSelectionViewModel;

        if (vm == null)
            return;

        bool hasSelection = vm.AllSeats.Any(s => s.IsSelected && s.IsSelectable);

        if (!hasSelection)
        {
            return;
        }

        e.Cancel = true;

        var result = await OverlayMessageBox.ShowAsync(
            "Вы уверены, что хотите покинуть эту страницу?",
            "Внимание",
            null,
            MessageBoxIcon.Warning,
            MessageBoxButton.YesNo);

        if (result == MessageBoxResult.Yes)
        {
            e.Cancel = false;
            await Dispatcher.UIThread.InvokeAsync(async () =>
            {
                await Navigation!.PopAsync();
            });
        }
        else
        {
            e.Cancel = true;
            
        }
    }*/

    private async void BookTicketsButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var newTickets = (DataContext as SeatSelectionViewModel)!.GetSelectedTickets();

        if (newTickets.Count > 0)
        {
            await SeatSelectionService.PostRangeTickets(newTickets);
            await Navigation!.PopAsync();
        }
        else
            AppState.MainView?.ShowToast("Выберите место", NotificationType.Information);
    }
}