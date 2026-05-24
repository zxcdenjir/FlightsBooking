using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace FlightsBookingX.Core.Session;

public class AndroidSessionStorage : ISessionStorage
{
    public Task SaveTokenAsync(string token)
    {
        Preferences.Set("jwt", token);
        return Task.CompletedTask;
    }

    public Task<string?> LoadTokenAsync()
    {
        var token = Preferences.Get("jwt", null);
        return Task.FromResult(token)!;
    }

    public Task ClearAsync()
    {
        Preferences.Remove("jwt");
        return Task.CompletedTask;
    }
}
