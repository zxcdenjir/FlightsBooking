using FlightsBookingX.Core.Session;
using FlightsBookingX.Views;
using Shared.Dtos;
using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace FlightsBookingX.Core;

public static class AppState
{
    public static MainView? MainView { get; set; }

    public static UserDto? CurrentUser { get; set; }

    public static readonly HttpClient HttpClient;

    public static ISessionStorage Session { get; set; } = null!;

    static AppState()
    {
        HttpClient = new HttpClient
        {
            BaseAddress = new Uri("https://denjir-host.ru/FlightsBookingApi/")
        };
    }
}