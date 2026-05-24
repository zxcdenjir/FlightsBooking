using System.Net.Mime;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using FlightsBookingX.Core;
using FlightsBookingX.Services;
using Ursa.Controls;

namespace FlightsBookingX.Views.Authorization;

public partial class WelcomeView : ContentPage
{
    private LoginView _loginView = null!;
    private RegistrationView _registrationView = null!;

    public WelcomeView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        AppState.MainView?.StartLoading();

        _loginView = new LoginView(this);
        _registrationView = new RegistrationView(this);

        ContentPresenter.Content = _loginView;

        

        AppState.MainView?.StopLoading();
    }

    public void SwitchToLoginView()
    {
        ContentPresenter.Content = _loginView;
    }

    public void SwitchToRegistrationView()
    {
        ContentPresenter.Content = _registrationView;
    }
}