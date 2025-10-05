using ServiceTrack.Models;

namespace ServiceTrack;

public partial class HomePage : ContentPage
{
    private User _currentShopkeeper;

    public HomePage(User currentShopkeeper)
    {
        InitializeComponent();
        _currentShopkeeper = currentShopkeeper;

        // Optionally, show welcome message dynamically
        WelcomeLabel.Text = $"Welcome, {_currentShopkeeper.Username}!";
    }

    private async void OnViewServicesClicked(object sender, EventArgs e)
    {
        // Navigate to ServiceListPage filtered by this shopkeeper
        await Navigation.PushAsync(new ServiceListPage(_currentShopkeeper));
    }

    private async void OnAddServiceClicked(object sender, EventArgs e)
    {
        // Navigate to AddServicePage with current shopkeeper
        await Navigation.PushAsync(new AddServicePage(_currentShopkeeper));
    }
}
