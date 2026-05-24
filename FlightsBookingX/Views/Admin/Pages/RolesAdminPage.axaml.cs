using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Services;

namespace FlightsBookingX.Views.Admin.Pages;

public partial class RolesAdminPage : ContentPage
{
    public RolesAdminPage()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            var roles = await RoleService.GetRolesAsync() ?? [];
            ItemsControl.ItemsSource = roles;
            TotalRolesBlock.Text = $"Всего ролей: {roles.Count}";
        };
    }

    private void DeleteRoleButton_OnClick(object? sender, RoutedEventArgs e)
    {
         
    }

    private void EditRoleButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }

    private void AddRoleButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }
}