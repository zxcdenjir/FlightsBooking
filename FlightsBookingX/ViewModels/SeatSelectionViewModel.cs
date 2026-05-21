using CommunityToolkit.Mvvm.ComponentModel;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace FlightsBookingX.ViewModels;

public partial class SeatSelectionViewModel : ObservableObject
{
    [ObservableProperty]
    private FlightDto currentFlight = null!;

    [ObservableProperty]
    private int currentPlaneColumns = 6;

    [ObservableProperty]
    private bool isUpperDeckVisible;

    public ObservableCollection<SeatViewModel> LowerDeckSeats { get; } = [];
    public ObservableCollection<SeatViewModel> UpperDeckSeats { get; } = [];

    private List<int> occupiedSeatNumbers = [];

    public SeatSelectionViewModel(FlightDto flight)
    {
        CurrentFlight = flight;
        _ = LoadTicketsAsync();
    }

    public string FlightRoute => $"{CurrentFlight.FromAirport?.City?.Name} → {CurrentFlight.ToAirport?.City?.Name}";

    public string FlightNumber => $"Рейс: {CurrentFlight.FlightNumber}";

    public string AircraftModel => CurrentFlight.Aircraft?.ToString() ?? "—";

    public int TotalSeats => CurrentFlight.Aircraft?.SeatsCount ?? 0;

    public int OccupiedSeats => occupiedSeatNumbers.Count;

    public int AvailableSeats => Math.Max(0, TotalSeats - OccupiedSeats);

    public string SeatsInfo => $"Свободно {AvailableSeats} из {TotalSeats}";

    public int SeatsProgressMaximum => TotalSeats;

    public int SeatsProgressValue => AvailableSeats;

    public IEnumerable<SeatViewModel> AllSeats => LowerDeckSeats.Concat(UpperDeckSeats);

    private async Task LoadTicketsAsync()
    {
        var tickets = await SeatSelectionService.GetTicketsFromFlight(CurrentFlight.Id);

        if (tickets is null)
            return;

        occupiedSeatNumbers = tickets
            .Where(t => t.SeatNumber > 0)
            .Select(t => t.SeatNumber)
            .ToList();

        OnPropertyChanged(nameof(OccupiedSeats));
        OnPropertyChanged(nameof(AvailableSeats));
        OnPropertyChanged(nameof(SeatsInfo));
        OnPropertyChanged(nameof(SeatsProgressMaximum));
        OnPropertyChanged(nameof(SeatsProgressValue));

        GenerateMap();
    }

    public void GenerateMap()
    {
        LowerDeckSeats.Clear();
        UpperDeckSeats.Clear();

        var aircraft = CurrentFlight.Aircraft;
        if (aircraft is null || aircraft.SeatsCount <= 0)
            return;

        var layout = GetLayout(aircraft.SeatsCount);

        CurrentPlaneColumns = layout.Cols;
        IsUpperDeckVisible = layout.TwoDecks;

        if (layout.TwoDecks)
        {
            int half = aircraft.SeatsCount / 2;

            FillDeck(LowerDeckSeats, 1, half, layout.Cols, layout.Spacers);
            FillDeck(UpperDeckSeats, half + 1, aircraft.SeatsCount, layout.Cols, layout.Spacers);
        }
        else
        {
            FillDeck(LowerDeckSeats, 1, aircraft.SeatsCount, layout.Cols, layout.Spacers);
        }
    }

    private (int Cols, int[] Spacers, bool TwoDecks) GetLayout(int seatsCount)
    {
        return seatsCount switch
        {
            <= 120 => (6, [2], false),
            <= 220 => (7, [ 3 ], false),
            _ => (11, [3, 7], true)
        };
    }

    private void FillDeck(
        ObservableCollection<SeatViewModel> target,
        int startNum,
        int endNum,
        int cols,
        int[] spacers)
    {
        int current = startNum;

        while (current <= endNum)
        {
            for (int c = 0; c < cols; c++)
            {
                if (current > endNum)
                    break;

                if (spacers.Contains(c))
                {
                    target.Add(new SeatViewModel
                    {
                        IsSpacer = true
                    });
                    continue;
                }

                int seatNumber = current++;
                target.Add(new SeatViewModel
                {
                    Number = seatNumber,
                    IsOccupied = occupiedSeatNumbers.Contains(seatNumber)
                });
            }
        }
    }

    public List<TicketDto> GetSelectedTickets()
    {
        var seats = AllSeats.Where(s => s.IsSelected && s.IsSelectable);

        List<TicketDto> newTickets = [];

        foreach (var seat in seats)
        {
            newTickets.Add(new TicketDto
            {
                UserId = AppState.CurrentUser!.Id,
                FlightId = CurrentFlight.Id,
                SeatNumber = seat.Number,
                BookingDate = DateTime.Now
            });
        }

        return newTickets;
    }
}

public partial class SeatViewModel : ObservableObject
{
    [ObservableProperty]
    private int number;

    [ObservableProperty]
    private bool isOccupied;

    [ObservableProperty]
    private bool isSelected;

    [ObservableProperty]
    private bool isSpacer;

    public bool IsSeat => !IsSpacer;
    public bool IsSelectable => !IsOccupied && !IsSpacer;

    partial void OnIsOccupiedChanged(bool value)
    {
        OnPropertyChanged(nameof(IsSelectable));
    }

    partial void OnIsSpacerChanged(bool value)
    {
        OnPropertyChanged(nameof(IsSeat));
        OnPropertyChanged(nameof(IsSelectable));
    }
}