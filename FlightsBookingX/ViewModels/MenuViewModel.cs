using CommunityToolkit.Mvvm.ComponentModel;


namespace FlightsBookingX.ViewModels;

public partial class MenuViewModel : ObservableObject
{
    [ObservableProperty] public partial bool IsFlightsLoading { get; set; } = false;
}