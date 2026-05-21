using System;
using System.Net.Http;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Interactivity;
using FlightsBookingX.Core;
using FlightsBookingX.Core.Session;
using FlightsBookingX.Services;
using Shared.Dtos;

namespace FlightsBookingX.Views.Authorization;

public partial class LoginView : UserControl
{
    private readonly WelcomeView _welcomeView = null!;

    public LoginView()
    {
        InitializeComponent();
    }

    public LoginView(WelcomeView welcomeView)
    {
        InitializeComponent();
        _welcomeView = welcomeView;

        EmailBox.Text = "admin1@mail.com";
        PasswordBox.Text = "admin";

        if (!Platform.IsAndroid && !Platform.IsDesktop)
        {
            RememberMeCheckBox.IsVisible = false;
        }
    }

    private async void LoginButton_OnClick(object? sender, RoutedEventArgs e)
    {
        string? email = EmailBox.Text;
        string? password = PasswordBox.Text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            AppState.MainView?.ShowToast("Заполните логин и пароль!", NotificationType.Error);
            return;
        }

        AppState.MainView?.StartLoading();

        try
        {
            ISessionStorage sessionStorage = null!;

            if (Platform.IsDesktop)
                sessionStorage = new FileSessionStorage();
            else if (Platform.IsAndroid)
                sessionStorage = new AndroidSessionStorage();


            var success = await AuthService.LoginAsync(email, password, RememberMeCheckBox.IsChecked == true);

            if (!success)
            {
                AppState.MainView?.ShowToast("Неверный логин или пароль!", NotificationType.Warning);
                return;
            }

            var authUser = await UserService.GetCurrentUserAsync();

            if (authUser != null)
            {
                if (RememberMeCheckBox.IsChecked == true)
                {

                }

                AppState.CurrentUser = authUser;

                AppState.MainView?.ShowToast($"Добро пожаловать, {authUser.FirstName}!", NotificationType.Success);

                AppState.MainView?.ShowMenu();
            }
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка соединения: {ex.Message}", NotificationType.Error);
        }
        finally
        {
            AppState.MainView?.StopLoading();
        }
    }

    private void RegisterButton_OnClick(object? sender, RoutedEventArgs e)
    {
        _welcomeView.SwitchToRegistrationView();
    }
}