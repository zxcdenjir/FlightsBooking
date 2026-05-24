using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls.Notifications;
using FlightsBookingX.Core;
using Shared.Dtos;
using Shared.Serialization;

namespace FlightsBookingX.Services;

public class RoleService
{
    public static async Task<List<UserRoleDto>?> GetRolesAsync()
    {
        try
        {
            var response = await AppState.HttpClient.GetAsync("Role");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                AppState.MainView?.ShowToast($"Ошибка {response.StatusCode}. {body}", NotificationType.Error);
                return null;
            }

            List<UserRoleDto>? result = JsonSerializer.Deserialize(body, ApiJsonContext.Default.ListUserRoleDto);
            return result;
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", NotificationType.Error);
            return null;
        }
    }
}