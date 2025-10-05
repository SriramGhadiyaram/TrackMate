using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using ServiceTrack.Models;
using Microsoft.Maui.Dispatching;

namespace ServiceTrack;

public partial class CustomerHomePage : ContentPage
{
    private User _currentUser;

    public CustomerHomePage(User currentUser)
    {
        InitializeComponent();
        _currentUser = currentUser;

        // Start periodic in-app notifications
        StartNotificationTimer();
    }

// Inside CustomerHomePage.xaml.cs
private void StartNotificationTimer()
{
    // Create a DispatcherTimer
    var timer = Dispatcher.CreateTimer();
    timer.Interval = TimeSpan.FromSeconds(30);

    // Use a standard lambda (non-async) and call async method safely
    timer.Tick += Timer_Tick;

    timer.Start();
}

// Separate async method for Tick
private async void Timer_Tick(object sender, EventArgs e)
{
    try
    {
        var services = await App.Database.GetServicesAsync();
        var customerServices = services
            .Where(s => s.CustomerName == _currentUser.Username && !s.CustomerNotified)
            .ToList();

        foreach (var service in customerServices)
        {
            // Show toast notification
            var toast = Toast.Make(
                $"Service '{service.ItemName}' status updated: {service.Status}",
                ToastDuration.Long, 14);
            toast.Show();

            // Mark service as notified
            service.CustomerNotified = true;
            await App.Database.SaveServiceAsync(service);
        }
    }
    catch (Exception ex)
    {
        // Optionally log or ignore errors
        System.Diagnostics.Debug.WriteLine($"Notification timer error: {ex.Message}");
    }
}


    // Event handler for "Track My Requests" button
    private async void OnTrackRequestsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TrackRequestsPage(_currentUser));
    }
}
