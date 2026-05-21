using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Shared.Dtos;

namespace FlightsBookingX.Core.Session;

public class FileSessionStorage : ISessionStorage
{
    private readonly string _path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "FlightsBookingX",
        "session.json");

    public async Task SaveTokenAsync(string token)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);

        var json = JsonSerializer.Serialize(new { Token = token });

        await File.WriteAllTextAsync(_path, json);
    }

    public async Task<string?> LoadTokenAsync()
    {
        if (!File.Exists(_path))
            return null;

        var json = await File.ReadAllTextAsync(_path);

        return JsonSerializer.Deserialize<TokenDto>(json)?.Token;
    }

    public Task ClearAsync()
    {
        if (File.Exists(_path))
            File.Delete(_path);

        return Task.CompletedTask;
    }
}