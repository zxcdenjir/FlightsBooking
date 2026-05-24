using System;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Avalonia.Controls.Notifications;
using FlightsBookingX.Core;
using FlightsBookingX.Core.Session;
using Shared.Dtos;
using Shared.Serialization;
using Ursa.Controls;

namespace FlightsBookingX.Services;

public static class AuthService
{
    private static readonly ISessionStorage? SessionStorage;

    static AuthService()
    {
        if (Platform.IsDesktop)
            SessionStorage = new FileSessionStorage();
        else if (Platform.IsAndroid)
            SessionStorage = new AndroidSessionStorage();
    }

    public static string? Token { get; private set; }

    public static async Task<(bool Success, string? Error)> LoginAsync(
        string email,
        string password,
        bool rememberMe)
    {
        try
        {
            var response = await AppState.HttpClient.PostAsJsonAsync(
                "Auth/login",
                new LoginDto
                {
                    Email = email,
                    Password = password
                },
                ApiJsonContext.Default.LoginDto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                return (false,
                    string.IsNullOrWhiteSpace(error)
                        ? $"Ошибка входа ({response.StatusCode})"
                        : error);
            }

            var tokenDto = await response.Content.ReadFromJsonAsync(ApiJsonContext.Default.TokenDto);

            if (tokenDto == null || string.IsNullOrWhiteSpace(tokenDto.Token))
                return (false, "Сервер не вернул токен");

            Token = tokenDto.Token;
            SetAuthHeader(Token);

            if (rememberMe && SessionStorage != null)
                await SessionStorage.SaveTokenAsync(Token);

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка соединения: {ex.Message}");
        }
    }

    public static async Task<(bool Success, string? Error)> RestoreSessionAsync()
    {
        if (SessionStorage == null)
            return (false, "SessionStorage не инициализирован");

        var token = await SessionStorage.LoadTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
            return (false, "Нет сохранённой сессии");

        Token = token;
        SetAuthHeader(token);

        return (true, null);
    }

    public static async Task LogoutAsync()
    {
        Token = null;
        AppState.HttpClient.DefaultRequestHeaders.Authorization = null;

        if (SessionStorage != null)
            await SessionStorage.ClearAsync();
    }

    private static void SetAuthHeader(string token)
    {
        AppState.HttpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }
}