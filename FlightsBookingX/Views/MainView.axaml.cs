using Avalonia;
using Avalonia.Layout;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Notifications;
using Avalonia.Markup.Xaml;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using FlightsBookingX.Views.Authorization;
using FlightsBookingX.Views.Menu;
using Shared.Dtos;
using System;
using System.Threading.Tasks;
using Avalonia.Media;
using Ursa.Controls;
using Material.Icons.Avalonia;
using Material.Icons;

namespace FlightsBookingX.Views;

public partial class MainView : UserControl
{
    public WindowToastManager ToastManager { get; private set; } = null!;

    public MainView()
    {
        InitializeComponent();

        if (Platform.IsAndroid)
        {
            RootScaler.LayoutTransform = new ScaleTransform(0.5, 0.5);
        }
        
        DataContext = this;

        Loaded += async (_, _) =>
        {
            AppState.MainView = this;

            ToastManager = new WindowToastManager(TopLevel.GetTopLevel(this))
            {
                MaxItems = 3
            };
            StartLoading();

            try
            {
                if (!await UserService.IsApiAvailableAsync())
                {
                    if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime app)
                    {
                        app.Shutdown();
                    }
                    return;
                }

                if (Platform.IsAndroid || Platform.IsDesktop)
                {
                    var restored = await AuthService.RestoreSessionAsync();

                    if (restored.Success)
                    {
                        var user = await UserService.GetCurrentUserAsync();
                        AppState.CurrentUser = user;
                    }
                }

                StopLoading();
            }
            catch (Exception ex)
            {
                StopLoading();
                ShowToast(ex.InnerException?.Message ?? ex.Message, NotificationType.Error);
            }
            
            if (AppState.CurrentUser != null)
                ShowMenu();
            else
                ShowWelcome();
        };
    }

    

    public void ShowToast(string message, NotificationType notificationType)
    {
        ToastManager.Show(
            content: message,
            showIcon: true,
            showClose: true,
            type: notificationType,
            expiration: TimeSpan.FromSeconds(3),
            classes: ["Light"]
        );
    }

    public void StartLoading()
    {
        LoadingContainer.IsLoading = true;
    }

    public void StopLoading()
    {
        LoadingContainer.IsLoading = false;
    }

    public async void ShowWelcome()
    {
        await Nav.ReplaceAsync(new WelcomeView());
    }

    public async void ShowMenu()
    {
        await Nav.ReplaceAsync(new MenuView());
    }

    public async void ShowSeatSelection(FlightDto flight)
    {
        await Nav.PushAsync(new SeatSelectionView(flight));
    }
}