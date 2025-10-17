using ServiceTrack.Models;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace ServiceTrack;

public partial class TrackRequestsPage : ContentPage
{
    private readonly User _currentUser;

    public TrackRequestsPage(User currentUser)
    {
        InitializeComponent();
        _currentUser = currentUser;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            if (_currentUser == null)
            {
                await DisplayAlert("Error", "User information not found.", "OK");
                return;
            }

            var allServices = await App.Database.GetServicesAsync();

            var customerServices = allServices
                .Where(s => s.CustomerName.Equals(_currentUser.Username, StringComparison.OrdinalIgnoreCase)
                         || s.CustomerPhone.Equals(_currentUser.Phone, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (customerServices.Any())
            {
                foreach (var service in customerServices)
                {
                    service.StatusColor = service.Status switch
                    {
                        "Completed" => Colors.Green,
                        "In Progress" => Colors.Orange,
                        "Pending" => Colors.Red,
                        _ => Colors.Gray
                    };

                    service.DeadlineColor = service.Deadline < DateTime.Now ? Colors.Red : Colors.Black;
                }

                RequestsList.ItemsSource = customerServices;
            }
            else
            {
                await DisplayAlert("No Requests", "You haven't requested any services yet.", "OK");
                RequestsList.ItemsSource = null;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load requests: {ex.Message}", "OK");
        }
    }

    private async void OnCopyPhoneClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is string phoneNumber && !string.IsNullOrEmpty(phoneNumber))
        {
            await Clipboard.Default.SetTextAsync(phoneNumber);
            await Toast.Make("Shopkeeper's phone number copied!", ToastDuration.Short).Show();
        }
    }
}
