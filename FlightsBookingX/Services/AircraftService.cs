using System;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls.Notifications;
using FlightsBookingX.Core;
using Shared.Dtos;
using Shared.Serialization;

namespace FlightsBookingX.Services;

public static class AircraftService
{
    public static async Task<AircraftForPageDto?> GetAircrafts(int page, int pageSize)
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync($"Aircraft?page={page}&pageSize={pageSize}");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
                return null;
            }

            AircraftForPageDto? result = JsonSerializer.Deserialize(body, ApiJsonContext.Default.AircraftForPageDto);
            return result;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return null;
        }
    }
}