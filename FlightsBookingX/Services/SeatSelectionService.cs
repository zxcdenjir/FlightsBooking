using Avalonia.Controls.Notifications;
using FlightsBookingX.Core;
using Shared.Dtos;
using Shared.Serialization;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace FlightsBookingX.Services;

public static class SeatSelectionService
{
    public static async Task<List<TicketDto>?> GetTicketsFromFlight(int flightId)
    {
        try
        {
            var response = await AppState.HttpClient.GetFromJsonAsync($"Ticket/GetTicketsFromFlight/{flightId}", ApiJsonContext.Default.ListTicketDto);

            if (response == null)
            {
                AppState.MainView?.ShowToast("Такой полёт не найден", Avalonia.Controls.Notifications.NotificationType.Error);
                return null;
            }

            return response;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast(ex.InnerException?.Message ?? ex.Message, Avalonia.Controls.Notifications.NotificationType.Error);
            return null;
        }
    }

    public static async Task PostRangeTickets(List<TicketDto> tickets)
    {
        var response = await AppState.HttpClient.PostAsJsonAsync(
                "Ticket/PostRangeTickets",
                tickets,
                ApiJsonContext.Default.ListTicketDto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            AppState.MainView?.ShowToast(string.IsNullOrWhiteSpace(error) ? $"Ошибка отправки билетов ({response.StatusCode})" : error, NotificationType.Error);
            return;
        }

        AppState.MainView?.ShowToast($"Успешно забронированных билетов: {tickets.Count}", NotificationType.Success);
    }
}
