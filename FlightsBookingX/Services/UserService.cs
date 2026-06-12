using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Notifications;
using FlightsBookingX.Core;
using Shared.Dtos;
using Shared.Serialization;
using Ursa.Controls;

namespace FlightsBookingX.Services;

public static class UserService
{
    public static async Task<UserDto?> GetCurrentUserAsync()
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync("User/me");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
                return null;
            }

            var user = JsonSerializer.Deserialize(body, ApiJsonContext.Default.UserDto);

            if (user == null)
            {
                AppState.MainView?.ShowToast("Ошибка: пустой ответ от сервера", NotificationType.Error);
            }

            return user;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);

            return null;
        }
    }

    public static async Task<int?> FindUserByEmail(string email)
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync($"User/FindUserIdByEmail?email={email}");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode != HttpStatusCode.NotFound)
                {
                    AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {response.ReasonPhrase}",
                        NotificationType.Error);
                }

                return null;
            }

            var userId = int.Parse(body);

            return userId;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);

            return null;
        }
    }

    public static async Task<bool> RegisterUserAsync(UserDto user)
    {
        try
        {
            var response =
                await AppState.HttpClient.PostAsJsonAsync("User/register", user, ApiJsonContext.Default.UserDto);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка: {response.StatusCode}. {body}", NotificationType.Error);
                return false;
            }

            AppState.MainView?.ShowToast("Регистрация прошла успешно! Теперь вы можете войти в систему.",
                NotificationType.Success);
            return true;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return false;
        }
    }

    public static async Task<List<TicketDto>?> GetMyTickets()
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync("User/myTickets");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
                return null;
            }

            var result = JsonSerializer.Deserialize(body, ApiJsonContext.Default.ListTicketDto);
            return result;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);

            return null;
        }
    }

    public static async Task<UsersForPageDto?> GetUsers(int page, int pageSize)
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync($"User?page={page}&pageSize={pageSize}");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
                return null;
            }

            UsersForPageDto? result = JsonSerializer.Deserialize(body, ApiJsonContext.Default.UsersForPageDto);
            return result;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return null;
        }
    }

    public static async Task<bool> ChangePassword(int userId, string newPassword)
    {
        try
        {
            var response = await AppState.HttpClient.PutAsJsonAsync($"User/{userId}/password",
                new ChangePasswordDto { NewPassword = newPassword }, ApiJsonContext.Default.ChangePasswordDto);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка: {response.StatusCode}. {body}", NotificationType.Error);
                return false;
            }

            AppState.MainView?.ShowToast("Пароль успешно изменён!", NotificationType.Success);
            return true;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return false;
        }
    }

    public static async Task<bool> IsApiAvailableAsync()
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync("User/ping");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception();
            }

            return response.IsSuccessStatusCode;
        }
        catch
        {
            await OverlayMessageBox.ShowAsync(
                "Не удалось установить соединение с сервером.\nПовторите попытку позже.",
                "Ошибка",
                null,
                MessageBoxIcon.Error);

            if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime app)
            {
                app.Shutdown();
            }

            return false;
        }
    }

    public static async Task UpdateUser(UserDto editedUser)
    {
        try
        {
            var response = await AppState.HttpClient.PutAsJsonAsync($"User",
                editedUser, ApiJsonContext.Default.UserDto);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка: {response.StatusCode}. {body}", NotificationType.Error);
                return;
            }

            AppState.MainView?.ShowToast("Данные успешно обновлены", NotificationType.Success);
            AppState.CurrentUser = editedUser;
            AppState.MainView?.ShowMenu();
            return;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return;
        }
    }
}