using System.Threading.Tasks;

namespace FlightsBookingX.Core.Session;

public interface ISessionStorage
{
    Task SaveTokenAsync(string token);
    Task<string?> LoadTokenAsync();
    Task ClearAsync();
}