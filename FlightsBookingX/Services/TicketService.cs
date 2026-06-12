using System;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls.Notifications;
using FlightsBookingX.Core;
using Shared.Dtos;
using Shared.Serialization;

namespace FlightsBookingX.Services;

public class TicketService
{
    public static async Task<TicketsForPageDto?> GetTickets(int page, int pageSize)
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync($"Ticket?page={page}&pageSize={pageSize}");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
                return null;
            }

            TicketsForPageDto? result = JsonSerializer.Deserialize(body, ApiJsonContext.Default.TicketsForPageDto);
            return result;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return null;
        }
    }

    public static async Task DeleteTicket(int ticketId)
    {
        var response = await AppState.HttpClient.DeleteAsync($"Ticket/{ticketId}");
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
            return;
        }
        else
        {
            AppState.MainView?.ShowToast("Успешно", NotificationType.Success);
        }
    }
}