using System.Collections.ObjectModel;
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
    public WelcomeView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        AppState.MainView?.StartLoading();

        CarouselPage.ItemsSource = new ObservableCollection<Page>([new LoginView(this), new RegistrationView(this)]);

        AppState.MainView?.StopLoading();
    }

    public async void SwitchToLoginView()
    {
        CarouselPage.SelectedIndex = 0;
    }

    public async void SwitchToRegistrationView()
    {
        CarouselPage.SelectedIndex = 1;
    }
}