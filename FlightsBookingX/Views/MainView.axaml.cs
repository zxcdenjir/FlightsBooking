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
        
        SizeChanged += MainView_SizeChanged;
        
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

    private void MainView_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        // Базовое разрешение, под которое затачивался дизайн (ваша десктопная минималка)
        const double baseWidth = 1280.0;
        const double baseHeight = 720.0;

        double currentWidth = e.NewSize.Width;
        double currentHeight = e.NewSize.Height;

        // Защита от нулевых размеров при инициализации
        if (currentWidth <= 0 || currentHeight <= 0) return;

        // Вычисляем коэффициенты масштабирования для обеих осей
        double scaleX = currentWidth / baseWidth;
        double scaleY = currentHeight / baseHeight;

        // Выбираем минимальный коэффициент (Uniform-масштабирование),
        // чтобы содержимое гарантированно влезло и по ширине, и по высоте.
        double scale = Math.Min(scaleX, scaleY);

        // --- НАСТРОЙКА ПОВЕДЕНИЯ ---
        
        // 1. Ограничение сверху: не хотим, чтобы на огромных 2K/4K мониторах 
        // интерфейс раздувался. Пусть он просто растягивается адаптивно (Scale = 1.0)
        if (scale > 1.0) 
        {
            scale = 1.0;
        }
        
        // 2. Ограничение снизу: чтобы на совсем крошечных экранах 
        // интерфейс не превратился в нечитаемую точку (минимальный масштаб 0.4)
        if (scale < 0.4) 
        {
            scale = 0.4;
        }

        // Применяем трансформацию к нашему RootScaler
        RootScaler.LayoutTransform = new ScaleTransform(scale, scale);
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