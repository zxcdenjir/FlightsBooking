using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using Shared.Dtos;
using Ursa.Controls;

namespace FlightsBookingX.Views.Authorization;

public partial class SendCodeView : ContentPage
{
    private DispatcherTimer _timer = new DispatcherTimer();
    private TimeSpan _time = TimeSpan.FromMinutes(1);
    private UserDto _user = null!;

    private bool _forRegistration = false;

    private int? _userId;
    private string? _emailForPassword;
    
    private string _code = string.Empty;

    public SendCodeView()
    {
        InitializeComponent();
    }

    public SendCodeView(UserDto user)
    {
        InitializeComponent();
        _user = user;
        _forRegistration = true;

        DescriptionTextBlock.Text =
            $"На почту {_user.Email} был отправлен код подтверждения. Проверьте папку спам, письмо могло попасть туда ошибочно.";

        TimerTextBlock.Text = _time.ToString(@"mm\:ss");
        _timer.Interval = TimeSpan.FromSeconds(1);

        _timer.Tick += (sender, args) =>
        {
            _time -= TimeSpan.FromSeconds(1);
            TimerTextBlock.Text = _time.ToString(@"mm\:ss");
            if (_time <= TimeSpan.Zero)
            {
                _timer.Stop();
                ResendCodeButton.IsEnabled = true;
            }
        };

        Loaded += (_, _) => _ = SendCodeForRegister();
    }
    
    public SendCodeView(string email)
    {
        InitializeComponent();
        _forRegistration = false;
        _emailForPassword = email;
        DescriptionTextBlock.Text =
            $"На почту {email} был отправлен код подтверждения. Проверьте папку спам, письмо могло попасть туда ошибочно.";

        TimerTextBlock.Text = _time.ToString(@"mm\:ss");
        _timer.Interval = TimeSpan.FromSeconds(1);

        _timer.Tick += (sender, args) =>
        {
            _time -= TimeSpan.FromSeconds(1);
            TimerTextBlock.Text = _time.ToString(@"mm\:ss");
            if (_time <= TimeSpan.Zero)
            {
                _timer.Stop();
                ResendCodeButton.IsEnabled = true;
            }
        };

        Loaded += (_, _) => _ = SendCodeForPassword();
    }

    private async Task SendCodeForRegister()
    {
        ResendCodeButton.IsEnabled = false;
        _time = TimeSpan.FromMinutes(1);
        _timer.Start();
        
        _code = new Random().Next(100000, 999999).ToString();
        try
        {
            MailAddress from = new("flightsbooking@denjir-host.ru", "FlightsBooking");
            MailAddress to = new(_user.Email);
            MailMessage message = new(from, to)
            {
                Subject = "FlightsBooking - Код подтверждения регистрации",
                Body = $"""
                        Ваш код: {_code}. Используйте его для продолжения регистрации.

                        Если Вы не запрашивали это сообщение, проигнорируйте его.

                        С уважением,
                        FlightsBooking.
                        """,
                IsBodyHtml = false
            };

            using SmtpClient smtpClient = new("mail.denjir-host.ru", 587);
            smtpClient.Credentials = new NetworkCredential("flightsbooking@denjir-host.ru", "15921592");
            smtpClient.EnableSsl = true;

            await smtpClient.SendMailAsync(message);
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка при отправке: {ex.Message}",  NotificationType.Error);
        }
    }

    private async Task SendCodeForPassword()
    {
        ResendCodeButton.IsEnabled = false;
        _time = TimeSpan.FromMinutes(1);
        _timer.Start();

        _userId = await UserService.FindUserByEmail(_emailForPassword!);
        
        if (_userId == null) return;
        
        _code = new Random().Next(100000, 999999).ToString();
        try
        {
            MailAddress from = new("flightsbooking@denjir-host.ru", "FlightsBooking");
            MailAddress to = new(_emailForPassword!);
            MailMessage message = new(from, to)
            {
                Subject = "FlightsBooking - Восстановления пароля",
                Body = $"""
                        Ваш код: {_code}. Используйте его для восстановления пароля.

                        Если Вы не запрашивали это сообщение, проигнорируйте его.

                        С уважением,
                        FlightsBooking.
                        """,
                IsBodyHtml = false
            };

            using SmtpClient smtpClient = new("mail.denjir-host.ru", 587);
            smtpClient.Credentials = new NetworkCredential("flightsbooking@denjir-host.ru", "15921592");
            smtpClient.EnableSsl = true;

            await smtpClient.SendMailAsync(message);
        }
        catch (Exception ex)
        {
            AppState.MainView?.ShowToast($"Ошибка при отправке: {ex.Message}",  NotificationType.Error);
        }
    }

    private async void PinCode_OnComplete(object? sender, PinCodeCompleteEventArgs e)
    {
        if (_code != string.Join("", e.Code))
        {
            AppState.MainView?.ShowToast("Неверный код", NotificationType.Error);
            return;
        }
        
        if (_forRegistration)
        {
            AppState.MainView?.StartLoading();
            var success = await UserService.RegisterUserAsync(_user);
            AppState.MainView?.StopLoading();

            if (success)
            {
                AppState.MainView?.ShowWelcome();
            }
        }
        else
        {
            await Navigation!.ReplaceAsync(new ChangePasswordView((int)_userId!));
        }

    }

    private async void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        await Navigation!.PopAsync();
    }

    private async void ResendCodeButton_OnClick(object? sender, RoutedEventArgs e)
    {
        _ = _forRegistration ? SendCodeForRegister() : SendCodeForPassword();
    }
}