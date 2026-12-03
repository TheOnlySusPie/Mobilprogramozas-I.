using MobileMotionTracker.ViewModels;

namespace MobileMotionTracker.Views;

/// <summary>
/// A főoldal nézet code-behind osztálya, amely összeköti a felületet a MainViewModellel.
/// </summary>
public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        BindingContext = _viewModel;
    }

    private async void OnGetLocationClicked(object? sender, EventArgs e)
    {
        await _viewModel.GetLocationAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.StopSensors();
    }
}
