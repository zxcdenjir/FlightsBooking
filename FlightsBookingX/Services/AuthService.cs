using FlightsBookingX.Core;
using FlightsBookingX.Core.Session;
using Shared.Dtos;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace FlightsBookingX.Services;

public static class AuthService
{
    private static ISessionStorage sessionStorage = null!;

    static AuthService()
    {
        if (Platform.IsDesktop)
            sessionStorage = new FileSessionStorage();
        else if (Platform.IsAndroid)
            sessionStorage = new AndroidSessionStorage();
    }

    public static string? Token { get; private set; }

    public static async Task<bool> LoginAsync(string email, string password, bool rememberMe)
    {
        try
        {
            var response = await AppState.HttpClient.PostAsJsonAsync(
                "Auth/login",
                new LoginDto
                {
                    Email = email,
                    Password = password
                });

            if (!response.IsSuccessStatusCode)
                return false;

            var tokenDto = await response.Content.ReadFromJsonAsync<TokenDto>();

            if (tokenDto == null || string.IsNullOrWhiteSpace(tokenDto.Token))
                return false;

            Token = tokenDto.Token;

            SetAuthHeader(Token);

            if (rememberMe)
                await sessionStorage.SaveTokenAsync(Token);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public static async Task<bool> RestoreSessionAsync()
    {
        var token = await sessionStorage.LoadTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
            return false;

        Token = token;

        SetAuthHeader(token);

        return true;
    }

    public static async Task LogoutAsync()
    {
        Token = null;

        AppState.HttpClient.DefaultRequestHeaders.Authorization = null;

        await sessionStorage.ClearAsync();
    }

    private static void SetAuthHeader(string token)
    {
        AppState.HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}