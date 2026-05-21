using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FlightsBookingX.Views.Authorization;

public partial class RegistrationView : UserControl
{
    private WelcomeView _welcomeView = null!;
    
    public RegistrationView()
    {
        InitializeComponent();
    }
    
    public RegistrationView(WelcomeView welcomeView)
    {
        InitializeComponent();
        _welcomeView = welcomeView;
    }

    private void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        _welcomeView.SwitchToLoginView();
    }

    private void RegisterButton_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }
}