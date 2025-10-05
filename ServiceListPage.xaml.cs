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

        // Load services for the current shopkeeper
        services = (await App.Database.GetServicesAsync())
            .Where(s => s.ShopkeeperName == _currentShopkeeper.Username)
            .ToList();

        // Update StatusColor and DeadlineColor for visual cues
        foreach (var s in services)
        {
            s.StatusColor = GetStatusColor(s.Status);
            s.DeadlineColor = (s.Deadline - DateTime.Now).TotalDays <= 2 ? Colors.Red : Colors.Black;
        }

        ServicesCollection.ItemsSource = services;

        // Notify shopkeeper if any deadline is near
        foreach (var s in services)
        {
            if ((s.Deadline - DateTime.Now).TotalDays <= 1)
                ShowToast($"Deadline approaching for {s.ItemName} ({s.CustomerName})");
        }
    }

    private void OnServiceSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Service selectedService)
        {
            // Show detailed popup
            var popup = new ServiceDetailPopup(selectedService);
            this.ShowPopup(popup);

            // Clear selection so user can reselect same item if needed
            ((CollectionView)sender).SelectedItem = null;
        }
    }

    private async Task ShowServiceDetailsPopup(Service service)
    {
        var action = await DisplayActionSheet(
            $"Service: {service.ItemName}",
            "Cancel",
            null,
            "Pending", "In Progress", "Completed"
        );

        if (action != "Cancel" && action != service.Status)
        {
            service.Status = action;
            await App.Database.SaveServiceAsync(service);

            // Notify customer of status change
            ShowToast($"Customer {service.CustomerName} notified: Status changed to {service.Status}");

            // Refresh list
            OnAppearing();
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
