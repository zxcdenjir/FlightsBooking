using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using FlightsBookingX.Core;
using Shared.Dtos;
using Shared.Serialization;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FlightsBookingX.Services;

public static class MenuService
{
    public static async Task<List<AirportDto>?> GetAirports()
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync("Airport/GetAllAirports");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
                return null;
            }

            var result = JsonSerializer.Deserialize(body, ApiJsonContext.Default.ListAirportDto);

            return result;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);

            return null;
        }
    }

    public static async Task<FlightsForPageDto?> GetFlights(int page, int pageSize, int sortingType)
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync($"Flight/GetFlights?page={page}&pageSize={pageSize}&sortingType={sortingType}");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
                return null;
            }

            var result = JsonSerializer.Deserialize(body, ApiJsonContext.Default.FlightsForPageDto);
            return result;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return null;
        }
    }

    public static async Task<FlightsForPageDto?> SearchFlights(int fromAirportId, int toAirportId, int page, int pageSize, int sortingType)
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync($"Flight/SearchFlights?fromAirportId={fromAirportId}&toAirportId={toAirportId}&page={page}&pageSize={pageSize}&sortingType={sortingType}");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
                return null;
            }

            var result = JsonSerializer.Deserialize(body, ApiJsonContext.Default.FlightsForPageDto);
            return result;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return null;
        }
    }
}