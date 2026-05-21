using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Avalonia.Controls.Notifications;
using FlightsBookingX.Core;
using Shared.Dtos;
using Ursa.Controls;

namespace FlightsBookingX.Services;

public static class UserService
{
    public static async Task<UserDto?> LoginAsync(string email, string password)
    {
        try
        {
            var loginDto = new LoginDto { Email = email, Password = password };

            var response = await AppState.HttpClient.PostAsJsonAsync("User/login", loginDto);

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast("Неверный логин или пароль", NotificationType.Warning);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<UserDto>();
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast(ex.InnerException?.Message ?? ex.Message, NotificationType.Error);
            return null;
        }
    }

    public static async Task<UserDto?> GetCurrentUserAsync()
    {
        try
        {
            return await AppState.HttpClient
                .GetFromJsonAsync<UserDto>("User/me");
        }
        catch
        {
            return null;
        }
    }

    public static async Task<bool> IsApiAvailableAsync()
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync("User/ping");

            return response.IsSuccessStatusCode;
        }
        catch
        {
            await OverlayMessageBox.ShowAsync(
                "Не удалось установить соединение с сервером.\nПовторите попытку позже.",
                "Ошибка",
                null,
                MessageBoxIcon.Error);
            return false;
        }
    }
}