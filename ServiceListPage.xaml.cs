using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
using ServiceTrack.Models;

namespace ServiceTrack;

public partial class ServiceListPage : ContentPage
{
    private User _currentShopkeeper;
    private List<Service> services = new();

    public ServiceListPage(User currentShopkeeper)
    {
        InitializeComponent();
        _currentShopkeeper = currentShopkeeper;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        services = (await App.Database.GetServicesAsync())
            .Where(s => s.ShopkeeperName == _currentShopkeeper.Username)
            .ToList();

        foreach (var s in services)
        {
            s.StatusColor = GetStatusColor(s.Status);
            s.DeadlineColor = (s.Deadline - DateTime.Now).TotalDays <= 2 ? Colors.Red : Colors.Black;
        }

        ServicesCollection.ItemsSource = services;

        foreach (var s in services)
        {
            if ((s.Deadline - DateTime.Now).TotalDays <= 1)
                ShowToast($"Deadline approaching for {s.ItemName} ({s.CustomerName})");
        }
    }

    // ✅ New event handler for button click
    private void OnViewDetailsClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Service selectedService)
        {
            var popup = new ServiceDetailPopup(selectedService);
            this.ShowPopup(popup);
        }
    }

    private void ShowToast(string message)
    {
        var toast = Toast.Make(message, ToastDuration.Short, 12);
        toast.Show();
    }

    private Color GetStatusColor(string status)
    {
        return status switch
        {
            "Pending" => Colors.Orange,
            "In Progress" => Colors.Blue,
            "Completed" => Colors.Green,
            _ => Colors.Gray
        };
    }
}
