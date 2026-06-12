using System;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls.Notifications;
using FlightsBookingX.Core;
using Shared.Dtos;
using Shared.Serialization;

namespace FlightsBookingX.Services;

public class AirportService
{
    public static async Task<AirportForPageDto?> GetAirports(int page, int pageSize)
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync($"Airport?page={page}&pageSize={pageSize}");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {response.ReasonPhrase}", NotificationType.Error);
                return null;
            }

            AirportForPageDto? result = JsonSerializer.Deserialize(body, ApiJsonContext.Default.AirportForPageDto);
            return result;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return null;
        }
    }
}