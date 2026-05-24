using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Services;
using Shared.Dtos;
using Ursa.Controls;

namespace FlightsBookingX.Views.Admin.Pages;

public partial class UsersAdminPage : ContentPage
{
    public UsersAdminPage()
    {
        InitializeComponent();
    }

    private void AddUserButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }

    private void EditUserButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }

    private void DeleteUserButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }

    private async void Pagination_CurrentPageChanged(object? sender, ValueChangedEventArgs<int> e)
    {
        LoadingContainer.IsLoading = true;
        var dto = await UserService.GetUsers(Pagination.CurrentPage ?? 1, Pagination.PageSize); 
        await Task.Delay(200);
        LoadingContainer.IsLoading = false;
        
        TotalUsersBlock.Text = $"Всего пользователей: {dto?.TotalCount ?? 0}";
        TotalAdminsBlock.Text = $"Администраторов: {dto?.AdminsCount ?? 0}";
        TotalClientsBlock.Text = $"Клиентов: {dto?.ClientsCount ?? 0}";

        Pagination.TotalCount = dto?.TotalCount ?? 0;
        ItemsControl.ItemsSource = dto?.UsersForPage ?? [];
    }
}