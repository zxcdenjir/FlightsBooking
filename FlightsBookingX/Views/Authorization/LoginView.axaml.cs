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

public partial class LoginView : NavigationPage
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
            var result = await AuthService.LoginAsync(email, password, RememberMeCheckBox.IsChecked == true);

            if (!result)
            {
                return;
            }

            var authUser = await UserService.GetCurrentUserAsync();

            if (authUser != null)
            {
                AppState.CurrentUser = authUser;

                AppState.MainView?.ShowToast($"Добро пожаловать, {authUser.FirstName}!", NotificationType.Success);

                AppState.MainView?.ShowMenu();
            }
            else
            {
                AppState.MainView?.ShowToast("Ошибка", NotificationType.Success);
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

    private void ForgotPasswordButton_OnClick(object? sender, RoutedEventArgs e)
    {
        PushAsync(new EnterEmailView());
    }
}